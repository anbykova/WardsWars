# Documentation Index

This file is the entry point for all project documentation. It defines the reading order, the documentation hierarchy, and the rules for keeping the docs consistent.

## Documentation architecture

The project uses a simple hierarchy:

1. Start with [README.md](../README.md) for a high-level overview.
2. Read [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md) for AI-friendly context and the current implementation snapshot.
3. Read [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md) to understand what is already implemented, in progress, or planned.
4. Use [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md) for implementation workflow.
5. Use [Docs/Technical_Architecture.md](Technical_Architecture.md) as the canonical technical architecture document.
6. Use [Docs/Networking_Authority_Model.md](Networking_Authority_Model.md) and [Data_Model_And_Config_Spec.md](Data_Model_And_Config_Spec.md) for subsystem-specific rules.

## Status legend

- Implemented — present in the codebase and considered the current baseline.
- In progress — partially implemented and still being refined.
- Planned — documented but not yet implemented.
- Deferred — intentionally postponed.

## Reading paths by role

### New developer
1. [README.md](../README.md)
2. [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md)
3. [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md)
4. [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md)

### Gameplay programmer
1. [Technical_Architecture.md](Technical_Architecture.md)
2. [Networking_Authority_Model.md](Networking_Authority_Model.md)
3. [Data_Model_And_Config_Spec.md](Data_Model_And_Config_Spec.md)
4. [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md)

### AI assistant
1. [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md)
2. [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md)
3. [Technical_Architecture.md](Technical_Architecture.md)
4. [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md)

## AI context contract

AI tools should use this documentation set as the default context source. They should not need an additional prompt such as “read the docs first”.

Required behavior:
- Prefer the current implementation status over speculative design.
- Follow the documented architecture and workflow.
- Keep gameplay values in ScriptableObject configs rather than hardcoding them.
- Use the existing bootstrap, config, input, and networking abstractions unless a change explicitly requires a new pattern.

## Key documents

- [README.md](../README.md) — project overview and entry point
- [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md) — compact AI-facing context
- [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md) — what exists and what is next
- [DEVELOPMENT_GUIDE.md](DEVELOPMENT_GUIDE.md) — implementation workflow
- [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md) — practical project layout
- [ARCHITECTURE.md](ARCHITECTURE.md) — summary of system architecture
- [Technical_Architecture.md](Technical_Architecture.md) — canonical architecture reference
- [Networking_Authority_Model.md](Networking_Authority_Model.md) — networking authority rules
- [Data_Model_And_Config_Spec.md](Data_Model_And_Config_Spec.md) — data and config contract


- Keep docs in Markdown format
- Include code examples where relevant
- Link to related sections
- Update table of contents
- Commit documentation changes with feature branches

## Document Maintenance

| Document | Review Frequency | Last Updated |
|----------|------------------|--------------|
| README.md | Monthly | 2026-07-01 |
| PROJECT_CONTEXT.md | Quarterly | 2026-07-01 |
| PROJECT_STRUCTURE.md | As-needed (files change) | 2026-07-01 |
| ARCHITECTURE.md | Quarterly | 2026-07-01 |
| DEVELOPMENT_GUIDE.md | As-needed (new patterns) | 2026-07-01 |
| QUICK_REFERENCE.md | Monthly | 2026-07-01 |
| TECH_STACK.md | On version update | 2026-07-01 |

## External Resources

### Official Unity Documentation
- **Unity Manual:** https://docs.unity.com/
- **Netcode:** https://docs-multiplayer.unity3d.com/
- **Input System:** https://docs.unity3d.com/Packages/com.unity.inputsystem@latest
- **URP:** https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest

### Community
- **Unity Learn:** https://learn.unity.com/
- **Netcode Samples:** https://github.com/Unity-Technologies/netcode.io/
- **GitHub Issues:** Check project issues for known problems

## Glossary

**ConfigManager** - Singleton providing centralized access to all game configs
**Netcode** - Unity's multiplayer framework (com.unity.netcode.gameobjects)
**ScriptableObject** - Asset type for storing configurable data
**RPC** - Remote Procedure Call (network method invocation)
**Prefab** - Template GameObject that can be instantiated multiple times
**InputActions** - Input action map definition file (.inputactions)
**URP** - Universal Render Pipeline (rendering system)

---

## Quick Start for Different Roles

### Just want to understand the project?
```
1. README.md
2. QUICK_REFERENCE.md
```

### Want to implement a feature?
```
1. PROJECT_STRUCTURE.md
2. ARCHITECTURE.md
3. DEVELOPMENT_GUIDE.md
```

### Need to onboard someone?
```
1. README.md
2. PROJECT_CONTEXT.md
3. QUICK_REFERENCE.md
4. PROJECT_STRUCTURE.md
```

### Using AI assistants?
```
1. PROJECT_CONTEXT.md
2. Reference specific files by path
```

---

**Last Updated:** 2026-07-01
**Documentation Version:** 1.0
**Project Version:** 0.1.0

For questions or suggestions on documentation, please create an issue or update the relevant document.
