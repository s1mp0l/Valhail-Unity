# Valhail — Procedural World Generation Plan

## 1. Design Goals

Reproduce the Valheim model adapted to our codebase rules (DI, EventBus, blittable structs, NGO-ready).

| Goal | Decision |
| ---- | ---- |
| **World shape** | Disc — finite, circular, ocean at the rim. No teleport edges. |
| **World size** | ~10 km radius (≈314 km²) for v1.0. MVP target: 2 km radius (≈12 km²). |
| **Determinism** | A single `int seed` reproduces the entire world byte-for-byte on every machine. |
| **Reproducibility** | Same seed + same code version → identical heightmap, biomes, resources, dungeons. |
| **Streaming** | Async chunk load/unload around player. No main-thread hitches > 2 ms. |
| **Authoring control** | Designers tune biomes, density, noise via ScriptableObjects only — no code edits. |
| **Multiplayer** | Server and clients each generate the world independently from the seed; only dynamic state is synced. |

### Anti-goals
- Infinite world (Minecraft-style).
- Runtime "live" terrain editing as a core mechanic. (Building system lives on top of terrain — no digging.)
- Editor-baked levels. Everything is generated at runtime from the seed.

---

## 2. Spatial Vocabulary

| Term | Size | Purpose |
| ---- | ---- | ---- |
| **World** | radius `R` (configurable in `WorldSettings`) | The disc. Anything outside `R` is open ocean. |
| **Zone** | 64 × 64 m | Deterministic placement unit. The atomic unit of object spawning. Mirrors Valheim's "zone". |
| **Chunk** | 1 zone = 1 Unity `Terrain` instance | Streaming unit. Loaded/unloaded by `ChunkManager`. |
| **Heightmap cell** | 1 m | Resolution of the heightmap (`65 × 65` samples per 64 m chunk → `64` quads). |

A 2 km radius MVP world ≈ 1 250 zones (manageable). A 10 km world ≈ 31 000 zones — the streaming system must never instantiate them all at once.

> **Why 64 m?** Big enough that zone boundaries are rarely visible in one frame; small enough that each zone is a few hundred KB of mesh + objects. Matches Valheim. Power-of-two sizes simplify hashing and make Unity heightmap dimensions clean.

---

## 3. Generation Pipeline (High Level)

Pipeline is **layered** — each layer is a pure function of `(seed, worldPosition)`, so any tile can be regenerated on demand without holding the entire world in memory.

```
seed ──► WorldGenerator
         ├─► BiomeMap            (biome per zone)        ─┐
         ├─► HeightField         (height per cell)        ├─► ChunkManager
         ├─► VegetationField     (per-zone object lists)  │       │
         └─► DungeonRegistry     (deterministic dungeon   │       ▼
                                  positions and ids)     ─┘   WorldChunk
                                                              ├─ Terrain (Unity)
                                                              ├─ Spawned props
                                                              └─ Dungeon entrance
```

Every layer is **stateless and pure**: given the same seed and coordinates, it returns the same bytes. The layers are derived from sub-seeds (`HashSeed(seed, "biome")`, `HashSeed(seed, "height")`, …) so changing one generator does not invalidate the others.

---

## 4. Layer 1 — Biome Map

The biome map is queried as `BiomeType GetBiome(Vector2 worldPos)`. It is **not** a giant 2D array — it is a function. Caching can be added later if profiling demands it.

### Biome assignment rules (Valheim-style)

Biomes are selected by **distance from center + low-frequency Perlin noise + height**:

```
distance = length(worldPos) / R              // 0 at center, 1 at rim
noiseA   = perlin(worldPos / 600 + offsetA)  // large warm/cold blobs
noiseB   = perlin(worldPos / 200 + offsetB)  // smaller variation
height   = HeightField.SampleNormalised(worldPos)

biome = ClassifyBiome(distance, noiseA, noiseB, height)
```

`ClassifyBiome` is a hand-authored decision tree configured in `WorldSettings` via `BiomeRule` SOs:

