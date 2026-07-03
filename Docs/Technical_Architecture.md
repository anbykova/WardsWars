# Technical Architecture — Wand Wars: Potion Panic

**Document Version:** 1.1
**Project:** Wand Wars: Potion Panic
**Status:** Canonical architecture reference for implementation
**Source of truth:** This document is the main technical architecture reference. Use [Docs/DOCUMENTATION_INDEX.md](DOCUMENTATION_INDEX.md) for navigation and [Docs/IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md) for the current implementation status.
**Engine:** Unity 2022 LTS
**Platform:** macOS-first development, Windows + macOS target builds
**Genre:** Online cooperative real-time action game
**Networking:** Netcode for GameObjects + Unity Transport + Unity Relay + Unity Lobby
**Document Purpose:** Architecture contract for Unity development and AI-assisted coding.

---

## 1. Purpose

This document defines the technical architecture for the MVP version of **Wand Wars: Potion Panic**.

The goal of this document is to:

* define the core Unity project structure;
* define runtime systems and their responsibilities;
* define scene flow;
* define the network authority model;
* define gameplay state ownership;
* define ScriptableObject configuration rules;
* define AI coding rules for Gemini, ChatGPT, Cursor, Continue, and other AI tools;
* prevent AI agents from inventing a different architecture for every ticket;
* protect already completed Project Setup and Networking work from unnecessary rewrites.

This file should be used as the main architecture reference before implementing any gameplay ticket.

---

## 2. Core Architecture Decision

The game uses:

* Unity 2022 LTS;
* 2D Universal Render Pipeline;
* Pixel Perfect Camera;
* Input System;
* Netcode for GameObjects;
* Unity Transport;
* Unity Relay;
* Unity Lobby;
* Unity Authentication.

The project does **not** use a dedicated server.

However, in Netcode for GameObjects, one client instance must still act as the authoritative gameplay coordinator. This is usually the player who creates the room and starts the session.

Unity Relay is used only for connection routing and NAT traversal. Relay does not simulate gameplay, does not store match state, and does not replace gameplay authority.

Therefore, the architecture is:

```text
No dedicated server
+
One host/client instance as gameplay authority
+
Relay for connection transport
+
Lobby for room discovery and joining by code
```

Important rule:

```text
Clients may request gameplay actions.
Only the authoritative coordinator writes final gameplay state.
```

---

## 3. High-Level Runtime Flow

The game flow is:

```text
BootScene
↓
Unity Services Initialization
↓
Anonymous Authentication
↓
MainMenuScene
↓
Create Room / Join Room
↓
LobbyScene
↓
Ready Check
↓
NetworkSceneManager.LoadScene(Level)
↓
Gameplay Scene
↓
Victory / Defeat Result Modal
↓
Retry / Return to Main Menu
```

---

## 4. Scenes

### BootScene

Responsible for:

* starting the project;
* initializing Unity Services;
* signing in anonymously;
* creating persistent bootstrap objects;
* moving the player to MainMenuScene after successful initialization.

BootScene must be the first scene in Build Settings.

---

### MainMenuScene

Responsible for:

* showing the magical academy corridor menu;
* allowing the player to choose one of three levels;
* allowing the player to create a room;
* allowing the player to join a room by code;
* showing authentication and connection errors;
* quitting the game in desktop builds.

All three levels are available immediately in the MVP.

---

### LobbyScene

Responsible for:

* showing lobby code;
* showing connected players;
* showing player colors;
* showing ready states;
* allowing players to mark themselves as ready;
* starting the selected level when at least 2 players are connected and all players are ready.

The UI must avoid host-only language. Even though one client acts as authority internally, players should experience the room as equal participants.

---

### Level_01_Library

First playable level.

Theme:

* forbidden magical library;
* flying books;
* central cauldron;
* recipe book;
* ingredient collection.

Recommended first vertical slice level.

---

### Level_02_Dungeon

Second level.

Theme:

* spider dungeon;
* dark corridors;
* spider nests;
* Lumos usefulness;
* more dangerous navigation.

---

### Level_03_Stairs

Third level.

Theme:

* moving stair hall;
* changing routes;
* mixed enemies and traps;
* more dynamic pathing.

---

## 5. Runtime Systems Overview

The project is divided into the following runtime systems:

```text
Bootstrap
Networking
Lobby
Session State
Player
Interaction
Brewing
QTE
Spells
Enemies
Traps
Levels
UI
Save System
Debug Tools
```

