# AI instructions for Wand Wars: Potion Panic

## Source of truth for implementation
- Read [DOC/DOCUMENTATION_INDEX.md](../DOC/DOCUMENTATION_INDEX.md) and [DOC/PROJECT_CONTEXT.md](../DOC/PROJECT_CONTEXT.md) before implementing a feature.
- Treat [Docs/Technical_Architecture.md](../Docs/Technical_Architecture.md) as the canonical architecture document.
- Treat [DOC/IMPLEMENTATION_STATUS.md](../DOC/IMPLEMENTATION_STATUS.md) as the current status and roadmap reference.
- Follow [DOC/DEVELOPMENT_GUIDE.md](../DOC/DEVELOPMENT_GUIDE.md) for implementation workflow.

## Required behavior for AI assistants
- Prefer existing project patterns over inventing new ones.
- Keep gameplay values in ScriptableObject configs rather than hardcoding them.
- Use the existing bootstrap, config, input, and networking abstractions unless a documented change requires otherwise.
- When implementing a feature, clearly distinguish between implemented, in-progress, and planned work.
- Update documentation when the implementation changes materially.

## Architecture rules
- Use the existing Unity structure under Assets/_Project.
- Prefer ConfigManager and ScriptableObjects for tunable values.
- Keep input access through InputManager and the Input System actions.
- For gameplay changes, make sure the design is compatible with the authority model described in [Docs/Networking_Authority_Model.md](../Docs/Networking_Authority_Model.md).
- Do not introduce contradictory folder structure or naming patterns.

## Token-saving context
- When answering a coding request, assume the project context files are already available.
- Do not ask the user to “read the docs” first unless a specific missing detail is truly needed.
- If a request touches architecture, networking, configuration, or gameplay flow, inspect the relevant docs before proposing code.
