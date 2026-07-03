# AI Prompt Library — Wand Wars: Potion Panic

**Document Version:** 1.0
**Project:** Wand Wars: Potion Panic
**Engine:** Unity 2022 LTS
**Architecture:** 2D Online Co-op / Netcode for GameObjects / Relay + Lobby
**Target Platforms:** macOS-first development, Windows + macOS builds
**Purpose:** Provide reusable AI prompts for Gemini, ChatGPT, Cursor, Continue, and other AI coding tools.

---

## 1. Purpose

This document contains reusable AI prompts for developing **Wand Wars: Potion Panic**.

The goal is to make AI-assisted development safer, cheaper, and more consistent.

This prompt library should help with:

* Unity C# implementation;
* Netcode for GameObjects;
* Relay and Lobby;
* ScriptableObject configs;
* player movement;
* interaction system;
* ingredients;
* recipe book;
* cauldron;
* QTE;
* health;
* UI;
* debugging;
* refactoring;
* code review;
* art prompt generation;
* documentation updates.

This document must be used together with:

```text
Docs/Technical_Architecture.md
Docs/Networking_Authority_Model.md
Docs/Data_Model_And_Config_Spec.md
Docs/Interaction_Rules_Matrix.md
Docs/Vertical_Slice_Plan.md
```

---

## 2. Core AI Usage Rule

Before asking AI to write code, always provide context.

Best practice:

```text
Read the project documentation first.
Implement only the requested ticket.
Do not rewrite completed systems.
Do not rename existing scenes.
Do not modify NetworkManager unless explicitly required.
Return only required files.
```

Do not ask AI vague prompts like:

```text
Make my Unity multiplayer game.
```

Use precise prompts like:

```text
Implement PlayerInteractor according to Docs/Interaction_Rules_Matrix.md.
Use ServerRpc validation.
Do not modify NetworkManager.
Return only required C# files.
```

---

## 3. Recommended AI Tool Usage

| Work Type               | Recommended AI             | Cost Control                                      |
| ----------------------- | -------------------------- | ------------------------------------------------- |
| Architecture reasoning  | ChatGPT                    | Use for planning and review, not endless rewrites |
| Unity C# implementation | Gemini / Cursor / Continue | Work ticket by ticket                             |
| Large codebase analysis | Gemini                     | Ask for summary first, then exact changes         |
| Debugging errors        | ChatGPT / Gemini           | Provide exact logs and relevant files             |
| Refactoring             | Gemini / Cursor            | Limit refactor scope                              |
| Documentation           | ChatGPT                    | Generate clean markdown                           |
| Art prompts             | ChatGPT + Gemini           | Generate few concepts, approve one                |
| Local explanation       | Ollama local model         | Use for low-cost explanations                     |
| Final code review       | ChatGPT / Gemini           | Ask for risk list and compile issues              |

---

## 4. Universal Prompt Header

Use this header before most coding tasks.

```text
Read the following project documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Project:
Wand Wars: Potion Panic

Engine:
Unity 2022 LTS

Networking:
Netcode for GameObjects + Unity Transport + Unity Relay + Unity Lobby

Development platform:
macOS-first

Rules:
- Do not rename existing scenes.
- Do not rename existing folders.
- Do not rewrite completed Project Setup or Networking systems.
- Do not modify NetworkManager unless the task explicitly requires it.
- Do not assume Unity Relay is a gameplay server.
- Use the host/client instance as authoritative gameplay coordinator.
- Use ServerRpc validation for gameplay-critical actions.
- Use NetworkVariable or NetworkList for shared gameplay state.
- Use ScriptableObject configs for tunable values.
- UI must read gameplay state, not own gameplay state.
- Use namespace WandWars.
- Use one class per file.
- Return only required files.
```

---

## 5. Universal Code Generation Prompt

Use this when asking AI to implement any feature.

