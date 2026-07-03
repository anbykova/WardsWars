# Interaction Rules Matrix — Wand Wars: Potion Panic

**Document Version:** 1.0
**Project:** Wand Wars: Potion Panic
**Engine:** Unity 2022 LTS
**Architecture:** 2D Online Co-op / Netcode for GameObjects / Relay + Lobby
**Purpose:** Define all player interaction rules, priorities, validation logic, blocked states, and expected outcomes for MVP gameplay.

---

## 1. Purpose

This document defines the interaction rules for the MVP version of **Wand Wars: Potion Panic**.

The goal of this document is to:

* remove ambiguity from the `E` interaction button;
* define what happens when the player is near multiple objects;
* define what happens when the player is holding or not holding an item;
* define which interactions are allowed or blocked in each game state;
* define server-authoritative validation rules;
* prevent duplicated or inconsistent interaction logic;
* provide a clear implementation reference for Gemini, ChatGPT, Cursor, Continue, and other AI coding tools.

This document must be used together with:

```text
Docs/Technical_Architecture.md
Docs/Networking_Authority_Model.md
Docs/Data_Model_And_Config_Spec.md
```

---

## 2. Core Interaction Principle

The player has one main contextual interaction button:

```text
E = Interact
```

The meaning of `E` depends on:

* player state;
* whether the player is holding an item;
* nearest valid interactable object;
* current level state;
* object state;
* server validation result.

The client may locally detect and highlight a nearby object, but the final interaction result must be validated by authority.

Core rule:

```text
Client detects possible interaction.
Client sends request.
Authority validates.
Authority executes result.
Clients display updated state.
```

---

## 3. MVP Interactable Objects

The MVP supports these interactable objects:

```text
Ingredient
RecipeBook
Cauldron
```

Optional later interactables:

```text
Door
Lever
Chest
MagicSwitch
NPC
```

Optional interactables are out of scope for the first MVP unless explicitly added by a later ticket.

---

## 4. Player Interaction States

A player can be in one of the following interaction states:

```text
EmptyHands
HoldingIngredient
Dead
QTEBlocked
ResultBlocked
Disconnected
```

---

## 4.1 EmptyHands

The player is alive and not holding any ingredient.

Allowed actions:

```text
Pick up ingredient
Read recipe book
Inspect cauldron progress
```

---

## 4.2 HoldingIngredient

The player is alive and holding exactly one ingredient.

Allowed actions:

```text
Insert ingredient into cauldron
Throw ingredient with G
Drop ingredient if implemented
```

Blocked actions:

```text
Pick up second ingredient
Read recipe book if the game chooses to block reading while carrying
```

Recommended MVP rule:

```text
Reading the recipe book while holding an ingredient is allowed only if it does not create interaction ambiguity.
If both RecipeBook and Cauldron are nearby, Cauldron takes priority when holding ingredient.
```

---

## 4.3 Dead

The player has 0 hearts or is in death/faint state.

Blocked actions:

```text
Move
Interact
Pick up
Throw
Cast spells
Submit normal gameplay actions
```

Allowed actions:

```text
View result modal
Return to menu if result screen is active
```

---

## 4.4 QTEBlocked

The player is participating in QTE.

Blocked actions:

```text
Move
Interact
Pick up
Throw
Cast spells
```

Allowed actions:

```text
Submit assigned QTE input
```

---

## 4.5 ResultBlocked

Victory or Defeat modal is active.

Blocked actions:

```text
Move
Interact
Pick up
Throw
Cast spells
Normal gameplay input
```

Allowed actions:

```text
Retry
Return to Main Menu
Quit if available
```

---

## 5. Interaction Button Rules

## 5.1 Interact Key

```text
E
```

Used for:

```text
Pick up ingredient
Read recipe book
Insert ingredient into cauldron
Inspect object feedback
```

---

## 5.2 Throw Key

```text
G
```

Used for:

```text
Throw currently held ingredient forward
```

Throw is not handled by the interaction matrix directly, but it depends on inventory state and level state.

