# Quick Reference Cheat Sheet

## Essential Commands

### Git Workflow
```bash
# Start feature
git checkout develop && git pull
git checkout -b feature/my-feature

# Commit changes
git add .
git commit -m "Add my feature: description here"

# Push and create PR
git push origin feature/my-feature
```

### Creating Assets in Inspector
```
Right-click in Project window > Create Asset > Game > [Type]

Available types:
- Game Config
- Player Config
- Ingredient Config
- Spell Config
- Level Config
```

### Input Actions
```
Available keys (in InputActions.inputactions):
- WASD: Move
- E: Interact
- G: Throw
- L: Lumos (spell)
- P: Protego (spell)
- S: Stupefy (spell)
- V: Leviosa (spell)
- Arrows: QTE actions
```

## Code Snippets

### Access Config Values
```csharp
// Game rules
int minPlayers = ConfigManager.Instance.Game.MinPlayers;
int playerLives = ConfigManager.Instance.Game.PlayerLives;

// Player stats
float moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
float interactionRadius = ConfigManager.Instance.Player.InteractionRadius;

// Spell data
SpellConfig.SpellData spell = 
    ConfigManager.Instance.Spells.GetSpellById(0);
KeyCode key = spell.activationKey;

// Level data
LevelConfig.LevelData level = 
    ConfigManager.Instance.Levels.GetLevel(0);
LevelConfig.DifficultyScaling diff = 
    ConfigManager.Instance.Levels.GetDifficultyScaling(level, 4);
```

### Access Input
```csharp
// Read movement (Vector2)
Vector2 moveInput = InputManager.Instance.GetMovement();

// Check if key pressed this frame
bool interactPressed = InputManager.Instance.IsInteractPressed();
bool throwPressed = InputManager.Instance.IsThrowPressed();

// Check spell keys
bool lumos = InputManager.Instance.IsLumosPressed();
bool protego = InputManager.Instance.IsProtegoPressed();
bool stupefy = InputManager.Instance.IsStupefyPressed();
bool leviosa = InputManager.Instance.IsLeviosaPressed();
```

### Logging
```csharp
// Basic log
Debug.Log("Message");

// With values
Debug.Log($"Speed: {speed}, Position: {transform.position}");

// Warning
Debug.LogWarning("Something wrong");

// Error
Debug.LogError("Critical error!");
```

### Instantiate Prefab
```csharp
// Spawn at position
GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

// Get component after spawn
PlayerController player = obj.GetComponent<PlayerController>();

// Destroy object
Destroy(obj);  // End of frame
Destroy(obj, 2f);  // After 2 seconds
```

### Networking (Netcode)
```csharp
// Spawn as player object
GetComponent<NetworkObject>().SpawnAsPlayerObject(playerId);

// Send RPC to all clients
[Rpc(SendTo.Everyone)]
private void MyRpc(int value)
{
    // Executes on all clients
}

// Check if owned by me
if (GetComponent<NetworkObject>().IsOwner)
{
    // Local player
}
```

## File Locations (Quick Access)

| What | Where |
|------|-------|
| Game rules config | `Assets/_Project/ScriptableObjects/GameConfig_Default.asset` |
| Player stats config | `Assets/_Project/ScriptableObjects/PlayerConfig_Default.asset` |
| Spell definitions | `Assets/_Project/ScriptableObjects/SpellConfig_Default.asset` |
| Level data | `Assets/_Project/ScriptableObjects/LevelConfig_Default.asset` |
| Input hotkeys | `Assets/_Project/Input/InputActions.inputactions` |
| InputManager script | `Assets/_Project/Scripts/InputManager.cs` |
| ConfigManager script | `Assets/_Project/Scripts/Config/ConfigManager.cs` |
| Example usage | `Assets/_Project/Scripts/Config/PlayerControllerExample.cs` |
| Documentation | `Assets/_Project/Documentation/` |
| Game scenes | `Assets/_Project/Scenes/` |
| Prefabs | `Assets/_Project/Prefabs/` |

## Common Tasks

### Change Player Speed
1. Open `PlayerConfig_Default.asset`
2. Change `moveSpeed` value (default: 4)
3. Save (Cmd+S)

