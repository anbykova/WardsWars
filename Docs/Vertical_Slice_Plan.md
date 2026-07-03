# Vertical Slice Plan — Wand Wars: Potion Panic

**Document Version:** 1.0
**Project:** Wand Wars: Potion Panic
**Engine:** Unity 2022 LTS
**Architecture:** 2D Online Co-op / Netcode for GameObjects / Relay + Lobby
**Target Platforms:** macOS-first development, Windows + macOS builds
**Purpose:** Define the smallest playable version of the game that proves the core multiplayer loop before expanding content.

---

## 1. Purpose

This document defines the first playable vertical slice for **Wand Wars: Potion Panic**.

The goal of the vertical slice is to prove that the core game works before adding all levels, all spells, enemies, traps, polish, final art, and final audio.

The vertical slice must answer one question:

```text
Can two players create a room, join by code, enter a level, collect ingredients, brew a potion, complete QTE, and reach Victory or Defeat in a macOS build without developer intervention?
```

This document must be used together with:

```text
Docs/Technical_Architecture.md
Docs/Networking_Authority_Model.md
Docs/Data_Model_And_Config_Spec.md
Docs/Interaction_Rules_Matrix.md
```

---

## 2. Core Principle

Do not build the full MVP at once.

Build the smallest complete multiplayer loop first.

The first vertical slice should include only what is required to prove the full loop:

```text
Boot
↓
Authentication
↓
Create / Join Room
↓
Lobby
↓
Ready
↓
Load Level_01_Library
↓
Move
↓
Reveal Recipe
↓
Pick Up Ingredients
↓
Insert Into Cauldron
↓
QTE
↓
Victory or Defeat
↓
Return to Menu
```

Anything that does not directly support this loop should be delayed.

---

## 3. Vertical Slice Target

## 3.1 Version Name

```text
Vertical Slice 0.1
```

## 3.2 Main Goal

Create a playable two-player online co-op build on macOS using Unity Relay and Lobby.

## 3.3 Main Test Scenario

```text
Player A creates a room.
Player B joins by code.
Both players ready up.
The game loads Level_01_Library.
Players find the recipe book.
Recipe appears for both players.
Players collect four ingredients.
Players insert ingredients into the cauldron.
QTE starts.
Both players press correct buttons.
Victory modal appears for both players.
```

---

## 4. What Is Included

Vertical Slice 0.1 includes:

```text
2 players
BootScene
MainMenuScene
LobbyScene
Level_01_Library
Unity Authentication
Unity Relay
Unity Lobby
NetworkManager
NetworkSessionState
Player prefab
WASD movement
Basic interaction system
Ingredient pickup
Ingredient throw
RecipeBook
Recipe reveal
4 required ingredients
Cauldron 0/4 counter
QTE
Player hearts
Basic explosion on failed QTE
Victory modal
Defeat modal
Return to menu
Basic HUD
Placeholder art
Placeholder audio
macOS .app test
```

---

## 5. What Is Excluded

Vertical Slice 0.1 does not include:

```text
Level_02_Dungeon
Level_03_Stairs
All 4 final spells
FlyingBook final AI
Spider final AI
SpiderNest trap
MovingStairs trap
Full difficulty scaling
Final pixel art
Final animations
Final audio
Full VFX polish
Tutorial
Pause
Gamepad support
Random matchmaking
Dedicated server
Reconnect
Steam integration
Windows final smoke test
```

These features belong to later MVP phases.

---

## 6. Why The Slice Is Small

The project has many systems:

```text
Networking
Movement
Interaction
Inventory
Recipe
Cauldron
QTE
Health
Spells
Enemies
Traps
Levels
UI
Save
Build
QA
```

Trying to implement all of them at once is risky.

A small vertical slice reduces risk by proving:

* Relay and Lobby work in real builds;
* NetworkObjects synchronize correctly;
* players can interact with shared objects;
* cauldron state is identical on all clients;
* QTE can be validated by authority;
* Victory and Defeat are synchronized;
* macOS build works outside Unity Editor.