---

## 5.3 Spell Keys

```text
L = Lumos
P = Protego
S = Stupefy
V = Leviosa
```

Spells are not normal interactables, but some spells affect objects:

```text
Lumos reveals hidden spiders/dark zones
Protego blocks hits
Stupefy stuns enemies
Leviosa pulls ingredient or slows spider
```

Spell-object interactions are covered in later gameplay implementation, but they must respect the same authority model.

---

## 6. Interaction Detection

## 6.1 Local Detection

The owner client may run local detection for:

```text
Highlighting nearest interactable
Showing "Press E" hint
Selecting candidate target
```

Recommended method:

```text
Physics2D.OverlapCircleAll
+
interactionRadius from PlayerConfig
+
Interactable layer mask
```

---

## 6.2 Server Validation

The authority must validate the interaction after the client sends the request.

The client-selected target is only a candidate.

Authority must not blindly trust it.

---

## 6.3 Recommended Detection Radius

Use:

```text
PlayerConfig.interactionRadius = 1.2
```

The final value should come from `PlayerConfig`.

Do not hardcode interaction radius in `PlayerInteractor`.

---

## 7. Interaction Priority

When multiple interactable objects are nearby, use this priority order.

## 7.1 Priority When Player Has Empty Hands

| Priority | Target                                | Result                      |
| -------: | ------------------------------------- | --------------------------- |
|        1 | RecipeBook, if recipe is not revealed | Read / reveal recipe        |
|        2 | Ingredient                            | Pick up ingredient          |
|        3 | Cauldron                              | Inspect cauldron progress   |
|        4 | Other interactables                   | Inspect / contextual action |

---

## 7.2 Priority When Player Is Holding Ingredient

| Priority | Target                                                              | Result                            |
| -------: | ------------------------------------------------------------------- | --------------------------------- |
|        1 | Cauldron                                                            | Try to insert held ingredient     |
|        2 | RecipeBook, if recipe is not revealed and not too close to Cauldron | Read / reveal recipe              |
|        3 | Other interactables                                                 | Inspect / blocked feedback        |
|        4 | Ingredient                                                          | Block pickup of second ingredient |

---

## 7.3 Priority During QTE

| Priority | Target     | Result              |
| -------: | ---------- | ------------------- |
|      Any | Any target | Interaction blocked |

---

## 7.4 Priority During Victory / Defeat

| Priority | Target     | Result              |
| -------: | ---------- | ------------------- |
|      Any | Any target | Interaction blocked |

---

## 8. Main Interaction Matrix

## 8.1 Empty Hands Matrix

| Player State | Nearby Target                       | Press E Result            | Authority Required          | Feedback                            |
| ------------ | ----------------------------------- | ------------------------- | --------------------------- | ----------------------------------- |
| EmptyHands   | Ingredient                          | Pick up ingredient        | Yes                         | Item attaches to player             |
| EmptyHands   | RecipeBook, recipe hidden           | Reveal recipe             | Yes                         | Recipe UI appears for all           |
| EmptyHands   | RecipeBook, recipe already revealed | Show recipe again / no-op | Optional                    | Recipe UI remains visible           |
| EmptyHands   | Cauldron, 0/4 to 3/4                | Inspect progress          | Optional / local UI allowed | Show counter                        |
| EmptyHands   | Cauldron, 4/4                       | No normal interaction     | Yes                         | QTE should already be active        |
| EmptyHands   | Nothing valid                       | No action                 | No                          | Optional "Nothing to interact with" |
| EmptyHands   | Enemy                               | No direct interaction     | No                          | Optional danger feedback            |
| EmptyHands   | Trap                                | No direct interaction     | No                          | Trap handles trigger separately     |

---

## 8.2 Holding Ingredient Matrix