### Change Spell Cooldown
1. Open `SpellConfig_Default.asset`
2. Expand spell in array
3. Change `cooldown` value
4. Save

### Change Game Difficulty
1. Open `LevelConfig_Default.asset`
2. Expand `DifficultyScaling` array
3. Adjust multipliers for player counts:
   - 2 players: 1.5x (harder)
   - 3 players: 1.0x (normal)
   - 4 players: 0.8x (easier)

### Add New Spell Keybinding
1. Open `InputActions.inputactions`
2. Add action to Player map
3. Set key binding
4. Save
5. Update `InputManager.cs` with getter method

### Add New Scene
1. File > New Scene > 2D Scene
2. Save to `Assets/_Project/Scenes/MyScene.unity`
3. Add to Build Settings

### Create New Prefab
1. Create GameObject in scene
2. Add components
3. Drag to `Assets/_Project/Prefabs/Category/`
4. Delete from scene

## Directory Structure (Mini)

```
Assets/_Project/
├── Scripts/Config/         ← Config classes
├── Scripts/InputManager.cs ← Input wrapper
├── Input/                  ← Input actions
├── Scenes/                 ← Game levels
├── Prefabs/                ← Reusable objects
├── ScriptableObjects/      ← Config assets
└── Documentation/          ← Docs
```

## Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Open Console | Ctrl+` (Mac: Cmd+`) |
| Play/Stop | Ctrl+P (Mac: Cmd+P) |
| Save | Ctrl+S (Mac: Cmd+S) |
| Find | Ctrl+H (Mac: Cmd+Shift+F) |
| Pause | Click pause button in toolbar |

## Performance Tips

✅ **Do:**
- Cache config values in Start()
- Use object pooling for frequent spawns
- Batch update calls
- Profile with Profiler

❌ **Don't:**
- Access ConfigManager every frame
- Instantiate/Destroy every frame
- Use expensive raycasts in Update()
- Hardcode magic numbers

## Debugging

### Find Errors
1. Open Console: Ctrl+`
2. Look for red error messages
3. Click message to find source file

### Test Config
1. Select ConfigManager in scene
2. Check all fields in Inspector
3. Verify assets assigned

### Test Input
1. Play scene
2. Open Console
3. Press keys and check logs

## Key Concepts

**ConfigManager:** Singleton providing access to all game configs
- Location: `Assets/_Project/Scripts/Config/ConfigManager.cs`
- Usage: `ConfigManager.Instance.Property`

**InputManager:** Singleton wrapper for input actions
- Location: `Assets/_Project/Scripts/InputManager.cs`
- Usage: `InputManager.Instance.GetMovement()` or `IsSpellPressed()`

**ScriptableObjects:** Inspector-editable configs
- Types: GameConfig, PlayerConfig, SpellConfig, etc.
- Location: `Assets/_Project/ScriptableObjects/`
- Pattern: No hardcoded values

**Prefabs:** Reusable game objects
- Location: `Assets/_Project/Prefabs/`
- Usage: `Instantiate(prefab)`

**Scenes:** Gameplay levels
- Location: `Assets/_Project/Scenes/`
- Types: BootScene (startup), Level_01-03 (gameplay), MainMenuScene, LobbyScene

## Quick Stats (Default Values)

| Config | Property | Value |
|--------|----------|-------|
| GameConfig | minPlayers | 2 |
| GameConfig | maxPlayers | 4 |
| GameConfig | playerLives | 5 |
| PlayerConfig | moveSpeed | 4 |
| PlayerConfig | throwForce | 6 |
| PlayerConfig | interactionRadius | 1.2 |
| SpellConfig | Lumos cooldown | 2s |
| SpellConfig | Protego cooldown | 8s |
| LevelConfig | Difficulty (2p) | 1.5x |
| LevelConfig | Difficulty (4p) | 0.8x |

## External Resources

- **PROJECT_CONTEXT.md** - For AI assistants
- **PROJECT_STRUCTURE.md** - Full directory structure
- **ARCHITECTURE.md** - Technical design patterns
- **DEVELOPMENT_GUIDE.md** - Step-by-step implementation
- **Assets/_Project/Documentation/** - In-engine docs

---

**Need more help?** Check the full documentation files above.