---

## 7. Success Criteria

Vertical Slice 0.1 is successful when:

```text
[ ] Two players can connect through Lobby + Relay.
[ ] Both players appear in LobbyScene.
[ ] Both players can mark Ready.
[ ] Level_01_Library loads for both players.
[ ] Both players spawn in the level.
[ ] Each player controls only their own character.
[ ] Movement is visible to the other player.
[ ] RecipeBook can be interacted with.
[ ] Recipe reveal appears for both players.
[ ] Ingredients spawn on the map.
[ ] Ingredients can be picked up.
[ ] Held ingredients are visible to both players.
[ ] Ingredients can be thrown.
[ ] Correct ingredients can be inserted into Cauldron.
[ ] Cauldron counter updates identically for both players.
[ ] QTE starts after 4/4 ingredients.
[ ] Each player sees their own QTE prompt.
[ ] Correct QTE input from both players triggers Victory.
[ ] Wrong QTE input or timeout triggers Explosion.
[ ] Explosion removes hearts.
[ ] 0 hearts triggers Defeat.
[ ] Result modal appears for both players.
[ ] Return to Main Menu works.
[ ] The same flow works in Unity Editor + macOS .app build.
```

---

## 8. Vertical Slice Scope Table

| Area        | Included In Slice                 | Notes                                    |
| ----------- | --------------------------------- | ---------------------------------------- |
| Players     | 2 players only                    | 3–4 player support can be verified later |
| Networking  | Relay + Lobby                     | Must work in macOS build                 |
| Level       | Level_01_Library only             | Placeholder layout allowed               |
| Art         | Placeholder pixel art             | Final art not required                   |
| Movement    | WASD                              | Basic animation optional                 |
| Interaction | E contextual interaction          | Ingredient, RecipeBook, Cauldron         |
| Throw       | G throw                           | Basic physics allowed                    |
| Recipe      | One recipe                        | 4 ingredients                            |
| Cauldron    | 0/4 counter                       | Network-synchronized                     |
| QTE         | One button per player             | Up/Down/Left/Right                       |
| Health      | 5 hearts                          | Basic HUD                                |
| Enemies     | Excluded or dummy hazard          | Add after core loop works                |
| Traps       | Excluded                          | Add after core loop works                |
| Spells      | Excluded or one placeholder spell | Add after core loop works                |
| UI          | Basic functional UI               | Polish later                             |
| Audio       | Placeholder                       | Polish later                             |
| Build       | macOS Development Build           | Required                                 |

---

## 9. Recommended Development Phases

Vertical Slice 0.1 should be implemented in small phases.

---

## 9.1 Phase VS-01 — Confirm Existing Foundation

### Goal

Confirm that completed Project Setup and Networking tasks still work.

### Tasks

```text
[ ] Open project on macOS.
[ ] Confirm Unity 2022 LTS version.
[ ] Confirm scenes exist in Build Settings.
[ ] Confirm NetworkManager prefab exists.
[ ] Confirm Unity Authentication works.
[ ] Confirm Relay allocation works.
[ ] Confirm Lobby create/join works.
[ ] Confirm NetworkSessionState works or is ready for integration.
[ ] Confirm no compile errors.
```

### Exit Criteria

```text
[ ] Project opens without compile errors.
[ ] Create Relay works.
[ ] Join Relay works.
[ ] Create Lobby works.
[ ] Join Lobby by code works.
[ ] At least two clients can connect in test environment.
```

---

## 9.2 Phase VS-02 — Player Spawn And Movement

### Goal

Two players spawn and move in the same scene.

### Required Systems

```text
PF_Player
PlayerController
PlayerInput
NetworkTransform
PlayerHealth
PlayerInventory placeholder
```

### Tasks

```text
[ ] Create or verify Player prefab.
[ ] Add NetworkObject.
[ ] Add Rigidbody2D.
[ ] Add Collider2D.
[ ] Add NetworkTransform.
[ ] Add PlayerInput.
[ ] Add PlayerController.
[ ] Add PlayerHealth.
[ ] Add PlayerInventory placeholder.
[ ] Ensure only owner reads input.
[ ] Ensure remote player movement is visible.
[ ] Add simple color assignment visual.
```