Each system must have clear ownership. Systems should communicate through explicit APIs, events, NetworkVariables, NetworkLists, ServerRpc, and ClientRpc.

Avoid hidden dependencies and direct scene object searches where possible.

---

## 6. Core Systems

## 6.1 GameBootstrap

### Class

```text
GameBootstrap.cs
```

### Scene

```text
BootScene
```

### Responsibilities

* exist once during application lifetime;
* initialize global game services;
* call UnityServicesInitializer;
* prevent duplicate bootstrap objects;
* load MainMenuScene after successful service initialization;
* expose global references only when necessary.

### Rules

* Must use `DontDestroyOnLoad` only for true global services.
* Must not own gameplay state.
* Must not own lobby state.
* Must not own player state.
* Must not directly control level gameplay.

---

## 6.2 UnityServicesInitializer

### Class

```text
UnityServicesInitializer.cs
```

### Responsibilities

* call `UnityServices.InitializeAsync()`;
* call `AuthenticationService.Instance.SignInAnonymouslyAsync()`;
* expose initialization status;
* expose readable error messages;
* prevent Lobby and Relay actions before successful authentication.

### States

```csharp
public enum UnityServicesState
{
    NotInitialized,
    Initializing,
    SignedIn,
    Failed
}
```

### Rules

* Lobby buttons must be disabled until `SignedIn`.
* Failed initialization must show a readable UI error.
* Re-entering Play Mode must not create duplicate initialization calls.

---

## 6.3 LobbyServiceManager

### Class

```text
LobbyServiceManager.cs
```

### Responsibilities

* create Unity Lobby;
* join Unity Lobby by code;
* store selected level in lobby data;
* store Relay join code in lobby data;
* maintain lobby heartbeat;
* delete lobby when creator exits before game start;
* expose lobby errors to UI.

### Lobby Data

Required lobby data:

```text
relayJoinCode
selectedLevelId
gameVersion
roomName
```

### Rules

* Lobby is used for room discovery and room state.
* Lobby is not used for real-time gameplay.
* Lobby heartbeat should run while the room is waiting for players.
* Lobby should be deleted if the creator leaves before the match starts.

---

## 6.4 RelayServiceManager

### Class

```text
RelayServiceManager.cs
```

### Responsibilities

* create Relay allocation;
* get Relay join code;
* join Relay allocation by join code;
* configure UnityTransport relay data;
* return readable errors for invalid, expired, or failed Relay joins.

### Required Methods

```csharp
Task<string> CreateRelayAsync(int maxPlayers);
Task JoinRelayAsync(string joinCode);
```

### Rules

* Relay join code must be copied into Lobby data.
* Relay join code must be copyable from UI.
* Relay is not gameplay state.
* Relay failure must not crash the game.

---

## 6.5 NetworkSessionState

### Class

```text
NetworkSessionState.cs
```

### Type

```text
NetworkBehaviour
```

### Responsibilities

* store connected player list;
* store clientId;
* store playerName;
* store colorId;
* store readyState;
* store selectedLevel;
* assign unique player colors;
* enforce 2–4 player limit;
* remove disconnected players;
* synchronize session state to all players.

### Suggested Data

```csharp
public struct PlayerSessionData : INetworkSerializable, IEquatable<PlayerSessionData>
{
    public ulong ClientId;
    public FixedString32Bytes PlayerName;
    public int ColorId;
    public bool IsReady;
    public int SelectedLevelId;
}
```

### Rules

* Player colors must be unique if possible.
* Fifth player must not be allowed to join gameplay.
* Ready state must be visible to all clients.
* Session state must not be stored only in UI.

---

## 6.6 LevelManager

### Class

```text
LevelManager.cs
```

### Type

```text
NetworkBehaviour
```

### Responsibilities

* own current level state;
* own level timer;
* start level gameplay;
* pause gameplay state during QTE, Victory, Defeat;
* trigger victory;
* trigger defeat;
* save progress after victory;
* return to menu after result.

### Level States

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

### Rules

* Timer must be authoritative.
* Victory/Defeat can only be triggered by authoritative gameplay logic.
* UI reads LevelState but does not own it.
* Player input is blocked during Victory and Defeat.

---

## 6.7 Player Systems

The player prefab must contain:

```text
NetworkObject
Rigidbody2D
Collider2D
NetworkTransform
PlayerInput
PlayerController
PlayerInteractor
PlayerInventory
PlayerHealth
PlayerSpellCaster
```

Child objects:

```text
HeldItemPoint
IngredientIconAnchor
SpellCastPoint
```

---

### PlayerController