| Player State      | Nearby Target                       | Press E Result                                 | Authority Required | Feedback                        |
| ----------------- | ----------------------------------- | ---------------------------------------------- | ------------------ | ------------------------------- |
| HoldingIngredient | Cauldron, correct ingredient        | Insert ingredient                              | Yes                | Counter increases               |
| HoldingIngredient | Cauldron, wrong ingredient          | Reject ingredient                              | Yes                | Red puff / warning              |
| HoldingIngredient | Cauldron, duplicate ingredient      | Reject ingredient                              | Yes                | "Already added" feedback        |
| HoldingIngredient | Ingredient                          | Block pickup                                   | Yes or local       | "Hands full" feedback           |
| HoldingIngredient | RecipeBook, recipe hidden           | Reveal recipe if not conflicting with Cauldron | Yes                | Recipe UI appears               |
| HoldingIngredient | RecipeBook, recipe already revealed | Show recipe / no-op                            | Optional           | Recipe UI remains visible       |
| HoldingIngredient | Nothing valid                       | No action                                      | No                 | Optional "No target"            |
| HoldingIngredient | Enemy                               | No direct interaction                          | No                 | Use spells instead              |
| HoldingIngredient | Trap                                | No direct interaction                          | No                 | Trap handles trigger separately |

---

## 8.3 Dead Player Matrix

| Player State | Nearby Target       | Press E Result         | Authority Required | Feedback                |
| ------------ | ------------------- | ---------------------- | ------------------ | ----------------------- |
| Dead         | Any                 | Blocked                | No                 | No gameplay interaction |
| Dead         | Result modal active | Use modal buttons only | No                 | UI action only          |

---

## 8.4 QTE State Matrix

| Player State | Nearby Target      | Press E Result   | Authority Required | Feedback                   |
| ------------ | ------------------ | ---------------- | ------------------ | -------------------------- |
| QTEBlocked   | Any                | Blocked          | No                 | QTE overlay remains active |
| QTEBlocked   | Assigned QTE input | Submit QTE input | Yes                | QTE response feedback      |

---

## 8.5 Result State Matrix

| Player State  | Nearby Target    | Press E Result | Authority Required                        | Feedback                    |
| ------------- | ---------------- | -------------- | ----------------------------------------- | --------------------------- |
| ResultBlocked | Any world target | Blocked        | No                                        | Result modal remains active |
| ResultBlocked | Retry button     | Request retry  | Yes, if multiplayer retry is synchronized | Retry/loading               |
| ResultBlocked | Main Menu button | Return to menu | Yes or coordinated scene flow             | Main menu                   |

---

## 9. Object-Specific Rules

## 9.1 Ingredient Interaction Rules

An ingredient can be picked up only if:

```text
Player is alive
LevelState is Playing
Player is not holding another item
Ingredient exists
Ingredient is not already held
Ingredient is not already consumed
Player is within interaction radius
Ingredient is interactable
```

An ingredient cannot be picked up if:

```text
Player is dead
Player is in QTE
Player is in Victory/Defeat
Player already holds an ingredient
Ingredient is already held by another player
Ingredient has been inserted into cauldron
Ingredient is despawning
```

---

## 9.2 RecipeBook Interaction Rules

RecipeBook can reveal the recipe only if:

```text
Player is alive
LevelState is Playing
RecipeBook exists
Recipe is not already revealed
Player is within interaction radius
```

If recipe is already revealed:

```text
Do not reset recipe
Do not trigger duplicate reveal
Optionally show recipe panel again for local player
```

RecipeBook must not:

```text
Change the active recipe after reveal
Reveal different recipe to different clients
Reset cauldron progress
Spawn ingredients
Modify player inventory
```

---

## 9.3 Cauldron Interaction Rules

Cauldron accepts ingredient only if:

```text
Player is alive
LevelState is Playing
Player is holding ingredient
Cauldron exists
Recipe is revealed
Held ingredient is part of active recipe
Held ingredient has not already been inserted
Player is within interaction radius
```

Cauldron rejects interaction if:

```text
Player has empty hands
Player is dead
Player is in QTE
Recipe is not revealed
Held ingredient is wrong
Held ingredient is duplicate
Cauldron already has 4/4 ingredients
LevelState is not Playing
```