### Exit Criteria

```text
[ ] Player A controls only Player A.
[ ] Player B controls only Player B.
[ ] Player A sees Player B move.
[ ] Player B sees Player A move.
[ ] Player movement does not break after scene load.
```

---

## 9.3 Phase VS-03 — Basic Level_01 Layout

### Goal

Create a minimal playable Level_01_Library layout.

### Layout Requirements

```text
Central cauldron area
RecipeBook location
4–6 ingredient spawn points
2 player spawn points
Simple walls/obstacles
Enough space for movement
No enemies required yet
No traps required yet
```

### Tasks

```text
[ ] Create placeholder Tilemap.
[ ] Add player spawn positions.
[ ] Add Cauldron placeholder.
[ ] Add RecipeBook placeholder.
[ ] Add ingredient spawn points.
[ ] Add camera setup.
[ ] Add basic colliders.
[ ] Verify players cannot leave map.
```

### Exit Criteria

```text
[ ] Level_01_Library loads.
[ ] Two players spawn in valid positions.
[ ] Players can move around the level.
[ ] Camera shows playable area clearly.
[ ] Placeholder objects are easy to find.
```

---

## 9.4 Phase VS-04 — Interaction Foundation

### Goal

Implement contextual `E` interaction with local highlight and authority validation.

### Required Systems

```text
IInteractable
PlayerInteractor
InteractionCandidate
InteractionResult
Basic highlight
InteractServerRpc
```

### Tasks

```text
[ ] Create IInteractable interface.
[ ] Create PlayerInteractor.
[ ] Scan nearby interactables using Physics2D.OverlapCircleAll.
[ ] Read interaction radius from PlayerConfig.
[ ] Select nearest/highest priority interactable.
[ ] Show highlight on selected target.
[ ] Press E sends InteractServerRpc.
[ ] Authority validates distance and player state.
[ ] Log interaction result for debugging.
```

### Exit Criteria

```text
[ ] Nearby interactable is highlighted.
[ ] E sends interaction request.
[ ] Server validates interaction.
[ ] Interaction is blocked during invalid states.
[ ] Two-player test does not duplicate interaction results.
```

---

## 9.5 Phase VS-05 — Ingredient Pickup And Throw

### Goal

Players can pick up, carry, and throw ingredients.

### Required Systems

```text
IngredientNetworkObject
IngredientConfig
IngredientDatabase
PlayerInventory
HeldItemPoint
IngredientIconAnchor
ThrowServerRpc
```

### Tasks

```text
[ ] Create IngredientType enum if not already created.
[ ] Create IngredientConfig assets for Level_01 ingredients.
[ ] Create IngredientDatabase.
[ ] Create PF_Ingredient placeholder prefab.
[ ] Add NetworkObject to ingredient prefab.
[ ] Add IngredientNetworkObject.
[ ] Implement pickup through interaction.
[ ] Attach ingredient to HeldItemPoint.
[ ] Show ingredient icon above player.
[ ] Implement G throw.
[ ] Re-enable world collider after throw.
```

### Exit Criteria

```text
[ ] Player can pick up ingredient with E.
[ ] Player cannot pick up second ingredient.
[ ] Held ingredient appears for both players.
[ ] Ingredient icon appears above correct player.
[ ] Player can throw ingredient with G.
[ ] Thrown ingredient can be picked up again.
[ ] Same ingredient cannot be duplicated by two players.
```

---

## 9.6 Phase VS-06 — RecipeBook And Recipe Reveal

### Goal

Players can reveal recipe and see it on both clients.

### Required Systems

```text
RecipeConfig
RecipeBook
Recipe UI placeholder
NetworkVariable<bool> isRecipeRevealed
```

### Tasks

