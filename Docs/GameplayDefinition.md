# Gameplay Definition – Wand Wars: Potion Panic

**Location:** `Docs/GameplayDefinition.md`  
**Purpose:** Define the complete playable loop, player actions, multiplayer responsibilities, rules, failure states, difficulty scaling, and UX expectations. This document establishes testable rules for the MVP.

---

## Main Gameplay Loop Flow

```mermaid
flowchart TD
    A[Start: Lobby] --> B[Load Level]
    B --> C[Find & Read Recipe Book]
    C --> D[Collect & Deliver 4 Required Ingredients]
    D --> E[Check: 4/4 Ingredients added to Cauldron?]
    E -- Yes --> F[Trigger Cauldron QTE Phase]
    E -- No --> D
    F --> G{QTE Inputs Correct?}
    G -- All Correct --> H[Victory Result Modal]
    G -- Any Incorrect or Timeout --> I[Cauldron Explosion & Deduct 1 Heart]
    I --> J{Any Hearts Remaining?}
    J -- Yes --> D
    J -- No --> K[Defeat Result Modal]
    H --> L[End: Return to Lobby or Retry]
    K --> L
```

---

## Core Gameplay Loop Details

| Step | Player Action | System Response |
| :--- | :--- | :--- |
| **1. Lobby** | Create room or join by code. | Players appear in lobby list, color assigned randomly, level selected. |
| **2. Start level** | All ready, start game. | Selected level loads for all players. |
| **3. Find recipe** | Player interacts with recipe book using `E`. | Recipe UI appears for all players. |
| **4. Collect ingredients** | Players search, pick up, and throw ingredients. | Held item icon appears above player; ingredients sync for all. |
| **5. Brew** | Players add 4 required ingredients to cauldron. | Cauldron counter updates `0/4` ➔ `4/4`. |
| **6. QTE** | Each player presses assigned arrow key. | All correct = victory. Any wrong/missing input = cauldron explosion. |
| **7. Result** | Players choose retry/menu. | Level state resets or returns to lobby. |

---

## Minute-to-Minute Player Experience

* **Central Objective:** Players start together near the cauldron, immediately understanding it as the primary delivery target.
* **Information Lock:** The recipe book creates the first team task: someone must find and read it before ingredient collection becomes meaningful.
* **Coordination & Splits:** Players split up to cover different areas of the level, generating communication pressure under a ticking timer.
* **Threat Mitigation:** Enemies and traps interrupt simple delivery routes, forcing improvisation and spell usage.
* **High-Volatility Plays:** Throwing ingredients lets players recover time, but introduces the risk of funny mistakes (e.g., throwing items into traps or pits).
* **Final QTE Climax:** The final QTE creates a shared high-pressure moment where a single mistimed keypress by one player triggers a comedic group disaster.

---

## Controls & Spells

| Action | Key | Gameplay Purpose | Blocked during QTE? |
| :--- | :--- | :--- | :--- |
| **Move** | `W`,`A`,`S`,`D` | Top-down 2D navigation. | **Yes** |
| **Interact** | `E` | Context-sensitive pick up, place, or trigger. | **Yes** |
| **Throw** | `G` | Throw held ingredient forward in direction of facing. | **Yes** |
| **Lumos** | `L` | Cast light radius to reveal hidden traps/enemies. | **Yes** |
| **Protego** | `P` | Create frontal shield blocking incoming hazards. | **Yes** |
| **Stupefy** | `S` | Fire stun projectile to disable enemies temporarily. | **Yes** |
| **Leviosa** | `V` | Lift and pull objects or slow down moving enemies. | **Yes** |
| **QTE Inputs** | Arrow Keys (`▲`,`▼`,`◄`,`►`) | Input assigned arrows to complete the potion. | **No** |

---

## Game Rules

* **Information Pre-requisite:** The level cannot be completed before the recipe is revealed by interacting with the Recipe Book.
* **Filter Matching:** The cauldron accepts **only** the ingredients required by the active recipe.
* **Fixed Recipe Length:** Each recipe requires exactly **4 ingredients** in the MVP.
* **Inventory Constraint:** Each player can hold only **one ingredient** at a time.
* **QTE Fail Penalty:** Incorrect QTE input or QTE timer expiration triggers a cauldron explosion.
* **Explosion Impact:** An explosion removes **1 heart** from every living player and resets the cauldron ingredients to `0/4`.
* **Collective Responsibility:** If **any** player reaches 0 hearts, the team loses. There is no individual recovery; either all survive or all fail.
* **UI Equality:** The HUD and modals must use equal, team-centric language (avoid host-only text at all times).

---

