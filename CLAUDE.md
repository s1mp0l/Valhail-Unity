# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Valhail — a Unity 6 third-person action game prototype. Single playable character with movement, jumping, and two melee attack types. Early-stage: one scene, no progression, no NPC AI.

**Unity version:** 6000.4.3f1  
**Render pipeline:** Universal Render Pipeline (URP) 17.4.0  
**Input:** New Input System 1.14.0 (PlayerInput in SendMessages mode)

# Game Concept: Valhail

---

## Elevator Pitch

> A procedurally generated Norse survival world where skill beats gear — craft weapons, build fortresses, 
> and conquer mythic biomes alongside friends. Fully scalable from high-end visuals to low-spec PC hardware, 
> with no compromise on the depth of its combat or crafting.

---

## Core Identity

| Aspect | Detail                                                                                     |
| ---- |--------------------------------------------------------------------------------------------|
| **Genre** | Survival / Action RPG / Sandbox Co-op                                                      |
| **Platform** | PC (Steam / Epic Games Store)                                                              |
| **Target Audience** | Achiever-Socializer: 15–40 y.o. PC gamers who want Valheim's depth with better performance |
| **Player Count** | Co-op 1–4 players (online)                                                                 |
| **Session Length** | 60–120+ minutes                                                                            |
| **Monetization** | Premium (buy-to-play)                                                                      |
| **Estimated Scope** | Large (6–9 months solo MVP; 18–24 months solo v1.0)                                        |
| **Comparable Titles** | Valheim, Minecraft, Grounded                                                               |

---

## Core Fantasy

We started with an axe and a campfire. After nights of surviving, dozens of crafting sessions, and a boss fight we barely won together — now we rule this world.

The core fantasy is **earned mastery through cooperative hardship**. Every item in your inventory was crafted from something you risked your life to gather. Every structure was placed with purpose. Every boss kill was a skill test, not a stat check. The player feels like a genuine survivor who became a conqueror — and did it with friends.

---

## Unique Hook

Like Valheim — AND ALSO designed from day one to run beautifully on low-end hardware. Valhail targets the massive underserved audience of Valheim fans who can't run it well: players on aging PCs and laptops. Full URP scalability from high-end visuals to minimum-spec gameplay without compromising combat or crafting depth.

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics (What the player FEELS)

| Aesthetic | Priority | How We Deliver It |
| ---- | ---- | ---- |
| **Fellowship** (social connection) | 1 | Shared base, shared risk, cooperative boss fights, emergent role specialization |
| **Challenge** (obstacle course, mastery) | 2 | Deliberate skill-based combat, punishing death, biome danger escalation |
| **Expression** (self-expression, creativity) | 3 | Modular building system, base customization, playstyle variety |
| **Discovery** (exploration, secrets) | 4 | Procedural biomes, hidden dungeons, lore fragments, world events |
| **Fantasy** (make-believe, role-playing) | 5 | Norse mythology aesthetic, mythic bosses, world with weight and history |
| **Sensation** (sensory pleasure) | 6 | Impact audio, scalable visual quality, weather effects, day/night cycle |
| **Narrative** (drama, story arc) | N/A | World lore exists but story is emergent, not authored |
| **Submission** (relaxation, comfort zone) | N/A | This game deliberately does not provide a comfort zone |

### Key Dynamics (Emergent player behaviors)

- Players naturally specialize roles (fighter, builder, gatherer) without being prompted
- Players set up forward outposts as exploration advances deeper into danger
- Players debate whether to push deeper or return safely — this tension IS the game
- Players share enemy pattern discoveries ("dodge left on the third swing")
- Players feel proud of their base and want to show it to others

### Core Mechanics (Systems we build)

1. **Deliberate stamina-based combat** — dodge, parry, and timing windows that reward pattern recognition over button-mashing; skill is the primary outcome differentiator
2. **Biome-tiered crafting tree** — resources found in each biome unlock the next tier of tools, weapons, and structures; the next step is always visible
3. **Seed-based procedural world generation** — bounded world with distinct biomes from a seed; no two worlds identical but biome structure is predictable
4. **Modular cooperative building system** — snap-based structure placement with material requirements; buildings persist and can be damaged by enemies
5. **Enemy AI with readable telegraphs** — enemies signal attacks clearly and create openings after committed moves; difficulty comes from pattern variety, not obscured information

---

## Player Motivation Profile

### Primary Psychological Needs Served

