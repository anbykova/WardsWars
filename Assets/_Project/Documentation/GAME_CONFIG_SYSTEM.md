# Game Configuration System

## Overview

The game configuration system uses ScriptableObjects to externalize game balance and settings. All game numbers and parameters can be modified in the Inspector without touching code.

## ScriptableObject Configs

### 1. GameConfig
**File:** `Assets/_Project/Scripts/Config/GameConfig.cs`
**Menu:** Create Asset > Game > Game Config

Defines global game rules and settings.

**Key Properties:**
- `minPlayers`: Minimum players required (default: 2)
- `maxPlayers`: Maximum players allowed (default: 4)
- `playerLives`: Starting lives per player (default: 5)
- `cauldronRequiredIngredients`: How many ingredients needed to complete cauldron (default: 4)
- `roundDuration`: Length of one round in seconds (default: 180)
- `preparePhaseTime`: Time before round starts (default: 30)
- `pointsPerCorrectIngredient`: Score for correct ingredient (default: 10)
- `pointsPerSuccessfulSpell`: Score for successful spell cast (default: 50)
- `pointsForWinningRound`: Bonus points for winning round (default: 100)

### 2. PlayerConfig
**File:** `Assets/_Project/Scripts/Config/PlayerConfig.cs`
**Menu:** Create Asset > Game > Player Config

Defines player character behavior and stats.

**Key Properties:**
- `moveSpeed`: Base movement speed (default: 4)
- `acceleration`: Movement acceleration (default: 20)
- `deceleration`: Movement deceleration (default: 15)
- `interactionRadius`: How far player can interact with objects (default: 1.2)
- `throwForce`: Force applied when throwing ingredients (default: 6)
- `throwCooldown`: Time between throws in seconds (default: 0.5)
- `maxThrowDistance`: Maximum distance an ingredient can travel (default: 10)
- `knockbackResistance`: Resistance to knockback effects (default: 0.8)
- `invulnerabilityDuration`: Frames of invulnerability after damage (default: 1)

### 3. IngredientConfig
**File:** `Assets/_Project/Scripts/Config/IngredientConfig.cs`
**Menu:** Create Asset > Game > Ingredient Config

Defines available ingredients for potion crafting.

**Structure:**
```csharp
public class IngredientData
{
    public string ingredientName;
    public int id;
    public Color color;
    public float weight;
    public float spawnProbability;
    public Sprite icon;
    public string description;
}
```

**Default Ingredients:**
- Moonstone Dust (ID: 1) - For illumination spells
- Dragon Scale (ID: 2) - For protective enchantments
- Phoenix Feather (ID: 3) - For rebirth magic
- Unicorn Horn (ID: 4) - Potent magical component

### 4. SpellConfig
**File:** `Assets/_Project/Scripts/Config/SpellConfig.cs`
**Menu:** Create Asset > Game > Spell Config

Defines spells and their properties.

**Structure:**
```csharp
public class SpellData
{
    public string spellName;
    public int spellId;
    public KeyCode activationKey;
    public int requiredIngredientsCount;
    public int[] requiredIngredientIds;
    public Color spellColor;
    public float castDuration;
    public float cooldown;
    public float effectRadius;
    public float effectDuration;
    public Sprite icon;
    public string description;
}
```

**Default Spells:**
- **Lumos** (L Key) - Illuminates area (requires 1 ingredient: Moonstone Dust)
- **Protego** (P Key) - Creates protective shield (requires 2 ingredients: Dragon Scale)
- **Stupefy** (S Key) - Stuns enemies (requires 2 ingredients: Unicorn Horn, Moonstone Dust)
- **Leviosa** (V Key) - Levitates enemies (requires 1 ingredient: Unicorn Horn)

### 5. LevelConfig
**File:** `Assets/_Project/Scripts/Config/LevelConfig.cs`
**Menu:** Create Asset > Game > Level Config

Defines levels, spawn points, and difficulty scaling.

**Contains:**
- **LevelData:** Level properties and spawn points
- **SpawnPoint:** Position-based spawn location with name
- **DifficultyScaling:** Settings per player count (2, 3, 4 players)

**Difficulty Properties:**
- `playerCount`: Number of players (2, 3, or 4)
- `difficultyMultiplier`: Overall difficulty multiplier
- `ingredientSpawnRate`: How often ingredients spawn
- `enemyHealthMultiplier`: Enemy health scaling
- `enemyDamageMultiplier`: Enemy damage scaling
- `maxConcurrentEnemies`: Maximum enemies at once

**Example:**
```csharp
2 Players: 1.5x difficulty (harder, fewer items)
3 Players: 1.0x difficulty (normal)
4 Players: 0.8x difficulty (easier, more items)
```

## ConfigManager

**File:** `Assets/_Project/Scripts/Config/ConfigManager.cs`