Responsible for:

* reading local movement input;
* moving the player with top-down 2D movement;
* blocking movement during QTE, death, Victory, Defeat;
* updating animation parameters.

Rules:

* Only owner client reads input.
* Remote players do not process local input.
* Movement values come from PlayerConfig.
* Rotation from physics must be frozen.

---

### PlayerInteractor

Responsible for:

* scanning nearby interactable objects;
* selecting the nearest valid target;
* showing highlight on target;
* sending interaction request through ServerRpc;
* supporting Ingredient, RecipeBook, and Cauldron.

Rules:

* Client may detect candidate target locally.
* Server validates the final interaction.
* Player cannot interact while dead.
* Player cannot interact during QTE or result modal.

---

### PlayerInventory

Responsible for:

* storing held item reference;
* attaching held item to HeldItemPoint;
* dropping or throwing held item;
* updating held item icon above player.

Rules:

* MVP supports only one held item.
* Held item state must be network-synchronized.
* Server validates pickup and drop.
* Item must not duplicate between clients.

---

### PlayerHealth

Responsible for:

* storing heart count;
* applying damage;
* handling death;
* notifying LevelManager when defeat condition is met.

Rules:

* Default hearts: 5.
* Health is server-authoritative.
* UI reads health state.
* If any player reaches 0 hearts, the level fails in MVP.

---

### PlayerSpellCaster

Responsible for:

* reading L/P/S/V input;
* applying cooldowns;
* sending spell cast request;
* spawning spell effects;
* blocking spells during QTE, death, Victory, Defeat.

Rules:

* Spell input is local owner only.
* Server validates spell cooldown.
* Visual effects may be shown through ClientRpc.
* Gameplay-relevant spell effects are authoritative.

---

## 6.8 Interaction System

### Interface

```csharp
public interface IInteractable
{
    bool CanInteract(PlayerInteractor interactor);
    void Interact(PlayerInteractor interactor);
}
```

### Supported MVP Interactables

```text
Ingredient
RecipeBook
Cauldron
```

### Interaction Priority

If multiple objects are nearby, priority should be:

```text
1. Cauldron, if player is holding ingredient
2. Ingredient, if player is not holding anything
3. RecipeBook, if recipe is not revealed
4. Other interactables
```

### General Rules

* Interaction range comes from PlayerConfig.
* Server must validate distance.
* Server must validate object state.
* Server must validate player state.
* Interaction must not rely only on client trust.

---

## 6.9 Ingredient System

### Ingredient Types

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

### Ingredient Responsibilities

Each ingredient must:

* have a NetworkObject;
* have an IngredientType;
* have a world sprite;
* have an icon sprite;
* be pickable;
* be throwable;
* be usable in Cauldron;
* despawn after successful insertion into Cauldron.

### Rules

* Required recipe ingredients must always be available on the level.
* Ingredients must not duplicate between clients.
* Picked ingredients must be visible in player hands for all clients.
* Ingredient icon above the player must match the held ingredient.

---

## 6.10 Recipe System

### RecipeConfig

A recipe defines:

```text
recipeId
displayName
requiredIngredients
qteSequenceLength
```

### RecipeBook

Responsibilities:

* exist on the level;
* reveal recipe when interacted with;
* synchronize recipe reveal to all players;
* display recipe UI for everyone.

### Rules

* Recipe must be the same for all clients.
* Recipe reveal is server-authoritative.
* Repeated interaction must not break the UI.
* For MVP, use one recipe per level.

---

## 6.11 Cauldron System

### Class

```text
Cauldron.cs
```

### Type

```text
NetworkBehaviour
IInteractable
```

### Responsibilities

* accept ingredients;
* validate ingredient against recipe;
* track inserted ingredients;
* update counter 0/4;
* reject wrong ingredient;
* start QTE when 4/4 ingredients are inserted.

### Network State

```text
NetworkList<IngredientType> insertedIngredients
```

### Rules

* Cauldron accepts ingredients only during Playing state.
* Correct ingredient increases counter.
* Wrong ingredient does not increase counter.
* Inserted ingredient despawns after successful insertion.
* QTE starts when inserted ingredient count reaches required amount.

---

## 6.12 QTE System

### Class

```text
QTEManager.cs
```

### Type

```text
NetworkBehaviour
```

### Responsibilities

* start QTE after Cauldron reaches 4/4;
* assign one button to each active player;
* block player movement;
* collect QTE inputs;
* validate input correctness;
* handle timeout;
* trigger Victory or Explosion.