```text
[ ] Create RecipeConfig for Level_01.
[ ] Assign 4 required ingredients.
[ ] Create PF_RecipeBook.
[ ] Add NetworkObject.
[ ] Implement IInteractable on RecipeBook.
[ ] Add isRecipeRevealed network state.
[ ] Show recipe panel for all players after reveal.
[ ] Prevent duplicate reveal bugs.
```

### Exit Criteria

```text
[ ] RecipeBook is visible in Level_01.
[ ] Player can press E near RecipeBook.
[ ] Recipe reveal happens once.
[ ] Recipe UI appears for both players.
[ ] Recipe shows 4 required ingredients.
[ ] Recipe stays consistent for both clients.
```

---

## 9.7 Phase VS-07 — Cauldron 0/4 Loop

### Goal

Players can insert correct ingredients into Cauldron and advance counter from 0/4 to 4/4.

### Required Systems

```text
Cauldron
NetworkList<IngredientType> InsertedIngredients
RecipeConfig validation
Cauldron UI counter
```

### Tasks

```text
[ ] Create PF_Cauldron.
[ ] Add NetworkObject.
[ ] Implement IInteractable.
[ ] Add inserted ingredients NetworkList.
[ ] Validate recipe is revealed.
[ ] Validate player is holding ingredient.
[ ] Validate ingredient belongs to active recipe.
[ ] Reject wrong ingredients.
[ ] Reject duplicate ingredients.
[ ] Despawn correct inserted ingredient.
[ ] Clear player inventory after successful insert.
[ ] Update counter for all clients.
```

### Exit Criteria

```text
[ ] Player can add correct ingredient.
[ ] Counter changes from 0/4 to 1/4.
[ ] All clients see same counter.
[ ] Wrong ingredient does not increase counter.
[ ] Duplicate ingredient does not increase counter.
[ ] Correct inserted ingredient disappears from hand.
[ ] After 4/4 ingredients, QTE starts or debug log confirms QTE trigger.
```

---

## 9.8 Phase VS-08 — QTE

### Goal

QTE starts after 4/4 ingredients and resolves into Victory or Explosion.

### Required Systems

```text
QTEManager
AssignedQteData
QteSubmissionData
QTE overlay
SubmitQteInputServerRpc
LevelState.QTE
```

### Tasks

```text
[ ] Create QTEManager.
[ ] Start QTE when Cauldron reaches 4/4.
[ ] Assign one QTE button per active player.
[ ] Block movement during QTE.
[ ] Show local assigned QTE prompt.
[ ] Add 5-second QTE timer.
[ ] Submit input through ServerRpc.
[ ] Validate input on authority.
[ ] Detect all-correct success.
[ ] Detect wrong input.
[ ] Detect timeout.
```

### Exit Criteria

```text
[ ] QTE starts after cauldron reaches 4/4.
[ ] Each player sees own assigned button.
[ ] Movement is blocked during QTE.
[ ] Correct inputs from all players trigger Victory.
[ ] Wrong input triggers Explosion.
[ ] Timeout triggers Explosion.
[ ] QTE result is identical on both clients.
```

---

## 9.9 Phase VS-09 — Health, Explosion, Victory, Defeat

### Goal

The slice has real win and fail results.

### Required Systems

```text
PlayerHealth
PotionExplosion
LevelManager
ResultModal
DefeatReason
ResultType
```

### Tasks

```text
[ ] Add PlayerHealth with 5 hearts.
[ ] Add hearts to HUD.
[ ] Create PotionExplosion.
[ ] Trigger explosion on QTE failure.
[ ] Damage all living players by 1 heart.
[ ] Reset Cauldron if all players still alive.
[ ] Trigger Defeat if any player reaches 0 hearts.
[ ] Trigger Victory if QTE succeeds.
[ ] Show ResultModal for all clients.
[ ] Add Main Menu button.
```

### Exit Criteria

```text
[ ] Explosion is visible after failed QTE.
[ ] Hearts decrease after explosion.
[ ] HUD updates hearts for both players.
[ ] Victory modal appears after successful QTE.
[ ] Defeat modal appears after 0 hearts.
[ ] Main Menu button returns players to menu.
```