## Multiplayer Flow

| State | What Players See | Technical Expectation |
| :--- | :--- | :--- |
| **Boot** | Auth/loading status. | Unity Services and anonymous auth complete before Lobby buttons activate. |
| **Main Menu** | Magical corridor, level selection buttons. | 3 levels available immediately. |
| **Lobby** | Room code, player list, ready states. | 2–4 players, unique random colors, ready state synchronization. |
| **Playing** | HUD, level timer, team hearts, active recipe. | `NetworkVariables` and `ClientRpc` keep player positions and level states synchronized. |
| **QTE** | Local assigned QTE button overlay. | Movement and spells blocked for all players. |
| **Result** | Victory/Defeat modal. | Retry/Menu transition flow synchronized across all clients. |

---

## Difficulty Scaling (2 / 3 / 4 Players)

| Player Count | Ingredient Placement | Enemies | Traps | Timer |
| :--- | :--- | :--- | :--- | :--- |
| **2 Players** | Closer spawn points, fewer distant objectives. | Reduce count by ~40%. | Slower trap intervals. | Base level timer + 10 seconds. |
| **3 Players** | Standard distribution. | Standard count. | Standard trap speed. | Base level timer (Standard). |
| **4 Players** | Full map distribution. | Maximum count. | High trap density & speed. | Base level timer (Standard). |

---

## Victory and Defeat

* **Victory:** Cauldron receives all 4 correct ingredients, and **every** active player submits their assigned QTE input correctly within the time window.
* **Defeat:** Any of the following occurs:
  1. Any player's health reaches **0 hearts**.
  2. The level **timer reaches 0**.
  3. An unrecoverable player disconnection occurs.
* **Recoverable Failure:** Wrong ingredient attempts (rejected at cauldron), enemy hits (temporary stun/knockback), trap slowing effects, and failed QTE explosions while the team has at least 1 heart remaining.

---

## Level Identity Summary

| Level Name | Main Threat | Gameplay Identity |
| :--- | :--- | :--- |
| **Forbidden Library** | Flying books | Open central hall with library routes. Learn basic movement, pickup, and book enemies. |
| **Spider Dungeon** | Spiders and nests | Dark corridors, Lumos usefulness, web slow-zones, and pressure from close-combat enemies. |
| **Moving Stairs Hall** | Moving stairs | Route disruption, timing blockades, traffic jams, and mixed enemy pressure. |

---

## Test Cases Checklist (QA Rules)

* [ ] **Recipe Reveal:** Interacting with the book displays the recipe UI for all connected clients. Cauldron refuses ingredients before this step.
* [ ] **Pickup & Delivery:** Players can pick up ingredients. Placing it in the cauldron increments the counter ONLY if the ingredient matches the recipe.
* [ ] **Throwing:** Throwing an ingredient syncs its trajectory across the network.
* [ ] **Cauldron Counter:** Adding a correct ingredient updates the synced counter for all players (e.g., `1/4` ➔ `2/4`).
* [ ] **QTE Trigger:** Reaching `4/4` locks player movement/spells and opens the QTE interface.
* [ ] **QTE Success:** All players hitting correct arrows within the window triggers the Victory Modal.
* [ ] **QTE Failure:** A wrong arrow or timeout triggers a camera shake, particle explosion, subtracts 1 heart, resets cauldron to `0/4`, and unlocks movement.
* [ ] **Shared Defeat:** A player taking damage when the team has 1 heart left triggers the Defeat Modal for all players.

---

## Suggested Classes for Implementation

* `LevelManager` – Controls level state, timer, and win/loss transitions.
* `RecipeManager` / `RecipeConfig` – Manages active recipe generation and validations.
* `PlayerInteractor` – Scans for nearest interactable objects (E).
* `PlayerInventory` – Tracks the currently carried ingredient or item.
* `Cauldron` – Synced network object that receives ingredients and triggers the QTE phase.
* `QTEManager` – Randomly distributes arrow prompts to active clients and evaluates inputs.
* `PlayerHealth` – Synced team/player hearts and death flow triggers.
* `SpellCaster` – Handles spell inputs, projectile spawning, and cooldowns.

---

## macOS & Platform Notes

* **Controls:** Arrow keys and WASD must be tested on Mac keyboards. Avoid mapping critical controls to keys commonly intercepted by macOS (e.g., function keys or standard window shortcuts).
* **Display UI:** UI HUD layout must scale cleanly on Retina displays (16:10 aspect ratios: e.g., `1440x900`, `1728x1117`).
* **Pixel Perfect:** Pixel Perfect Camera scaling must keep sprites crisp and prevent blurring when macOS windows are resized.