### QTE Buttons

```text
Up
Down
Left
Right
```

### Rules

* Each active player receives one assigned button.
* Player sees only their own assigned button.
* QTE duration default: 5 seconds.
* Correct input from all players means Victory.
* Wrong input from one player means Explosion.
* Timeout means Explosion.
* Disconnect during QTE means Explosion or Defeat depending on implementation stage.

---

## 6.13 Potion Explosion System

### Class

```text
PotionExplosion.cs
```

### Responsibilities

* play explosion VFX;
* play explosion SFX;
* apply knockback;
* damage players;
* reset Cauldron if players are still alive;
* trigger Defeat if any player reaches 0 hearts.

### Rules

* Explosion must be visible to all clients.
* Each alive player loses 1 heart.
* Cauldron resets after failed QTE if all players are still alive.
* Defeat modal appears if any player has 0 hearts.

---

## 6.14 Spell System

### Spell Types

```csharp
public enum SpellType
{
    Lumos,
    Protego,
    Stupefy,
    Leviosa
}
```

### SpellConfig

Each spell defines:

```text
spellType
inputKey
cooldown
duration
range
vfxPrefab
sfx
```

### Spell Rules

* Spells are allowed only during Playing state.
* Spells are blocked during QTE.
* Spells are blocked when player is dead.
* Cooldown must be enforced.
* Gameplay-relevant effects must be validated by authority.

### MVP Spell Behavior

#### Lumos

* creates light around player;
* reveals dark zones;
* reveals hidden spiders.

#### Protego

* creates shield;
* blocks one hit;
* reflects or blocks FlyingBook.

#### Stupefy

* fires projectile forward;
* stuns FlyingBook or Spider for 3 seconds.

#### Leviosa

* lifts or pulls nearby ingredient;
* slows Spider for 2 seconds;
* must not move objects through walls.

---

## 6.15 Enemy System

Enemies are authoritative gameplay objects.

### Enemy Types

```text
FlyingBook
Spider
```

### General Rules

* Enemy AI runs on authoritative side.
* Enemy movement is synchronized to clients.
* Enemy collisions are validated by authority.
* Enemy damage is server-authoritative.
* Enemy count scales with player count.

---

### FlyingBook

States:

```text
Idle
Patrol
Chase
Attack
Stunned
Reflected
```

Behavior:

* patrols waypoints;
* chases nearest player in radius;
* damages player on collision;
* can be blocked by Protego;
* can be stunned by Stupefy.

---

### Spider

States:

```text
Hidden
Wander
Chase
Attack
Stunned
Slowed
```

Behavior:

* wanders in dungeon areas;
* chases nearby player;
* slows player on contact;
* damages player with cooldown;
* becomes easier to detect with Lumos;
* can be stunned by Stupefy;
* can be slowed by Leviosa.

---

## 6.16 Trap System

### Trap Types

```text
SpiderNest
MovingStairs
```

### SpiderNest

Responsibilities:

* trigger when player enters area;
* show warning pulse;
* explode after delay;
* apply slow and knockback;
* optionally spawn spider on higher difficulty.

Rules:

* Warning duration default: 0.8 seconds.
* Cooldown default: 8 seconds.
* Trap state must be synchronized.

---

### MovingStairs

Responsibilities:

* move players along direction;
* change direction on timer;
* show direction arrows;
* synchronize phase across clients.

Rules:

* Direction change default: every 10 seconds.
* For 2 players, direction change may be slower.
* All clients must see the same direction phase.

---

## 6.17 UI System

UI must read gameplay state. UI must not own gameplay state.

### UI Screens

```text
Main Menu
Join Room Panel
Create Room Panel
Lobby Screen
Gameplay HUD
Recipe Panel
QTE Overlay
Result Modal
Error Modal
Debug Panel
```

### Gameplay HUD

Must show:

* timer;
* current objective;
* player list;
* player colors;
* hearts;
* held ingredient icons;
* recipe panel after recipe reveal;
* cauldron counter;
* spell cooldowns.

### Rules

* UI reads NetworkVariables and NetworkLists.
* UI sends user intentions to gameplay systems.
* UI never directly mutates gameplay state.
* UI must be readable on macOS Retina displays.
* Canvas Scaler should use Scale With Screen Size.
* Reference resolution should be 1920x1080 or 1280x720.

---

## 6.18 Save System

### MVP Save Method

Use PlayerPrefs for MVP.

### Saved Data

```text
completedLevelsCount
completedLevelIds
lastPlayedLevel
settingsVersion
```

