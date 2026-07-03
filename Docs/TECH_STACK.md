# Technology Stack & Requirements

## Engine & Core

| Component | Version | Link |
|-----------|---------|------|
| **Unity** | 6000.0.x (LTS) | https://unity.com/download |
| **.NET** | Net Framework | Built-in |
| **C#** | 11.0+ | - |

**Installation:** Download Unity Hub → Install Unity 6000.0 (LTS)

## Networking Stack

### Core Networking Packages

```json
{
  "com.unity.netcode.gameobjects": "1.10.0"
}
```

| Package | Purpose | Version | Status |
|---------|---------|---------|--------|
| Netcode for GameObjects | Multiplayer sync & RPCs | 1.10.0 | **Installed** |
| Transport | Low-level network transport | Auto-resolved | **Installed** |

**Setup:** Packages managed in `Packages/manifest.json`

## Input & Control

| Component | Version | Purpose |
|-----------|---------|---------|
| **Input System** | 1.14.1 | New input handling (WASD, hotkeys, rebinding) |
| **InputActions** | Auto-generated | Action map for player controls |

**File:** `Assets/_Project/Input/InputActions.inputactions`

## Rendering & Graphics

| Component | Version | Purpose |
|-----------|---------|---------|
| **URP** | Built-in (17.x/6000.x) | Universal Render Pipeline for 2D |
| **2D Pixel Perfect** | Built-in (part of URP) | Pixel-perfect 2D rendering |
| **2D Tilemap Extras** | 6.0.2 | Enhanced tilemap editor |
| **Cinemachine** | 3.1.1 | Advanced camera system |

**Rendering:** 2D pixel art using URP (not Built-in Renderer)

## Development Tools

### IDE Support