---

## 9.10 Phase VS-10 — macOS Build Validation

### Goal

Confirm the vertical slice works outside Unity Editor.

### Required Test Setup

Minimum:

```text
Unity Editor
+
macOS .app Development Build
```

Better:

```text
Two macOS .app builds
or
Two machines
```

### Tasks

```text
[ ] Create macOS Development Build.
[ ] Run one player in Editor.
[ ] Run one player in .app.
[ ] Create room from one instance.
[ ] Join room from second instance.
[ ] Complete full Level_01 loop.
[ ] Test failed QTE.
[ ] Test Victory.
[ ] Test Defeat.
[ ] Collect Player.log after issues.
```

### Exit Criteria

```text
[ ] Full loop works in Editor + .app.
[ ] No editor-only dependencies are required.
[ ] No crash on connect.
[ ] No crash on level load.
[ ] No crash on result modal.
[ ] Logs are readable.
```

---

## 10. Development Order Summary

Recommended order:

```text
VS-01 Confirm foundation
VS-02 Player spawn and movement
VS-03 Basic Level_01 layout
VS-04 Interaction foundation
VS-05 Ingredient pickup and throw
VS-06 RecipeBook and recipe reveal
VS-07 Cauldron 0/4 loop
VS-08 QTE
VS-09 Health, explosion, victory, defeat
VS-10 macOS build validation
```

Do not start enemies, traps, or all spells before VS-10 is complete.

---

## 11. Task Mapping To Backlog

This vertical slice maps to the larger backlog like this:

| Vertical Slice Phase | Related Backlog Area                  |
| -------------------- | ------------------------------------- |
| VS-01                | Project Setup / Networking Foundation |
| VS-02                | Movement & Interaction                |
| VS-03                | Levels                                |
| VS-04                | Movement & Interaction                |
| VS-05                | Movement & Interaction / Ingredients  |
| VS-06                | Cauldron & Potion Brewing             |
| VS-07                | Cauldron & Potion Brewing             |
| VS-08                | QTE                                   |
| VS-09                | UI & Result / Health                  |
| VS-10                | Testing & Release                     |

---

## 12. Feature Gating

Features must be gated to avoid scope creep.

## 12.1 Allowed In Vertical Slice 0.1

```text
Functional UI
Placeholder sprites
Placeholder VFX
Placeholder SFX
One level
One recipe
Two players
Basic QTE
Basic health
Basic result modal
```

## 12.2 Not Allowed Until Slice Works

```text
Final art pass
All 3 levels
All enemies
All traps
All 4 polished spells
Cosmetics
Progression
Tutorial
Pause
Steam
Advanced save system
Reconnect
Matchmaking
```

---

## 13. Placeholder Policy

Vertical Slice 0.1 should use placeholder assets.

Allowed placeholders:

```text
Colored squares
Simple pixel icons
Basic cauldron sprite
Simple recipe book sprite
Simple ingredient icons
Temporary UI panels
Temporary audio blips
Temporary VFX circles
```

Not required:

```text
Final character animations
Final environment tiles
Final spell VFX
Final enemy art
Final music
```

Rule:

```text
Gameplay first.
Polish later.
```

---

## 14. Minimal Art Requirements

Even with placeholders, the slice must remain readable.

Required visual clarity:

```text
Player A and Player B have different colors.
Cauldron is clearly visible.
RecipeBook is clearly visible.
Ingredients are visually distinct enough.
Held ingredient icon appears above player.
Cauldron counter is readable.
QTE prompt is large and clear.
Victory/Defeat modal is unmistakable.
```

---

## 15. Minimal UI Requirements

Vertical Slice 0.1 UI must include:

```text
Authentication/loading status
Create Room button
Join Room input
Lobby code display
Copy lobby code button
Player list
Ready state
Start Game button
Gameplay HUD
Timer placeholder
Hearts
Held ingredient icon
Recipe panel
Cauldron counter
QTE overlay
Victory modal
Defeat modal
Main Menu button
Error messages
```

