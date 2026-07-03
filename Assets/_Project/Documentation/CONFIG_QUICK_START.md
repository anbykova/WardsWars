# Game Config Quick Start Guide

## Overview

This game uses **ScriptableObject-based configuration system** to manage all game balance, player stats, and gameplay rules without modifying code.

## Quick Start (5 minutes)

### Step 1: Open Unity Project
1. Open the project in Unity 6000.5.1f1
2. Wait for scripts to compile

### Step 2: Create Default Configs
1. Go to **Tools > Project Setup > Create Default Configs**
2. Wait a moment for assets to be created
3. Check `Assets/_Project/ScriptableObjects/` - you should see 5 .asset files

### Step 3: Setup ConfigManager in Scene
1. Open `Assets/_Project/Scenes/BootScene.unity`
2. Go to **Tools > Project Setup > Setup ConfigManager in Scene**
3. A new "ConfigManager" GameObject will be created with all configs assigned
4. Save the scene (Ctrl+S / Cmd+S)

### Step 4: Test Configuration
1. Select any of the config assets in `Assets/_Project/ScriptableObjects/`
2. Modify values in the Inspector (e.g., PlayerConfig > moveSpeed = 6)
3. See the values update in real-time in Inspector
4. Your game code will automatically use these new values

## What Each Config Does

### 1. GameConfig
**Location:** `Assets/_Project/ScriptableObjects/GameConfig_Default.asset`

Controls overall game rules:
- `minPlayers`: 2 (minimum players needed)
- `maxPlayers`: 4 (maximum players allowed)
- `playerLives`: 5 (health/lives per player)
- `cauldronRequiredIngredients`: 4 (how many ingredients to complete potion)

### 2. PlayerConfig
**Location:** `Assets/_Project/ScriptableObjects/PlayerConfig_Default.asset`

Controls player character behavior:
- `moveSpeed`: 4 (how fast player moves)
- `interactionRadius`: 1.2 (how far can interact with objects)
- `throwForce`: 6 (how hard ingredients are thrown)
- `throwCooldown`: 0.5s (time between throws)

### 3. IngredientConfig
**Location:** `Assets/_Project/ScriptableObjects/IngredientConfig_Default.asset`

Defines potion ingredients:
- Moonstone Dust (for light spells)
- Dragon Scale (for protection)
- Phoenix Feather (for power)
- Unicorn Horn (for levitation)

Each ingredient has spawn probability and weight settings.

### 4. SpellConfig
**Location:** `Assets/_Project/ScriptableObjects/SpellConfig_Default.asset`

Defines spells and their properties:
- **Lumos (L)**: Illuminates area
- **Protego (P)**: Creates shield
- **Stupefy (S)**: Stuns enemies
- **Leviosa (V)**: Levitates enemies

Each spell has cooldown, cast duration, and required ingredients.

### 5. LevelConfig
**Location:** `Assets/_Project/ScriptableObjects/LevelConfig_Default.asset`

Defines level properties and difficulty:
- Spawn points for players, ingredients, enemies
- Level duration timer
- Difficulty scaling for 2, 3, and 4 players

**Difficulty Scaling Example:**
```
2 Players: 1.5x multiplier (harder difficulty)
3 Players: 1.0x multiplier (normal)
4 Players: 0.8x multiplier (easier, more items)
```

## Using Configs in Code

### Method 1: Simple Access
```csharp
public class PlayerController : MonoBehaviour
{
    private void Start()
    {
        float moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
        float interactionRadius = ConfigManager.Instance.Player.InteractionRadius;
    }
}
```

### Method 2: With Null Check
```csharp
if (ConfigManager.Instance?.Player != null)
{
    float moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
}
```

### Method 3: Get Spell by Key
```csharp
SpellConfig.SpellData spell = 
    ConfigManager.Instance.Spells.GetSpellByKeyCode(KeyCode.L);

if (spell != null)
{
    Debug.Log($"Casting {spell.spellName} with cooldown {spell.cooldown}s");
}
```

### Method 4: Get Difficulty Scaling
```csharp
LevelConfig levelConfig = ConfigManager.Instance.Levels;
LevelConfig.LevelData level = levelConfig.GetLevel(0);
LevelConfig.DifficultyScaling difficulty = 
    levelConfig.GetDifficultyScaling(level, playerCount);

// Use difficulty multipliers for scaling
float enemyHealth = baseHealth * difficulty.enemyHealthMultiplier;
int maxEnemies = difficulty.maxConcurrentEnemies;
```