```text
Read the project documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Implement the following feature:

[FEATURE NAME]

Requirements:
[PASTE EXACT REQUIREMENTS HERE]

Constraints:
- Unity 2022 LTS.
- Netcode for GameObjects.
- Use namespace WandWars.
- One class per file.
- Do not modify NetworkManager unless explicitly required.
- Do not rename scenes.
- Do not rename existing folders.
- Do not hardcode tunable gameplay values if a config exists.
- Use ScriptableObject configs where appropriate.
- Use ServerRpc validation for gameplay-critical actions.
- Use ClientRpc only for visual feedback or UI events.
- UI must read state, not own state.
- Keep the implementation simple for MVP.

Output:
- List files to create.
- List files to modify.
- Provide full code for each file.
- Explain any required Unity Inspector setup.
- Mention any risks or assumptions.
```

---

## 6. Universal Code Review Prompt

Use this after AI writes code.

```text
Review the following Unity C# code for Wand Wars: Potion Panic.

Use these documents as rules:
- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Check for:
- Unity 2022 LTS compatibility.
- Netcode for GameObjects correctness.
- Missing ServerRpc validation.
- Incorrect ClientRpc usage.
- UI owning gameplay state.
- Hardcoded gameplay values that should be configs.
- Scene renaming or folder changes.
- NetworkVariable misuse.
- NetworkObject duplication risks.
- Possible null reference errors.
- macOS build issues.
- Compile errors.
- Over-engineering.

Return:
1. Critical issues.
2. Important improvements.
3. Minor cleanup.
4. Exact code changes needed.
```

---

## 7. Universal Bug Fix Prompt

Use this when you have errors.

```text
I am developing Wand Wars: Potion Panic in Unity 2022 LTS on macOS.

Read these architecture rules:
- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Problem:
[DESCRIBE WHAT IS BROKEN]

Expected behavior:
[WHAT SHOULD HAPPEN]

Actual behavior:
[WHAT HAPPENS INSTEAD]

Logs:
[PASTE CONSOLE LOGS OR Player.log EXCERPT]

Relevant files:
[PASTE FILES OR FILE NAMES]

Constraints:
- Do not rewrite unrelated systems.
- Do not modify NetworkManager unless required.
- Do not rename scenes.
- Keep the fix minimal.
- Explain root cause.
- Return only changed files.
```

---

## 8. Project Setup Prompt

Use only if project setup needs verification or repair.

```text
Read Docs/Technical_Architecture.md first.

Verify the Unity project setup for Wand Wars: Potion Panic.

Expected setup:
- Unity 2022 LTS.
- 2D URP / Universal 2D.
- Pixel Perfect Camera package.
- Input System.
- Netcode for GameObjects.
- Unity Transport.
- Unity Relay.
- Unity Lobby.
- Unity Authentication.
- Scenes:
  - BootScene
  - MainMenuScene
  - LobbyScene
  - Level_01_Library
  - Level_02_Dungeon
  - Level_03_Stairs
- Main folder:
  - Assets/_Project

Task:
- Check what is missing.
- Do not rename existing scenes.
- Do not restructure working folders.
- Suggest only minimal fixes.
- Return a checklist, not code, unless code is required.
```

---

## 9. ScriptableObject Config Prompt

Use this for data/config implementation.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Data_Model_And_Config_Spec.md

Create the ScriptableObject config layer for Wand Wars: Potion Panic.

Requirements:
- Use Unity 2022 LTS.
- Use namespace WandWars.Configs.
- Create required enums:
  - GameState
  - LevelState
  - IngredientType
  - SpellType
  - EnemyType
  - TrapType
  - QteButton
  - PlayerColorId
  - InteractionType
  - ResultType
  - DefeatReason
- Create config classes:
  - GameConfig
  - PlayerConfig
  - LevelConfig
  - IngredientConfig
  - IngredientDatabase
  - RecipeConfig
  - SpellConfig
  - EnemyConfig
  - TrapConfig
  - UIThemeConfig
  - AudioConfig
  - DebugConfig
- Add CreateAssetMenu attributes.
- Do not store runtime state in ScriptableObjects.
- Do not modify NetworkManager.
- Do not rename scenes.

