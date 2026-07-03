# Networking Authority Model — Wand Wars: Potion Panic

**Document Version:** 1.0
**Project:** Wand Wars: Potion Panic
**Engine:** Unity 2022 LTS
**Networking Stack:** Netcode for GameObjects + Unity Transport + Unity Relay + Unity Lobby
**Target Platforms:** macOS + Windows
**Purpose:** Define the authoritative networking rules for all multiplayer gameplay systems.

---

## 1. Purpose

This document defines the networking authority model for the MVP version of **Wand Wars: Potion Panic**.

The purpose of this document is to:

* clarify how multiplayer authority works;
* define which system owns which gameplay state;
* prevent inconsistent state between clients;
* prevent AI tools from generating unsafe networking code;
* define when to use `ServerRpc`, `ClientRpc`, `NetworkVariable`, and `NetworkList`;
* define validation rules for player actions;
* define how Relay and Lobby should be understood in the architecture.

This document must be read together with:

```text
Docs/Technical_Architecture.md
```

---

## 2. Core Networking Decision

Wand Wars: Potion Panic uses:

```text
Unity Netcode for GameObjects
+
Unity Transport
+
Unity Relay
+
Unity Lobby
+
Unity Authentication
```

The game does **not** use a dedicated server.

However, in Netcode for GameObjects, one client instance still acts as the authoritative gameplay coordinator.

This means:

```text
No dedicated server
does not mean
no authority
```

For the MVP, the player who creates the room starts the Netcode host/client instance. That instance becomes the authoritative coordinator for gameplay state.

Unity Relay is only responsible for network transport routing and NAT traversal.

Unity Lobby is only responsible for room creation, room joining, lobby data, and pre-game player coordination.

Neither Relay nor Lobby owns gameplay simulation.

---

## 3. Simple Authority Rule

The entire MVP follows this rule:

```text
Client requests.
Authority validates.
Authority writes state.
Clients display state.
```

Clients are allowed to:

* read local input;
* show local UI;
* predict lightweight visual feedback when safe;
* send gameplay requests through `ServerRpc`.

Clients are not allowed to:

* directly modify health;
* directly complete QTE;
* directly add ingredients to cauldron;
* directly spawn gameplay-critical objects;
* directly declare Victory or Defeat;
* directly change level timer;
* directly damage other players;
* directly mutate authoritative game state.

---

## 4. Definitions

## 4.1 Client

A client is any connected player instance.

A client may be:

* the room creator;
* a joining player;
* the host/client authority;
* a normal remote client.

A client owns only its local input and local UI.

---

## 4.2 Authority

Authority is the Netcode host/client instance responsible for validating and writing final gameplay state.

For MVP, the authority is the player instance that created the room and started the session.

Authority owns:

* player session state;
* level timer;
* ingredient spawning;
* cauldron state;
* QTE result;
* health;
* enemy AI;
* trap state;
* Victory/Defeat state.

---

## 4.3 Relay

Unity Relay is a connection transport service.

Relay does:

* help players connect through the internet;
* avoid manual port forwarding;
* route packets between players.

Relay does not:

* simulate gameplay;
* validate player actions;
* store match state;
* run enemy AI;
* decide win/loss;
* replace the host/client authority.

---

## 4.4 Lobby

Unity Lobby is a room coordination service.

Lobby does:

* create room;
* join room by code;
* store selected level before the game starts;
* store Relay join code;
* store simple lobby metadata;
* keep room alive with heartbeat.

Lobby does not:

* run gameplay;
* store real-time player position;
* store cauldron state;
* store QTE results;
* store health;
* own Victory/Defeat.

---

## 5. Authority Table

