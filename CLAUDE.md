# CLAUDE.md

Guidance for Claude Code when working in this repository.

## Project

**Valhail** — Unity 6 third-person Norse survival game (Valheim-style co-op).  
See [`docs/GAME_DESIGN.md`](docs/GAME_DESIGN.md) for the full design document.  
See [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) for the implementation plan and system breakdown.

## Technical Stack

| | |
| ---- | ---- |
| **Unity** | 6000.4.3f1 |
| **Render pipeline** | URP 17.4.0 |
| **Input** | New Input System 1.14.0 (PlayerInput, SendMessages mode) |
| **DI** | VContainer (not yet added — next step) |
| **Networking** | Netcode for GameObjects — NGO (deferred, Phase 5) |
| **Data** | ScriptableObject-driven (items, mobs, recipes, biomes) |

## Current State

- `Assets/Scripts/Player/ValhailController.cs` — movement, jump, two attack types
- `Assets/Scripts/Camera/ThirdPersonCamera.cs` — orbital, collision-aware
- `Assets/Animations/ValhailAnimator.controller` — animator state machine
- Single scene: `Assets/Scenes/SampleScene.unity`
- No inventory, no enemies, no building, no world gen yet

## Architecture Rules

These apply from Phase 1 and must not be violated:

1. **No singletons for game state** — use VContainer DI. `GameManager.Instance` is forbidden.
2. **All state mutations through services** — never write directly to entity fields from outside the owning component.
3. **Events, not polling** — systems communicate via `EventBus.Publish<T>` / `Subscribe<T>`.
4. **Input → Action → Service** — input handlers dispatch action structs; services validate and execute.
5. **Data structs must be blittable** — `ItemNetworkData`, `DamageInfo` etc. must use only primitive fields (NGO-ready).
6. **SOs are never mutated at runtime** — all runtime state lives in wrapper instances (`ItemInstance`, etc.).

## Code Conventions

- No comments unless the WHY is non-obvious
- Animator parameters cached with `Animator.StringToHash` (already established)
- ScriptableObject assets named `[Category]_[Name]` e.g. `Item_IronAxe`, `Mob_Draugr`
- One script per file, filename matches class name
- Namespace: `Valhail` root, sub-namespaces per system (`Valhail.Inventory`, `Valhail.Combat`, etc.)
