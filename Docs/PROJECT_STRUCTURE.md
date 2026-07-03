# Project Structure Guide

## Root Directory Overview

```
WandWarsPotionPanic/
├── Assets/                    # All game assets and code
├── Library/                   # Unity cache (git-ignored)
├── Logs/                      # Runtime logs (git-ignored)
├── Packages/                  # Installed packages
├── ProjectSettings/           # Unity project configuration
├── Temp/                      # Temporary files (git-ignored)
├── UserSettings/              # Local user preferences (git-ignored)
├── .gitignore                 # Git ignore rules
├── README.md                  # Project overview
├── PROJECT_CONTEXT.md         # AI context (this folder)
├── PROJECT_STRUCTURE.md       # This file
├── ARCHITECTURE.md            # Technical architecture
└── DEVELOPMENT_GUIDE.md       # Development instructions
```

## Assets Directory Structure

### Core Organization: Assets/_Project/

All project files organized under `Assets/_Project/` to keep engine assets separate:

```
Assets/
└── _Project/
    ├── Art/                   # 2D sprites, textures, animations
    │   ├── Characters/        # Player and enemy sprites
    │   ├── Environments/      # Background tiles, decorations
    │   ├── UI/                # UI icons and graphics
    │   └── Effects/           # Particle effects, visual effects
    │
    ├── Audio/                 # Sound files
    │   ├── SFX/               # Sound effects
    │   ├── Music/             # Background music
    │   └── Ambience/          # Ambient sounds
    │
    ├── Scripts/               # All C# code
    │   ├── Config/            # ScriptableObject configuration
    │   │   ├── GameConfig.cs
    │   │   ├── PlayerConfig.cs
    │   │   ├── IngredientConfig.cs
    │   │   ├── SpellConfig.cs
    │   │   ├── LevelConfig.cs
    │   │   ├── ConfigManager.cs
    │   │   ├── ConfigSetupHelper.cs
    │   │   ├── PlayerControllerExample.cs
    │   │   └── GameManagerExample.cs
    │   │
    │   ├── Input/             # Input handling
    │   │   ├── InputActions.inputactions
    │   │   └── InputManager.cs
    │   │
    │   ├── Game/              # Game logic (future)
    │   │   ├── PlayerController.cs
    │   │   ├── GameManager.cs
    │   │   ├── SpellCaster.cs
    │   │   ├── IngredientSpawner.cs
    │   │   └── CauldronManager.cs
    │   │
    │   ├── Networking/        # Multiplayer code (future)
    │   │   ├── NetworkManager.cs
    │   │   ├── PlayerNetworkSync.cs
    │   │   └── GameNetworkState.cs
    │   │
    │   ├── UI/                # UI scripts (future)
    │   │   ├── MainMenuUI.cs
    │   │   ├── HUD.cs
    │   │   ├── LobbyUI.cs
    │   │   └── PauseMenuUI.cs
    │   │
    │   ├── Utilities/         # Helper scripts
    │   │   ├── SingletonMonoBehaviour.cs
    │   │   ├── ObjectPool.cs
    │   │   └── AudioManager.cs
    │   │
    │   ├── InputSystemTest.cs
    │   ├── InputManager.cs
    │   ├── ProjectSetupEditor.cs
    │   ├── ExternalToolsSetup.cs
    │   └── NetworkSetupHelper.cs
    │
    ├── Prefabs/               # Reusable game objects
    │   ├── Player/            # Player prefab variants
    │   │   └── PlayerCharacter.prefab
    │   ├── Enemies/           # Enemy prefabs
    │   │   ├── Goblin.prefab
    │   │   ├── Troll.prefab
    │   │   └── Witch.prefab
    │   ├── Items/             # Ingredient and spell objects
    │   │   ├── IngredientPickup.prefab
    │   │   ├── SpellEffect.prefab
    │   │   └── Projectile.prefab
    │   ├── UI/                # UI prefabs
    │   │   ├── MainMenuUI.prefab
    │   │   ├── HUD.prefab
    │   │   └── PauseMenuUI.prefab
    │   └── Managers/          # Manager prefabs
    │       ├── GameBootstrap.prefab
    │       ├── ConfigManager.prefab
    │       └── NetworkManager.prefab
    │
    ├── Scenes/                # Unity scenes
    │   ├── BootScene.unity          # Game initialization
    │   ├── MainMenuScene.unity      # Main menu
    │   ├── LobbyScene.unity         # Multiplayer lobby
    │   ├── Level_01.unity           # First level
    │   ├── Level_02.unity           # Second level
    │   ├── Level_03.unity           # Third level
    │   └── DevTestScene.unity       # Development testing
    │
    ├── ScriptableObjects/     # Configuration assets
    │   ├── GameConfig_Default.asset
    │   ├── PlayerConfig_Default.asset
    │   ├── IngredientConfig_Default.asset
    │   ├── SpellConfig_Default.asset
    │   └── LevelConfig_Default.asset
    │
    ├── UI/                    # UI prefabs and layouts
    │   ├── Layouts/           # UI layout prefabs
    │   ├── Icons/             # UI icons (ingredients, spells)
    │   └── Fonts/             # Custom fonts
    │
    ├── Tests/                 # Unit tests
    │   ├── ConfigSystemTests.cs
    │   ├── InputSystemTests.cs
    │   └── GameLogicTests.cs
    │
    └── Documentation/         # Markdown documentation
        ├── CONFIG_QUICK_START.md        # 5-minute config guide
        ├── GAME_CONFIG_SYSTEM.md        # Full config reference
        ├── INPUT_SYSTEM_SETUP.md        # Input system guide
        ├── NETWORKING_SETUP.md          # (future) Network setup
        ├── SPELL_SYSTEM.md              # (future) Spell mechanics
        └── GAMEPLAY_GUIDE.md            # (future) Gameplay mechanics
```

