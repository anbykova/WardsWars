# Data Model And Config Spec — Wand Wars: Potion Panic

**Document Version:** 1.0
**Project:** Wand Wars: Potion Panic
**Engine:** Unity 2022 LTS
**Architecture:** 2D Online Co-op / Netcode for GameObjects / Relay + Lobby
**Purpose:** Define all core data models, ScriptableObject configs, enums, IDs, save keys, and network data structures used by the MVP.

---

## 1. Purpose

This document defines the data model and configuration structure for the MVP version of **Wand Wars: Potion Panic**.

The goal of this document is to:

* prevent hardcoded gameplay values;
* define all shared enums and IDs;
* define ScriptableObject config objects;
* define network-serializable data structures;
* define save data keys;
* define naming conventions for data assets;
* make Unity code generation safer for Gemini, ChatGPT, Cursor, Continue, and other AI tools;
* make future balancing possible without rewriting gameplay code.

This document must be used together with:

```text
Docs/Technical_Architecture.md
Docs/Networking_Authority_Model.md
```

---

## 2. Core Data Principle

All tunable gameplay values must live in ScriptableObject configs.

MonoBehaviours and NetworkBehaviours should read configuration data from assets, not hardcode gameplay constants.

Preferred approach:

```text
ScriptableObject configs define values.
Runtime systems read configs.
Network state stores only dynamic match data.
UI reads runtime state and config data.
```

Avoid:

```text
Hardcoded movement speed
Hardcoded spell cooldowns
Hardcoded ingredient names
Hardcoded recipe contents
Hardcoded enemy damage
Hardcoded trap timings
Hardcoded UI colors
Hardcoded level timers
```

---

## 3. Data Categories

The project uses four data categories:

| Category              | Purpose                                  | Example                        |
| --------------------- | ---------------------------------------- | ------------------------------ |
| Static Config Data    | Tunable values created in Unity Editor   | PlayerConfig, SpellConfig      |
| Runtime Local State   | State that exists only on one client     | local input, UI hover          |
| Runtime Network State | Shared state synchronized across players | hearts, level timer, QTE state |
| Persistent Save Data  | Local progress saved between sessions    | completed level IDs            |

---

## 4. Folder Structure For Data

Use this folder structure:

```text
Assets/_Project/ScriptableObjects/
  Game/
  Player/
  Levels/
  Ingredients/
  Recipes/
  Spells/
  Enemies/
  Traps/
  UI/
  Audio/
  Debug/

Assets/_Project/Scripts/
  Configs/
  Data/
  Save/
```

Recommended script folders:

```text
Assets/_Project/Scripts/Configs/
Assets/_Project/Scripts/Data/
Assets/_Project/Scripts/Save/
```

---

## 5. Naming Conventions

## 5.1 ScriptableObject Asset Prefixes

| Config Type        | Prefix         | Example                |
| ------------------ | -------------- | ---------------------- |
| GameConfig         | CFG_Game       | CFG_Game_Default       |
| PlayerConfig       | CFG_Player     | CFG_Player_Default     |
| LevelConfig        | CFG_Level      | CFG_Level_01_Library   |
| IngredientDatabase | DB_Ingredients | DB_Ingredients_Default |
| IngredientConfig   | ING            | ING_MandrakeRoot       |
| RecipeConfig       | RCP            | RCP_Level01_Potion     |
| SpellConfig        | SPELL          | SPELL_Lumos            |
| EnemyConfig        | ENEMY          | ENEMY_FlyingBook       |
| TrapConfig         | TRAP           | TRAP_SpiderNest        |
| UIThemeConfig      | UI_THEME       | UI_THEME_Default       |
| AudioConfig        | AUDIO          | AUDIO_Default          |

---

## 5.2 Enum Naming

Enums use PascalCase.

Enum values use PascalCase.

Example:

```csharp
public enum IngredientType
{
    MandrakeRoot,
    DragonScale,
    PhoenixTear,
    NewtEye
}
```

---

## 5.3 IDs

String IDs must be stable.

Do not rename IDs after they are used in saves, configs, or scenes.

Recommended ID format:

```text
level_01_library
level_02_dungeon
level_03_stairs

recipe_level_01_basic
recipe_level_02_spider
recipe_level_03_stairs

spell_lumos
spell_protego
spell_stupefy
spell_leviosa
```

---

## 6. Core Enums

## 6.1 GameState

```csharp
public enum GameState
{
    Boot,
    MainMenu,
    Lobby,
    LoadingLevel,
    Playing,
    Brewing,
    QTE,
    Victory,
    Defeat,
    ReturningToMenu
}
```

Purpose:

* global high-level game flow;
* used by UI and managers;
* not every scene needs every state.

---

## 6.2 LevelState

```csharp
public enum LevelState
{
    Loading,
    Playing,
    Brewing,
    QTE,
    Victory,
    Defeat,
    ReturningToMenu
}
```

Purpose:

* gameplay scene state;
* owned by LevelManager;
* synchronized through NetworkVariable if needed.

---

## 6.3 IngredientType

```csharp
public enum IngredientType
{
    MandrakeRoot,
    DragonScale,
    PhoenixTear,
    NewtEye,
    MoonMushroom,
    BatWing,
    CrystalDust,
    SpiderVenom
}
```

MVP ingredient list:

| IngredientType | Display Name  | Visual Direction               |
| -------------- | ------------- | ------------------------------ |
| MandrakeRoot   | Mandrake Root | Twisted root with small leaves |
| DragonScale    | Dragon Scale  | Gold/orange shiny scale        |
| PhoenixTear    | Phoenix Tear  | Cyan/blue glowing drop         |
| NewtEye        | Newt Eye      | Green eye in small jar         |
| MoonMushroom   | Moon Mushroom | Purple/blue glowing mushroom   |
| BatWing        | Bat Wing      | Dark violet wing silhouette    |
| CrystalDust    | Crystal Dust  | White/cyan sparkling powder    |
| SpiderVenom    | Spider Venom  | Toxic green vial               |

---

## 6.4 SpellType

```csharp
public enum SpellType
{
    Lumos,
    Protego,
    Stupefy,
    Leviosa
}
```

---

## 6.5 EnemyType

```csharp
public enum EnemyType
{
    FlyingBook,
    Spider
}
```

---

## 6.6 TrapType

```csharp
public enum TrapType
{
    SpiderNest,
    MovingStairs
}
```

---

## 6.7 QteButton

```csharp
public enum QteButton
{
    Up,
    Down,
    Left,
    Right
}
```

---

## 6.8 PlayerColorId

```csharp
public enum PlayerColorId
{
    Red,
    Blue,
    Green,
    Yellow
}
```

---

## 6.9 InteractionType

```csharp
public enum InteractionType
{
    None,
    PickupIngredient,
    ReadRecipeBook,
    InsertIntoCauldron,
    Inspect
}
```

---

## 6.10 ResultType

```csharp
public enum ResultType
{
    None,
    Victory,
    Defeat
}
```

---

## 6.11 DefeatReason

```csharp
public enum DefeatReason
{
    None,
    PlayerDied,
    TimerExpired,
    QteFailed,
    PlayerDisconnected,
    SessionInterrupted
}
```

---

## 7. ScriptableObject Configs Overview

Required ScriptableObjects:

```text
GameConfig
PlayerConfig
LevelConfig
IngredientDatabase
IngredientConfig
RecipeConfig
SpellConfig
EnemyConfig
TrapConfig
UIThemeConfig
AudioConfig
DebugConfig
```

---

## 8. GameConfig

## 8.1 Purpose

`GameConfig` stores global MVP gameplay values.

It should be loaded by bootstrap or referenced by core managers.

---

## 8.2 Asset Name

```text
CFG_Game_Default
```

---

## 8.3 Folder

```text
Assets/_Project/ScriptableObjects/Game/CFG_Game_Default.asset
```

---

## 8.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "CFG_Game_Default",
        menuName = "Wand Wars/Configs/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Players")]
        public int minPlayers = 2;
        public int maxPlayers = 4;

        [Header("Health")]
        public int playerLives = 5;

        [Header("Brewing")]
        public int cauldronRequiredIngredients = 4;
        public float qteDurationSeconds = 5f;

        [Header("Levels")]
        public float defaultLevelTimerSeconds = 180f;

        [Header("Version")]
        public string gameVersion = "0.1.0";
    }
}
```

---

## 8.5 Rules

* `minPlayers` must be 2 for MVP.
* `maxPlayers` must be 4 for MVP.
* `playerLives` must be 5 for MVP.
* `cauldronRequiredIngredients` must be 4 for MVP.
* Do not duplicate these values in other scripts unless they are level-specific overrides.

---

## 9. PlayerConfig

## 9.1 Purpose

`PlayerConfig` stores movement, interaction, throw, and knockback values.

---

## 9.2 Asset Name

```text
CFG_Player_Default
```

---

## 9.3 Folder

```text
Assets/_Project/ScriptableObjects/Player/CFG_Player_Default.asset
```

---

## 9.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "CFG_Player_Default",
        menuName = "Wand Wars/Configs/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        public float moveSpeed = 4f;
        public float slowMultiplier = 0.5f;

        [Header("Interaction")]
        public float interactionRadius = 1.2f;
        public LayerMask interactableLayerMask;
        public bool requireLineOfSight = true;

        [Header("Throw")]
        public float throwForce = 6f;
        public float throwCooldownSeconds = 0.2f;

        [Header("Damage")]
        public float knockbackForce = 5f;
        public float damageInvulnerabilitySeconds = 0.75f;

        [Header("Death")]
        public float deathDelaySeconds = 1f;
    }
}
```

---

## 9.5 Rules

* PlayerController reads `moveSpeed`.
* PlayerInteractor reads `interactionRadius`.
* PlayerInventory reads `throwForce`.
* PlayerHealth reads damage-related values when needed.
* Movement must be disabled during QTE, Victory, Defeat, and death.