---

## 10. Recipe Reveal Dependency

Recommended MVP rule:

```text
The cauldron should not accept ingredients until the recipe is revealed.
```

Reason:

* creates a clear objective order;
* makes RecipeBook meaningful;
* prevents players from brute-forcing the cauldron before finding the recipe;
* improves readability for first-time players.

If the player tries to insert an ingredient before recipe reveal:

```text
Reject interaction.
Show feedback: "Find the recipe book first."
```

---

## 11. Held Item Rules

## 11.1 One Item Limit

MVP rule:

```text
Each player can hold only one ingredient at a time.
```

No backpack.

No inventory list.

No item stacking.

No swapping directly from ground to hand.

---

## 11.2 Held Item Visibility

When a player holds an ingredient:

```text
Ingredient appears at HeldItemPoint
Ingredient icon appears above player
Ingredient is visible to all clients
World collider is disabled or adjusted
Ingredient cannot be picked up by another player
```

---

## 11.3 Held Item Release

Held item is released when:

```text
Player throws item with G
Player successfully inserts item into cauldron
Player disconnects and authority drops or despawns item
Player dies, depending on implementation decision
```

Recommended MVP death rule:

```text
If player dies while holding an ingredient, drop the ingredient at player position.
```

---

## 12. Throw Rules

The `G` key throws the held ingredient.

Throw is allowed only if:

```text
Player is alive
LevelState is Playing
Player is holding ingredient
Held item exists
Player is not in QTE
Player is not in result modal
```

Throw is blocked if:

```text
Player has empty hands
Player is dead
Player is in QTE
Player is in Victory/Defeat
Held item reference is invalid
```

Throw result:

```text
Held item detaches
Collider is enabled
Item receives velocity or impulse
Inventory becomes empty
All clients see the thrown item
```

---

## 13. Interaction Feedback Rules

Every blocked interaction should give feedback if it helps the player understand the rule.

## 13.1 Recommended Feedback

| Situation                                  | Feedback                        |
| ------------------------------------------ | ------------------------------- |
| Player tries to pick up second ingredient  | "Hands full" icon / small shake |
| Player tries cauldron before recipe reveal | "Find recipe first" hint        |
| Player inserts wrong ingredient            | Red puff / reject bounce        |
| Player inserts duplicate ingredient        | Slot shake / "Already added"    |
| Player presses E near nothing              | No feedback or subtle click     |
| Player tries interact during QTE           | No feedback; QTE is priority    |
| Player tries interact while dead           | No feedback                     |
| Player tries interact during result modal  | Modal remains focused           |

---

## 13.2 Feedback Ownership

Visual/audio feedback can be local or synchronized depending on importance.

| Feedback Type         | Ownership                            |
| --------------------- | ------------------------------------ |
| Local highlight       | Local client                         |
| Press E hint          | Local client                         |
| Hands full hint       | Local client or ClientRpc            |
| Recipe reveal UI      | Synchronized                         |
| Cauldron counter      | Synchronized                         |
| Wrong ingredient puff | ClientRpc recommended                |
| Explosion             | Synchronized / ClientRpc             |
| QTE overlay           | Local UI from synchronized QTE state |

---

## 14. Interaction Validation

All gameplay-critical interactions must be validated by authority.

## 14.1 Required Validation Checklist

For any interaction request, validate:

```text
[ ] Sender client is connected
[ ] Sender has a valid player object
[ ] Sender owns that player object
[ ] Player is alive
[ ] Player is not in QTE
[ ] Player is not in Victory/Defeat
[ ] LevelState allows interaction
[ ] Target object exists
[ ] Target object is still interactable
[ ] Distance is within PlayerConfig.interactionRadius
[ ] Target is not consumed/despawned
[ ] Player inventory state allows this action
```

---

## 14.2 Extra Ingredient Validation

For pickup:

```text
[ ] Player inventory is empty
[ ] Ingredient is not already held
[ ] Ingredient is not consumed
[ ] Ingredient canBePickedUp = true
```