## Key Directories Explained

### Scripts/Config/
**Purpose:** All game configuration as ScriptableObjects

- **GameConfig.cs** - Global game rules (min/max players, lives, scoring)
- **PlayerConfig.cs** - Player character stats (movement, interaction, throwing)
- **IngredientConfig.cs** - Ingredient database with spawn properties
- **SpellConfig.cs** - Spell definitions with keybindings and effects
- **LevelConfig.cs** - Level data with spawn points and difficulty
- **ConfigManager.cs** - Singleton providing access to all configs

**Pattern:** Modify values in Inspector, not in code. Use `ConfigManager.Instance.Property` to access.

### Scripts/Input/
**Purpose:** Handle player input with new Input System

- **InputActions.inputactions** - Input action map definition (11 actions)
- **InputManager.cs** - Singleton wrapper for convenient access

**Integration:** Attached to BootScene, persists across scenes.

### Scenes/
**Purpose:** Main gameplay scenes

| Scene | Purpose | Contents |
|-------|---------|----------|
| **BootScene** | Initialize game, load managers | GameBootstrap, ConfigManager, InputManager |
| **MainMenuScene** | Main menu and settings | MainMenuUI, AudioManager |
| **LobbyScene** | Player lobby before game | LobbyUI, NetworkManager |
| **Level_01-03** | Gameplay levels | Player spawns, enemies, ingredients, level layout |
| **DevTestScene** | Development testing | Test objects, debug scripts |

### Prefabs/
**Organization:** By category (Player, Enemies, Items, UI, Managers)

**Key Prefabs:**
- `Player/PlayerCharacter.prefab` - Main player character (will be instantiated 2-4 times)
- `Managers/GameBootstrap.prefab` - Game initialization script
- `Managers/ConfigManager.prefab` - Configuration singleton
- `Enemies/*` - Enemy variants with different behaviors

### ScriptableObjects/
**Purpose:** Game configuration assets

Created by `ConfigSetupHelper` in `Assets/_Project/ScriptableObjects/`:

```
GameConfig_Default.asset              (game rules)
PlayerConfig_Default.asset            (character stats)
IngredientConfig_Default.asset        (ingredients)
SpellConfig_Default.asset             (spells)
LevelConfig_Default.asset             (levels)
```

**Workflow:** Right-click Project > Create Asset > Game > [Config Type]

