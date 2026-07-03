# Character Concepts – Wand Wars: Potion Panic

**Location:** `Docs/CharacterConcepts.md`  
**Purpose:** Establish design rules, sizes, animation sheets, behavior states, and visual requirements for playable characters (students), enemies, and traps. 

---

## 1. Core Character Design Rules

* **Compacted View:** The visual style is a 16-bit chibi pixel art style. Character silhouettes must stand out against background tiles.
* **Instant Readability:** A player must be able to identify within **0.5 seconds** their own character, what they are holding, and any nearby danger (enemies, traps, cauldrons).
* **IP Safety:** No house crests, branded scarves, sorting hats, or protected franchise names. The characters are generic, cute magic academy students.
* **Mechanical Equality:** All players are identical in terms of speed, hitboxes, and abilities in the MVP. Distinctions are purely cosmetic and color-based.

---

## 2. Character & Enemy Specs

| Object | Sprite Size | PPU | Collision Type | Pivot Point | Sorting Layer |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Player (Red/Blue/Green/Yellow)** | 24x32 or 32x32 px | 16 | `CapsuleCollider2D` (feet-only) | Bottom-Center | `Characters` |
| **Flying Book** | 24x24 px | 16 | `CircleCollider2D` (solid/trigger) | Center | `Characters` |
| **Spider** | 24x16 px | 16 | `CircleCollider2D` | Center | `Characters` |
| **Spider Nest** | 32x32 px | 16 | `CircleCollider2D` (trigger radius) | Center | `GroundProps` |
| **Held Ingredient Icon** | 16x16 px | 16 | None | Center | `HeldItems` |

---

## 3. Playable Characters (Students)

Each of the 2-4 players is assigned a random color variant upon entering the Lobby.

| Player Variant | Robe Color | Silhouette | Distinct Cosmetic Detail | Role in MVP |
| :--- | :--- | :--- | :--- | :--- |
| **Player Red** | Warm Red | Standard Robe | Gold wand and matching collar clasp | Player 1 / Random |
| **Player Blue** | Cold Blue | Standard Robe | Silver collar trim and wand | Player 2 / Random |
| **Player Green** | Forest Green | Standard Robe | Leather ingredient satchel on belt | Player 3 / Random |
| **Player Yellow** | Ochre Yellow | Standard Robe | Dark brown belt strap and buckle | Player 4 / Random |

---

## 4. Player Animations (MVP)

All players share the same animator setup using standard parameters:

| Animation State | Frame Count | Priority | Description | Animator Parameters |
| :--- | :--- | :--- | :--- | :--- |
| **Idle** | 2–4 | High | Gentle robe breathing animation. Static wand. | `IsMoving = false` |
| **Run 4-Dir** | 4–6 per dir | High | Top/Down/Left/Right run. Left/Right can be mirrored. | `MoveX` (float), `MoveY` (float), `IsMoving = true` |
| **Carry** | 2–4 | High | Hands raised, ingredient sprite displayed on `HeldItems` layer. | `HasItem = true` |
| **Cast Spell** | 3–5 | Medium | Short wand swing pointing toward facing direction. | `CastTrigger` (trigger) |
| **Hurt** | 2–3 | Medium | Character flashes white/red, knocked back by physics. | `HurtTrigger` (trigger) |
| **Death/Down** | 1–3 | Medium | Faints to the ground, small stars above head. | `IsDead = true` |

---

## 5. Enemies and Traps

| Object | Visual Idea | Animations | Readability Rule |
| :--- | :--- | :--- | :--- |
| **Flying Book** | Ancient spellbook with bat-like page wings and a single glowing red eye on the cover. | `Idle`, `Fly`, `Attack`, `Stunned` | Neon red/purple outline glow when attacking. Contrast with bookshelves. |
| **Spider** | Fat dark-shelled arachnid with glowing red compound eyes and moving legs. | `Walk`, `Chase`, `Stunned` | Eyes remain visible in dark dungeons; high contrast on stone floors. |
| **Spider Nest** | Web sac pulsing with toxic green or orange chemical energy. | `Idle`, `Warning`, `Explode` | Pulse frequency increases dramatically **0.8s** before exploding. |

---

## 6. Concept Art Reference Board

The following conceptual art references have been generated to establish the exact 16-bit pixel density and color styling for production.

### Player Characters
* **Concept Sheet:** [player_concept.png](file:///Users/bykovaa/Projects/WandWarsPotionPanic/Assets/_Project/Art/References/player_concept.png)
* *Prompt used:* Cute original magic academy student, 16-bit pixel art, top-down 2D game sprite, colored robes, transparent background.

### Flying Book (Enemy)
* **Concept Sheet:** [flying_book_concept.png](file:///Users/bykovaa/Projects/WandWarsPotionPanic/Assets/_Project/Art/References/flying_book_concept.png)
* *Prompt used:* Animated evil flying spellbook enemy, 16-bit pixel art, flapping pages, glowing red eyes, transparent background.

### Dungeon Spider (Enemy)
* **Concept Sheet:** [spider_concept.png](file:///Users/bykovaa/Projects/WandWarsPotionPanic/Assets/_Project/Art/References/spider_concept.png)
* *Prompt used:* Small dungeon spider, 16-bit pixel art, glowing red eyes, readable on dark floors, transparent background.

---

## 7. Non-Modification Constraint

> [!IMPORTANT]
> **This Character Concepts specification does not modify any networking or gameplay code.**  
> Already completed setup, multiplayer synchronization scripts (`NetworkPlayerSync`, etc.), input management assemblies, and scene build mappings must **never** be renamed, refactored, or modified for art tasks. All visual changes are applied strictly to child sprite renderers and animators on existing prefab variants.
