# Valhail

A Unity prototype of a **procedurally generated Norse survival / action-RPG sandbox** for up to 4 co-op players, inspired by Valheim but designed to run well on low-end PCs. The core idea: skill beats gear – deliberate stamina-based combat, a biome-tiered crafting tree, modular base building and mythic bosses.

> Status: early prototype / pre-production. The foundation (DI bootstrap, event bus, entities, stats, inventory, combat, world-generation work) is in place; crafting, building, AI, multiplayer and boss encounters are still planned. No playable build or demo.

## Planned features (see `docs/GAME_DESIGN.md`)

- Stamina-based combat with dodge/parry timing and readable enemy telegraphs
- Seed-based procedural world with distinct biomes (`docs/WORLD_GENERATION.md`)
- Biome-tiered crafting and a snap-based modular building system
- 1–4 player online co-op (planned via Netcode for GameObjects)
- URP quality tiers targeting low-spec hardware

## Tech stack

Unity 6 (`6000.4.6f1`), C#, Universal Render Pipeline, Input System, VContainer (dependency injection), a custom EventBus, ScriptableObject-driven data (items, entities, recipes, biomes), Unity Test Framework.

## Getting started

1. Install Unity Hub and Unity Editor `6000.4.6f1`.
2. Clone the repo and open the folder as a project in Unity Hub (packages restore automatically).
3. Open the bootstrap/sample scene under `Assets/` and press Play.

## Structure

- `Assets/Common` – bootstrap, DI scope, EventBus, combat components, UI scripts
- `Assets/Domains` – feature domains: `Entities`, `Items`, `Player`, `World`, `HUD`
- `Assets/Tests` – tests
- `docs/` – game design, technical architecture (including implementation roadmap), world generation design
- `.claude/` – AI-assistant agent/rule definitions used during development
