# Valhail — Technical Architecture

## Core Pattern

**Bootstrap scene → VContainer DI → EventBus → ScriptableObject-driven data**

All systems are registered in the DI container at startup. They communicate via the EventBus (decoupled, no direct references). All data (items, mobs, recipes, biomes) lives in ScriptableObjects. All code is written as if multiplayer exists from day one — no direct field mutations, everything goes through service methods.

---

## Folder Structure

```
Assets/Scripts/
├── Bootstrap/
│   ├── Bootstrapper.cs           — Scene 0 entry point, initializes all services
│   └── GameLifetimeScope.cs      — VContainer root scope, registers all services
├── Core/
│   ├── EventBus.cs               — Publish<T> / Subscribe<T> / Unsubscribe<T>
│   └── Extensions/               — Unity extension methods
├── Events/
│   ├── InventoryEvents.cs        — InventoryChangedEvent, ItemEquippedEvent, ...
│   ├── CombatEvents.cs           — DamageDealtEvent, EntityDiedEvent, ...
│   ├── BuildingEvents.cs         — PiecePlacedEvent, PieceDamagedEvent, ...
│   └── WorldEvents.cs            — ChunkLoadedEvent, BiomeEnteredEvent, ...
├── Entity/
│   ├── EntityDefinition.cs       — SO: base for all living things
│   ├── StatsComponent.cs         — health, stamina, speed, attack
│   ├── IDamageable.cs
│   └── FactionType.cs            — enum: Hostile / Neutral / Friendly / Boss
├── Inventory/
│   ├── ItemDefinition.cs         — SO: name, icon, weight, stackSize, itemType
│   ├── ItemInstance.cs           — runtime: definition + quantity + durability
│   ├── IInventory.cs             — AddItem / RemoveItem / HasItem / GetItems
│   ├── InventoryComponent.cs     — implements IInventory; attach to Player/Chest/etc.
│   ├── EquipmentComponent.cs     — weapon, helmet, chest, legs, boots slots
│   └── HotbarComponent.cs        — quick-access subset of inventory
├── Combat/
│   ├── WeaponDefinition.cs       — SO: damage, range, attackSpeed, staminaCost
│   ├── CombatComponent.cs        — attack execution, damage calculation
│   ├── HitboxComponent.cs        — trigger collider activated by animation events
│   └── DamageInfo.cs             — struct: damage, type, direction, knockback, source
├── Crafting/
│   ├── RecipeDefinition.cs       — SO: ingredients, result, requiredStation, craftTime
│   ├── StationDefinition.cs      — SO: station type, available recipe list
│   ├── ICraftingStation.cs
│   ├── CraftingStationComponent.cs
│   └── CraftingService.cs        — validates, executes crafting transactions
├── Mobs/
│   ├── MobDefinition.cs          — SO: extends EntityDefinition + faction + lootTable
│   ├── LootTable.cs              — SO: weighted ItemDefinition drop list
│   ├── MobController.cs          — orchestrates AI state machine
│   ├── MobSpawner.cs             — spawns based on biome density
│   └── States/
│       ├── IMobState.cs
│       ├── IdleState.cs
│       ├── PatrolState.cs
│       ├── ChaseState.cs
│       ├── AttackState.cs
│       └── DeadState.cs
├── Building/
│   ├── BuildingPieceDefinition.cs — SO: mesh, cost, category, health
│   ├── SnapPoint.cs               — transform + connection type
│   ├── BuildingPiece.cs           — placed piece with health and snap points
│   ├── BuildingGhost.cs           — preview mesh, green/red validity indicator
│   ├── BuildManager.cs            — build mode, ghost management, placement validation
│   └── InteractivePiece.cs        — BuildingPiece + interact (chest, crafting station)
├── World/
│   ├── WorldSettings.cs           — SO: seed, worldSize, chunkSize, biome configs
│   ├── BiomeDefinition.cs         — SO: terrain params, allowed mobs/resources, palette
│   ├── WorldGenerator.cs          — generates biome map from seed (Voronoi + Perlin)
│   ├── ChunkManager.cs            — loads/unloads chunks based on player positions
│   ├── WorldChunk.cs              — single loaded chunk: terrain mesh + spawned objects
│   ├── TerrainGenerator.cs        — heightmap per chunk (layered Perlin noise)
│   └── ResourceScatter.cs         — places trees, rocks, pickups by biome density
├── Player/
│   ├── ValhailController.cs       — (existing) movement, jump, attack input
│   └── PlayerService.cs           — player state access point for other systems
├── Camera/
│   └── ThirdPersonCamera.cs       — (existing)
└── UI/
    ├── InventoryUI.cs
    ├── CraftingUI.cs
    ├── HotbarUI.cs
    └── HUDController.cs
```

---

## Bootstrap

