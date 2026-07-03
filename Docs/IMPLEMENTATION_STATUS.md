# Implementation Status & Roadmap

## Status legend
- Implemented: exists in code or project assets and is considered the current baseline.
- In progress: partially implemented and still being refined.
- Planned: documented but not yet implemented.
- Deferred: intentionally postponed for later phases.

## Current implementation status

### Foundation
- Implemented: Unity project structure under Assets/_Project.
- Implemented: Bootstrap scene and basic GameBootstrap.
- Implemented: ConfigManager with ScriptableObject-based config access.
- Implemented: InputManager and InputActions input map.
- Implemented: Basic networking scaffold with NetworkManager.

### Gameplay systems
- Planned: Player movement and combat logic.
- Planned: Ingredient collection and cauldron brewing loop.
- Planned: Recipe system and QTE flow.
- Planned: Enemy and trap systems.
- Planned: Victory and defeat state handling.

### UI and content
- Planned: Main menu flow.
- Planned: Lobby UI.
- Planned: HUD and result screens.
- Planned: Audio and VFX polish.

## Architecture decisions
- The canonical architecture reference is Docs/Technical_Architecture.md.
- The canonical networking authority model is Docs/Networking_Authority_Model.md.
- The canonical data/config model is Docs/Data_Model_And_Config_Spec.md.
- The canonical implementation workflow is Docs/DEVELOPMENT_GUIDE.md.

## Recommended reading order
1. Docs/PROJECT_CONTEXT.md
2. Docs/DOCUMENTATION_INDEX.md
3. Docs/Technical_Architecture.md
4. Docs/Networking_Authority_Model.md
5. Docs/DEVELOPMENT_GUIDE.md
6. Docs/IMPLEMENTATION_STATUS.md