For throw:

```text
[ ] Player has held item
[ ] Held item reference is valid
[ ] Held item belongs to this player's inventory state
```

---

## 14.3 Extra RecipeBook Validation

For recipe reveal:

```text
[ ] RecipeBook is valid
[ ] RecipeConfig is assigned
[ ] Recipe has not already been revealed
[ ] Player is close enough
```

---

## 14.4 Extra Cauldron Validation

For cauldron insert:

```text
[ ] Recipe is revealed
[ ] Player holds ingredient
[ ] Held ingredient type is valid
[ ] Held ingredient is required by active recipe
[ ] Held ingredient has not already been inserted
[ ] Cauldron has fewer than required ingredients
[ ] LevelState is Playing
```

---

## 15. Line Of Sight Rule

Optional MVP rule:

```text
Use Linecast to prevent interaction through walls.
```

Recommended approach:

```text
PlayerConfig.requireLineOfSight = true
```

If enabled, authority validates:

```text
No wall collider blocks line between player and target.
```

For first playable slice, this may be simplified if the level layout does not create confusing through-wall interactions.

---

## 16. Interaction Distance Rule

Distance must be checked on authority.

Recommended formula:

```text
distance(player.position, target.position) <= PlayerConfig.interactionRadius + tolerance
```

Suggested tolerance:

```text
0.15 units
```

Reason:

* avoids rejecting valid interactions due to minor network position differences;
* keeps validation strict enough to avoid broken interactions.

---

## 17. Interaction State Machine

## 17.1 Player Interaction State

```csharp
public enum PlayerInteractionState
{
    EmptyHands,
    HoldingIngredient,
    Dead,
    QTEBlocked,
    ResultBlocked
}
```

---

## 17.2 Interactable State

```csharp
public enum InteractableState
{
    Available,
    Highlighted,
    Held,
    Consumed,
    Disabled
}
```

---

## 17.3 Interaction Result

```csharp
public enum InteractionResult
{
    None,
    Success,
    Blocked,
    InvalidTarget,
    TooFar,
    HandsFull,
    NeedsRecipe,
    WrongIngredient,
    DuplicateIngredient,
    NotAllowedInCurrentState
}
```

These enums are optional but recommended because they make debugging and feedback easier.

---

## 18. Interaction Interface Contract

Recommended interface:

```csharp
namespace WandWars.Interaction
{
    public interface IInteractable
    {
        bool CanInteract(PlayerInteractor interactor);
        InteractionType GetInteractionType(PlayerInteractor interactor);
        InteractionResult Interact(PlayerInteractor interactor);
    }
}
```

Important note:

```text
The local CanInteract result is only for UI hinting.
Authority must validate again before executing the interaction.
```

---

## 19. Networked Interaction Contract

Recommended flow:

```text
Owner client presses E
↓
PlayerInteractor selects candidate target
↓
Client sends InteractServerRpc(NetworkObjectReference targetReference)
↓
Authority resolves target
↓
Authority validates player state, target state, distance, inventory, level state
↓
Authority executes object-specific interaction
↓
NetworkVariables / NetworkLists / NetworkObjects update all clients
↓
Feedback is shown locally or through ClientRpc
```

---

## 20. Recommended ServerRpc Shape

Example:

```csharp
[ServerRpc]
private void InteractServerRpc(NetworkObjectReference targetReference, ServerRpcParams rpcParams = default)
{
    // 1. Resolve sender client id from rpcParams.
    // 2. Resolve player object.
    // 3. Resolve target object.
    // 4. Validate player state.
    // 5. Validate target state.
    // 6. Validate distance.
    // 7. Execute interaction.
    // 8. Send feedback if needed.
}
```

Rules:

```text
Do not trust targetReference blindly.
Do not trust client-side distance.
Do not let client directly call target.Interact without authority validation.
```

---

## 21. Object Priority Algorithm

Recommended local selection algorithm:

```text
1. Get all IInteractable objects within interaction radius.
2. Remove invalid / disabled objects.
3. Score each candidate by priority.
4. If priorities are equal, choose nearest object.
5. Show highlight on selected object only.
6. On E, send selected NetworkObjectReference to authority.
```

---

## 21.1 Suggested Priority Scores

When player has empty hands:

| Target                  | Score |
| ----------------------- | ----: |
| RecipeBook not revealed |   100 |
| Ingredient              |    80 |
| Cauldron                |    40 |
| Other                   |    10 |

When player is holding ingredient:

| Target                  | Score |
| ----------------------- | ----: |
| Cauldron                |   100 |
| RecipeBook not revealed |    60 |
| Ingredient              |     5 |
| Other                   |    10 |

During QTE / Result / Dead:

```text
No target should be selected.
```

---

## 22. Edge Cases

## 22.1 Two Players Try To Pick Up Same Ingredient

Expected result:

```text
Only one player succeeds.
Other player gets blocked or no-op feedback.
Ingredient does not duplicate.
```

Authority rule:

```text
First valid request processed by authority wins.
After ingredient is held, later requests fail validation.
```

---

## 22.2 Player Disconnects While Holding Ingredient

Recommended MVP result:

```text
Authority drops ingredient at last known player position.
```

Alternative:

```text
Authority despawns ingredient and respawns it at a valid spawn point.
```

Recommended for simplicity:

```text
Drop at last known player position if safe.
Respawn if position is invalid or blocked.
```

---

## 22.3 Player Dies While Holding Ingredient

Recommended MVP result:

```text
Held ingredient drops at player position.
Player inventory clears.
Other players can pick it up.
```

---

## 22.4 Player Inserts Ingredient At Same Time As QTE Starts

Expected result:

```text
Authority processes cauldron insert once.
If count reaches 4/4, LevelState becomes QTE.
Further insert requests are rejected.
```

---

## 22.5 Player Presses E Before Recipe Is Revealed

If near Cauldron:

```text
Reject.
Show "Find recipe first."
```

If near RecipeBook:

```text
Reveal recipe.
```

---

## 22.6 Player Presses E While Standing Between RecipeBook And Cauldron

If holding ingredient:

```text
Cauldron takes priority.
```

If empty hands and recipe is not revealed:

```text
RecipeBook takes priority.
```

If empty hands and recipe already revealed:

```text
Nearest valid target or Cauldron inspect.
```

---

## 22.7 Wrong Ingredient Inserted

Expected result:

```text
Counter does not increase.
Ingredient remains in player hands, unless design chooses to destroy it.
Show reject feedback.
```

Recommended MVP rule:

```text
Wrong ingredient remains in player hands.
```

Reason:

* less punishing;
* easier to understand;
* avoids frustration;
* still creates time pressure.

---

## 22.8 Duplicate Correct Ingredient Inserted

Expected result:

```text
Counter does not increase.
Ingredient remains in player hands.
Show duplicate feedback.
```

---

## 22.9 Item Thrown Into Cauldron

MVP rule:

```text
Thrown ingredient does not automatically insert into cauldron.
Player must press E near cauldron while holding ingredient.
```

Reason:

* simpler implementation;
* fewer physics/network edge cases;
* easier to teach.

Optional later feature:

```text
Thrown ingredient can land in cauldron trigger and insert automatically.
```

This is out of scope for MVP.

---

## 23. Allowed Actions By Game State

| Game State      | Move          | Interact E | Throw G | Spells | QTE Input | Modal Input |
| --------------- | ------------- | ---------- | ------- | ------ | --------- | ----------- |
| Boot            | No            | No         | No      | No     | No        | No          |
| MainMenu        | No            | No         | No      | No     | No        | UI only     |
| Lobby           | No            | No         | No      | No     | No        | UI only     |
| LoadingLevel    | No            | No         | No      | No     | No        | No          |
| Playing         | Yes           | Yes        | Yes     | Yes    | No        | No          |
| Brewing         | No or limited | No         | No      | No     | No        | No          |
| QTE             | No            | No         | No      | No     | Yes       | No          |
| Victory         | No            | No         | No      | No     | No        | Yes         |
| Defeat          | No            | No         | No      | No     | No        | Yes         |
| ReturningToMenu | No            | No         | No      | No     | No        | No          |