Output:
- Full C# files.
- Folder paths.
- Inspector setup instructions.
```

---

## 10. Player Prefab Prompt

Use for creating or reviewing the player prefab scripts.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Vertical_Slice_Plan.md

Implement the player prefab scripts for Wand Wars: Potion Panic.

Required Unity components:
- NetworkObject
- Rigidbody2D
- Collider2D
- NetworkTransform
- PlayerInput
- PlayerController
- PlayerInteractor
- PlayerInventory
- PlayerHealth
- PlayerSpellCaster

Required child objects:
- HeldItemPoint
- IngredientIconAnchor
- SpellCastPoint

Requirements:
- Owner client reads input.
- Remote clients do not process local input.
- Movement uses PlayerConfig.moveSpeed.
- Movement is disabled during QTE, Victory, Defeat, and death.
- Rigidbody2D uses Gravity Scale = 0 and Freeze Rotation Z.
- Use namespace WandWars.
- Do not implement unrelated systems.

Output:
- Required scripts.
- Inspector setup checklist.
- Prefab setup instructions.
```

---

## 11. Movement Prompt

Use for WASD movement.

```text
Read Docs/Technical_Architecture.md and Docs/Vertical_Slice_Plan.md first.

Implement WASD top-down movement for Wand Wars: Potion Panic.

Requirements:
- Unity 2022 LTS.
- Input System.
- PlayerInput reads Move action.
- Movement uses Rigidbody2D.MovePosition in FixedUpdate.
- Movement speed comes from PlayerConfig.
- Only owner client reads input.
- Remote clients do not process movement input.
- Movement is blocked if CanMove is false.
- CanMove is false during QTE, Victory, Defeat, and death.
- Add Animator parameters:
  - MoveX
  - MoveY
  - IsMoving
- Use namespace WandWars.
- Do not modify NetworkManager.
- Do not rename scenes.

Output:
- PlayerController.cs.
- Any supporting code.
- Inspector setup instructions.
```

---

## 12. Interaction Foundation Prompt

Use for `PlayerInteractor` and `IInteractable`.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Implement Phase VS-04: Interaction Foundation.

Requirements:
- Create IInteractable interface.
- Create PlayerInteractor.
- Owner client scans nearby interactables using Physics2D.OverlapCircleAll.
- Use interactionRadius and interactableLayerMask from PlayerConfig.
- Select one target using priority rules from Interaction_Rules_Matrix.md.
- Show highlight only on selected target.
- Pressing E sends InteractServerRpc(NetworkObjectReference target).
- Authority validates:
  - player exists;
  - player is alive;
  - player owns the object;
  - LevelState allows interaction;
  - target exists;
  - target is interactable;
  - distance is valid;
  - inventory state allows action.
- Support future Ingredient, RecipeBook, and Cauldron interactables.
- Do not implement enemies, traps, or spells.
- Do not modify NetworkManager.
- Use namespace WandWars.

Output:
- IInteractable.cs.
- PlayerInteractor.cs.
- InteractionResult enum if needed.
- Inspector setup.
```

---

## 13. Ingredient Pickup And Throw Prompt

Use for ingredient interaction and inventory.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Implement ingredient pickup and throw for Wand Wars: Potion Panic.

Requirements:
- Create IngredientNetworkObject as NetworkBehaviour.
- Ingredient has NetworkObject.
- Ingredient has IngredientType.
- PlayerInventory stores held item reference.
- Player can hold only one ingredient.
- Pressing E near ingredient picks it up if hands are empty.
- Picked ingredient attaches to HeldItemPoint.
- Ingredient world collider is disabled while held.
- Ingredient icon appears above player using IngredientIconAnchor.
- Pressing G throws held ingredient forward.
- Thrown ingredient detaches, collider is enabled, and velocity/impulse is applied.
- Same ingredient cannot be picked up by two players.
- Authority validates pickup and throw.
- Use ServerRpc for gameplay-critical actions.
- Use NetworkVariable or NetworkObjectReference for held item state.
- Use IngredientDatabase for icon lookup.
- Do not modify NetworkManager.
- Use namespace WandWars.

Output:
- PlayerInventory.cs.
- IngredientNetworkObject.cs.
- Any required helper classes.
- Inspector setup instructions.
- Multiplayer test checklist.
```

---

## 14. RecipeBook Prompt

Use for recipe reveal.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Implement RecipeBook for Wand Wars: Potion Panic.