### Rules

* All levels are available from the start.
* Progress is used only for statistics.
* Victory saves completed level.
* Defeat does not save completed level.
* Save system must not block gameplay.

---

## 6.19 Debug Tools

Debug tools are required for fast development.

### Debug Features

```text
Start Host
Start Client
Create Relay
Join Relay
Reveal Recipe
Spawn Ingredient
Fill Cauldron
Force QTE
Force Victory
Force Defeat
Damage Player
Reset Progress
Toggle Enemy AI
```

### Rules

* Debug UI is allowed in Development Build.
* Debug UI must not appear in final release build unless explicitly enabled.
* Debug actions must not corrupt normal gameplay state.
* Debug tools should reduce manual testing time.

---

## 7. Game State Machine

### GameState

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

### State Rules

| State           | Movement      | Interaction | Spells | UI           |
| --------------- | ------------- | ----------- | ------ | ------------ |
| Boot            | No            | No          | No     | Loading UI   |
| MainMenu        | No            | No          | No     | Menu UI      |
| Lobby           | No            | No          | No     | Lobby UI     |
| LoadingLevel    | No            | No          | No     | Loading UI   |
| Playing         | Yes           | Yes         | Yes    | Gameplay HUD |
| Brewing         | No or limited | No          | No     | Brewing UI   |
| QTE             | No            | No          | No     | QTE Overlay  |
| Victory         | No            | No          | No     | Result Modal |
| Defeat          | No            | No          | No     | Result Modal |
| ReturningToMenu | No            | No          | No     | Loading UI   |

### Critical Rules

* Movement is allowed only during Playing.
* Pickup and drop are allowed only during Playing.
* Cauldron accepts ingredients only during Playing.
* Spells are allowed only during Playing.
* QTE blocks movement and spells.
* Victory and Defeat block all player input except result modal actions.
* Only authoritative gameplay logic can switch to Victory or Defeat.

---

## 8. Network Authority Model

| System                        | Authority                             |
| ----------------------------- | ------------------------------------- |
| Unity Services initialization | Local client                          |
| Lobby creation/join           | Lobby creator + Unity Lobby           |
| Relay allocation              | Lobby creator                         |
| Player list                   | NetworkSessionState authority         |
| Player color assignment       | Authority                             |
| Player movement               | Owner input + NetworkTransform sync   |
| Pickup/drop                   | ServerRpc validation                  |
| Recipe reveal                 | ServerRpc validation                  |
| Ingredient spawn              | Authority                             |
| Cauldron insertion            | ServerRpc validation                  |
| QTE assignment                | Authority                             |
| QTE result validation         | Authority                             |
| Health                        | Authority                             |
| Enemy AI                      | Authority                             |
| Trap state                    | Authority                             |
| Timer                         | Authority                             |
| Victory/Defeat                | Authority                             |
| UI                            | Local read-only view of network state |

### Authority Rule

```text
Clients request.
Authority validates.
Authority writes state.
Clients display state.
```

---

## 9. Core Data Flows

## 9.1 Room Creation Flow

```text
Player clicks Create Room
↓
UnityServices must be SignedIn
↓
RelayServiceManager.CreateRelayAsync()
↓
Relay join code is created
↓
LobbyServiceManager.CreateLobbyAsync()
↓
Relay join code is stored in Lobby data
↓
Player moves to LobbyScene
↓
Other players can join by lobby code
```

---

## 9.2 Room Join Flow

```text
Player enters lobby code
↓
LobbyServiceManager.JoinLobbyByCodeAsync()
↓
Client receives Relay join code from Lobby data
↓
RelayServiceManager.JoinRelayAsync()
↓
UnityTransport is configured
↓
Client connects to Netcode session
↓
Player moves to LobbyScene
```

---

## 9.3 Level Start Flow

```text
All players are Ready
↓
At least 2 players are connected
↓
Start Game is pressed
↓
Authority calls NetworkSceneManager.LoadScene()
↓
Selected level scene loads for all clients
↓
LevelManager initializes gameplay
↓
IngredientSpawner spawns ingredients
↓
LevelState becomes Playing
```

---

## 9.4 Pickup Flow

```text
Owner client presses E
↓
PlayerInteractor finds nearest IInteractable
↓
Client sends InteractServerRpc(target)
↓
Authority validates:
- player is alive
- player is close enough
- player can interact
- target exists
- target can be interacted with
- inventory is empty
↓
Authority updates PlayerInventory
↓
Ingredient collider is disabled
↓
Ingredient attaches to HeldItemPoint
↓
All clients see held item and icon
```