```
1. height < seaLevel       → Ocean
2. distance > 0.95         → Ashlands or DeepNorth (by noiseA hemisphere)
3. distance > 0.6 & noiseA → Plains
4. height > mountainLine   → Mountain
5. swampMask(noiseB)       → Swamp
6. distance < 0.2          → Meadows (always near spawn)
7. fallthrough             → BlackForest
```

This approach guarantees:
- Meadows always exist near spawn (player safety on first run).
- Hostile biomes (Plains, Ashlands) are never adjacent to spawn.
- Distance from center IS the difficulty curve.

### MVP Biome Set
1. **Meadows** — starter biome, low-poly grass plains, basic enemies.
2. **BlackForest** — first tier-up, denser trees, troll-like enemies.
3. **Ocean** — visual rim, no gameplay yet.

(Later: Swamp, Mountain, Plains, Mistlands, Ashlands, DeepNorth.)

### `BiomeDefinition : ScriptableObject`
```csharp
public class BiomeDefinition : ScriptableObject
{
    public BiomeType type;
    public Color minimapColor;

    // Terrain
    public TerrainLayer[] terrainLayers;     // grass, dirt, rock, snow
    public AnimationCurve heightCurve;       // remaps the global height to biome-specific shape
    public float heightAmplitude;
    public Vector2 heightFrequencyRange;

    // Vegetation/resources
    public BiomeSpawnEntry[] spawnEntries;   // tree/rock/pickup defs + density + min separation

    // Mobs
    public MobSpawnEntry[] mobSpawns;        // mob def + density + group size

    // Dungeons
    public DungeonSpawnEntry[] dungeons;     // dungeon def + density + min separation per zone
}
```

---

## 5. Layer 2 — Height Field

A pure function: `float SampleHeight(Vector2 worldPos)` returning meters.

### Composition

```
baseHeight        = fbm(worldPos, octaves: 5, persistence: 0.5, lacunarity: 2.1, scale: 800)
ridges            = ridgedNoise(worldPos, scale: 300) * mountainMask
plateaus          = step(plateauNoise) * plateauHeight
biomeShaped       = biomeDef.heightCurve.Evaluate(baseHeight) * biomeDef.heightAmplitude
finalHeight       = biomeShaped + ridges + plateaus + oceanFalloff(worldPos, R)
```

Where:
- **`fbm`** — fractal Brownian motion (sum of octaves of Perlin), gives natural rolling terrain.
- **`ridgedNoise`** — `1 - abs(perlin)` for sharp mountain ridges.
- **`oceanFalloff`** — radial mask that pulls heights below sea level outside `0.95 * R`.
- **`biomeDef.heightCurve`** — designer-authored curve per biome (Meadows is gentle, Mountain is sharp).

### Biome blending

At biome boundaries, the height function blends weighted by distance to the boundary:
```
height = sum over nearby biomes:  weight(biome) * heightOf(biome, pos)
```
The blend radius (e.g. 32 m) lives in `WorldSettings` and prevents sharp cliffs at biome seams.

### Implementation note
Use `Unity.Mathematics.noise.cnoise` (Burst-compatible) rather than `Mathf.PerlinNoise` (CPU-only, allocates). `WorldGenerator` jobs that compute heightmaps can be Burst-compiled `IJobParallelFor`s — important for the 10 km world target.

---

## 6. Layer 3 — Vegetation & Resources (Deterministic Placement)

The whole point of deterministic procedural is: **the same tree exists in the same spot for every player on every machine**.

### Per-zone scatter algorithm

For a zone at integer coordinates `(zx, zy)`:

```
zoneHash = HashSeed(seed, "scatter", zx, zy)
zoneRng  = new Unity.Mathematics.Random(zoneHash)
biome    = GetBiome(zoneCenter)
entries  = biome.spawnEntries

for each entry in entries:
    expectedCount = entry.densityPerZone               // e.g. 25 trees
    candidates    = PoissonDiscSample(64m × 64m,
                                       minSeparation = entry.minSeparation,
                                       rng           = zoneRng,
                                       maxSamples    = expectedCount * 2)
    for each candidate:
        if entry.placementRules.IsValid(candidate):
            yield SpawnRecord { prefabId = entry.prefab.id, pos, rot, scale }
```