**Recommended IDEs:**
- Visual Studio Code (with C# extension)
- Cursor (AI-powered VS Code fork)
- Visual Studio Community (Windows only)
- JetBrains Rider (commercial, auto-completion)

**External Script Editor:** Configured in `ExternalToolsSetup.cs`

### Package Management

```bash
# Check installed packages
cat Packages/manifest.json

# Verify all packages imported
Unity > Window > Package Manager > Check all installed
```

## System Requirements

### Development Machine

| Requirement | Minimum | Recommended |
|------------|---------|-------------|
| **CPU** | 4 cores | 8+ cores |
| **RAM** | 8 GB | 16+ GB |
| **Disk** | 20 GB free | 50+ GB SSD |
| **GPU** | Integrated | Dedicated (4GB+) |
| **OS** | macOS, Windows, Linux | macOS 12+, Windows 10+ |

### Target Platforms

| Platform | Status | Note |
|----------|--------|------|
| **Windows** | Supported | x86-64 |
| **macOS** | Supported | Intel & Apple Silicon |
| **Linux** | Supported | x86-64 |
| **WebGL** | Supported | In Packages |

## Configuration System (Custom)

### ScriptableObject Types

```csharp
// Framework: Unity ScriptableObject
// Pattern: Singleton ConfigManager + 5 Config types
// Benefits: Inspector-editable, no recompile, type-safe

1. GameConfig       → Global game rules
2. PlayerConfig     → Character stats
3. IngredientConfig → Item database
4. SpellConfig      → Ability definitions
5. LevelConfig      → Level data & difficulty
```

**Design:** Custom, not external library (no dependencies on third-party config systems)

## Networking Architecture

### Transport Layer

```
Application Layer (GameObjects, RPCs)
         ↓
Netcode for GameObjects (1.10.0)
         ↓
Transport (1.4.1)
         ↓
Relay Service (1.0.5) ← Cloud-based P2P
         ↓
UDP/TCP
```

**Setup:** Uses Unity Cloud Services (free tier available)

### Expected Features

- [x] Host/Client architecture
- [x] RPC method calls
- [x] NetworkObject spawning
- [x] Player ownership
- [ ] Custom serialization (TBD)
- [ ] Advanced lag compensation (TBD)

## Browser Support (WebGL)

**Target:** Chrome, Firefox, Edge, Safari
**Limitations:**
- No UDP (only WebSocket)
- Higher latency
- More bandwidth

## Version Control

| Component | Version/Config |
|-----------|-----------------|
| **Git** | Latest (system default) |
| **Branches** | main (stable), develop (integration), feature/* (work) |
| **Commits** | Descriptive messages, atomic commits |
| **.gitignore** | Unity-optimized (Library, Temp, Logs, Build, etc.) |

**Repository:** Git Flow workflow

## Development Conventions

### Namespace Convention
```csharp
namespace WandWarsPotionPanic.[Category]
{
    // Game.PlayerController
    // Config.GameConfig
    // Networking.NetworkManager
    // UI.MainMenuUI
}
```

### Code Style
- **Language:** C# 11+
- **Naming:** PascalCase for public, _camelCase for private
- **Documentation:** XML comments for public APIs
- **Testing:** Unit tests + Play Mode tests

### Asset Organization
```
Assets/_Project/
├── Scripts/        → C# code with namespaces
├── Scenes/         → Unity scenes
├── Prefabs/        → Categorized by type
├── ScriptableObjects/ → Config assets
├── Art/            → Sprites & textures
├── Audio/          → SFX & music
└── Documentation/  → Markdown docs
```

## External Services (Optional)

### Unity Cloud Services

**Required for multiplayer:**
- Unity Authentication (free tier)
- Relay Service (free tier: 50 CCU/month)
- Lobby Service (free tier)

**Setup:** Services > Account Services > Sign in

## Testing Framework

| Framework | Type | Status |
|-----------|------|--------|
| **NUnit** | Unit testing | Built-in |
| **Unity Test Framework** | Play Mode & Edit Mode | Built-in |

**Location:** `Assets/_Project/Tests/`

## Build Targets

### Current Supported Targets

- ✅ **Windows** (x86-64)
- ✅ **macOS** (Intel & Apple Silicon)
- ✅ **Linux** (x86-64)
- ✅ **WebGL** (Experimental)
- ⏳ **iOS** (Future)
- ⏳ **Android** (Future)

### Build Settings
```
File > Build Settings
Scenes: BootScene, MainMenuScene, LobbyScene, Level_01-03
```

## Documentation Tools

### In-Project Documentation

| File | Purpose |
|------|---------|
| **README.md** | Project overview & setup |
| **PROJECT_CONTEXT.md** | AI assistant context (token-efficient) |
| **PROJECT_STRUCTURE.md** | Folder organization |
| **ARCHITECTURE.md** | Technical design & patterns |
| **DEVELOPMENT_GUIDE.md** | Step-by-step implementation |
| **QUICK_REFERENCE.md** | Cheat sheet (this file) |
| **Assets/_Project/Documentation/** | In-engine docs |

### External Documentation

- **Unity Manual:** https://docs.unity.com/
- **Netcode Docs:** https://docs-multiplayer.unity3d.com/
- **Input System:** https://docs.unity3d.com/Packages/com.unity.inputsystem@latest
- **URP:** https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest

## Performance Targets

| Metric | Target |
|--------|--------|
| **FPS** | 60+ (desktop), 30+ (mobile) |
| **Input Latency** | <100ms |
| **Network Tickrate** | 20-30 ticks/sec |
| **Memory** | <500MB (desktop), <300MB (mobile) |
| **Build Size** | <100MB (standalone) |

## AI Assistant Context

When asking AI for help, provide:

1. **Version Info**
   ```
   Unity 6000.5.1f1
   Netcode 1.10.0
   InputSystem 1.14.1
   ```

2. **Relevant File Path**
   ```
   Assets/_Project/Scripts/Config/PlayerConfig.cs
   ```

3. **Component Type**
   ```
   ScriptableObject, MonoBehaviour, NetworkBehaviour
   ```

4. **Current Problem**
   ```
   "SpellCaster not casting spells"
   ```

**AI Token-Saving Tips:**
- Refer to PROJECT_CONTEXT.md instead of explaining entire project
- Mention "ConfigManager pattern" instead of explaining config system
- Use file paths like "PlayerConfig.cs" for quick reference
- Include line numbers when possible

## Recommended Third-Party Tools

### Visual Debugging
- **ProBuilder** (In-engine level design)
- **Odin Inspector** (Enhanced Inspector UI) - *Optional*

### Performance
- **Unity Profiler** (Built-in)
- **Memory Profiler** (Free package)

### Version Control
- **GitHub Desktop** or **GitKraken** (GUI tools)

## Known Limitations & Workarounds

### Multiplayer

**Issue:** Latency in P2P connections
**Workaround:** Use Relay service for better connectivity

**Issue:** UDP packet loss
**Workaround:** Implement reliable message system via RPC

### Input System

**Issue:** Input latency on some devices
**Workaround:** Use `UnityEngine.Input` as fallback (set to "Both" in settings)

### WebGL

**Issue:** No UDP, higher latency
**Workaround:** Use WebSocket transport, design tolerant to 200ms+ latency

## Continuous Integration (Future)

**Recommended Setup:**
```
GitHub Actions:
1. Build: Windows, macOS, Linux
2. Tests: Run unit + play mode tests
3. Analysis: Code coverage
4. Deploy: WebGL to GitHub Pages
```

## Deployment Checklist

- [ ] All scenes in build settings
- [ ] ConfigManager in BootScene
- [ ] All prefabs have proper tags/layers
- [ ] Build for target platform
- [ ] Test on target hardware
- [ ] Check file size (<100MB)
- [ ] Verify all audio assets
- [ ] Test networking paths
- [ ] Final smoke test

## Support & Troubleshooting

**Issue:** Package import errors
```
Solution: Delete Library/ folder, reimport packages
```

**Issue:** Netcode connection fails
```
Solution: Check NetworkSetupHelper, verify firewall
```

**Issue:** Input not working
```
Solution: Check InputActions.inputactions, verify bindings
```

---

## Dependency Graph

```
Input System
    ↓
InputManager
    ↓
PlayerController
    ↓
SpellCaster ← SpellConfig
    ↓
GameManager ← GameConfig, LevelConfig
    ↓
NetworkManager ← Netcode, Transport, Relay
    ↓
Synchronized State
```

## Version History

| Date | Version | Changes |
|------|---------|---------|
| 2026-07-01 | 0.1.0 | Initial setup (Config system) |

---

**Keep this documentation updated as dependencies change!**