---

## 10. LevelConfig

## 10.1 Purpose

`LevelConfig` defines per-level data:

* scene name;
* timer;
* recipe;
* spawn points;
* enemy scaling;
* trap scaling;
* difficulty modifiers.

---

## 10.2 Asset Names

```text
CFG_Level_01_Library
CFG_Level_02_Dungeon
CFG_Level_03_Stairs
```

---

## 10.3 Folder

```text
Assets/_Project/ScriptableObjects/Levels/
```

---

## 10.4 Suggested C# Structure

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "CFG_Level_New",
        menuName = "Wand Wars/Configs/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Header("Identity")]
        public string levelId;
        public string displayName;
        public string sceneName;
        public int levelIndex;

        [Header("Timer")]
        public float timerSeconds = 180f;

        [Header("Recipe")]
        public RecipeConfig recipe;

        [Header("Difficulty")]
        public PlayerCountDifficulty difficultyFor2Players;
        public PlayerCountDifficulty difficultyFor3Players;
        public PlayerCountDifficulty difficultyFor4Players;

        [Header("Spawn Point IDs")]
        public List<string> ingredientSpawnPointIds = new();
        public List<string> enemySpawnPointIds = new();
        public List<string> trapSpawnPointIds = new();
    }

    [System.Serializable]
    public struct PlayerCountDifficulty
    {
        public int playerCount;
        public float timerBonusSeconds;
        public float enemyCountMultiplier;
        public float trapSpeedMultiplier;
        public float ingredientDistanceMultiplier;
    }
}
```

---

## 10.5 Required MVP Level Configs

### Level 01

```text
levelId: level_01_library
displayName: Forbidden Library
sceneName: Level_01_Library
timerSeconds: 180
mainThreat: FlyingBook
```

### Level 02

```text
levelId: level_02_dungeon
displayName: Spider Dungeon
sceneName: Level_02_Dungeon
timerSeconds: 210
mainThreat: Spider + SpiderNest
```

### Level 03

```text
levelId: level_03_stairs
displayName: Moving Stairs Hall
sceneName: Level_03_Stairs
timerSeconds: 240
mainThreat: MovingStairs
```

---

## 10.6 Difficulty Recommendations

| Player Count | Ingredient Placement  | Enemies          | Traps        | Timer           |
| ------------ | --------------------- | ---------------- | ------------ | --------------- |
| 2            | Closer spawn points   | -40% count       | Slower       | Base or +10 sec |
| 3            | Medium distribution   | Slight reduction | Standard     | Base            |
| 4            | Full map distribution | Full count       | Full density | Base            |

---

## 11. IngredientConfig

## 11.1 Purpose

`IngredientConfig` defines one ingredient type.

It is used by:

* IngredientSpawner;
* IngredientNetworkObject;
* PlayerInventory;
* Cauldron;
* Recipe UI;
* HUD icon above player.

---

## 11.2 Asset Names

```text
ING_MandrakeRoot
ING_DragonScale
ING_PhoenixTear
ING_NewtEye
ING_MoonMushroom
ING_BatWing
ING_CrystalDust
ING_SpiderVenom
```

---

## 11.3 Folder

```text
Assets/_Project/ScriptableObjects/Ingredients/
```

---

## 11.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "ING_NewIngredient",
        menuName = "Wand Wars/Configs/Ingredient Config")]
    public class IngredientConfig : ScriptableObject
    {
        [Header("Identity")]
        public IngredientType ingredientType;
        public string displayName;
        public string ingredientId;

        [Header("Visuals")]
        public Sprite worldSprite;
        public Sprite iconSprite;
        public Color uiColor = Color.white;

        [Header("Prefab")]
        public GameObject prefab;

        [Header("Gameplay")]
        public bool canBePickedUp = true;
        public bool canBeThrown = true;
        public bool canBeUsedInRecipe = true;
    }
}
```

---

## 11.5 Rules

* Each IngredientType must have exactly one IngredientConfig.
* IngredientConfig must not store runtime state.
* IngredientConfig is static data.
* Runtime held item state belongs to PlayerInventory.
* Runtime world object state belongs to IngredientNetworkObject.

---

## 12. IngredientDatabase

## 12.1 Purpose

`IngredientDatabase` stores all ingredient configs and provides lookup methods.

---

## 12.2 Asset Name

```text
DB_Ingredients_Default
```

---

## 12.3 Folder

```text
Assets/_Project/ScriptableObjects/Ingredients/DB_Ingredients_Default.asset
```

---