---

## 9.5 Drop / Throw Flow

```text
Owner client presses G
↓
Client sends ThrowServerRpc(direction)
↓
Authority validates:
- player is alive
- player holds item
- item exists
↓
Authority detaches item
↓
Collider is enabled
↓
Impulse or velocity is applied
↓
All clients see thrown item
```

---

## 9.6 Recipe Reveal Flow

```text
Player presses E near RecipeBook
↓
Client sends InteractServerRpc(recipeBook)
↓
Authority validates interaction
↓
RecipeBook isRecipeRevealed becomes true
↓
Recipe UI opens for all clients
```

---

## 9.7 Cauldron Flow

```text
Player holds ingredient
↓
Player presses E near Cauldron
↓
Client sends InteractServerRpc(cauldron)
↓
Authority validates:
- player is alive
- player holds ingredient
- cauldron accepts input
- level state is Playing
↓
Authority checks recipe
↓
If correct:
    ingredient despawns
    insertedIngredients updates
    cauldron counter updates
If wrong:
    reject feedback or minor explosion
↓
If insertedIngredients count == 4:
    QTEManager starts QTE
```

---

## 9.8 QTE Flow

```text
Cauldron reaches 4/4
↓
QTEManager assigns one button per active player
↓
LevelState becomes QTE
↓
All player movement is blocked
↓
Each client sees only personal QTE button
↓
Client submits QTE input through ServerRpc
↓
Authority validates input
↓
If all players submit correct input before timeout:
    LevelState becomes Victory
If any player submits wrong input or timeout happens:
    PotionExplosion starts
```

---

## 9.9 Explosion Flow

```text
QTE fails
↓
PotionExplosion plays VFX/SFX
↓
Players receive knockback
↓
Each alive player loses 1 heart
↓
If any player has 0 hearts:
    LevelState becomes Defeat
Else:
    Cauldron resets
    LevelState becomes Playing
```

---

## 10. ScriptableObject Architecture

All tunable gameplay values must be stored in ScriptableObjects.

Do not hardcode gameplay numbers in MonoBehaviours when a config object exists.

### Required Configs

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
```

---

## 10.1 GameConfig

Fields:

```text
minPlayers
maxPlayers
playerLives
cauldronRequiredIngredients
qteDurationSeconds
defaultLevelTimer
```

Recommended MVP values:

```text
minPlayers = 2
maxPlayers = 4
playerLives = 5
cauldronRequiredIngredients = 4
qteDurationSeconds = 5
```

---

## 10.2 PlayerConfig

Fields:

```text
moveSpeed
slowMultiplier
throwForce
interactionRadius
knockbackForce
deathDelay
```

Recommended MVP values:

```text
moveSpeed = 4
slowMultiplier = 0.5
throwForce = 6
interactionRadius = 1.2
```

---

## 10.3 LevelConfig

Fields:

```text
levelId
sceneName
displayName
timerSeconds
recipeConfig
ingredientSpawnPoints
enemySpawnPoints
trapSpawnPoints
difficultyFor2Players
difficultyFor3Players
difficultyFor4Players
```

---

## 10.4 IngredientConfig

Fields:

```text
ingredientType
displayName
worldSprite
iconSprite
uiColor
prefab
canBeThrown
```

---

## 10.5 IngredientDatabase

Fields:

```text
List<IngredientConfig> ingredients
```

Responsibilities:

* lookup ingredient config by IngredientType;
* provide icon for UI;
* provide prefab for spawning;
* provide display name.

---

## 10.6 RecipeConfig

Fields:

```text
recipeId
displayName
requiredIngredients
qteSequenceLength
successPotionName
```

---

## 10.7 SpellConfig

Fields:

```text
spellType
displayName
inputKey
cooldown
duration
range
vfxPrefab
sfxClip
```

---

## 10.8 EnemyConfig

Fields:

```text
enemyType
displayName
prefab
moveSpeed
aggroRadius
damage
attackCooldown
stunDuration
```

---

## 10.9 TrapConfig

Fields:

```text
trapType
displayName
warningDuration
cooldown
damage
slowDuration
knockbackForce
```

---

## 10.10 UIThemeConfig

Fields:

```text
font
primaryColor
secondaryColor
dangerColor
successColor
panelSprite
buttonSprite
heartIcon
emptyHeartIcon
```

---

## 11. Unity Folder Structure

The project must use this folder structure:

```text
Assets/_Project/
  Art/
    Characters/
    Enemies/
    Ingredients/
    Environments/
    UI/
    VFX/
  Audio/
    Music/
    SFX/
  Prefabs/
    Player/
    Network/
    Gameplay/
    Ingredients/
    Enemies/
    Traps/
    UI/
    VFX/
  Scenes/
    BootScene.unity
    MainMenuScene.unity
    LobbyScene.unity
    Level_01_Library.unity
    Level_02_Dungeon.unity
    Level_03_Stairs.unity
  Scripts/
    Bootstrap/
    Networking/
    Lobby/
    Player/
    Interaction/
    Brewing/
    QTE/
    Spells/
    Enemies/
    Traps/
    Levels/
    UI/
    Save/
    Debug/
    Configs/
  ScriptableObjects/
    Game/
    Player/
    Ingredients/
    Recipes/
    Spells/
    Levels/
    Enemies/
    Traps/
    UI/
  Tests/
    EditMode/
    PlayMode/