UI does not need final styling.

---

## 16. Minimal Audio Requirements

Audio is optional for the first internal test but recommended.

Useful placeholder sounds:

```text
UI click
Pickup
Throw
Correct ingredient
Wrong ingredient
QTE start
QTE success
QTE fail
Explosion
Victory
Defeat
```

If audio is missing, gameplay must still work.

---

## 17. Minimal Networking Requirements

Vertical Slice 0.1 must prove:

```text
Lobby create works.
Lobby join by code works.
Relay connection works.
NetworkManager does not duplicate.
Player prefab spawns correctly.
NetworkSceneManager loads Level_01 for both players.
Player movement syncs.
Ingredient pickup/drop syncs.
Recipe reveal syncs.
Cauldron counter syncs.
QTE result syncs.
Result modal syncs.
```

---

## 18. Known Risks

## 18.1 Relay And Lobby Risk

Risk:

```text
Connection works in Editor but fails in .app.
```

Mitigation:

```text
Test Editor + macOS .app early.
Check macOS Firewall.
Show readable errors.
Log Relay/Lobby failures.
```

---

## 18.2 Interaction Desync Risk

Risk:

```text
One client thinks an ingredient is held while another sees it on the floor.
```

Mitigation:

```text
Authority validates pickup.
Ingredient state is networked.
Only authority changes held item.
Test two players picking same ingredient.
```

---

## 18.3 QTE Timing Risk

Risk:

```text
QTE timeout or inputs behave differently across clients.
```

Mitigation:

```text
Authority owns QTE timer.
Clients submit input only.
Authority decides success/failure.
Keep QTE duration generous at 5 seconds.
```

---

## 18.4 Scope Creep Risk

Risk:

```text
Development gets stuck adding spells, enemies, and final art before the core loop works.
```

Mitigation:

```text
Do not start enemies/traps/spell polish until VS-10 is completed.
Use placeholder art.
Track vertical slice checklist.
```

---

## 18.5 macOS Build Risk

Risk:

```text
The game works in Unity Editor but fails as .app.
```

Mitigation:

```text
Build early.
Test networking in .app.
Check Player.log:
~/Library/Logs/<CompanyName>/<ProductName>/Player.log
```

---

## 19. QA Checklist

## 19.1 Connection QA

```text
[ ] Player A can create room.
[ ] Lobby code is visible.
[ ] Lobby code can be copied.
[ ] Player B can join by code.
[ ] Wrong code shows readable error.
[ ] Lobby full state does not crash.
[ ] Disconnect in lobby is handled.
```

---

## 19.2 Lobby QA

```text
[ ] Player list shows both players.
[ ] Player colors are different.
[ ] Ready toggle syncs.
[ ] Start Game disabled with fewer than 2 players.
[ ] Start Game disabled if not all ready.
[ ] Start Game loads Level_01 for both players.
```

---

## 19.3 Gameplay QA

```text
[ ] Players spawn in correct positions.
[ ] Player A controls only Player A.
[ ] Player B controls only Player B.
[ ] Movement syncs.
[ ] RecipeBook interaction works.
[ ] Recipe appears for both players.
[ ] Ingredients spawn.
[ ] Pickup works.
[ ] Throw works.
[ ] Cauldron insertion works.
[ ] Cauldron counter syncs.
```

---

## 19.4 QTE QA

```text
[ ] QTE starts after 4/4 ingredients.
[ ] Movement is blocked during QTE.
[ ] Each player sees one assigned button.
[ ] Correct inputs from both players trigger Victory.
[ ] Wrong input triggers Explosion.
[ ] Timeout triggers Explosion.
[ ] QTE result is same for both clients.
```

---

## 19.5 Result QA

```text
[ ] Victory modal appears for both players.
[ ] Defeat modal appears for both players.
[ ] Hearts decrease after explosion.
[ ] 0 hearts triggers Defeat.
[ ] Main Menu button works.
[ ] No gameplay input works behind result modal.
```

---