Two scenes:
- **Scene 0 — Bootstrap**: Bootstrapper + VContainer scope. Loads game scene additively and does not unload.
- **Scene 1 — Game**: All gameplay content.

`Bootstrapper.cs` initializes services in dependency order:
1. EventBus (no dependencies)
2. WorldSettings (ScriptableObject reference)
3. CraftingService
4. ChunkManager + WorldGenerator
5. BuildManager
6. PlayerService

Services that persist across scenes live in the Bootstrap scene.

---

## Dependency Injection — VContainer

```csharp
// GameLifetimeScope.cs
public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] WorldSettings worldSettings;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(worldSettings);
        builder.Register<EventBus>(Lifetime.Singleton);
        builder.Register<CraftingService>(Lifetime.Singleton);
        builder.Register<ChunkManager>(Lifetime.Singleton);
        builder.RegisterComponentInHierarchy<BuildManager>();
        builder.RegisterComponentInHierarchy<PlayerService>();
    }
}
```

VContainer injector is `[Inject]` attribute on constructors or fields. MonoBehaviours use `[Inject]` method injection via `VContainerInjector`.

---

## EventBus

Decouples all system-to-system communication. No system holds a direct reference to another just to notify it.

```csharp
// Usage
_eventBus.Publish(new EntityDiedEvent { EntityId = id, Position = pos });

// Subscriber (in any MonoBehaviour or service)
_eventBus.Subscribe<EntityDiedEvent>(OnEntityDied);
```

All event types live in `Events/` as plain structs or classes — no inheritance required.

---

## System Details

### 1. Entity & Stats

Every living thing (Player, Mob, Boss) has:
- `EntityDefinition : ScriptableObject` — base data
- `StatsComponent : MonoBehaviour` — runtime health/stamina/speed
- `IDamageable` — `void TakeDamage(DamageInfo info)`
- `FactionType` — `Hostile | Neutral | Friendly | Boss`

Player and Mobs both implement `IDamageable`. No special-casing.

---

### 2. Inventory

`IInventory` is the only interface other systems care about. A Player's inventory and a Chest's inventory are the same interface. `InventoryComponent` attaches to any GameObject.

```csharp
public interface IInventory
{
    bool AddItem(ItemInstance item);
    bool RemoveItem(ItemDefinition definition, int amount);
    bool HasItem(ItemDefinition definition, int amount);
    IReadOnlyList<ItemInstance> GetItems();
}
```

`ItemDefinition` is a ScriptableObject and acts as the item identity. `ItemInstance` wraps it with runtime state (quantity, durability).

`EquipmentComponent` fires `ItemEquippedEvent` when the player equips something. `CombatComponent` listens to this to know the active weapon.

**Multiplayer note**: `InventoryComponent` will use `NetworkList<ItemNetworkData>` (NGO). All mutations go through `ServerRpc`. Data structs must be blittable.

---

### 3. Crafting

`CraftingService` owns all crafting logic. It receives a `CraftRequest { PlayerId, RecipeDefinition, StationId }` and:
1. Validates the player has a `ICraftingStation` in range of the given type
2. Validates `IInventory` has all ingredients
3. Deducts ingredients, adds result
4. Publishes `CraftingCompletedEvent`

`RecipeDefinition` and `StationDefinition` are ScriptableObjects. Recipes are assigned to stations in the SO — no code changes to add a new recipe.

---

### 4. Mobs

State machine pattern, not coroutines. Each `IMobState` is a plain class. `MobController` owns the active state and calls `Update()` on it each frame.

```csharp
public interface IMobState
{
    void Enter(MobController mob);
    void Update(MobController mob);
    void Exit(MobController mob);
}
```

`MobDefinition : ScriptableObject` defines faction, aggroRadius, patrolRadius, speed, attack data, and a `LootTable`. New mob types = new SO asset, no new scripts.

`MobSpawner` places mobs during chunk generation using biome density maps from `BiomeDefinition`.

---

### 5. Building System

`BuildManager` owns a state machine: `Normal ↔ BuildMode`. In BuildMode it:
1. Instantiates a `BuildingGhost` that follows the cursor
2. Detects nearby `SnapPoint` components via `OverlapSphere`
3. Snaps the ghost to the closest compatible snap point
4. Shows green (valid) / red (invalid — overlapping or unsupported)
5. On confirm: checks `IInventory` for cost, places the real piece, deducts materials