Singleton manager that provides access to all configs.

### Usage

```csharp
// Access configurations
GameConfig gameConfig = ConfigManager.Instance.Game;
PlayerConfig playerConfig = ConfigManager.Instance.Player;
LevelConfig levelConfig = ConfigManager.Instance.Levels;
SpellConfig spellConfig = ConfigManager.Instance.Spells;
IngredientConfig ingredientConfig = ConfigManager.Instance.Ingredients;

// Example: Get player move speed
float moveSpeed = ConfigManager.Instance.Player.MoveSpeed;

// Example: Get spell by key
SpellConfig.SpellData spell = ConfigManager.Instance.Spells.GetSpellByKeyCode(KeyCode.L);

// Example: Get difficulty for 3 players
LevelConfig.LevelData level = ConfigManager.Instance.Levels.GetLevel(0);
LevelConfig.DifficultyScaling difficulty = 
    ConfigManager.Instance.Levels.GetDifficultyScaling(level, 3);
```

## Creating New Configs

### Step 1: Create Asset Instance
1. In Project Window, navigate to `Assets/_Project/ScriptableObjects`
2. Right-click > Create Asset > Game > [Config Type]
3. Name the asset (e.g., "GameConfig_Default")
4. Save

### Step 2: Configure in Inspector
1. Select the created asset
2. In Inspector, modify all properties
3. Changes are saved automatically

### Step 3: Assign to ConfigManager
1. Create an empty GameObject in your startup scene (e.g., "ConfigManager")
2. Add the ConfigManager component
3. Drag each config asset into the corresponding field
4. Save the scene

## Example Scripts

### PlayerControllerExample
**File:** `Assets/_Project/Scripts/Config/PlayerControllerExample.cs`

Shows how to use PlayerConfig for movement and interaction:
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

### GameManagerExample
**File:** `Assets/_Project/Scripts/Config/GameManagerExample.cs`

Shows how to use all configs for game initialization:
```csharp
public class GameManager : MonoBehaviour
{
    private void InitializeLevel()
    {
        LevelConfig levelConfig = ConfigManager.Instance.Levels;
        LevelConfig.LevelData level = levelConfig.GetLevel(0);
        LevelConfig.DifficultyScaling difficulty = 
            levelConfig.GetDifficultyScaling(level, playerCount);
    }

    public void CastSpell(KeyCode key)
    {
        SpellConfig.SpellData spell = 
            ConfigManager.Instance.Spells.GetSpellByKeyCode(key);
        if (spell != null)
        {
            // Use spell properties
            float castDuration = spell.castDuration;
            float cooldown = spell.cooldown;
        }
    }
}
```

## Best Practices

### 1. Cache Values in Start()
```csharp
private float _moveSpeed;

private void Start()
{
    _moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
}

private void Update()
{
    // Use cached value
    transform.Translate(Vector3.right * _moveSpeed * Time.deltaTime);
}
```

### 2. Validate Configs
```csharp
if (ConfigManager.Instance?.Player != null)
{
    float moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
}
```

### 3. Never Hardcode Values
❌ **Bad:**
```csharp
float moveSpeed = 4f;
```

✅ **Good:**
```csharp
float moveSpeed = ConfigManager.Instance.Player.MoveSpeed;
```

## Modifying Configs at Runtime

All config properties have private setters to maintain data integrity. To modify configs at runtime:

```csharp
// NOT recommended - direct modification
// ConfigManager.Instance.Game.SomeValue = newValue;

// Instead: Create a separate runtime settings class
public class RuntimeSettings : MonoBehaviour
{
    public float currentDifficultyMultiplier = 1f;
    
    public float GetAdjustedEnemyHealth(float baseHealth)
    {
        return baseHealth * currentDifficultyMultiplier;
    }
}
```

## Troubleshooting

### "ConfigManager not found in scene"
- Make sure ConfigManager.prefab or a GameObject with ConfigManager component exists in the active scene
- Check that it's not in a scene that hasn't been loaded yet

### Config values are null
- Verify all config fields are assigned in the Inspector
- Check if configs were loaded from Resources (use ConfigManager.LoadConfigsFromResources())

### Changes in Inspector not applied
- Configs use OnValidate() for data validation
- Make sure you're modifying the correct asset (not a prefab instance)

## Project Structure

```
Assets/_Project/ScriptableObjects/
├── GameConfig_Default.asset
├── PlayerConfig_Default.asset
├── IngredientConfig_Default.asset
├── LevelConfig_Default.asset
└── SpellConfig_Default.asset

Assets/_Project/Scripts/Config/
├── GameConfig.cs
├── PlayerConfig.cs
├── IngredientConfig.cs
├── LevelConfig.cs
├── SpellConfig.cs
├── ConfigManager.cs
├── PlayerControllerExample.cs
└── GameManagerExample.cs
```