Requirements:
- RecipeBook is a NetworkBehaviour.
- RecipeBook implements IInteractable.
- RecipeBook has NetworkObject.
- RecipeBook references RecipeConfig.
- Recipe reveal happens when player presses E near RecipeBook.
- Authority validates interaction.
- Recipe reveal is stored in NetworkVariable<bool> isRecipeRevealed.
- Recipe appears for all clients after reveal.
- Repeated interaction must not reset recipe or break UI.
- RecipeBook must not spawn ingredients.
- RecipeBook must not modify cauldron state.
- Use namespace WandWars.
- Do not modify NetworkManager.

Output:
- RecipeBook.cs.
- Any UI event hooks if needed.
- Inspector setup instructions.
```

---

## 15. Cauldron Prompt

Use for cauldron 0/4 loop.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Implement Cauldron insertion flow for Wand Wars: Potion Panic.

Requirements:
- Cauldron is a NetworkBehaviour.
- Cauldron implements IInteractable.
- Cauldron has NetworkObject.
- Cauldron stores inserted ingredients in NetworkList<IngredientType>.
- Player must hold ingredient to insert.
- Recipe must be revealed before insertion.
- Authority validates:
  - player is alive;
  - LevelState is Playing;
  - player is close enough;
  - player holds ingredient;
  - held ingredient is valid;
  - recipe is revealed;
  - ingredient is required by active recipe;
  - ingredient is not duplicate;
  - cauldron count is below required amount.
- Correct ingredient despawns.
- Player inventory clears after successful insert.
- Wrong ingredient is rejected and remains in player hands.
- Duplicate ingredient is rejected and remains in player hands.
- Counter updates for all clients.
- When counter reaches 4/4, QTEManager starts QTE.
- UI reads cauldron state, not owns it.
- Use namespace WandWars.
- Do not modify NetworkManager.

Output:
- Cauldron.cs.
- Required helper methods.
- UI binding notes.
- Inspector setup instructions.
```

---

## 16. QTE Prompt

Use for QTE implementation.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md

Implement QTEManager for Wand Wars: Potion Panic.

Requirements:
- QTEManager is a NetworkBehaviour.
- QTE starts when Cauldron reaches 4/4.
- Authority assigns one QTE button per active player.
- QTE buttons:
  - Up
  - Down
  - Left
  - Right
- Each client sees only their own assigned button.
- Movement is blocked during QTE.
- Interactions are blocked during QTE.
- Spells are blocked during QTE.
- QTE duration comes from GameConfig.qteDurationSeconds.
- Client submits input through SubmitQteInputServerRpc.
- Authority validates:
  - QTE is active;
  - player is part of QTE;
  - player has not already submitted;
  - input is within time window;
  - submitted button matches assigned button.
- If all active players submit correct input before timeout, trigger Victory.
- If any player submits wrong input, trigger Explosion.
- If timeout happens, trigger Explosion.
- Use NetworkList<QteSubmissionData> if needed.
- Use namespace WandWars.
- Do not modify NetworkManager.

Output:
- QTEManager.cs.
- QTE data structs if needed.
- QTE UI event hooks.
- Inspector setup instructions.
```

---

## 17. Health And Explosion Prompt

Use for health, failed QTE, and defeat.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Vertical_Slice_Plan.md

Implement PlayerHealth and PotionExplosion for Wand Wars: Potion Panic.

Requirements:
- PlayerHealth is a NetworkBehaviour.
- PlayerHealth stores hearts in NetworkVariable<int>.
- Default hearts come from GameConfig.playerLives.
- Authority applies damage.
- Clients cannot directly modify hearts.
- PotionExplosion plays VFX/SFX through ClientRpc.
- Failed QTE triggers PotionExplosion.
- Explosion damages all living players by 1 heart.
- If any player reaches 0 hearts, LevelManager triggers Defeat.
- If all players still alive, Cauldron resets and LevelState returns to Playing.
- HUD reads hearts state.
- Use namespace WandWars.
- Do not modify NetworkManager.

Output:
- PlayerHealth.cs.
- PotionExplosion.cs.
- Any required events or hooks.
- Inspector setup instructions.
```

---

## 18. LevelManager Prompt