| Need | How This Game Satisfies It | Strength |
| ---- | ---- | ---- |
| **Autonomy** | Player chooses exploration direction, build style, combat approach, and role in co-op | Core |
| **Competence** | Skill-based combat provides direct feedback — you know when you've improved; boss kills feel earned | Core |
| **Relatedness** | Shared base as a physical record of time spent together; cooperative boss fights as shared memories | Core |

### Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers** — Primary. Gear tiers, boss kills, crafting completion, biome conquest
- [x] **Explorers** — Secondary. Biome discovery, dungeon secrets, procedural world variety, lore fragments
- [x] **Socializers** — Secondary. Co-op design center of gravity; shared base and survival narrative
- [ ] **Killers/Competitors** — Not applicable. No PvP, no leaderboards. Cooperative only.

### Flow State Design

- **Onboarding curve**: The world is the tutorial. Spawn with a basic axe. Nearby trees and weak animals teach gathering and combat. No UI tooltips beyond the first craft prompt.
- **Difficulty scaling**: Biome danger increases with distance from spawn. Players can return to safer zones at any time — the tension is self-imposed.
- **Feedback clarity**: Damage numbers, enemy health bars, stamina depletion, crafting progress, gear tier indicators. Parry sound confirmation and hit impact audio are critical.
- **Recovery from failure**: Corpse run system. Gear remains on your body at death location. You respawn at base and must recover it. Punishing but recoverable — death has cost, not game-over.

---

## Core Loop

### Moment-to-Moment (30 seconds)

*Approach enemy → read attack telegraph → time dodge or parry → find opening → commit strike → manage stamina*

The core verb in any encounter is **read and respond**. Stamina governs aggression. Every animation is a commitment. The satisfaction is: pattern recognition → correct response → clean execution. If the enemy kills you, you know why.

### Short-Term (5–15 minutes)

*Gather resources from an area → decide to push deeper or return → craft an upgrade → test new gear on nearby enemies*

The "one more ingredient" psychology fires when the next crafting tier is a single item away. The key choice: *is the risk of pushing further worth the potential reward?* This is where the design tension lives.

### Session-Level (60–120 minutes)

*Set a goal (explore new zone / craft weapon tier / kill a boss) → execute the gather-combat loop → return to base → upgrade → log off with a plan for next session*

Natural stopping points: base reached, inventory full, objective complete, or died and gear recovered. End-of-session hook: *"I almost have enough [material] for [next upgrade]."*

### Long-Term Progression

