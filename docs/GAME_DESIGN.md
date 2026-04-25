# Valhail — Game Design Document

## Elevator Pitch

> A procedurally generated Norse survival world where skill beats gear — craft weapons, build fortresses,
> and conquer mythic biomes alongside friends. Fully scalable from high-end visuals to low-spec PC hardware,
> with no compromise on the depth of its combat or crafting.

---

## Core Identity

| Aspect | Detail |
| ---- | ---- |
| **Genre** | Survival / Action RPG / Sandbox Co-op |
| **Platform** | PC (Steam / Epic Games Store) |
| **Target Audience** | Achiever-Socializer: 15–40 y.o. PC gamers who want Valheim's depth with better performance |
| **Player Count** | Co-op 1–4 players (online) |
| **Session Length** | 60–120+ minutes |
| **Monetization** | Premium (buy-to-play) |
| **Estimated Scope** | Large (6–9 months solo MVP; 18–24 months solo v1.0) |
| **Comparable Titles** | Valheim, Minecraft, Grounded |

---

## Core Fantasy

The core fantasy is **earned mastery through cooperative hardship**. Every item in your inventory was crafted from something you risked your life to gather. Every structure was placed with purpose. Every boss kill was a skill test, not a stat check.

---

## Unique Hook

Like Valheim — AND ALSO designed from day one to run beautifully on low-end hardware. Valhail targets the massive underserved audience of Valheim fans who can't run it well: players on aging PCs and laptops. Full URP scalability from high-end visuals to minimum-spec gameplay without compromising combat or crafting depth.

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics

| Aesthetic | Priority | How We Deliver It |
| ---- | ---- | ---- |
| **Fellowship** | 1 | Shared base, shared risk, cooperative boss fights, emergent role specialization |
| **Challenge** | 2 | Deliberate skill-based combat, punishing death, biome danger escalation |
| **Expression** | 3 | Modular building system, base customization, playstyle variety |
| **Discovery** | 4 | Procedural biomes, hidden dungeons, lore fragments, world events |
| **Fantasy** | 5 | Norse mythology aesthetic, mythic bosses, world with weight and history |
| **Sensation** | 6 | Impact audio, scalable visual quality, weather effects, day/night cycle |

### Core Mechanics

1. **Deliberate stamina-based combat** — dodge, parry, and timing windows that reward pattern recognition over button-mashing
2. **Biome-tiered crafting tree** — resources found in each biome unlock the next tier of tools, weapons, and structures
3. **Seed-based procedural world generation** — bounded world with distinct biomes from a seed
4. **Modular cooperative building system** — snap-based structure placement with material requirements
5. **Enemy AI with readable telegraphs** — enemies signal attacks clearly and create openings after committed moves

---

## Core Loop

### Moment-to-Moment (30 seconds)
*Approach enemy → read attack telegraph → time dodge or parry → find opening → commit strike → manage stamina*

### Short-Term (5–15 minutes)
*Gather resources → decide to push deeper or return → craft an upgrade → test new gear*

### Session-Level (60–120 minutes)
*Set a goal → execute the gather-combat loop → return to base → upgrade → log off with a plan*

### Long-Term Progression
Biome tiers gate the world. Each biome = new enemy set, new materials, new boss. Game is "complete" when the final biome boss falls.

---

## Game Pillars

### Pillar 1: Skill is the Reward
Combat mastery matters more than gear level. No feature should make gear outweigh skill.

### Pillar 2: The World Has Weight
Every resource collected, structure placed, and enemy killed should feel consequential.

### Pillar 3: Hardship Together
The game is designed around cooperative play. Every system must answer: "How does this work better with friends?"

### Pillar 4: Run on Anything
Scalable performance is a first-class design constraint. Every visual and system decision must have a low-spec path.

### Pillar 5: One More Ingredient
Progression always gives the player a clear, reachable near-term goal. The next crafting step is always visible.