Use for level state, timer, victory, and defeat.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Vertical_Slice_Plan.md

Implement LevelManager for Wand Wars: Potion Panic.

Requirements:
- LevelManager is a NetworkBehaviour.
- LevelManager owns LevelState.
- LevelManager owns level timer.
- Timer is authority-owned.
- Clients read timer through NetworkVariable.
- LevelState includes:
  - Loading
  - Playing
  - Brewing
  - QTE
  - Victory
  - Defeat
  - ReturningToMenu
- Victory can only be triggered by authority.
- Defeat can only be triggered by authority.
- Victory saves completed level locally.
- Defeat does not save progress.
- Result modal appears for all clients.
- Return to Main Menu works.
- Use LevelConfig for timer and level ID.
- Use namespace WandWars.
- Do not modify NetworkManager.

Output:
- LevelManager.cs.
- Required events.
- UI binding instructions.
```

---

## 19. Gameplay HUD Prompt

Use for HUD implementation.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Vertical_Slice_Plan.md

Implement basic Gameplay HUD for Vertical Slice 0.1.

Requirements:
- Show level timer.
- Show player hearts.
- Show held ingredient icon.
- Show recipe panel after recipe reveal.
- Show cauldron counter 0/4.
- Show QTE overlay when QTE is active.
- Show Victory modal.
- Show Defeat modal.
- UI must read NetworkVariables and NetworkLists.
- UI must not own gameplay state.
- UIThemeConfig may be used for icons and colors.
- Canvas Scaler:
  - Scale With Screen Size.
  - Reference resolution 1920x1080 or 1280x720.
  - Match 0.5.
- Must be readable on macOS Retina and 16:10 screens.
- Use namespace WandWars.UI.
- Do not modify gameplay authority logic.

Output:
- HUD controller scripts.
- UI binding explanation.
- Unity hierarchy setup.
```

---

## 20. Lobby UI Prompt

Use for LobbyScene.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Vertical_Slice_Plan.md

Implement LobbyScene UI for Wand Wars: Potion Panic.

Requirements:
- Show lobby code.
- Add Copy Code button.
- Show connected players.
- Show player colors.
- Show ready states.
- Add Ready toggle/button.
- Add Start Game button.
- Start Game is enabled only if:
  - at least 2 players are connected;
  - all players are ready.
- Avoid host-only wording in UI.
- Show connection errors as readable messages.
- Do not modify RelayServiceManager unless required.
- Do not modify NetworkManager.
- Use namespace WandWars.UI.

Output:
- Lobby UI controller scripts.
- Required event bindings.
- Inspector setup instructions.
```

---

## 21. Relay And Lobby Debug Prompt

Use when Relay or Lobby is broken.

```text
I am debugging Wand Wars: Potion Panic on macOS.

Networking stack:
- Netcode for GameObjects
- Unity Transport
- Unity Relay
- Unity Lobby
- Unity Authentication

Problem:
[DESCRIBE ISSUE]

Test setup:
[Editor + .app / two .app / two machines]

Logs:
[PASTE LOGS]

Relevant files:
[PASTE FILES OR FILE NAMES]

Please:
- Identify likely root cause.
- Check Authentication -> Relay -> Lobby -> Transport order.
- Check whether Relay join code is stored in Lobby data.
- Check UnityTransport.SetRelayServerData usage.
- Check macOS Firewall issues.
- Do not rewrite completed networking setup.
- Return minimal fix.
```

---

## 22. macOS Build Debug Prompt

Use when the macOS build fails.

```text
I am building Wand Wars: Potion Panic on macOS.

Unity version:
[UNITY VERSION]

Build target:
macOS

Architecture:
[Apple Silicon / Intel / Universal]

Problem:
[DESCRIBE ISSUE]

Console logs:
[PASTE UNITY CONSOLE]

Player.log:
[PASTE ~/Library/Logs/<CompanyName>/<ProductName>/Player.log EXCERPT]

Please:
- Identify build/runtime issue.
- Check for Editor-only code.
- Check missing scenes in Build Settings.
- Check macOS Firewall/network permission issues.
- Check file path issues.
- Check case-sensitive file name issues.
- Suggest minimal fix.
- Do not rename scenes unless absolutely required.
```

---

## 23. Refactoring Prompt

Use when cleaning code.

```text
Read the project architecture documents first.