Biome tiers gate the world. Each biome = new enemy set, new materials, new boss. Players grow through gear (stronger tools and armor) AND knowledge (I now know this enemy's third attack opens a parry window). Game is "complete" when the final biome boss falls. The cooperative completion moment is the designed climax.

### Retention Hooks

- **Curiosity**: Next biome visible on the horizon. Unknown enemy silhouettes spotted. Dungeon entrance found but not entered.
- **Investment**: Base built with friends over many sessions. Gear crafted carefully. World shaped by player choices.
- **Social**: Friends logging in to continue the shared run. Shared goals and shared failures.
- **Mastery**: Noticeably better at combat week over week. Content that was hard is now readable.

---

## Game Pillars

### Pillar 1: Skill is the Reward

Combat mastery matters more than gear level. A skilled player should be able to punch above their tier. No feature should make gear outweigh skill — if it does, we rebalance or cut it.

*Design test: "Do we add a +5% damage bonus stat on this armor piece?" — Pillar says no. Add a new combat option (parry timing window, dodge distance, stamina threshold) instead.*

### Pillar 2: The World Has Weight

Every resource collected, structure placed, and enemy killed should feel consequential. The world doesn't reset without cost. Choices accumulate. If a feature makes the world feel disposable or consequence-free, it doesn't belong.

*Design test: "Should trees respawn automatically?" — Pillar says no, or only slowly, with visible ecological consequence.*

### Pillar 3: Hardship Together

The game is designed around cooperative play. Solo is supported but the design center of gravity is 2–4 players sharing a base, sharing risk, and sharing victory. Every system must answer: "How does this work better with friends?"

*Design test: "Should this boss be soloable?" — Yes, but it should be designed as a cooperative experience first. Solo players are guests in the design, not the primary audience.*

### Pillar 4: Run on Anything

Scalable performance is a first-class design constraint, not an afterthought. Every visual and system decision must have a low-spec path. If a feature cannot be disabled or scaled without breaking the game, it needs a redesign.

*Design test: "We want real-time global illumination." — Pillar says only if there's a fully functional baked fallback that looks intentional, not degraded.*

### Pillar 5: One More Ingredient

Progression always gives the player a clear, reachable near-term goal. The crafting and gear system must always have a visible next step achievable in the next session. If the player cannot see what to work toward, we have failed the design.

*Design test: "Is it clear what the player needs to reach the next weapon tier?" — Must always be yes. If the path is hidden, surface it.*

### Anti-Pillars (What This Game Is NOT)

- **NOT a loot-box progression game** — No random stat rolls on gear. Gear quality is earned through crafting, not luck. This would undermine Pillar 1.
- **NOT an infinite sandbox** — The world is large but bounded. There is a final boss. There is an ending. Infinity dilutes consequence.
- **NOT a PvP game** — Co-op is the social layer. No base raiding between players. This would undermine Pillar 3.
- **NOT a gun game** — Medieval/ancient weapons only: axes, swords, bows, spears, shields, and late-game magic staves. No firearms. Tone preservation.
- **NOT a mobile port** — "Run on Anything" means low-end PC, not touchscreen. Input model is keyboard/mouse + gamepad. Touch would compromise combat depth.

---

## Inspiration and References

| Reference | What We Take From It | What We Do Differently | Why It Matters |
| ---- | ---- | ---- | ---- |
| **Valheim** | Combat rhythm, biome progression arc, base-building philosophy, death consequences | Better low-end performance, cleaner onboarding, multiplayer as a design priority from day one | Proves the market: 5M+ copies, 95% positive. Our audience is in the negative reviews. |
| **Minecraft** | Building freedom, world permanence, crafting discovery, player-driven pacing | Active skill-based combat, defined progression arc, bounded world with a designed end state | Proves the building + survival combination works at massive scale |
| **GTA5** | Open world density, the feeling that the world exists independently of the player | Survival focus, medieval setting, cooperative not competitive | The feeling of a dense, living world separates great survival games from generic ones |

**Non-game inspirations**: Norse mythology as visual and tonal reference (Prose Edda). The physical weight of forged tools — axes, hammers, iron. The feeling of being genuinely small in a large, indifferent wilderness.

---

## Target Player Profile

| Attribute | Detail |
| ---- | ---- |
| **Age range** | 22–40 |
| **Gaming experience** | Mid-core to Hardcore |
| **Time availability** | 1–2 hour weeknight sessions; longer weekend sessions with 1–3 friends |
| **Platform preference** | PC (Steam) |
| **Current games they play** | Valheim, Minecraft, Deep Rock Galactic, Baldur's Gate 3 |
| **What they're looking for** | Valheim's depth playable on their aging PC; a co-op game to play with specific friends; combat that rewards getting better |
| **What would turn them away** | Pay-to-win mechanics; combat that feels random or unfair; poor performance on mid-spec hardware |

---

## Visual Identity Anchor

*Full visual direction to be established with `/art-bible`. This anchor captures the intent from brainstorm.*

**Direction name**: Stylized Norse Realism

**Core visual rule**: Every biome must be instantly readable from a screenshot — distinct palette, distinct silhouette language, distinct lighting temperature. Players should know where they are without opening a map.

**Supporting principles**:
- *Biome color as navigation tool* — Warm amber/gold in starter biomes (safety). Cold blue-grey in deeper biomes (danger). Color temperature communicates threat level without UI.
    - Design test: "Could a colorblind player distinguish this biome from the previous one by silhouette alone?" Must be yes.
- *Performance-first beauty* — Low-poly-count models with high-quality diffuse textures. Readable at distance, good on low-end GPUs. No feature that only looks good at high settings.
    - Design test: "Does this asset look intentional and stylized at Low quality settings, or does it look like a degraded version of the High setting?" Must be intentional.
- *Weather as mood, not obstacle* — Fog deepens atmosphere and tension without blocking visibility. Rain creates audio texture. Weather scales with biome danger.
    - Design test: "Does this weather effect still read clearly on minimum quality settings?" Must be yes.

**Color philosophy**: Earth tones dominate the starter world (safety, warmth, familiarity). Cold desaturated blues and greys dominate the danger zones (hostility, unfamiliarity). The art direction is the difficulty curve made visible.

---

## Technical Considerations

| Consideration | Assessment |
| ---- | ---- |
| **Engine** | Unity 6000.4.3f1 (URP) — project already started. URP quality tiers are the performance scalability mechanism. |
| **Key Technical Challenges** | (1) Multiplayer architecture — must be decided before combat physics are implemented; (2) Procedural generation quality — generic worlds kill retention; (3) Combat animation timing — months of iteration required |
| **Art Style** | 3D stylized-realistic (Valheim-adjacent, cleaner silhouettes) |
| **Art Pipeline Complexity** | High — custom 3D characters, environment assets, procedural terrain |
| **Audio Needs** | Moderate-High — combat audio feedback (parry confirmation, hit impact) is critical for skill-based play; ambient sound supports biome identity |
| **Networking** | TBD — **critical open question** (see Risks). Options: Netcode for GameObjects, Mirror, Photon PUN2, DOTS Netcode |
| **Content Volume** | MVP: 1 biome, ~15–20 craftable items, 1 boss. v1.0: 4–5 biomes, ~100 items, 5–6 bosses, ~20–30 hrs |
| **Procedural Systems** | Seed-based biome map generation, terrain heightmap, resource/enemy scatter, dungeon placement |

---

## Risks and Open Questions

### Design Risks

- Combat feel requires 3–6 months of iteration before it "clicks" — this is a full design discipline, not a sprint task
- Procedural worlds that feel handcrafted are one of the hardest problems in the genre — generic-feeling terrain significantly harms retention
- Multiplayer difficulty scaling: content balanced for 1 player may be trivial for 4 — requires separate balancing pass

### Technical Risks

- **Multiplayer architecture (CRITICAL)**: Wrong framework choice = full rewrite of combat physics, state synchronization, and world authority. Must be decided at project start, before any networked gameplay is written.
- Procedural terrain performance: biome-scale generation must be chunked and streamed correctly or causes hitching
- Animation state machine complexity: deliberate combat requires precise timing; Unity's Animator becomes a maintenance problem at scale

### Market Risks

- Valheim has a loyal, established fanbase; differentiation must be meaningful, not incremental
- Solo developer vs. Valheim's full team — content volume is a real constraint; scope tiers must be respected
- Early Access timing: too early risks negative perception; too late risks losing the relevance window

### Scope Risks

- Three hard problems in parallel: multiplayer + procedural gen + skilled combat — each alone could consume the MVP timeline
- First-game scope bias: adding features before the core loop is polished is the most common reason first games don't ship
- Art production is a bottleneck for a solo developer — custom 3D is slow at quality

### Open Questions

- **Which multiplayer framework?** — Resolve with a research + architecture decision session (`/architecture-decision networking`) before writing any networked code
- **What is the exact death penalty model?** — Corpse run assumed; details (gear durability loss? Stat debuff? Timer?) need design + prototype validation
- **How to make procedural gen feel handcrafted?** — Prototype chunk-based biome gen with hand-authored landmark anchors; test before committing to system architecture
- **What is the magic system?** — Deliberately deferred to v1.0. Out of MVP scope.

---

## MVP Definition

**Core hypothesis**: Players find the combat-crafting-building loop engaging for 60+ minute cooperative sessions in a single starter biome.

**Required for MVP**:
1. 1 biome (starter meadows/forest) with procedurally placed resources and enemies
2. 5–8 enemy types with readable attack telegraphs and distinct patterns
3. 2 gear tiers (~15 craftable items: tools, weapons, basic armor)
4. 1 boss encounter (pattern-based, cooperative design, punishing but fair)
5. Modular building system (~20 pieces: foundation, walls, roof, door, campfire, workbench, storage)
6. 2-player networked co-op (framework chosen first)
7. Core inventory system (functional, not final UI)
8. Death / corpse run system

**Explicitly NOT in MVP** (defer to later):
- Weather effects
- Magic / staff system
- More than 1 biome
- More than 2 gear tiers
- World events / raid system
- Final UI polish
- More than 2 players

### Scope Tiers

| Tier | Content | Features | Timeline (solo) |
| ---- | ---- | ---- | ---- |
| **MVP** | 1 biome, ~15 items, 1 boss | Core combat + building + 2p co-op | 6–9 months |
| **Vertical Slice** | 2 biomes, ~30 items, 2 bosses | Core + weather + 4p co-op | 9–12 months |
| **Alpha** | 3–4 biomes, ~60 items, 4 bosses | All features (rough) | 12–18 months |
| **Full Vision (v1.0)** | 5 biomes, ~100 items, 6 bosses, magic | All features (polished) | 18–24 months |