### Anti-Pillars
- **NOT a loot-box progression game** — no random stat rolls
- **NOT an infinite sandbox** — bounded world with a final boss and an ending
- **NOT a PvP game** — cooperative only
- **NOT a gun game** — medieval/ancient weapons only
- **NOT a mobile port** — keyboard/mouse + gamepad; "Run on Anything" means low-end PC

---

## Inspiration and References

| Reference | What We Take | What We Do Differently |
| ---- | ---- | ---- |
| **Valheim** | Combat rhythm, biome progression, base-building, death consequences | Better low-end performance, multiplayer as design priority from day one |
| **Minecraft** | Building freedom, world permanence, crafting discovery | Active skill-based combat, defined progression arc, bounded world |
| **GTA5** | Open world density, world that exists independently of the player | Survival focus, medieval setting, cooperative not competitive |

---

## Target Player Profile

| Attribute | Detail |
| ---- | ---- |
| **Age range** | 22–40 |
| **Gaming experience** | Mid-core to Hardcore |
| **Time availability** | 1–2 hour weeknight sessions; longer weekend sessions with 1–3 friends |
| **Platform preference** | PC (Steam) |
| **Current games** | Valheim, Minecraft, Deep Rock Galactic, Baldur's Gate 3 |
| **What they want** | Valheim's depth on their aging PC; co-op with specific friends; combat that rewards skill |

---

## Visual Identity

**Direction**: Stylized Norse Realism

**Core rule**: Every biome must be instantly readable from a screenshot — distinct palette, distinct silhouette language, distinct lighting temperature.

**Color philosophy**: Earth tones dominate the starter world (safety). Cold desaturated blues and greys dominate danger zones. Art direction IS the difficulty curve made visible.

---

## MVP Definition

**Core hypothesis**: Players find the combat-crafting-building loop engaging for 60+ minute cooperative sessions in a single starter biome.

### Required for MVP
1. 1 biome (starter meadows/forest) with procedurally placed resources and enemies
2. 5–8 enemy types with readable attack telegraphs and distinct patterns
3. 2 gear tiers (~15 craftable items: tools, weapons, basic armor)
4. 1 boss encounter (pattern-based, cooperative design)
5. Modular building system (~20 pieces)
6. 2-player networked co-op (framework chosen first)
7. Core inventory system (functional, not final UI)
8. Death / corpse run system

### Not in MVP
- Weather effects, magic system, more than 1 biome, more than 2 gear tiers, world events, final UI polish, more than 2 players

### Scope Tiers

| Tier | Content | Timeline (solo) |
| ---- | ---- | ---- |
| **MVP** | 1 biome, ~15 items, 1 boss, 2p co-op | 6–9 months |
| **Vertical Slice** | 2 biomes, ~30 items, 2 bosses, 4p co-op | 9–12 months |
| **Alpha** | 3–4 biomes, ~60 items, 4 bosses | 12–18 months |
| **v1.0** | 5 biomes, ~100 items, 6 bosses, magic | 18–24 months |

---

## Risks and Open Questions

### Critical Open Questions
- **Which multiplayer framework?** — Resolve before writing any networked code. Leading candidate: Netcode for GameObjects (NGO).
- **Death penalty model?** — Corpse run assumed; details (durability loss? stat debuff? timer?) need prototype validation.
- **How to make procedural gen feel handcrafted?** — Chunk-based biome gen with hand-authored landmark anchors; prototype before committing.
- **Magic system?** — Deferred to v1.0. Out of MVP scope.

### Key Technical Risks
- **Multiplayer architecture (CRITICAL)**: Wrong framework choice = full rewrite. Decide before combat physics.
- Procedural terrain performance: must be chunked and streamed or causes hitching.
- Animation state machine complexity at scale.

### Scope Risks
- Three hard problems in parallel: multiplayer + procedural gen + skill combat — each could consume the MVP timeline.
- Art production is a bottleneck for a solo developer.