## 12.4 Suggested C# Structure

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "DB_Ingredients_Default",
        menuName = "Wand Wars/Configs/Ingredient Database")]
    public class IngredientDatabase : ScriptableObject
    {
        public List<IngredientConfig> ingredients = new();

        public IngredientConfig GetByType(IngredientType type)
        {
            foreach (var ingredient in ingredients)
            {
                if (ingredient != null && ingredient.ingredientType == type)
                {
                    return ingredient;
                }
            }

            return null;
        }
    }
}
```

---

## 12.5 Rules

* IngredientDatabase must include all 8 MVP ingredients.
* UI must get ingredient icons from IngredientDatabase.
* Spawners must get ingredient prefabs from IngredientDatabase.
* Do not search ingredient configs manually in multiple systems.

---

## 13. RecipeConfig

## 13.1 Purpose

`RecipeConfig` defines the potion recipe for a level.

---

## 13.2 Asset Names

```text
RCP_Level01_BasicPotion
RCP_Level02_SpiderPotion
RCP_Level03_StairsPotion
```

---

## 13.3 Folder

```text
Assets/_Project/ScriptableObjects/Recipes/
```

---

## 13.4 Suggested C# Structure

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "RCP_NewRecipe",
        menuName = "Wand Wars/Configs/Recipe Config")]
    public class RecipeConfig : ScriptableObject
    {
        [Header("Identity")]
        public string recipeId;
        public string displayName;
        public string successPotionName;

        [Header("Ingredients")]
        public List<IngredientType> requiredIngredients = new();

        [Header("QTE")]
        public int qteSequenceLength = 1;
    }
}
```

---

## 13.5 MVP Recipe Rules

* Each recipe requires exactly 4 ingredients.
* Each MVP level uses one recipe.
* Recipe reveal is synchronized through RecipeBook state.
* RecipeConfig does not store whether the recipe has been revealed.
* Runtime reveal state belongs to RecipeBook / LevelManager.

---

## 13.6 Recommended MVP Recipes

### Level 01 — Basic Potion

```text
recipeId: recipe_level_01_basic
displayName: Library Stabilizing Potion
requiredIngredients:
- PhoenixTear
- MandrakeRoot
- DragonScale
- NewtEye
```

### Level 02 — Spider Potion

```text
recipeId: recipe_level_02_spider
displayName: Web-Clearing Potion
requiredIngredients:
- SpiderVenom
- MoonMushroom
- BatWing
- CrystalDust
```

### Level 03 — Stair Potion

```text
recipeId: recipe_level_03_stairs
displayName: Stair-Calming Potion
requiredIngredients:
- DragonScale
- CrystalDust
- MoonMushroom
- PhoenixTear
```

---

## 14. SpellConfig

## 14.1 Purpose

`SpellConfig` defines one spell.

---

## 14.2 Asset Names

```text
SPELL_Lumos
SPELL_Protego
SPELL_Stupefy
SPELL_Leviosa
```

---

## 14.3 Folder

```text
Assets/_Project/ScriptableObjects/Spells/
```

---

## 14.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "SPELL_NewSpell",
        menuName = "Wand Wars/Configs/Spell Config")]
    public class SpellConfig : ScriptableObject
    {
        [Header("Identity")]
        public SpellType spellType;
        public string spellId;
        public string displayName;

        [Header("Input")]
        public string inputActionName;

        [Header("Gameplay")]
        public float cooldownSeconds = 5f;
        public float durationSeconds = 3f;
        public float range = 5f;

        [Header("Visuals")]
        public Sprite iconSprite;
        public GameObject vfxPrefab;
        public GameObject projectilePrefab;

        [Header("Audio")]
        public AudioClip castSfx;
        public AudioClip hitSfx;
    }
}
```

---

## 14.5 Recommended Spell Values

| Spell   | Key | Cooldown |   Duration | Range | MVP Effect                          |
| ------- | --- | -------: | ---------: | ----: | ----------------------------------- |
| Lumos   | L   |    8 sec |      6 sec |     3 | Reveals dark areas / hidden spiders |
| Protego | P   |    8 sec |      3 sec |   1.5 | Blocks one hit                      |
| Stupefy | S   |    4 sec | 3 sec stun |     5 | Stuns enemy                         |
| Leviosa | V   |    6 sec |      2 sec |     3 | Pulls ingredient / slows spider     |

---

## 14.6 Rules

* SpellConfig is static.
* Runtime cooldown state belongs to PlayerSpellCaster.
* Gameplay effect validation belongs to authority.
* UI cooldown display reads PlayerSpellCaster state and SpellConfig values.

---

## 15. EnemyConfig

## 15.1 Purpose

`EnemyConfig` defines enemy balancing values.

---

## 15.2 Asset Names

```text
ENEMY_FlyingBook
ENEMY_Spider
```

---

## 15.3 Folder

```text
Assets/_Project/ScriptableObjects/Enemies/
```

---

## 15.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "ENEMY_NewEnemy",
        menuName = "Wand Wars/Configs/Enemy Config")]
    public class EnemyConfig : ScriptableObject
    {
        [Header("Identity")]
        public EnemyType enemyType;
        public string enemyId;
        public string displayName;

        [Header("Prefab")]
        public GameObject prefab;

        [Header("Movement")]
        public float moveSpeed = 2f;
        public float chaseSpeed = 3f;
        public float aggroRadius = 5f;

        [Header("Combat")]
        public int damage = 1;
        public float attackCooldownSeconds = 1.5f;

        [Header("Status Effects")]
        public float stunDurationSeconds = 3f;
        public float slowDurationSeconds = 2f;
    }
}
```