| System                        | Authority Owner                  | Network Method                        |
| ----------------------------- | -------------------------------- | ------------------------------------- |
| Unity Services Initialization | Local Client                     | Local async service call              |
| Anonymous Authentication      | Local Client                     | Unity Authentication                  |
| Lobby Creation                | Room Creator                     | Unity Lobby API                       |
| Lobby Join                    | Joining Client                   | Unity Lobby API                       |
| Relay Allocation              | Room Creator                     | Unity Relay API                       |
| Relay Join                    | Joining Client                   | Unity Relay API                       |
| Network Session State         | Authority                        | `NetworkList`, `NetworkVariable`      |
| Player Color Assignment       | Authority                        | `NetworkVariable`, `NetworkList`      |
| Ready State                   | Authority validates request      | `ServerRpc` → `NetworkVariable`       |
| Level Selection               | Lobby creator before start       | Lobby Data + Network State            |
| Scene Loading                 | Authority                        | `NetworkSceneManager.LoadScene`       |
| Level Timer                   | Authority                        | `NetworkVariable<float>`              |
| Player Movement               | Owner input + NetworkTransform   | Owner input, `NetworkTransform`       |
| Player Health                 | Authority                        | `NetworkVariable<int>`                |
| Pickup Ingredient             | Authority validates request      | `ServerRpc`                           |
| Drop / Throw Ingredient       | Authority validates request      | `ServerRpc`                           |
| Recipe Reveal                 | Authority                        | `ServerRpc` → `NetworkVariable<bool>` |
| Ingredient Spawn              | Authority                        | `NetworkObject.Spawn()`               |
| Ingredient Despawn            | Authority                        | `NetworkObject.Despawn()`             |
| Cauldron Insert               | Authority                        | `ServerRpc` → `NetworkList`           |
| QTE Assignment                | Authority                        | `ClientRpc` or targeted message       |
| QTE Input Validation          | Authority                        | `ServerRpc`                           |
| Potion Explosion              | Authority triggers               | `ClientRpc` for VFX/SFX               |
| Enemy AI                      | Authority                        | `NetworkTransform`, `NetworkVariable` |
| Trap State                    | Authority                        | `NetworkVariable`, `ClientRpc`        |
| Spell Cooldowns               | Client UI + authority validation | Local UI + `ServerRpc`                |
| Spell Gameplay Effect         | Authority                        | `ServerRpc`, `NetworkObject.Spawn()`  |
| Spell VFX                     | Clients display                  | `ClientRpc`                           |
| Victory/Defeat                | Authority                        | `NetworkVariable<LevelState>`         |
| UI                            | Local Client                     | Read-only view of network state       |
| Save Progress                 | Local Client after victory       | PlayerPrefs                           |

---

## 6. Network Objects

## 6.1 Required NetworkObjects

The following prefabs must have `NetworkObject`:

```text
PF_Player
PF_NetworkManager
PF_Cauldron
PF_RecipeBook
PF_Ingredient_*
PF_Enemy_FlyingBook
PF_Enemy_Spider
PF_Trap_SpiderNest
PF_Trap_MovingStairs
PF_SpellProjectile_Stupefy
```

---

## 6.2 Objects That Should Not Be NetworkObjects

The following objects usually do not need `NetworkObject`:

```text
Static Tilemap
Static walls
Static props
HUD UI
Menu UI
Purely local cursor/highlight visuals
Purely local camera effects
Non-gameplay background decorations
```

---

## 6.3 NetworkObject Rules

All gameplay-critical shared objects must be spawned, despawned, or modified by authority.

Clients must not locally create gameplay-critical NetworkObjects unless explicitly allowed by Netcode ownership rules and validated by authority.

---

## 7. NetworkVariables

Use `NetworkVariable` for shared state that:

* has one current value;
* needs to be read by all clients;
* changes over time;
* must be synchronized.

Examples:

```text
PlayerHealth.hearts
PlayerInventory.heldItemReference
RecipeBook.isRecipeRevealed
LevelManager.timer
LevelManager.levelState
QTEManager.qteState
Trap.currentState
Enemy.currentState
```

---

## 7.1 NetworkVariable Rules

Rules:

1. Only authority writes gameplay-critical NetworkVariables.
2. Clients may read NetworkVariables.
3. Clients must not assume that local UI state is authoritative.
4. NetworkVariable changes should trigger UI updates through callbacks.
5. Do not use NetworkVariable for static config values that already exist in ScriptableObjects.
6. Do not use NetworkVariable for large lists unless a `NetworkList` is more appropriate.

---

## 8. NetworkLists

Use `NetworkList` for shared dynamic collections.

Examples:

```text
Connected player session list
Inserted cauldron ingredients
Submitted QTE results
Active level objectives
```

---

## 8.1 Recommended NetworkLists

```csharp
NetworkList<PlayerSessionData> Players;
NetworkList<IngredientType> InsertedIngredients;
NetworkList<QteSubmissionData> QteSubmissions;
```