### Documentation/
**Purpose:** In-engine documentation

- **CONFIG_QUICK_START.md** - 5-minute setup guide for configs
- **GAME_CONFIG_SYSTEM.md** - Full configuration system reference (1000+ lines)
- **INPUT_SYSTEM_SETUP.md** - Input system configuration guide
- **(future) NETWORKING_SETUP.md** - Multiplayer setup
- **(future) SPELL_SYSTEM.md** - Spell mechanics explanation

## Development Workflow

### Adding a New Script

1. **Decide on category:** Game logic? UI? Utilities?
   ```
   Scripts/Game/             # Game mechanics
   Scripts/UI/               # UI systems
   Scripts/Networking/       # Network features
   Scripts/Utilities/        # Helper functions
   ```

2. **Create script** with appropriate namespace:
   ```csharp
   using UnityEngine;
   
   namespace WandWarsPotionPanic.Game
   {
       public class MyScript : MonoBehaviour
       {
           // Implementation
       }
   }
   ```

3. **Use ConfigManager** for any game parameters:
   ```csharp
   void Start()
   {
       float speed = ConfigManager.Instance.Player.MoveSpeed;
       // Not: float speed = 4f;
   }
   ```

### Adding a New Prefab

1. **Create GameObject** in appropriate scene
2. **Add components** (scripts, renderers, colliders, etc.)
3. **Drag into** `Assets/_Project/Prefabs/[Category]/`
4. **Delete scene instance** (prefab is now reusable)

### Adding a New Scene

1. **Create new scene:** File > New Scene
2. **Save to:** `Assets/_Project/Scenes/`
3. **Add to build settings:** File > Build Settings > Drag scene here
4. **Add necessary managers:**
   - If initial scene: Add ConfigManager and InputManager
   - If gameplay: Add necessary prefabs (Player spawn points, enemies, etc.)

### Modifying Game Balance

1. **Open config asset** in Inspector (e.g., `PlayerConfig_Default.asset`)
2. **Modify value** (e.g., moveSpeed: 4 → 6)
3. **Save asset** (Ctrl+S)
4. **Game automatically uses new value** (ConfigManager reads config)

## Common File Locations

| Task | Location |
|------|----------|
| Change player movement speed | `PlayerConfig_Default.asset` → moveSpeed |
| Change game rules | `GameConfig_Default.asset` → properties |
| Add new spell | Edit `SpellConfig_Default.asset` → add SpellData |
| Change input keybinds | `InputActions.inputactions` → rebind actions |
| Add enemy type | Create prefab in `Prefabs/Enemies/` |
| Add UI screen | Create prefab in `Prefabs/UI/` |
| Fix script bugs | Edit appropriate script in `Scripts/` |
| Update documentation | Edit `Documentation/*.md` files |

## Meta Files (.meta)

Each file/folder has a `.meta` file (auto-generated by Unity):
```
MyScript.cs
MyScript.cs.meta          ← DO NOT EDIT
```

These contain GUID references and import settings. Always commit `.meta` files to git.

## Git Structure

**Ignore patterns** (in `.gitignore`):
```
Library/              # Cache
Temp/                 # Temporary files
Logs/                 # Runtime logs
Build/                # Build artifacts
Builds/
.vs/                  # Visual Studio
.idea/                # JetBrains IDEs
UserSettings/         # Local preferences
.DS_Store             # macOS files
```

**Always commit:**
```
Assets/
ProjectSettings/
Packages/manifest.json
```

## Summary

- **Assets/_Project/** = All project content
- **Scripts/** = All C# code
- **Config/** = ScriptableObject configurations
- **Scenes/** = Gameplay levels
- **Prefabs/** = Reusable game objects
- **ScriptableObjects/** = Configuration assets
- **Documentation/** = In-engine docs

**Golden Rule:** No hardcoded magic numbers. Use ConfigManager for all game parameters.

---

For more details:
- **ARCHITECTURE.md** - Technical decisions and patterns
- **DEVELOPMENT_GUIDE.md** - Step-by-step implementation guide
- **PROJECT_CONTEXT.md** - Quick reference for AI assistants