```

---

## 12. Naming Conventions

## 12.1 Scripts

Use PascalCase.

Examples:

```text
GameBootstrap.cs
UnityServicesInitializer.cs
LobbyServiceManager.cs
RelayServiceManager.cs
NetworkSessionState.cs
PlayerController.cs
PlayerInventory.cs
PlayerHealth.cs
PlayerSpellCaster.cs
Cauldron.cs
QTEManager.cs
LevelManager.cs
```

---

## 12.2 Prefabs

Use `PF_` prefix.

Examples:

```text
PF_Player
PF_NetworkManager
PF_Cauldron
PF_RecipeBook
PF_Ingredient_MandrakeRoot
PF_Enemy_FlyingBook
PF_Enemy_Spider
PF_Trap_SpiderNest
PF_Trap_MovingStairs
PF_UI_GameplayHUD
```

---

## 12.3 ScriptableObjects

Use clear prefixes.

Examples:

```text
CFG_Game_Default
CFG_Player_Default
CFG_Level_01_Library
CFG_Level_02_Dungeon
CFG_Level_03_Stairs
DB_Ingredients
RCP_Level01_BasicPotion
SPELL_Lumos
SPELL_Protego
SPELL_Stupefy
SPELL_Leviosa
```

---

## 12.4 Scenes

Scene names must remain stable.

```text
BootScene
MainMenuScene
LobbyScene
Level_01_Library
Level_02_Dungeon
Level_03_Stairs
```

---

## 12.5 Namespaces

All project C# code must use:

```csharp
namespace WandWars
{
}
```

Sub-namespaces are allowed:

```csharp
namespace WandWars.Networking
namespace WandWars.Player
namespace WandWars.Brewing
namespace WandWars.UI
```

---

## 13. AI Coding Rules

AI agents must follow these rules:

1. Do not rename existing scenes.
2. Do not rename existing folders unless explicitly requested.
3. Do not move completed systems unless explicitly requested.
4. Do not modify NetworkManager prefab unless the ticket requires it.
5. Do not hardcode gameplay values if a ScriptableObject config exists.
6. Use namespace `WandWars`.
7. Use one class per file.
8. File name must match class name.
9. Game-critical actions must use ServerRpc validation.
10. ClientRpc is used for visual feedback, UI notifications, and non-authoritative effects.
11. Game-critical state must be stored in NetworkVariable, NetworkList, or authoritative system state.
12. UI must read gameplay state and send user intent, not own gameplay state.
13. Do not create direct references to scene objects when a serialized reference, config, or manager reference is cleaner.
14. Do not use Harry Potter names, characters, music, logos, house names, or protected assets.
15. Use original terms: magical academy, enchanted library, student robe, spell book, ancient corridor.
16. Keep macOS paths clean: no Cyrillic, no special characters, no iCloud/Dropbox project location.
17. Generated code must compile in Unity 2022 LTS.
18. Generated code must not require paid assets.
19. Generated code must not require dedicated server infrastructure.
20. Before editing existing code, read related files first.

---

## 14. macOS Development Notes

The main development environment is macOS.

### Required Tools

```text
Unity Hub
Unity 2022 LTS
macOS Build Support
Windows Build Support, if building Windows from Mac
Xcode Command Line Tools
Cursor or VS Code
Git
```

Install Xcode Command Line Tools:

```bash
xcode-select --install
```

### Project Path Rule

Use a clean path:

```text
~/Projects/WandWarsPotionPanic
```

Avoid:

```text
iCloud Drive
Dropbox
Google Drive
paths with Cyrillic
paths with special characters
paths with very long names
```

### Network Testing on macOS

Do not test multiplayer only inside one Unity Editor window.

Minimum recommended test setup:

```text
Unity Editor
+
macOS .app Development Build
```

Better setup:

```text
Two .app builds
or
Two machines
or
One Mac + one remote tester
```

### macOS Firewall

Allow network access for:

```text
Unity Editor
WandWarsPotionPanic.app
```

### Logs

Main macOS player log:

```text
~/Library/Logs/<CompanyName>/<ProductName>/Player.log
```

### Display Testing

Test UI on:

```text
1440x900
1728x1117
1920x1080
2560x1440
16:10 MacBook screens
Retina scaling
Resizable window
```

### Build Architecture

For personal local development:

```text
Apple Silicon only
```

For external MVP testing:

```text
Universal build
```

---

## 15. Out of Scope for MVP

The following features are not part of the MVP:

```text
Dedicated server
Random matchmaking
Voice chat
Gamepad support
Console support
Character progression
Cosmetics
Skins
Tutorial
Pause system
Cloud save
Steam integration
Anti-cheat
Public ranking
In-game store
Account system beyond anonymous Unity Authentication
```

---

## 16. Vertical Slice Priority

The first playable vertical slice should not include everything.

### Vertical Slice 0.1

Must include:

```text
2 players
Level_01_Library only
Create room
Join room by code
Ready state
Player movement
Pickup ingredient
Drop/throw ingredient
Recipe book reveal
Cauldron 0/4
One recipe
QTE
Victory modal
Defeat modal
Basic HUD
macOS .app test
```

Should not include yet:

```text
All 3 levels
All spells
All enemies
All traps
Full polish
Final art
Final audio
```

The goal is to prove that the core online cooperative loop works before expanding content.

---

## 17. Development Order Recommendation

Recommended implementation order after completed Project Setup and Networking:

```text
1. Player prefab
2. WASD movement
3. Interaction scanner
4. Ingredient pickup/drop
5. Main menu level selection
6. Lobby screen ready state
7. Level_01 basic layout
8. Recipe book
9. Ingredient spawner
10. Cauldron 0/4
11. QTE
12. Victory/Defeat
13. Basic HUD
14. First macOS build test
15. Add enemies
16. Add spells
17. Add traps
18. Add levels 2 and 3
19. Add polish
20. QA and release build
```

---

## 18. Architecture Definition of Done

This architecture is considered ready when:

* all core runtime systems are named;
* scene flow is fixed;
* network authority is defined;
* GameState and LevelState are defined;
* ScriptableObject configs are listed;
* Unity folder structure is fixed;
* naming conventions are fixed;
* AI coding rules are written;
* macOS development constraints are documented;
* vertical slice priority is documented;
* the document can be given to Gemini, ChatGPT, Cursor, or Continue before coding tasks.

---

## 19. How To Use This Document With AI

Before asking AI to implement a ticket, include this instruction:

```text
Read Docs/Technical_Architecture.md first.