---

## 8.2 NetworkList Rules

Rules:

1. Only authority modifies NetworkLists.
2. Clients subscribe to list change events.
3. UI reads NetworkLists but does not own them.
4. Do not store unnecessary heavy data in NetworkLists.
5. Store IDs, enum values, and references instead of full objects.

---

## 9. ServerRpc Usage

Use `ServerRpc` when a client wants to request a gameplay action.

Examples:

```text
SetReadyServerRpc()
InteractServerRpc()
PickupIngredientServerRpc()
ThrowHeldItemServerRpc()
InsertIngredientServerRpc()
CastSpellServerRpc()
SubmitQteInputServerRpc()
RequestRetryServerRpc()
```

---

## 9.1 ServerRpc Validation Rules

Every gameplay `ServerRpc` must validate:

```text
Is the sender connected?
Does the sender own the player object?
Is the player alive?
Is the level in the correct state?
Is the target object valid?
Is the player close enough?
Is the action allowed right now?
Is cooldown available?
Is the object already used by someone else?
```

Never trust client-provided values without validation.

---

## 9.2 ServerRpc Example Contract

Example: pickup ingredient.

```text
Client says:
"I want to pick up this ingredient."

Authority checks:
- player exists;
- player is alive;
- player is not already holding an item;
- ingredient exists;
- ingredient is not already held;
- distance is valid;
- level state is Playing.

If valid:
- update inventory state;
- attach ingredient;
- disable ingredient world collider;
- notify clients through NetworkVariables or ClientRpc.

If invalid:
- ignore request or send error feedback.
```

---

## 10. ClientRpc Usage

Use `ClientRpc` for notifying clients about events or visual effects.

Examples:

```text
ShowSpellVfxClientRpc()
PlayExplosionClientRpc()
ShowWrongIngredientFeedbackClientRpc()
ShowQteOverlayClientRpc()
ShowResultModalClientRpc()
PlayDamageFeedbackClientRpc()
```

---

## 10.1 ClientRpc Rules

Rules:

1. Use ClientRpc for visual/audio feedback.
2. Use ClientRpc for UI notifications.
3. Do not use ClientRpc as the only source of critical gameplay state.
4. Critical gameplay state must be stored in authoritative variables or systems.
5. If a client misses a ClientRpc, the game should still recover from NetworkVariable state.

---

## 11. Ownership Model

## 11.1 Player Ownership

Each player owns their own player object.

Owner client can:

* read local input;
* move local player;
* request interactions;
* request spell casts;
* submit QTE input;
* update local UI.

Owner client cannot:

* directly change health;
* directly change cauldron;
* directly reveal recipe for all;
* directly spawn ingredients;
* directly damage enemies;
* directly declare Victory/Defeat.

---

## 11.2 Ingredient Ownership

Ingredients are gameplay objects.

For MVP, ingredients should be authority-owned.

Players can request pickup or throw through ServerRpc.

Recommended model:

```text
Authority owns ingredient object.
Player requests interaction.
Authority attaches or detaches ingredient.
All clients display the result.
```

Do not transfer ownership unless there is a clear reason.

---

## 11.3 Enemy Ownership

Enemies are authority-owned.

Enemy AI must run only on authority.

Clients display enemy movement and animation.

---

## 11.4 Trap Ownership

Traps are authority-owned.

Trap timing, activation, cooldown, and effects are authoritative.

Clients display warning, VFX, and animation.

---

## 12. Player Movement Model

For MVP, use:

```text
Owner client input
+
NetworkTransform synchronization
```

The owner client reads WASD input and moves the local `Rigidbody2D`.

`NetworkTransform` synchronizes position to remote clients.

---

## 12.1 Movement Rules

Rules:

1. Only owner client reads movement input.
2. Remote clients do not process movement input for other players.
3. Movement is disabled during QTE, Victory, Defeat, and death.
4. Movement speed comes from PlayerConfig.
5. Physics rotation is frozen.
6. Movement should be smooth enough for co-op gameplay.
7. Server-authoritative movement is not required for MVP unless cheating or desync becomes a major problem.

---

## 12.2 Movement Risks

This model is simple and fast for MVP but has risks:

```text
Client-side movement trust
Possible minor position disagreement
Possible cheating if public release
```

These risks are acceptable for MVP because the game is cooperative and friend-based.

---

## 13. Interaction Authority

All interaction results are authoritative.

The client may locally detect the nearest interactable object for UI highlight, but the final interaction must be validated by authority.

---

## 13.1 Interaction Flow

```text
Owner client presses E
↓
Local PlayerInteractor finds candidate target
↓
Client sends InteractServerRpc(targetReference)
↓
Authority validates target and player state
↓
Authority executes interaction
↓
NetworkVariables / NetworkObjects update clients
```

---

## 13.2 Interaction Validation

Authority must validate:

```text
Player exists
Player is alive
Player is not in QTE
Player is not in result modal
Target exists
Target is interactable
Distance is within interactionRadius
Line of sight is valid, if required
Target is not already consumed
Target is not already held by someone else
```

---

## 14. Pickup / Drop / Throw Authority

Pickup, drop, and throw must be authority-validated.

---

## 14.1 Pickup Flow

```text
Client requests pickup
↓
Authority checks inventory is empty
↓
Authority checks ingredient exists
↓
Authority checks ingredient is not already held
↓
Authority checks distance
↓
Authority sets held item
↓
Authority disables ingredient world collider
↓
Authority attaches ingredient to HeldItemPoint
↓
All clients update visual state
```

---

## 14.2 Throw Flow

```text
Client requests throw
↓
Authority checks player holds item
↓
Authority detaches item
↓
Authority enables collider
↓
Authority applies velocity / impulse
↓
All clients see thrown item
```

---

## 14.3 Pickup Rules

Rules:

1. Player can hold only one item in MVP.
2. Held item must be visible to all players.
3. Held item icon must be synchronized.
4. Ingredient cannot be picked up by two players at the same time.
5. Dropped item must return to world interaction state.
6. Thrown item must not duplicate.

---

## 15. Recipe Authority

Recipe reveal is authoritative.

---

## 15.1 Recipe Reveal Flow

```text
Player interacts with RecipeBook
↓
Authority validates interaction
↓
Authority sets isRecipeRevealed = true
↓
Recipe UI appears for all clients
```

---

## 15.2 Recipe Rules

Rules:

1. Recipe is the same for all clients.
2. Recipe reveal happens once.
3. Repeated interaction does not reset the recipe.
4. Recipe UI reads shared recipe state.
5. Recipe data comes from RecipeConfig.

---

## 16. Cauldron Authority

Cauldron is fully authoritative.

Clients cannot directly add ingredients to the cauldron.

---

## 16.1 Cauldron Insert Flow

```text
Player holds ingredient
↓
Player presses E near Cauldron
↓
Client sends request
↓
Authority validates:
- player is alive
- player holds ingredient
- cauldron exists
- player is close enough
- level state is Playing
- ingredient has not already been inserted
↓
Authority checks recipe
↓
If ingredient is valid:
    despawn ingredient
    clear player held item
    add IngredientType to InsertedIngredients NetworkList
    update cauldron counter
If ingredient is invalid:
    reject and show feedback
```

---

## 16.2 Cauldron Rules

Rules:

1. Only authority modifies inserted ingredients.
2. Correct ingredients increase counter.
3. Wrong ingredients do not increase counter.
4. Inserted ingredient despawns.
5. Required count for MVP is 4.
6. When counter reaches 4/4, authority starts QTE.
7. After failed QTE, cauldron resets if players are still alive.

---

## 17. QTE Authority

QTE is fully authoritative.

The client only submits input.

The authority decides whether the QTE succeeds or fails.

---

## 17.1 QTE Start Flow

```text
Cauldron reaches 4/4
↓
Authority starts QTE
↓
Authority assigns one button per active player
↓
Authority sets LevelState = QTE
↓
All players stop moving
↓
Each client receives own QTE prompt
```

---

## 17.2 QTE Input Flow

```text
Client presses assigned QTE key
↓
Client sends SubmitQteInputServerRpc(button)
↓
Authority validates:
- player is part of QTE
- QTE is active
- input is within time window
- player has not already submitted
- submitted button matches assigned button
↓
Authority records result
```

---

## 17.3 QTE Success Rules

QTE succeeds only if:

```text
All active players submit correct input
before timeout
```