---

## 15.5 Recommended Enemy Values

| Enemy      | Move Speed | Chase Speed | Aggro Radius | Damage | Attack Cooldown |
| ---------- | ---------: | ----------: | -----------: | -----: | --------------: |
| FlyingBook |        2.2 |         3.2 |            5 |      1 |             1.5 |
| Spider     |        1.8 |         2.8 |            4 |      1 |             2.0 |

---

## 15.6 Rules

* EnemyConfig is static.
* Runtime enemy state belongs to enemy NetworkBehaviour.
* Enemy AI runs only on authority.
* Enemy count scaling comes from LevelConfig difficulty values.

---

## 16. TrapConfig

## 16.1 Purpose

`TrapConfig` defines trap balancing values.

---

## 16.2 Asset Names

```text
TRAP_SpiderNest
TRAP_MovingStairs
```

---

## 16.3 Folder

```text
Assets/_Project/ScriptableObjects/Traps/
```

---

## 16.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "TRAP_NewTrap",
        menuName = "Wand Wars/Configs/Trap Config")]
    public class TrapConfig : ScriptableObject
    {
        [Header("Identity")]
        public TrapType trapType;
        public string trapId;
        public string displayName;

        [Header("Prefab")]
        public GameObject prefab;

        [Header("Timing")]
        public float warningDurationSeconds = 0.8f;
        public float cooldownSeconds = 8f;

        [Header("Gameplay")]
        public int damage = 1;
        public float slowDurationSeconds = 3f;
        public float knockbackForce = 5f;

        [Header("Moving Stairs")]
        public float directionChangeIntervalSeconds = 10f;
        public float movementForce = 2f;
    }
}
```

---

## 16.5 Recommended Trap Values

| Trap         | Warning | Cooldown | Damage |  Slow | Special                        |
| ------------ | ------: | -------: | -----: | ----: | ------------------------------ |
| SpiderNest   | 0.8 sec |    8 sec |      1 | 3 sec | Optional spider spawn          |
| MovingStairs |   0 sec |      N/A |      0 |     0 | Direction changes every 10 sec |

---

## 16.6 Rules

* TrapConfig is static.
* Runtime trap state belongs to trap NetworkBehaviour.
* Trap activation is authoritative.
* Visual warning can be ClientRpc.
* Trap timing must be synchronized.

---

## 17. UIThemeConfig

## 17.1 Purpose

`UIThemeConfig` defines shared UI visuals.

---

## 17.2 Asset Name

```text
UI_THEME_Default
```

---

## 17.3 Folder

```text
Assets/_Project/ScriptableObjects/UI/
```

---

## 17.4 Suggested C# Structure

```csharp
using UnityEngine;
using TMPro;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "UI_THEME_Default",
        menuName = "Wand Wars/Configs/UI Theme Config")]
    public class UIThemeConfig : ScriptableObject
    {
        [Header("Fonts")]
        public TMP_FontAsset mainFont;
        public TMP_FontAsset pixelFont;

        [Header("Colors")]
        public Color primaryColor;
        public Color secondaryColor;
        public Color dangerColor;
        public Color successColor;
        public Color warningColor;
        public Color panelColor;

        [Header("Sprites")]
        public Sprite panelSprite;
        public Sprite buttonSprite;
        public Sprite heartFullIcon;
        public Sprite heartEmptyIcon;
        public Sprite qteUpIcon;
        public Sprite qteDownIcon;
        public Sprite qteLeftIcon;
        public Sprite qteRightIcon;
    }
}
```

---

## 17.5 Rules

* UIThemeConfig defines UI appearance.
* HUD uses UIThemeConfig for icons and colors.
* Do not hardcode UI colors across many scripts.
* UI must remain readable on macOS Retina screens.

---

## 18. AudioConfig

## 18.1 Purpose

`AudioConfig` stores references to common audio clips.

---

## 18.2 Asset Name

```text
AUDIO_Default
```

---

## 18.3 Folder

```text
Assets/_Project/ScriptableObjects/Audio/
```

---

## 18.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "AUDIO_Default",
        menuName = "Wand Wars/Configs/Audio Config")]
    public class AudioConfig : ScriptableObject
    {
        [Header("UI")]
        public AudioClip uiClick;
        public AudioClip uiError;

        [Header("Gameplay")]
        public AudioClip pickup;
        public AudioClip throwItem;
        public AudioClip damage;
        public AudioClip death;

        [Header("Cauldron")]
        public AudioClip cauldronBubble;
        public AudioClip correctIngredient;
        public AudioClip wrongIngredient;
        public AudioClip explosion;

        [Header("QTE")]
        public AudioClip qteStart;
        public AudioClip qteSuccess;
        public AudioClip qteFail;

        [Header("Result")]
        public AudioClip victory;
        public AudioClip defeat;
    }
}
```

