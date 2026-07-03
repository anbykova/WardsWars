# Project Context for AI

This file is the compact context source for AI tools. It is intentionally short so that new tasks can start with the essential constraints without consuming many tokens.

## Current project snapshot

- Project: Wand Wars: Potion Panic
- Engine: Unity 6000.5.1f1
- Primary language: C#
- Main architecture: Unity project with a Bootstrap scene, config-driven gameplay, Input System integration, and a networking scaffold.
- Current implementation status:
  - Implemented: project structure under Assets/_Project, bootstrap, config manager, input manager, basic networking scaffold.
  - In progress: architecture alignment and documentation contract.
  - Planned: gameplay systems, UI, audio, and full networking authority flow.

## Canonical documentation

Use these files as the source of truth:

- [DOCUMENTATION_INDEX.md](DOCUMENTATION_INDEX.md)
- [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md)
- [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md)
- [Docs/Technical_Architecture.md](Technical_Architecture.md)
- [Docs/Networking_Authority_Model.md](Networking_Authority_Model.md)
- [Docs/Data_Model_And_Config_Spec.md](Data_Model_And_Config_Spec.md)

## Project structure

- [Assets/_Project/Scripts](../Assets/_Project/Scripts) — C# code
- [Assets/_Project/Scripts/Config](../Assets/_Project/Scripts/Config) — ScriptableObject-based configs and ConfigManager
- [Assets/_Project/Scripts/Networking](../Assets/_Project/Scripts/Networking) — networking scaffold
- [Assets/_Project/Input](../Assets/_Project/Input) — Input System assets
- [Assets/_Project/Scenes](../Assets/_Project/Scenes) — Unity scenes
- [Assets/_Project/Prefabs](../Assets/_Project/Prefabs) — reusable prefabs
- [Assets/_Project/ScriptableObjects](../Assets/_Project/ScriptableObjects) — config assets

## Core rules for AI and developers

- Prefer existing patterns over inventing new ones.
- Keep tunable gameplay values in ScriptableObject configs.
- Use ConfigManager for shared config access.
- Use InputManager for input queries.
- Keep architecture aligned with the authority model in [Docs/Networking_Authority_Model.md](Networking_Authority_Model.md).
- Distinguish clearly between implemented, in-progress, and planned work.

## Recommended implementation workflow

1. Check [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md) for the current state.
2. Read the relevant architecture file before coding.
3. Implement in the existing folder structure and naming patterns.
4. Update the documentation when a feature changes architecture or workflow.

## Quick examples

- Prefer: ConfigManager.Instance.Player.MoveSpeed
- Avoid: hardcoded magic values in gameplay scripts
- Prefer: InputManager.Instance.IsInteractPressed()
- Avoid: direct input polling from scene objects when a wrapper exists