Implement the requested feature according to this architecture.

Do not rename existing scenes.
Do not rewrite completed systems.
Do not modify NetworkManager unless required.
Use Unity 2022 LTS.
Use Netcode for GameObjects.
Use ServerRpc validation for gameplay actions.
Use ScriptableObject configs instead of hardcoded values.
Return only the files that must be changed.
```

Example prompt:

```text
Read Docs/Technical_Architecture.md first.

Implement the PlayerInteractor system for Wand Wars: Potion Panic.

Requirements:
- scan nearby IInteractable objects;
- select nearest valid target;
- show highlight;
- send InteractServerRpc with NetworkObjectReference;
- validate distance and player state on authority;
- support Ingredient, RecipeBook, and Cauldron;
- do not modify NetworkManager;
- do not rename existing scenes;
- use namespace WandWars.
```

---

## 20. Final Architecture Principle

The project must remain simple.

The MVP architecture should prefer:

```text
clear ownership
simple NetworkVariables
simple ServerRpc validation
ScriptableObject configs
small focused MonoBehaviours
readable UI state binding
manual QA
fast macOS builds
```

Avoid:

```text
over-engineered service locators
complex dependency injection
custom networking layer
dedicated server assumptions
large god classes
hardcoded gameplay values
UI-owned gameplay state
unvalidated client actions
protected IP references
```

The main goal of the MVP is:

```text
Two players can create a room, join by code, enter Level_01_Library, collect ingredients, brew a potion, complete QTE, and reach Victory or Defeat in a macOS build without developer intervention.
```