`BuildingPieceCategory` enum drives which snap points are compatible (e.g., foundations don't snap to roof tops).

`InteractivePiece` is a subclass of `BuildingPiece`. When interacted with, it opens the relevant UI (Chest → InventoryUI, Workbench → CraftingUI).

---

### 6. World Generation

Generation is seed-based and happens once per world. The biome map is stored as `MapData` (2D array of `BiomeType`).

**Generation pipeline:**
1. `WorldGenerator.Generate(seed)` → `MapData` using Voronoi relaxation for biome regions
2. `ChunkManager` maintains a set of loaded `WorldChunk` objects centered on player(s)
3. When a chunk enters load range: `TerrainGenerator` creates the heightmap mesh, `ResourceScatter` places objects
4. When a chunk leaves range: serialize state and unload

Chunk loading is async (C# `async/await` + Unity Addressables for prefabs). No hitching on main thread.

`WorldSettings : ScriptableObject` is the single source of truth for all generation parameters: seed, world size (in chunks), chunk size (in units), biome blend radius, etc.

**Multiplayer note**: World generation is deterministic by seed. Server and all clients generate the same world independently — only dynamic state (mob positions, building pieces, harvested resources) is synced via NGO.

---

### 7. Multiplayer (NGO — deferred but design-ready)

**Framework decision: Netcode for GameObjects (NGO)**

Rationale:
- Unity 6 official framework, best long-term support
- Server-authoritative model fits a survival game (anti-cheat, world authority)
- `NetworkBehaviour`, `NetworkVariable<T>`, `NetworkList<T>` map cleanly to our component model

**Authority model**: Server owns world state. Clients own local input only. Client-side prediction for movement (lag compensation). All combat, inventory, and crafting mutations are `ServerRpc` calls.

**Network-ready rules (apply now, before NGO is integrated):**
- Never mutate game state directly from input handlers. Input dispatches an action; a service validates and executes it.
- All item/stat mutations go through service methods, not direct field writes.
- `ItemInstance` and `DamageInfo` must be structs with only blittable fields (ready for `INetworkSerializable`).
- `EntityDefinition` assets must have a stable `int id` (set in SO inspector) for network serialization.

**Objects that will become `NetworkObject`:** Player, Mob, BuildingPiece, InteractableObject, DroppedItem.

---

## ScriptableObject Conventions

- Every SO type gets its own folder under `Assets/Data/`
- SO assets are named `[Category]_[Name]` e.g. `Item_IronAxe`, `Mob_Draugr`, `Recipe_IronAxe`
- SOs are never modified at runtime — only `ItemInstance` wraps runtime state
- SOs referenced by services are injected via VContainer (`RegisterInstance`)

---

## Multiplayer-Ready Coding Rules

These apply from the start, even before NGO is added:

1. **No singletons for game state** — use DI. `GameManager.Instance.health--` is forbidden.
2. **All state mutations through services** — `inventoryService.AddItem(...)` not `player.inventory.slots[0] = item`.
3. **Events, not polling** — systems react to `EventBus` events, not checking state each frame.
4. **Input → Action → Service** — `ValhailController` dispatches an action struct; `CombatComponent` (or `PlayerService`) processes it.
5. **Data structs must be blittable** — `ItemNetworkData`, `DamageInfo` use only primitive fields.

---

## Implementation Order (MVP)

Phase 1 — Foundation ✅
- [x] Bootstrap scene + VContainer setup (GameLifetimeScope in SampleScene)
- [x] EventBus
- [x] Entity + StatsComponent + IDamageable + FactionType + DamageInfo
- [x] ItemDefinition SO + ItemInstance + ItemType
- [x] InventoryComponent + IInventory

Phase 2 — Core Loop (partial)
- [x] CombatComponent + HitboxComponent + AnimationEventRelay
- [x] PlayerController (renamed from ValhailController)
- [x] WeaponDefinition SO
- [ ] EquipmentComponent + HotbarComponent  ← IN PROGRESS
- [ ] InventoryUI + HotbarUI                ← IN PROGRESS
- [ ] MobController + basic AI states (Idle, Chase, Attack, Dead)
- [ ] LootTable + item drop on death
- [ ] RecipeDefinition + CraftingService + basic workbench

Phase 3 — World & Building
- [ ] WorldSettings + BiomeDefinition SOs
- [ ] WorldGenerator + ChunkManager (single biome, no procedural yet)
- [ ] TerrainGenerator (heightmap mesh)
- [ ] ResourceScatter
- [ ] BuildManager + BuildingPiece + SnapPoint
- [ ] InteractivePiece (chest, workbench)

Phase 4 — UI Polish
- [ ] CraftingUI
- [ ] HUD (health, stamina bars)
- [ ] Map

Phase 5 — Multiplayer (NGO)
- [ ] NetworkManager setup + lobby
- [ ] Migrate PlayerController to NetworkBehaviour
- [ ] Migrate InventoryComponent to NetworkList
- [ ] ServerRpc for combat and crafting
- [ ] World state sync (buildings, mob positions)

Phase 6 — Polish MVP
- [ ] Death + corpse run system
- [ ] Boss encounter
- [ ] Audio (combat hit feedback, ambient)
- [ ] Performance pass (URP quality tiers)