**`PlacementRules`** validates per-tile constraints: slope, height, distance from water, distance from previous spawn. All checks read the height field and biome map — both stateless functions of seed + position.

### Why Poisson disc?
- Even, organic distribution (looks better than uniform random).
- Guaranteed minimum separation (no overlapping trees).
- Deterministic when given a seeded RNG.

### Output
A list of `SpawnRecord` per zone. The `WorldChunk` instantiates these prefabs (via Addressables) when it loads. Unloading writes only **modified** records (chopped trees, harvested rocks) to a delta store — pristine state is regenerated from seed on reload.

### `ResourceScatter` is the orchestrator
```csharp
public sealed class ResourceScatter
{
    public void Populate(WorldChunk chunk)
    {
        var records = _scatterCache.GetOrCompute(chunk.coord, () =>
            ScatterJob.Run(_seed, chunk.coord, _biomeMap, _heightField));

        foreach (var rec in records)
            chunk.SpawnPrefab(rec);
    }
}
```

---

## 7. Layer 4 — Dungeons

Dungeons are the trickiest piece. Two-part problem:

1. **Where** does each dungeon spawn? (Deterministic, on the world map.)
2. **What** is the interior layout? (Deterministic, generated when the player enters.)

### 7.1 Dungeon location

Same scatter algorithm as resources, but at zone granularity (1 dungeon per N zones max):

```
For each zone:
    if biome.dungeons.Length == 0: skip
    rng = new Random(HashSeed(seed, "dungeon", zx, zy))
    foreach (entry in biome.dungeons):
        if rng.NextFloat() < entry.spawnChance:
            site = ChooseFlatSpot(zone, rng)
            if site.IsValid:
                Register(new DungeonInstance {
                    id      = HashSeed(seed, "dungeon-id", zx, zy, entry.def.id),
                    coord   = site,
                    defId   = entry.def.id,
                    biome   = biome.type
                })
                break
```

The `DungeonRegistry` is built once at world creation and cached. It lives in `WorldGenerator` and is queryable as `GetDungeonsInZone(zx, zy)`.

### 7.2 Dungeon entrance

A `DungeonEntrance` prefab is spawned by the chunk just like any other resource. Interacting with it loads the dungeon **scene** (additively) or instantiates a self-contained dungeon prefab depending on the chosen approach below.

### 7.3 Interior generation — two approaches

**Option A (MVP) — Hand-authored prefab pool**

- Each `DungeonDefinition` references a list of authored interior prefabs.
- On entry, pick one deterministically: `index = HashSeed(dungeonInstance.id) % prefabs.Length`.
- Pros: fast, predictable, easy to balance.
- Cons: low replay variety per biome.

**Option B (post-MVP) — Modular room stitching**

- `DungeonDefinition` defines a grammar: room types, corridor types, max depth, branch chance.
- A seeded generator stitches authored room prefabs along snap points (similar to building system).
- Dungeons remain deterministic from `dungeonInstance.id`.
- Pros: high variety, scales well.
- Cons: 2–3 weeks of additional generator + prefab work; risks bad layouts.

**Decision:** Ship MVP with Option A; design SOs so Option B drops in later without touching gameplay code. The `DungeonDefinition` SO will already expose `interiorPrefabs[]` *and* `roomGrammar` — only one is used at a time.

### 7.4 Persistence
Dungeon state (cleared mobs, opened chests) keys off `dungeonInstance.id`. Unloading the dungeon writes a delta to the save file; the prefab is destroyed; re-entering re-instantiates and re-applies the delta.

---

## 8. Unity Terrain Strategy

### Why Unity Terrain (vs. custom mesh)?
- LOD, culling, and grass/detail systems are free.
- Terrain Tools are useful for **authored** landmarks (spawn area, set-piece dungeons that need bespoke topology).
- URP-compatible terrain shaders, scalable from low- to high-end.