---

## 17.4 QTE Failure Rules

QTE fails if:

```text
Any player submits wrong input
Any player does not submit before timeout
Any required player disconnects during QTE
QTEManager receives invalid state
```

---

## 17.5 QTE Output

If QTE succeeds:

```text
LevelState = Victory
Show Victory modal
Save progress locally
```

If QTE fails:

```text
Start PotionExplosion
Damage players
Reset cauldron if players remain alive
Defeat if any player reaches 0 hearts
```

---

## 18. Health Authority

Health is fully authoritative.

Clients must not directly modify hearts.

---

## 18.1 Damage Flow

```text
Enemy / Trap / Explosion hits player
↓
Authority validates hit
↓
Authority subtracts hearts
↓
PlayerHealth NetworkVariable updates
↓
HUD updates on all clients
↓
If hearts <= 0:
    LevelManager triggers Defeat
```

---

## 18.2 Health Rules

Rules:

1. Default hearts: 5.
2. Damage amount for most MVP hazards: 1 heart.
3. If any player reaches 0 hearts, the level fails.
4. Health UI is read-only.
5. Damage feedback may use ClientRpc.
6. Actual heart count must use NetworkVariable.

---

## 19. Enemy Authority

Enemy AI runs only on authority.

Clients display enemy position, animation, and visual state.

---

## 19.1 FlyingBook Authority

Authority owns:

```text
Current state
Target player
Patrol route
Aggro logic
Collision damage
Stun state
Reflect state
```

Clients display:

```text
Movement
Animation
Hit VFX
Stun VFX
```

---

## 19.2 Spider Authority

Authority owns:

```text
Hidden / visible state
Wander behavior
Chase behavior
Slow effect
Damage cooldown
Stun state
Leviosa slow state
```

Clients display:

```text
Movement
Animation
Lumos reveal feedback
Slow feedback
```

---

## 19.3 Enemy Rules

Rules:

1. Enemy AI must not run on every client independently.
2. Enemy collision damage must be authority-validated.
3. Stun and slow states must be synchronized.
4. Enemy count scales with player count.
5. Enemy movement uses NetworkTransform or authoritative position sync.

---

## 20. Trap Authority

Trap behavior is authoritative.

---

## 20.1 SpiderNest Authority

Authority owns:

```text
Idle state
Warning state
Explosion timing
Cooldown
Slow effect
Knockback effect
Optional spider spawn
```

Clients display:

```text
Warning pulse
Explosion cloud
SFX
Animation
```

---

## 20.2 MovingStairs Authority

Authority owns:

```text
Current direction
Phase timer
Direction changes
Movement influence
```

Clients display:

```text
Direction arrows
Stair movement animation
Player displacement
```

---

## 20.3 Trap Rules

Rules:

1. Trap activation is authoritative.
2. Trap cooldown is authoritative.
3. Trap damage and slow are authoritative.
4. Visual effects can be ClientRpc.
5. All clients must see the same trap phase.

---

## 21. Spell Authority

Spell casting uses mixed authority.

The client owns input and local UI cooldown feedback.

The authority validates gameplay effects.

---

## 21.1 Spell Cast Flow

```text
Owner client presses spell key
↓
Client checks local cooldown for responsiveness
↓
Client sends CastSpellServerRpc(spellType, aimDirection)
↓
Authority validates:
- player is alive
- LevelState is Playing
- spell exists
- cooldown is available
- target or aim is valid
↓
Authority applies gameplay effect
↓
Clients receive VFX/SFX
```

---

## 21.2 Lumos

Authority validates cast.

Effect:

```text
Reveal hidden spiders
Reveal dark zones
Show light around player
```

Network model:

```text
Gameplay reveal state: authoritative
Light VFX: ClientRpc or NetworkObject visual
```

---

## 21.3 Protego

Authority validates cast.

Effect:

```text
Create shield
Block one hit
Reflect or block FlyingBook
```

Network model:

```text
Shield active state: authoritative
Shield VFX: ClientRpc or NetworkObject visual
```

---

## 21.4 Stupefy

Authority validates cast.

Effect:

```text
Spawn projectile
Hit enemy
Apply stun
```

Network model:

```text
Projectile: NetworkObject
Hit validation: authority
Stun state: authoritative
VFX: ClientRpc
```