## 19.6 macOS QA

```text
[ ] Build runs as .app.
[ ] Networking works in Editor + .app.
[ ] macOS Firewall does not silently block connection.
[ ] Cmd+Q exits without hanging.
[ ] Player.log is created.
[ ] UI is readable on Retina.
[ ] UI is readable on 16:10 MacBook screen.
```

---

## 20. Slice Completion Definition

Vertical Slice 0.1 is complete when:

```text
[ ] All VS-01 checks pass.
[ ] All VS-02 checks pass.
[ ] All VS-03 checks pass.
[ ] All VS-04 checks pass.
[ ] All VS-05 checks pass.
[ ] All VS-06 checks pass.
[ ] All VS-07 checks pass.
[ ] All VS-08 checks pass.
[ ] All VS-09 checks pass.
[ ] All VS-10 checks pass.
[ ] A full successful run is recorded.
[ ] A failed run is recorded.
[ ] Main critical bugs are fixed.
[ ] The next phase can safely add enemies, traps, spells, and levels.
```

---

## 21. What Comes After Vertical Slice 0.1

After the slice works, continue in this order:

```text
1. Add FlyingBook enemy to Level_01.
2. Add basic Protego or Stupefy.
3. Add Spider enemy.
4. Add SpiderNest trap.
5. Add Level_02_Dungeon.
6. Add MovingStairs.
7. Add Level_03_Stairs.
8. Add remaining spells.
9. Add difficulty scaling for 2/3/4 players.
10. Add art pass.
11. Add audio pass.
12. Add full QA.
13. Build Windows and macOS MVP.
```

---

## 22. AI Implementation Rules

When asking AI to implement vertical slice tasks, include this instruction:

```text
Read Docs/Technical_Architecture.md,
Docs/Networking_Authority_Model.md,
Docs/Data_Model_And_Config_Spec.md,
Docs/Interaction_Rules_Matrix.md,
and Docs/Vertical_Slice_Plan.md first.

Implement only the current vertical slice phase.

Do not add enemies, traps, final spells, extra levels, final art, or unrelated polish unless the current phase explicitly requires it.

Do not rewrite completed Project Setup or Networking work.

Do not rename scenes.

Do not modify NetworkManager unless the phase explicitly requires it.

Use Unity 2022 LTS.

Use Netcode for GameObjects.

Use ServerRpc validation for gameplay actions.

Use ScriptableObject configs for tunable values.

Return only required files.
```

---

## 23. Example AI Prompt

Use this prompt for the next implementation task:

```text
Read Docs/Technical_Architecture.md,
Docs/Networking_Authority_Model.md,
Docs/Data_Model_And_Config_Spec.md,
Docs/Interaction_Rules_Matrix.md,
and Docs/Vertical_Slice_Plan.md first.

Implement Phase VS-04: Interaction Foundation.

Requirements:
- Create IInteractable.
- Create PlayerInteractor.
- Owner client scans nearby interactables using Physics2D.OverlapCircleAll.
- Read interactionRadius from PlayerConfig.
- Select target using priority rules from Interaction_Rules_Matrix.md.
- Show highlight on selected target.
- Pressing E sends InteractServerRpc(NetworkObjectReference target).
- Authority validates player state, target state, distance, inventory, and LevelState.
- Support future Ingredient, RecipeBook, and Cauldron interactables.
- Do not implement enemies, traps, or spells.
- Do not modify NetworkManager.
- Do not rename existing scenes.
- Use namespace WandWars.
- Return only required C# files.
```

---

## 24. Final Rule

The vertical slice must stay small.

Prefer:

```text
One level
Two players
One recipe
Four ingredients
Basic cauldron
Basic QTE
Basic result modal
Placeholder assets
Fast macOS build tests
```

Avoid:

```text
All levels at once
All spells at once
Enemies before core loop works
Traps before core loop works
Final art before gameplay works
Advanced reconnect
Complex save system
Premature optimization
```

The main goal is:

```text
Finish one complete, playable, networked loop first.
Then expand.
```