Recommended MVP:

```text
Use Playing and QTE as the main gameplay states.
Brewing can be skipped or used only internally if it adds clarity.
```

---

## 24. Highlight Rules

Highlight is local UI feedback.

Highlight should appear only when:

```text
Player is owner
Player is alive
LevelState is Playing
Valid interactable candidate exists
Player is not in QTE
Result modal is not active
```

Highlight should disappear when:

```text
Player moves away
Target becomes invalid
Player enters QTE
Player dies
Result modal opens
Player picks up target
Target is consumed
```

---

## 25. Press E Hint Rules

The Press E hint should be short.

Recommended hints:

| Situation                          | Hint                    |
| ---------------------------------- | ----------------------- |
| Empty hands near ingredient        | Press E: Pick up        |
| Empty hands near recipe book       | Press E: Read recipe    |
| Empty hands near cauldron          | Press E: Inspect        |
| Holding ingredient near cauldron   | Press E: Add ingredient |
| Holding ingredient near ingredient | Hands full              |
| Cauldron before recipe reveal      | Find recipe first       |
| Wrong ingredient                   | Wrong ingredient        |
| Duplicate ingredient               | Already added           |

---

## 26. UI Interaction Rules

UI buttons are separate from world interactions.

UI buttons may include:

```text
Create Room
Join Room
Ready
Start Game
Retry
Main Menu
Quit
Copy Lobby Code
```

World interaction rules do not apply to UI buttons.

However, UI buttons must still respect game state and network state.

Examples:

```text
Start Game disabled if players < 2.
Start Game disabled if not all players ready.
Join button disabled until Unity Services are signed in.
Retry disabled or synchronized depending on implementation.
```

---

## 27. Interaction Implementation Order

Recommended implementation order:

```text
1. Define IInteractable interface.
2. Create PlayerInteractor local scanner.
3. Add highlight support.
4. Implement Ingredient interaction.
5. Implement PlayerInventory held item state.
6. Implement Throw G.
7. Implement RecipeBook interaction.
8. Implement Cauldron interaction.
9. Add interaction priority scoring.
10. Add blocked-state checks.
11. Add feedback messages.
12. Add authority validation.
13. Test with 2 clients.
```

---

## 28. Testing Checklist

## 28.1 Basic Interaction Tests

```text
[ ] Empty-handed player can pick up ingredient.
[ ] Player holding ingredient cannot pick up second ingredient.
[ ] Player can throw held ingredient with G.
[ ] Thrown ingredient can be picked up again.
[ ] Empty-handed player can read recipe book.
[ ] Recipe appears for all players.
[ ] Player can insert correct ingredient into cauldron.
[ ] Cauldron counter updates for all players.
[ ] Wrong ingredient does not increase counter.
[ ] Duplicate ingredient does not increase counter.
```

---

## 28.2 Multiplayer Interaction Tests

```text
[ ] Two players cannot duplicate same ingredient.
[ ] If two players pick same ingredient, only one succeeds.
[ ] Held item appears correctly on remote client.
[ ] Held item icon appears above correct player.
[ ] Thrown item appears correctly on remote client.
[ ] Cauldron counter remains same on all clients.
[ ] Recipe reveal is visible to all clients.
[ ] Interaction remains valid in macOS .app + Editor test.
```

---

## 28.3 Blocked State Tests

```text
[ ] Player cannot interact during QTE.
[ ] Player cannot throw during QTE.
[ ] Player cannot cast spells during QTE.
[ ] Player cannot interact during Victory modal.
[ ] Player cannot interact during Defeat modal.
[ ] Dead player cannot interact.
[ ] Player cannot insert ingredient before recipe reveal.
[ ] Player cannot interact with consumed/despawned ingredient.
```