Refactor the following code for Wand Wars: Potion Panic.

Goals:
- Keep behavior identical.
- Improve readability.
- Keep classes small.
- Preserve Netcode authority rules.
- Preserve ServerRpc validation.
- Preserve public Inspector fields unless unsafe.
- Do not rename scenes.
- Do not modify NetworkManager.
- Do not introduce new architecture patterns.
- Do not add dependency injection frameworks.
- Do not move files unless necessary.

Return:
- Refactored code.
- Explanation of what changed.
- Risk list.
- Manual test checklist.
```

---

## 24. Compile Error Prompt

Use when AI code does not compile.

```text
The following Unity C# code does not compile.

Project:
Wand Wars: Potion Panic

Unity:
2022 LTS

Architecture docs:
- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md

Compiler errors:
[PASTE ERRORS]

Files:
[PASTE RELEVANT FILES]

Fix requirements:
- Return only corrected files.
- Do not change architecture.
- Do not rename scenes.
- Do not modify NetworkManager.
- Keep namespace WandWars.
- Use Unity 2022 LTS-compatible APIs.
```

---

## 25. Netcode Review Prompt

Use for reviewing networked code.

```text
Review this Netcode for GameObjects implementation for Wand Wars: Potion Panic.

Check specifically:
- Is gameplay-critical state authority-owned?
- Are ServerRpc methods validating sender, distance, target, state, and ownership?
- Are ClientRpc methods used only for feedback/UI?
- Are NetworkVariables written only by authority?
- Are NetworkLists modified only by authority?
- Are NetworkObjectReferences resolved safely?
- Can two clients cause duplicate item ownership?
- Can clients fake QTE success?
- Can UI mutate gameplay state?
- Can disconnects break the session?
- Does it work in Editor + macOS .app?

Return:
1. Critical netcode bugs.
2. Desync risks.
3. Authority violations.
4. Exact fixes.
```

---

## 26. Art Concept Prompt — Characters

Use for generating character concept references.

```text
Create concept art prompts for original pixel-art characters for Wand Wars: Potion Panic.

Style:
- original magical academy fantasy;
- 16-bit inspired pixel art;
- cute, readable, top-down 2D;
- small student characters;
- oversized head;
- simple robe silhouette;
- visible wand;
- no famous characters;
- no protected franchise symbols;
- no house crests;
- no recognizable Harry Potter elements.

Needed variants:
- red player;
- blue player;
- green player;
- yellow player.

Output:
- 5 image prompts.
- 1 final recommended prompt.
- negative prompt.
- notes for converting concept into 32x32 sprite.
```

---

## 27. Art Concept Prompt — Environment

Use for level concept prompts.

```text
Create concept art prompts for original pixel-art environments for Wand Wars: Potion Panic.

Style:
- 16-bit inspired pixel art;
- top-down 2D tilemap;
- readable paths;
- cooperative chaos game;
- original fantasy academy;
- no protected franchise symbols.

Levels:
1. Forbidden Library
   - warm browns, burgundy, gold, candle light;
   - bookshelves, old floors, floating books;
   - central cauldron area.

2. Spider Dungeon
   - dark blue, green, purple, sickly cyan;
   - webs, glowing mushrooms, stone floors;
   - hidden spider danger.

3. Moving Stairs Hall
   - stone gray, blue shadows, gold signs, magic glow;
   - moving stair segments;
   - readable direction arrows.

Output:
- 3 prompts per level.
- Negative prompt.
- Tilemap asset notes.
```

---

## 28. Art Concept Prompt — UI

Use for UI concept prompts.

```text
Create UI concept prompts for Wand Wars: Potion Panic.

Style:
- 16-bit pixel-art UI;
- readable on desktop;
- works on macOS Retina;
- fantasy academy theme;
- clean panels;
- large icons;
- no protected franchise symbols.

Required UI:
- main menu;
- lobby screen;
- gameplay HUD;
- recipe panel;
- cauldron counter;
- QTE overlay;
- victory modal;
- defeat modal;
- spell cooldown icons;
- hearts.