---

## 21.5 Leviosa

Authority validates cast.

Effect:

```text
Lift or pull ingredient
Slow spider
Prevent object from passing through walls
```

Network model:

```text
Affected object state: authoritative
Movement/path validation: authority
VFX: ClientRpc
```

---

## 21.6 Spell Rules

Rules:

1. Spells are blocked during QTE.
2. Spells are blocked during Victory and Defeat.
3. Spells are blocked when player is dead.
4. Cooldown must be enforced by authority.
5. Local cooldown UI may update immediately.
6. Gameplay effects must not rely only on local client logic.

---

## 22. Timer Authority

The level timer is authoritative.

---

## 22.1 Timer Rules

Rules:

1. Timer starts when LevelState becomes Playing.
2. Timer is written by authority.
3. Clients read timer from NetworkVariable.
4. If timer reaches 0, authority triggers Defeat.
5. Timer pauses or stops during Victory/Defeat.
6. Timer behavior during QTE must be explicitly chosen.

Recommended MVP behavior:

```text
Timer stops during QTE.
QTE has its own 5-second countdown.
```

---

## 23. Victory / Defeat Authority

Only authority can set final result state.

---

## 23.1 Victory Conditions

Victory occurs when:

```text
Cauldron has 4/4 correct ingredients
QTE starts
All active players submit correct QTE input
before timeout
```

---

## 23.2 Defeat Conditions

Defeat occurs when:

```text
Any player reaches 0 hearts
Level timer reaches 0
Required player disconnects during critical gameplay
Authority decides session cannot continue
```

---

## 23.3 Result Rules

Rules:

1. Clients cannot declare victory.
2. Clients cannot declare defeat.
3. Result modal appears after LevelState changes.
4. Progress saves only after Victory.
5. Defeat does not save completed level.

---

## 24. Disconnect Handling

Disconnects must be handled gracefully.

---

## 24.1 Lobby Disconnect

If a player disconnects in LobbyScene:

```text
Remove player from player list
Update ready state
Keep lobby open if creator remains
Disable Start Game if player count < 2
```

If the room creator exits before start:

```text
Delete lobby
Disconnect clients
Return clients to MainMenuScene
Show readable message
```

---

## 24.2 Gameplay Disconnect

MVP recommended behavior:

```text
If any player disconnects during gameplay:
    show session interrupted message
    return remaining players to lobby or menu
```

Alternative later behavior:

```text
Allow remaining players to continue if at least 2 players remain
```

For MVP, prefer simple behavior.

---

## 24.3 QTE Disconnect

If a player disconnects during QTE:

```text
Treat as QTE failure
or
Treat as session interruption
```

Recommended MVP behavior:

```text
Session interruption → return to menu
```

This is simpler and less error-prone.

---

## 25. Reconnect Policy

Reconnect is out of scope for MVP.

If a player disconnects:

```text
They must rejoin from menu using a new or existing room code if possible.
```

Do not implement automatic reconnect in MVP.

---

## 26. Anti-Cheat Policy

Anti-cheat is out of scope for MVP.

The game is cooperative and intended for friends.

However, authority validation is still required to prevent accidental desync and broken state.

Do not trust clients for:

```text
Health
Cauldron progress
QTE success
Ingredient insertion
Enemy damage
Victory/Defeat
```

---

## 27. Latency Policy

The MVP should prioritize simplicity over complex prediction.

Allowed:

```text
Owner-side movement
Immediate local UI feedback
Local highlight selection
Local cooldown display
```

Authority required:

```text
Pickup result
Cauldron insertion
QTE result
Health changes
Victory/Defeat
Enemy hits
Trap effects
```

Do not implement advanced rollback or prediction in MVP.

---

## 28. Network Bandwidth Guidelines

The game should keep network traffic low.

Rules:

1. Avoid syncing large data structures.
2. Sync IDs and enum values, not full objects.
3. Use ScriptableObjects for static data.
4. Use NetworkVariables for small state.
5. Use ClientRpc for one-time events.
6. Avoid sending input every frame through RPC.
7. Avoid spawning/despawning too many objects per second.
8. Keep enemy count modest for MVP.
9. Reduce NetworkTransform sync rate if needed.

---

## 29. Local UI vs Network State

UI is local.