---

## 28.4 Edge Case Tests

```text
[ ] Player disconnects while holding ingredient.
[ ] Player dies while holding ingredient.
[ ] Ingredient thrown into wall does not disappear permanently.
[ ] Ingredient thrown near cauldron does not auto-insert.
[ ] Player standing near book and cauldron gets correct priority.
[ ] Player standing near two ingredients picks nearest/highest priority.
[ ] Line of sight blocks interaction through wall if enabled.
[ ] Interaction distance tolerance feels fair.
```

---

## 29. AI Implementation Rules

When asking AI to implement interaction logic, include this instruction:

```text
Read Docs/Technical_Architecture.md,
Docs/Networking_Authority_Model.md,
Docs/Data_Model_And_Config_Spec.md,
and Docs/Interaction_Rules_Matrix.md first.

Implement interactions according to the interaction matrix.

Do not let the client directly mutate gameplay state.
Use local detection only for highlight and candidate selection.
Use ServerRpc for gameplay interaction requests.
Authority must validate player state, target state, distance, inventory, level state, and object rules.
Do not modify NetworkManager.
Do not rename scenes.
Use namespace WandWars.
```

---

## 30. Example AI Prompt

Use this prompt for implementing the first interaction system:

```text
Read Docs/Technical_Architecture.md,
Docs/Networking_Authority_Model.md,
Docs/Data_Model_And_Config_Spec.md,
and Docs/Interaction_Rules_Matrix.md first.

Implement PlayerInteractor and IInteractable for Wand Wars: Potion Panic.

Requirements:
- Owner client scans nearby interactables using Physics2D.OverlapCircleAll.
- Use interactionRadius and interactableLayerMask from PlayerConfig.
- Select one target using the priority rules from Interaction_Rules_Matrix.md.
- Show highlight only on the selected target.
- Pressing E sends InteractServerRpc(NetworkObjectReference target).
- Authority validates player state, target state, distance, inventory, and LevelState.
- Support Ingredient, RecipeBook, and Cauldron as MVP interactables.
- Do not implement optional objects like doors or NPCs.
- Do not modify NetworkManager.
- Do not rename existing scenes.
- Use namespace WandWars.
- Return only required C# files.
```

---

## 31. Definition Of Done

The interaction rules are correctly implemented when:

```text
[ ] PlayerInteractor selects only one valid target.
[ ] Highlight appears only on the selected valid target.
[ ] E picks up ingredient when empty-handed.
[ ] E reveals recipe book when recipe is hidden.
[ ] E inserts held ingredient into cauldron when valid.
[ ] E does not pick up second ingredient.
[ ] G throws held ingredient.
[ ] Wrong ingredient does not increase cauldron counter.
[ ] Duplicate ingredient does not increase cauldron counter.
[ ] Recipe must be revealed before cauldron accepts ingredients.
[ ] QTE blocks all normal interactions.
[ ] Victory and Defeat block all normal interactions.
[ ] Dead players cannot interact.
[ ] Authority validates all gameplay-critical interactions.
[ ] Two clients cannot duplicate one ingredient.
[ ] Cauldron counter is identical on all clients.
[ ] Recipe reveal is identical on all clients.
[ ] macOS Editor + .app test passes for pickup, throw, recipe, and cauldron.
```

---

## 32. Final Rule

The interaction system must stay simple.

Prefer:

```text
One contextual E button
One held item
Clear priority rules
ServerRpc validation
Local-only highlight
Networked final state
Readable feedback
Small focused classes
```

Avoid:

```text
Multiple competing interaction buttons
Backpack inventory
Auto-inserting thrown items into cauldron
Client-owned gameplay state
UI-owned gameplay state
Unvalidated pickup
Duplicate item ownership
Complex interaction combos before MVP
```

The MVP interaction goal is:

```text
A player can understand and use the core loop without tutorial:
find recipe book, pick up ingredient, carry or throw it, add it to cauldron, and see clear feedback for success, wrong actions, and blocked states.
```