Output:
- 5 UI prompt variations.
- Recommended final prompt.
- UI readability checklist.
```

---

## 29. Documentation Update Prompt

Use when updating docs after decisions.

```text
Update the documentation for Wand Wars: Potion Panic.

Current decision:
[DESCRIBE DECISION]

Documents that may need updates:
- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md
- Docs/06_AI_Prompt_Library.md

Rules:
- Keep documents consistent.
- Do not rewrite unrelated sections.
- Preserve completed decisions.
- Mark changed sections clearly.
- Return exact markdown replacement text.
```

---

## 30. Ticket Implementation Prompt Template

Use this for every backlog ticket.

```text
Read these documents first:

- Docs/Technical_Architecture.md
- Docs/Networking_Authority_Model.md
- Docs/Data_Model_And_Config_Spec.md
- Docs/Interaction_Rules_Matrix.md
- Docs/Vertical_Slice_Plan.md
- Docs/06_AI_Prompt_Library.md

Implement this ticket:

Ticket ID:
[TICKET ID]

Ticket title:
[TICKET TITLE]

Ticket goal:
[GOAL]

Technical requirements:
[REQUIREMENTS]

Acceptance criteria:
[ACCEPTANCE CRITERIA]

Constraints:
- Implement only this ticket.
- Do not add extra features.
- Do not rename scenes.
- Do not modify NetworkManager unless explicitly required.
- Do not rewrite completed systems.
- Use Unity 2022 LTS.
- Use namespace WandWars.
- Use ScriptableObject configs for tunable values.
- Use Netcode authority rules from the docs.
- Return only required files.

Output:
1. Files to create.
2. Files to modify.
3. Full code.
4. Unity Inspector setup.
5. Manual test checklist.
6. Risks / assumptions.
```

---

## 31. Minimal Cost Workflow

Recommended near-zero-cost workflow:

```text
1. Use ChatGPT to clarify the ticket and identify risks.
2. Use Gemini/Cursor/Continue to generate code.
3. Use ChatGPT or Gemini to review code.
4. Run Unity compile.
5. Paste errors back into AI only if needed.
6. Commit small working changes.
7. Move to next ticket.
```

Avoid:

```text
Asking multiple AIs to rewrite the same feature repeatedly.
Generating full game systems without reading docs.
Accepting code that renames scenes or rewrites NetworkManager.
Mixing many features in one prompt.
Using paid prompts for small obvious changes.
```

---

## 32. Git Commit Prompt

Use for commit message generation.

```text
Generate a concise Git commit message for Wand Wars: Potion Panic.

Changes:
[PASTE SUMMARY OR DIFF]

Rules:
- Use conventional commit style.
- Keep subject under 72 characters.
- Mention ticket ID if available.
- Add bullet list body if useful.

Examples:
feat(interaction): add PlayerInteractor target selection
fix(networking): validate cauldron insert distance
docs(ai): add prompt library for vertical slice
```

---

## 33. Pull Request Review Prompt

Use before merging a task.

```text
Review this change as a senior Unity developer.

Project:
Wand Wars: Potion Panic

Focus:
- Unity 2022 LTS compatibility.
- Netcode for GameObjects correctness.
- ServerRpc validation.
- ScriptableObject usage.
- macOS build risks.
- Scope control.
- No scene renaming.
- No unnecessary NetworkManager changes.

Diff:
[PASTE DIFF]

Return:
1. Merge blockers.
2. Recommended fixes.
3. Nice-to-have improvements.
4. Manual QA checklist.
5. Final merge recommendation.
```

---

## 34. Final Rule

AI should accelerate development, not replace project decisions.

Prefer prompts that are:

```text
specific
small
ticket-based
grounded in docs
clear about constraints
clear about output format
clear about what not to change
```

Avoid prompts that are:

```text
broad
ambiguous
multi-system
not grounded in docs
asking for full game implementation
allowing AI to rename or restructure everything
asking for polish before vertical slice works
```

The main goal of this prompt library is:

```text
Use AI to implement one safe, documented, testable piece of Wand Wars at a time.
```