### One Terrain per chunk
Each `WorldChunk` owns one `Terrain` + `TerrainData`:
- `TerrainData.heightmapResolution = 65` (for a 64 m chunk).
- `TerrainData.size = (64, maxHeight, 64)`.
- `TerrainData.SetHeights(...)` filled from the height field.
- `TerrainData.SetAlphamaps(...)` filled by biome → splat weights.
- `TerrainData.SetDetailLayer(...)` for grass/foliage in Meadows.

Adjacent chunks share heightmap edges (we sample one extra column/row to make them stitch seamlessly with `Terrain.SetNeighbors`).

### Terrain pooling
Allocating a `Terrain` per chunk is expensive. The `ChunkManager` keeps a pool of N pre-allocated `Terrain` GameObjects (size = max loaded chunks + 25%) and recycles them. Only `TerrainData` is replaced on chunk swap.

### Terrain Tools usage
**Editor only.** We use Terrain Tools (Mesh Stamps, Erosion brushes) to:
- Author the **starter zone** (a hand-tuned spawn area baked into a `TerrainData` asset and stamped into the world during generation).
- Author **landmark biomes** (e.g. the final boss arena) that need exact topology.
- Generate **biome height curves** by sculpting an example and exporting the curve.

At runtime, only the procedural pipeline runs. No Terrain Tools APIs are called in builds.

---

## 9. Streaming — `ChunkManager`

Responsibilities:
- Track the union of "active" zones around all local players (radius `loadRadius`, e.g. 3 zones = 192 m).
- Schedule async load for any active zone not currently loaded.
- Schedule unload (after a grace period) for chunks no longer active.
- Maintain neighbor links (`Terrain.SetNeighbors`) so terrain edges blend.

### Load pipeline (per chunk, async)

```
1. Reserve a Terrain instance from the pool.
2. Job: compute heightmap (Burst, IJobParallelFor over 65×65 samples).
3. Job: compute splat weights (alphamap).
4. Main thread: TerrainData.SetHeights / SetAlphamaps (these ARE main-thread only).
5. Job: PoissonDisc resource scatter (Burst) → list of SpawnRecords.
6. Main thread: instantiate prefabs via Addressables (frame-budgeted, e.g. 4 spawns/frame).
7. Apply persistence deltas (chopped trees etc.).
8. Publish ChunkLoadedEvent.
```

Steps 4 and 6 are the only main-thread steps. Steps 2-5 are jobified and Burst-compiled.

### Frame budget
- Hard cap: **2 ms/frame** spent on chunk work (instantiations, terrain commits).
- Spread over multiple frames if exceeded — never hitch.

### Unload
- Serialize delta state (anything not derivable from seed: harvested resources, placed buildings, mob deaths).
- Despawn prefabs (return to Addressables pool where pooled).
- Return `Terrain` to the pool, clear `TerrainData`.
- Publish `ChunkUnloadedEvent`.

---

## 10. Determinism Discipline

For multiplayer (NGO) and seed-reproducibility, generation MUST be deterministic. Rules:

1. **Single source of randomness per layer.** Each generator owns its own `Unity.Mathematics.Random` seeded from `HashSeed(seed, layerName, coord...)`. Never use `UnityEngine.Random` in generation code.
2. **No floating-point platform divergence.** Use `Unity.Mathematics.noise` and integer-math hashing where possible. Test on Windows + Linux server before shipping multiplayer.
3. **Never depend on iteration order of `HashSet` / `Dictionary`** in generation. Iterate sorted keys or use `NativeArray`.
4. **No dependency on time, frame number, or scene load order.** Generation is a pure function of the seed.
5. **Pin dependencies that affect noise output.** Note Unity version and `Unity.Mathematics` version in the world save header. If we change them, old worlds may regenerate differently — version migration plan needed.

A `WorldDeterminismTests` test asset validates: same seed, fresh editor → identical heightmap hash, identical scatter list hash, identical dungeon registry hash.

---