## Modifying Configs

### In Editor
1. Select config asset in Project window
2. Modify values in Inspector
3. Changes apply immediately in Play Mode

### Recommended Values

#### PlayerConfig
- `moveSpeed`: 3-6 (slower = 3, faster = 6)
- `throwForce`: 4-10 (weaker = 4, stronger = 10)
- `interactionRadius`: 0.8-2.0

#### GameConfig
- `playerLives`: 3-7 (3 = hard, 7 = easy)
- `cauldronRequiredIngredients`: 3-6

#### LevelConfig Difficulty
For 2 players (harder):
- `difficultyMultiplier`: 1.3-1.7
- `enemyHealthMultiplier`: 1.2-1.5
- `maxConcurrentEnemies`: 5-8

For 4 players (easier):
- `difficultyMultiplier`: 0.6-0.9
- `enemyHealthMultiplier`: 0.7-0.9
- `maxConcurrentEnemies`: 6-10

## Checking Configs

### In Play Mode
1. Open Console (Ctrl+` or Cmd+`)
2. Play the game
3. ConfigManager will log initialization messages

### Using Unity Inspector
1. Select ConfigManager GameObject in Hierarchy
2. Expand its fields in Inspector
3. All assigned configs visible and editable

## Troubleshooting

### "ConfigManager not found"
- Make sure ConfigManager is in the startup scene
- Run **Tools > Project Setup > Setup ConfigManager in Scene** again

### Values not updating
- Verify you're modifying the correct asset
- Check Inspector has the asset selected
- In Play Mode, values are cached - restart Play Mode to see changes

### Script says "PlayerConfig is null"
- Check ConfigManager.cs in Inspector - is PlayerConfig field assigned?
- Run **Tools > Project Setup > Create Default Configs** again

## Example Game Adjustments

### Make Game Easier
```
GameConfig:
  playerLives: 7 (instead of 5)
  
PlayerConfig:
  moveSpeed: 6 (instead of 4)
  interactionRadius: 1.5 (instead of 1.2)

LevelConfig (4 players):
  difficultyMultiplier: 0.6
  ingredientSpawnRate: 1.2
```

### Make Game Harder
```
GameConfig:
  playerLives: 3 (instead of 5)
  cauldronRequiredIngredients: 5 (instead of 4)

PlayerConfig:
  moveSpeed: 2 (instead of 4)
  throwForce: 4 (instead of 6)

LevelConfig (2 players):
  difficultyMultiplier: 2.0
  enemyHealthMultiplier: 1.5
  maxConcurrentEnemies: 8
```

## Files & Locations

**Config Scripts:**
```
Assets/_Project/Scripts/Config/
├── GameConfig.cs              # Game rules
├── PlayerConfig.cs            # Player stats
├── IngredientConfig.cs        # Ingredients database
├── SpellConfig.cs             # Spells database
├── LevelConfig.cs             # Levels & difficulty
├── ConfigManager.cs           # Config manager singleton
├── ConfigSetupHelper.cs       # Helper to create configs
├── PlayerControllerExample.cs # Usage example
└── GameManagerExample.cs      # Usage example
```

**Config Assets:**
```
Assets/_Project/ScriptableObjects/
├── GameConfig_Default.asset
├── PlayerConfig_Default.asset
├── IngredientConfig_Default.asset
├── LevelConfig_Default.asset
└── SpellConfig_Default.asset
```

**Documentation:**
```
Assets/_Project/Documentation/
└── GAME_CONFIG_SYSTEM.md      # Full reference
```

## Next Steps

1. ✅ Create configs: **Tools > Project Setup > Create Default Configs**
2. ✅ Setup ConfigManager: **Tools > Project Setup > Setup ConfigManager in Scene**
3. 📝 Adjust values in Inspector to balance gameplay
4. 💻 Use ConfigManager.Instance in your game code
5. 🎮 Test different difficulty settings with different player counts

## Best Practices

✅ **Do:**
- Cache config values in Start() to avoid repeated lookups
- Use ConfigManager.Instance to access configs
- Modify configs through Inspector, not in code
- Check for null before using configs

❌ **Don't:**
- Hardcode magic numbers like `moveSpeed = 4f`
- Modify configs directly at runtime
- Try to create new config systems, use this one
- Forget to assign configs to ConfigManager

---

For detailed documentation, see **Assets/_Project/Documentation/GAME_CONFIG_SYSTEM.md**