Gameplay state is networked.

UI may show:

```text
Buttons
Panels
Cooldown visuals
Local prompts
Highlights
Error messages
```

UI must read:

```text
Player health
Held item
Recipe reveal
Cauldron counter
Timer
Level state
QTE assignment
Lobby player list
Ready states
```

UI must not own:

```text
Health
Cauldron state
Recipe state
QTE result
Victory/Defeat
Enemy state
Trap state
```

---

## 30. Error Handling Authority

Network errors must be shown clearly.

Common errors:

```text
Authentication failed
Lobby create failed
Lobby join failed
Lobby full
Wrong lobby code
Relay allocation failed
Relay join failed
Network unavailable
Player disconnected
Session ended
Host authority left
```

UI should show readable messages.

Do not expose raw exception text to players unless in debug mode.

---

## 31. Development Debug Rules

Debug tools may call authority methods, but they must respect network ownership.

Debug actions:

```text
Reveal Recipe
Spawn Ingredient
Fill Cauldron
Force QTE
Force Victory
Force Defeat
Damage Player
Toggle Enemy AI
Reset Progress
```

Rules:

1. Debug buttons should be visible only in Development Build or Editor.
2. Debug actions should run on authority.
3. Debug actions should not corrupt network state.
4. Debug actions must be disabled in normal release builds.

---

## 32. AI Implementation Rules

When asking Gemini, ChatGPT, Cursor, Continue, or any AI agent to implement networked gameplay, include this instruction:

```text
Read Docs/Technical_Architecture.md and Docs/Networking_Authority_Model.md first.

Use Netcode for GameObjects.

Do not assume Relay is a gameplay server.

Do not create a dedicated server.

Use the host/client instance as authoritative gameplay coordinator.

Clients may request gameplay actions through ServerRpc.

Authority validates gameplay actions and writes final state.

Use NetworkVariable or NetworkList for game-critical shared state.

Use ClientRpc only for visual feedback, UI prompts, and non-authoritative events.

Do not let UI own gameplay state.

Do not rewrite completed networking setup.

Do not rename scenes or existing folders.
```

---

## 33. Example AI Prompt

Use this prompt before implementing a networked feature:

```text
Read Docs/Technical_Architecture.md and Docs/Networking_Authority_Model.md first.

Implement the Cauldron insertion flow.

Requirements:
- Cauldron is a NetworkBehaviour and IInteractable.
- Client presses E near Cauldron while holding Ingredient.
- Client sends interaction request.
- Authority validates player state, distance, held item, level state, and recipe.
- Correct ingredient despawns and is added to NetworkList<IngredientType>.
- Wrong ingredient is rejected and shows feedback.
- Counter updates for all clients.
- When counter reaches 4/4, QTEManager starts QTE.
- UI must read state, not own state.
- Do not modify NetworkManager.
- Do not rename scenes.
- Use namespace WandWars.
```

---

## 34. Authority Definition of Done

The networking authority model is correctly implemented when:

* gameplay-critical state is not owned by UI;
* clients do not directly modify health;
* clients do not directly modify cauldron progress;
* clients do not directly declare QTE success;
* clients do not directly declare Victory or Defeat;
* enemies and traps run on authority;
* ingredient pickup/drop is validated;
* recipe reveal is synchronized;
* QTE result is authority-validated;
* health is synchronized;
* timer is synchronized;
* disconnects do not crash the game;
* two players can complete Level_01 in a macOS build;
* all clients see the same result state.

---

## 35. Final Rule

The networking model must remain simple.

Prefer:

```text
Simple ServerRpc validation
Small NetworkVariables
Small NetworkLists
Authority-owned gameplay objects
Client-owned input
Read-only UI views
Clear error states
Manual multiplayer QA
```

Avoid:

```text
Client-owned gameplay state
UI-owned gameplay state
Unvalidated RPCs
Duplicated NetworkObjects
Independent enemy AI on each client
Relay-as-server assumptions
Dedicated server assumptions
Complex prediction systems
Rollback networking
Automatic reconnect
Premature anti-cheat
```

The MVP networking goal is:

```text
Two players can create a room, join by code, load Level_01_Library, move, pick up ingredients, insert them into the cauldron, complete QTE, and see the same Victory or Defeat result on all clients.
```