## 11. Save / Load

**World metadata (on disk):**
- `seed: int`
- `worldRadius`
- `version` (gen-pipeline version)
- `worldName`

**Delta store (on disk, per zone, only mutated state):**
- Removed scatter records (chopped trees) — keyed by record index.
- Placed building pieces — full state (the building system owns this).
- Killed mobs (with respawn timer).
- Modified terrain (post-MVP if we add digging).

Pristine zones use **zero disk space.** A 10 km world the player has barely visited is a few KB on disk. Only zones the player touched have any data.

---

## 12. Multiplayer (NGO) Considerations

| Concern | Approach |
| ---- | ---- |
| **World sync** | Server and clients run the generator independently from the same seed. Only deltas are networked. |
| **Authority** | Server is authoritative for: chopped resources, placed buildings, dungeon state, mob spawns. |
| **Streaming** | Each client streams chunks around their own player. Server streams chunks around all connected players (the union). |
| **Mob spawning** | Server-only. Clients see mobs as `NetworkObject`s, never spawn locally. |
| **Determinism gotcha** | If server runs Linux and clients run Windows, validate float behavior of `Unity.Mathematics.noise` on both. (Worst case: server precomputes and ships a height-hash to clients for verification.) |

---

## 13. Performance Targets

| Metric | Target |
| ---- | ---- |
| Frame time spent on chunk loading | ≤ 2 ms/frame (off main thread where possible) |
| Cold chunk load (one zone, full pipeline) | ≤ 80 ms wall-clock (mostly off-thread) |
| Memory: 9 active chunks (radius 1) | ≤ 60 MB |
| Memory: 49 active chunks (radius 3) | ≤ 250 MB |
| World gen of dungeon registry (full 10 km world) | ≤ 4 s on a Ryzen 5 / equivalent |

These are validated by a **`ProfileChunkLoad`** test scene that loads/unloads N chunks in a script and reports timings.

---

## 14. File Structure (extends `Assets/Scripts/World/`)

```
Assets/Scripts/World/
├── Settings/
│   ├── WorldSettings.cs            — SO: seed, radius, chunkSize, loadRadius, …
│   └── BiomeDefinition.cs          — SO: per-biome rules
├── Generation/
│   ├── WorldGenerator.cs           — top-level, owns sub-generators
│   ├── BiomeMap.cs                 — pure function: biome by world pos
│   ├── HeightField.cs              — pure function: height by world pos
│   ├── ScatterJob.cs               — IJobParallelFor for resource scatter
│   ├── PoissonDisc.cs              — deterministic, Burst-friendly
│   ├── HashSeed.cs                 — combine seed + label + coords → uint
│   └── DungeonRegistry.cs          — deterministic dungeon site list
├── Streaming/
│   ├── ChunkManager.cs             — load/unload orchestrator
│   ├── WorldChunk.cs               — one zone instance
│   ├── ChunkPool.cs                — pool of Terrain GameObjects
│   ├── ChunkPersistence.cs         — delta read/write
│   └── ChunkCoord.cs               — value type for zone coords
├── Terrain/
│   ├── TerrainBuilder.cs           — fills TerrainData heightmap + alphamaps
│   └── TerrainNeighborStitcher.cs  — sets Terrain.SetNeighbors on load/unload
├── Resources/
│   ├── BiomeSpawnEntry.cs          — SO row: prefab + density + rules
│   ├── ResourceScatter.cs          — orchestrator (calls ScatterJob)
│   └── PlacementRules.cs           — slope/height/water validation
└── Dungeons/
    ├── DungeonDefinition.cs        — SO
    ├── DungeonInstance.cs          — runtime data (id, coord, def)
    ├── DungeonEntrance.cs          — interactable trigger
    └── DungeonSceneLoader.cs       — loads/unloads dungeon scenes additively
```

This drops into the existing `Assets/Scripts/World/` slot in `ARCHITECTURE.md` and follows the same DI/EventBus rules.

---

## 15. ScriptableObject Authoring Workflow