---

## 18.5 Rules

* Audio clips may be placeholder CC0 sounds for MVP.
* Do not block gameplay if audio is missing.
* Missing audio should log warning only in development.

---

## 19. DebugConfig

## 19.1 Purpose

`DebugConfig` defines which debug tools are available in Editor and Development Build.

---

## 19.2 Asset Name

```text
CFG_Debug_Default
```

---

## 19.3 Folder

```text
Assets/_Project/ScriptableObjects/Debug/
```

---

## 19.4 Suggested C# Structure

```csharp
using UnityEngine;

namespace WandWars.Configs
{
    [CreateAssetMenu(
        fileName = "CFG_Debug_Default",
        menuName = "Wand Wars/Configs/Debug Config")]
    public class DebugConfig : ScriptableObject
    {
        public bool enableDebugPanelInEditor = true;
        public bool enableDebugPanelInDevelopmentBuild = true;
        public bool enableDebugPanelInReleaseBuild = false;

        public bool allowForceVictory = true;
        public bool allowForceDefeat = true;
        public bool allowSpawnIngredients = true;
        public bool allowFillCauldron = true;
        public bool allowResetProgress = true;
    }
}
```

---

## 19.5 Rules

* Debug tools must not appear in final release unless explicitly enabled.
* Debug actions must run through authority when affecting gameplay.
* Debug tools must not corrupt save data unless Reset Progress is explicitly called.

---

## 20. Runtime Network Data Structures

## 20.1 PlayerSessionData

Used by `NetworkSessionState`.

```csharp
using System;
using Unity.Collections;
using Unity.Netcode;

namespace WandWars.Data
{
    public struct PlayerSessionData : INetworkSerializable, IEquatable<PlayerSessionData>
    {
        public ulong ClientId;
        public FixedString32Bytes PlayerName;
        public int ColorId;
        public bool IsReady;
        public int SelectedLevelId;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer)
            where T : IReaderWriter
        {
            serializer.SerializeValue(ref ClientId);
            serializer.SerializeValue(ref PlayerName);
            serializer.SerializeValue(ref ColorId);
            serializer.SerializeValue(ref IsReady);
            serializer.SerializeValue(ref SelectedLevelId);
        }

        public bool Equals(PlayerSessionData other)
        {
            return ClientId == other.ClientId;
        }
    }
}
```

Rules:

* `ClientId` is the stable match identifier for a connected player.
* `ColorId` maps to PlayerColorId.
* `IsReady` controls Lobby ready state.
* `SelectedLevelId` may be stored here if needed, but selected level should be consistent for all players.

---

## 20.2 QteSubmissionData

Used by `QTEManager`.

```csharp
using System;
using Unity.Netcode;

namespace WandWars.Data
{
    public struct QteSubmissionData : INetworkSerializable, IEquatable<QteSubmissionData>
    {
        public ulong ClientId;
        public QteButton SubmittedButton;
        public bool IsCorrect;
        public bool HasSubmitted;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer)
            where T : IReaderWriter
        {
            serializer.SerializeValue(ref ClientId);
            serializer.SerializeValue(ref SubmittedButton);
            serializer.SerializeValue(ref IsCorrect);
            serializer.SerializeValue(ref HasSubmitted);
        }

        public bool Equals(QteSubmissionData other)
        {
            return ClientId == other.ClientId;
        }
    }
}
```

Rules:

* Each active player should have at most one submission.
* Authority validates correctness.
* Client cannot directly set `IsCorrect`.

---

## 20.3 AssignedQteData

Used when authority assigns QTE buttons.

```csharp
using System;
using Unity.Netcode;

namespace WandWars.Data
{
    public struct AssignedQteData : INetworkSerializable, IEquatable<AssignedQteData>
    {
        public ulong ClientId;
        public QteButton AssignedButton;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer)
            where T : IReaderWriter
        {
            serializer.SerializeValue(ref ClientId);
            serializer.SerializeValue(ref AssignedButton);
        }

        public bool Equals(AssignedQteData other)
        {
            return ClientId == other.ClientId;
        }
    }
}
```

Rules:

* Only authority assigns QTE buttons.
* Each active player receives one assigned button.
* UI shows only the local player’s assigned button.

---

## 20.4 HeldItemData

Optional structure if needed for inventory.

```csharp
using Unity.Netcode;

namespace WandWars.Data
{
    public struct HeldItemData : INetworkSerializable
    {
        public bool HasItem;
        public NetworkObjectReference ItemReference;
        public IngredientType IngredientType;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer)
            where T : IReaderWriter
        {
            serializer.SerializeValue(ref HasItem);
            serializer.SerializeValue(ref ItemReference);
            serializer.SerializeValue(ref IngredientType);
        }
    }
}
```

Rules:

* Held item state must be synchronized.
* IngredientType is used for UI icon lookup.
* NetworkObjectReference points to the world item object.

---

## 21. Runtime Non-Network Data Structures

## 21.1 InteractionCandidate

Local-only structure used by PlayerInteractor.

```csharp
namespace WandWars.Data
{
    public struct InteractionCandidate
    {
        public IInteractable Interactable;
        public float Distance;
        public InteractionType InteractionType;
        public bool IsValid;
    }
}
```

Rules:

* This is local-only.
* Do not synchronize InteractionCandidate.
* Server validates final interaction separately.

---

## 21.2 SpellCooldownState

Local and/or server-side runtime state.

```csharp
namespace WandWars.Data
{
    public struct SpellCooldownState
    {
        public SpellType SpellType;
        public float LastCastTime;
        public float CooldownSeconds;
        public bool IsAvailable;
    }
}
```

Rules:

* Client may use this for UI.
* Authority must also validate cooldown.
* Do not rely only on local cooldown for gameplay effects.

---

## 22. Save Data

MVP uses PlayerPrefs.

Save system should be simple and local.

---

## 22.1 Save Keys

Use this prefix:

```text
wandwars.
```

Required keys:

```text
wandwars.completedLevelsCount
wandwars.completedLevelIds
wandwars.lastPlayedLevelId
wandwars.settingsVersion
wandwars.gameVersion
```

Optional keys:

```text
wandwars.audio.masterVolume
wandwars.audio.musicVolume
wandwars.audio.sfxVolume
wandwars.video.windowMode
wandwars.video.resolutionWidth
wandwars.video.resolutionHeight
```

---

## 22.2 Completed Level IDs Format

Recommended string format:

```text
level_01_library;level_02_dungeon;level_03_stairs
```

Alternative JSON format can be added later, but simple semicolon-separated string is acceptable for MVP.

---

## 22.3 Save Rules

* Victory saves completed level.
* Defeat does not save completed level.
* All levels are available immediately.
* Progress is used for stats only.
* Save data must not affect lobby connection.
* Save data must not block gameplay.

---

## 22.4 Suggested Save Data Class

```csharp
using System.Collections.Generic;

namespace WandWars.Save
{
    public class SaveData
    {
        public int CompletedLevelsCount;
        public List<string> CompletedLevelIds = new();
        public string LastPlayedLevelId;
        public string SettingsVersion;
        public string GameVersion;
    }
}
```

---

## 23. Scene Data

## 23.1 Scene Names

Scene names must remain stable:

```text
BootScene
MainMenuScene
LobbyScene
Level_01_Library
Level_02_Dungeon
Level_03_Stairs
```

---

## 23.2 Scene IDs

Use these IDs in configs:

```text
boot
main_menu
lobby
level_01_library
level_02_dungeon
level_03_stairs
```

---

## 23.3 Scene Rules

* Scene names must match Build Settings.
* LevelConfig.sceneName must match Unity scene name exactly.
* Do not rename completed scenes unless all references are updated.
* AI agents must not rename scenes automatically.

---

## 24. Spawn Point Data

## 24.1 Spawn Point Component

Recommended component:

```csharp
using UnityEngine;

namespace WandWars.Levels
{
    public class SpawnPoint : MonoBehaviour
    {
        public string spawnPointId;
        public SpawnPointType spawnPointType;
        public int minPlayersRequired = 2;
    }

    public enum SpawnPointType
    {
        Player,
        Ingredient,
        Enemy,
        Trap
    }
}
```

---

## 24.2 Spawn Point Rules

* SpawnPoint IDs must be unique within a level.
* LevelConfig references spawn point IDs.
* IngredientSpawner chooses from Ingredient spawn points.
* EnemySpawner chooses from Enemy spawn points.
* Trap setup chooses from Trap spawn points if needed.
* For 2 players, use closer / easier spawn points.
* For 4 players, use full map spawn points.

---

## 25. Data Validation Rules

Create editor validation later if possible.

For MVP, manual validation is acceptable.

---

## 25.1 Required Validation Checklist

GameConfig:

```text
[ ] minPlayers = 2
[ ] maxPlayers = 4
[ ] playerLives = 5
[ ] cauldronRequiredIngredients = 4
```

PlayerConfig:

```text
[ ] moveSpeed > 0
[ ] interactionRadius > 0
[ ] throwForce > 0
```

IngredientDatabase:

```text
[ ] Contains all 8 IngredientType values
[ ] No duplicate IngredientType values
[ ] Every ingredient has iconSprite
[ ] Every ingredient has prefab
```

RecipeConfig:

```text
[ ] Exactly 4 required ingredients
[ ] No null recipe ID
[ ] Recipe ID is unique
```

LevelConfig:

```text
[ ] sceneName matches Build Settings
[ ] recipe is assigned
[ ] timerSeconds > 0
[ ] difficulty data exists for 2, 3, and 4 players
```

SpellConfig:

```text
[ ] spellType assigned
[ ] cooldownSeconds >= 0
[ ] range >= 0
[ ] iconSprite assigned
```

EnemyConfig:

```text
[ ] prefab assigned
[ ] moveSpeed > 0
[ ] damage >= 0
[ ] aggroRadius > 0
```

TrapConfig:

```text
[ ] prefab assigned
[ ] cooldownSeconds >= 0
[ ] warningDurationSeconds >= 0
```

---

## 26. Data Ownership Rules

| Data                          | Owner                               |
| ----------------------------- | ----------------------------------- |
| Config values                 | ScriptableObjects                   |
| Local input                   | Local client                        |
| Local UI hover/highlight      | Local client                        |
| Player session list           | NetworkSessionState authority       |
| Ready state                   | NetworkSessionState authority       |
| Level timer                   | LevelManager authority              |
| Health                        | PlayerHealth authority              |
| Held item                     | PlayerInventory authority           |
| Recipe reveal                 | RecipeBook / LevelManager authority |
| Cauldron inserted ingredients | Cauldron authority                  |
| QTE assignment/result         | QTEManager authority                |
| Enemy state                   | Enemy authority                     |
| Trap state                    | Trap authority                      |
| Save progress                 | Local client after Victory          |

---

## 27. Data Rules For AI Agents

AI agents must follow these rules:

1. Do not hardcode tunable gameplay values.
2. Add values to ScriptableObject configs when they need balancing.
3. Do not create duplicate enums.
4. Do not rename existing enum values without explicit request.
5. Do not rename scene names.
6. Do not rename save keys.
7. Do not store runtime state in ScriptableObjects.
8. Do not store config data in NetworkVariables.
9. Use NetworkVariables only for dynamic network state.
10. Use NetworkLists only for dynamic network collections.
11. UI must read config/state, not define gameplay rules.
12. If a value affects gameplay balance, it belongs in a config.
13. If a value affects only one visual effect, it may stay in a local VFX component.
14. Use namespace `WandWars`.
15. Keep one class per file.
16. Use clear IDs that remain stable.

---

## 28. Example AI Prompt

Use this prompt when asking AI to create configs:

```text
Read Docs/Technical_Architecture.md,
Docs/Networking_Authority_Model.md,
and Docs/Data_Model_And_Config_Spec.md first.

Create ScriptableObject config classes for Wand Wars: Potion Panic.

Requirements:
- Use namespace WandWars.Configs.
- Create GameConfig, PlayerConfig, IngredientConfig, IngredientDatabase, RecipeConfig, SpellConfig, EnemyConfig, TrapConfig.
- Do not hardcode gameplay values in MonoBehaviours.
- Add CreateAssetMenu attributes.
- Use Unity 2022 LTS.
- Do not rename existing scenes.
- Do not modify NetworkManager.
- Return only the required C# files.
```

---

## 29. Minimal Implementation Order

Recommended order for implementing this data layer:

```text
1. Create shared enums.
2. Create GameConfig.
3. Create PlayerConfig.
4. Create IngredientConfig.
5. Create IngredientDatabase.
6. Create RecipeConfig.
7. Create LevelConfig.
8. Create SpellConfig.
9. Create EnemyConfig.
10. Create TrapConfig.
11. Create UIThemeConfig.
12. Create AudioConfig.
13. Create DebugConfig.
14. Create initial assets in ScriptableObjects folders.
15. Link configs to existing managers when implementing gameplay tickets.
```

---

## 30. Definition of Done

This data model spec is implemented when:

```text
[ ] All required enums exist.
[ ] All required ScriptableObject config classes exist.
[ ] Config assets are created in the correct folders.
[ ] GameConfig contains MVP global values.
[ ] PlayerConfig contains movement/interaction/throw values.
[ ] IngredientDatabase contains all 8 ingredients.
[ ] Recipes exist for all 3 MVP levels.
[ ] Spell configs exist for all 4 spells.
[ ] Enemy configs exist for FlyingBook and Spider.
[ ] Trap configs exist for SpiderNest and MovingStairs.
[ ] UIThemeConfig exists.
[ ] AudioConfig exists or placeholder audio handling is documented.
[ ] Save keys are defined.
[ ] No gameplay system relies on scattered hardcoded balance values.
[ ] No completed Project Setup or Networking work is renamed or broken.
```

---

## 31. Final Rule

The project data model must stay simple.

Prefer:

```text
Small enums
Small ScriptableObjects
Stable IDs
Readable config assets
NetworkVariables for dynamic state
NetworkLists for dynamic collections
PlayerPrefs for MVP progress
```

Avoid:

```text
Large god configs
Runtime state stored in ScriptableObjects
Config values duplicated in multiple scripts
Hardcoded balance values
Scene names generated dynamically
Complex save system before MVP
Addressables before they are needed
Custom database systems
```

The main goal is:

```text
A developer or AI agent can implement gameplay systems without guessing what data types, configs, IDs, save keys, or runtime ownership rules should exist.
```