1. **Author a biome:**
   - Create `BiomeDefinition` SO at `Assets/Data/Biomes/Biome_Meadows.asset`.
   - Set terrain layers, height curve, amplitude, frequency.
   - Add `BiomeSpawnEntry` rows (Tree_Birch with density 25, Rock_Grass with density 8, …).
   - Add `MobSpawnEntry` rows.
   - Add `DungeonSpawnEntry` rows.

2. **Add a resource:**
   - Create the prefab.
   - Add a row in the relevant biome's `spawnEntries`.
   - Done — no code changes.

3. **Add a dungeon:**
   - Author the interior prefab(s).
   - Create `DungeonDefinition` SO with the prefab list.
   - Add a `DungeonSpawnEntry` to one or more biomes.

---

## 16. Implementation Order

### Stage 1 — Foundations (2 weeks)
- [ ] `WorldSettings`, `BiomeDefinition`, `BiomeSpawnEntry` SOs
- [ ] `HashSeed`, `PoissonDisc` (Burst), unit tests
- [ ] `BiomeMap`, `HeightField` (pure functions, no streaming yet)
- [ ] Debug visualizer scene: top-down "minimap" of the entire world from a seed (renders biomes + height as a Texture2D)
- [ ] Determinism tests: hash heightmap, hash scatter list

### Stage 2 — Single chunk (1 week)
- [ ] `WorldChunk`, `TerrainBuilder` — generate one chunk's terrain
- [ ] `ResourceScatter` for one biome — instantiate a few tree prefabs
- [ ] Manual scene to view a single chunk

### Stage 3 — Streaming (2 weeks)
- [ ] `ChunkManager` with load/unload around a single player
- [ ] `ChunkPool`
- [ ] `Terrain.SetNeighbors` stitching
- [ ] Async/jobified load pipeline; profile to ≤ 2 ms/frame

### Stage 4 — Multi-biome (1 week)
- [ ] Implement Meadows + BlackForest biomes
- [ ] Biome blending at boundaries
- [ ] Splatmap painting per biome layer

### Stage 5 — Dungeons MVP (2 weeks)
- [ ] `DungeonRegistry`, `DungeonEntrance`
- [ ] Authored interior prefab loading (Option A)
- [ ] Persistence (mobs killed, chests opened)

### Stage 6 — Polish (1 week)
- [ ] Frame-budgeted prefab instantiation
- [ ] Addressables integration for all biome prefabs
- [ ] Save/load delta store
- [ ] Final perf pass

**Total: ~9 weeks solo to a fully streaming 2-biome MVP world with dungeons.**

---

## 17. Open Questions

| Question | Owner | Resolve by |
| ---- | ---- | ---- |
| Do we use Unity Terrain, or a custom mesh? Recommend **Unity Terrain** for v1; revisit if profiling demands custom. | Tech | End of Stage 2 |
| `Unity.Mathematics.noise` cross-platform float stability — will server/client diverge? | Tech | Before NGO integration (Phase 5) |
| Dungeon interior approach — authored prefabs (A) or modular grammar (B)? | Design | Before Stage 5; A for MVP |
| World radius for MVP — 1 km, 2 km, or 5 km? | Design | Before Stage 1 (affects testing time) |
| Save format — binary, JSON, or MessagePack? | Tech | Before Stage 6 |

---

## 18. Risks

- **Determinism cliff in multiplayer.** If float-noise diverges between OSes, we must precompute and ship the heightmap. Adds 30 + MB to client downloads. → Validate early.
- **Terrain-per-chunk allocation cost.** If `TerrainData.SetHeights` blocks for > 5 ms, chunk loads will hitch. Mitigation: pool, async, frame-budget. → Stage 3 perf pass is gating.
- **Dungeon scope creep.** Modular dungeon stitching is its own multi-week project. MVP must ship with Option A; do not start Option B until MVP loop is proven fun.
- **Vegetation density on low-end PCs.** GPU instancing must work; URP terrain detail prototype must hold 60 fps on a 1050 Ti at draft density. → Stage 4 perf check.
