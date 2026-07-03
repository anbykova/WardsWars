# Art Bible – Wand Wars: Potion Panic

**Location:** `Docs/ArtBible.md`  
**Purpose:** Turn the approved art direction into concrete production specifications. This document defines exactly how characters, environments, ingredients, UI, VFX, and Unity import settings should be produced. All subsequent asset creation, level design, and prefab setup tasks must reference this document.

---

## 1. Global Asset Rules

| Rule | Production Specification |
| :--- | :--- |
| **File Format** | **PNG** (24-bit with alpha channel) for sprites, sheets, and UI elements. **WAV** (uncompressed, 16-bit, 44.1kHz) for sound effects. **OGG** (quality 5-7) for loops and background music. |
| **Pixels Per Unit (PPU)** | **16 PPU** is the official target for all in-game sprites, tilemaps, and world props. UI elements may use **32 PPU** for high resolution scaling. |
| **Filter Mode** | **Point (no filter)** to maintain crisp pixel boundaries and prevent blurring. |
| **Compression** | **None** or **High Quality / Low Compression** for all core sprites to prevent color artifacting. |
| **Sprite Mode** | **Single** for standalone props, UI icons, and single world items. **Multiple** for character sheets, tilesets, and VFX sprite sheets. |
| **Pivot Point** | **Center** for player characters, floating items, and projectile VFX. **Bottom-Center** for static ground-placed props (e.g., pillars, bookshelves) to enable accurate sorting. |
| **Asset Naming Convention**| * `spr_<name>`: Standalone static sprites.  <br> * `anim_<name>`: Animation clips.  <br> * `vfx_<name>`: Visual effects and sheets.  <br> * `icon_<name>`: UI-only icons.  <br> * `tile_<name>`: Tilemap source tilesets.  <br> * `pf_<name>`: Unity Prefabs. |
| **Licensing Constraint** | Only original, self-made assets, AI-generated assets with verified commercial rights, or CC0/public domain assets are permitted in production. |

---

## 2. Characters Specification

### Visual Design
* **Player Count:** 4 color variants: Red, Blue, Green, Yellow.
* **Sprite Size:** 32x32 px canvas (character occupies approx. 18x24 px).
* **Silhouette:** Large head (chibi style), short robes, carrying a small visible wand in hand, simple feet (no detailed toes/shoes).
* **Unity Components:** `SpriteRenderer`, `Animator`, `NetworkObject`, `Rigidbody2D`, `BoxCollider2D` (for feet physics), `CircleCollider2D` (for trigger interactions).

### Character Animations
* **Required Animations:** Idle, Run (4-direction), Carry (carrying ingredient), Cast (spell casting), Hurt, Death/Faint.
* **Frame Limits:**
  * Idle: 2–4 frames
  * Run: 4–6 frames per direction
  * Cast: 3–5 frames
  * Hurt: 2 frames
  * Death/Faint: 4–6 frames

### Character Animation Naming Convention

| State | Naming Example |
| :--- | :--- |
| **Idle Down** | `anim_player_red_idle_down` |
| **Run Up** | `anim_player_blue_run_up` |
| **Carry Side** | `anim_player_green_carry_side` |
| **Cast Down** | `anim_player_yellow_cast_down` |
| **Hurt (Common)** | `anim_player_common_hurt` |
| **Death/Faint (Common)** | `anim_player_common_faint` |

---

## 3. Ingredients Specification

All ingredients must be readable as small 16x16 px icons floating above a player's head and on the cauldron UI slots.

| Ingredient | Visual Description | Color Cue | Readability Strategy |
| :--- | :--- | :--- | :--- |
| **Mandrake Root** | Twisted root shape with a tiny screaming face outline and green leaves at the top. | Green / Brown | Dark outlines on leaves to stand out from walls. |
| **Dragon Scale** | A single glowing, almond-shaped scale with segmented reflective plates. | Gold / Orange | High contrast specular pixel in center. |
| **Phoenix Tear** | A glowing, drop-shaped vial containing swirling warm liquid. | Cyan / Blue | White outer outline to make it pop against dark tiles. |
| **Newt Eye** | A circular eyeball with a prominent black pupil inside a small glass jar. | Green | Light reflection highlight on the glass container. |
| **Moon Mushroom** | A round, fat mushroom cap with small glowing spots on top. | Purple / Blue | Soft outer glow pixel outline. |
| **Bat Wing** | A double-webbed wing silhouette, thin but stylized. | Dark Violet | Distinct jagged outline to distinguish from shadow tiles. |
| **Crystal Dust** | A small, sparkling pile of crystal shards with particle sparkles. | White / Cyan | Alternating highlight pixels for a sparkling effect. |
| **Spider Venom** | A round potion bottle with a green skull/danger symbol on the label. | Toxic Green | Bright saturated green body with dark border. |

---

## 4. Enemies and Traps Specification

| Asset | Visual Design | Required States |
| :--- | :--- | :--- |
| **Flying Book** | An open book flapping its pages like wings. Angry glowing eyes on the cover, a loose red bookmark acting as a tongue. | * Idle  <br> * Fly  <br> * Attack  <br> * Stunned  <br> * Reflected (by Protego) |
| **Spider** | A round, dark-segmented body with 8 visible creeping legs and glowing red or green eyes. | * Idle  <br> * Walk  <br> * Chase  <br> * Stunned  <br> * Slowed (by Leviosa) |
| **Spider Nest** | A white web cocoon sac pulsing with a toxic green/orange warning color. | * Idle  <br> * Warning (faster pulse)  <br> * Explosion cloud (despawning)  <br> * Cooldown (depleted state) |
| **Moving Stairs** | A modular segment of stone or wooden stairs with bright magical arrow indicators. | * Direction A  <br> * Direction B  <br> * Shifting Transition (rotation/movement) |

---

## 5. Level Production Guidelines

### Level 01: Forbidden Library
* **Mood & Palette:** Warm, dusty, magical, cozy but tense. Dominated by warm browns, parchment gold, dark red, and dusty violet.
* **Tileset:** Polished wooden floor tiles, stone wall columns, red carpets, candle stands.
* **Props:** Large wooden bookshelves, scattered scrolls, floating book stacks, reading desks.
* **Visibility Rule:** Flying books (purple/blue covers) must contrast strongly with floor tiles (warm brown) and bookshelves.

### Level 02: Spider Dungeon
* **Mood & Palette:** Cold, damp, webbed, spooky. Dominated by dark blues, moss green, deep purple, and toxic green.
* **Tileset:** Cracked damp stone floors, green moss wall overlays, web clusters, water puddles.
* **Props:** Cocoon piles, bones, broken wooden chests, glowing mushrooms, locked web gates.
* **Visibility Rule:** Player casting `Lumos` must create a bright circular light mask (2D stencil/mask) that reveals hidden items and slows enemies.

### Level 03: Moving Stairs Hall
* **Mood & Palette:** Magical architecture, high-altitude halls. Stone gray walls, blue shadow tiles, golden signs, and bright magical blue path indicators.
* **Tileset:** Light stone tiles, stair segments, wooden railings, golden direction arrow signs.
* **Props:** Floating candles, portraits, magical gears, platform mechanisms.
* **Visibility Rule:** Shifting arrows on moving platforms must remain highly visible (golden yellow) even when players cast spells nearby.

---

## 6. UI and HUD Specification

* **Timer:** Placed at top-center. Large, clean pixel font. Normally white; turns red and pulses (scale animation) when time drops below 30 seconds.
* **Objective Text:** Centered below the timer. Short instructions: `Find Recipe`, `Collect Ingredients (1/4)`, `Complete QTE!`.
* **Player Panel:** Set in the HUD corners. Displays player's selected avatar color, custom name, 5 hearts, and a small slot showing the currently held ingredient icon.
* **Recipe Panel:** Placed in the upper-middle HUD. Displays 4 circular slots containing the icons of the required ingredients. Complete ingredients are checked off or grayed out.
* **QTE Overlay:** Darkens the gameplay screen by 50% opacity. Displays a large arrow prompt (`▲`, `▼`, `◄`, or `►`) centered for the local player, and a shrinking progress bar representing the 5-second timeout.
* **Result Modal:** A centered menu displaying `Victory` or `Defeat` with descriptive text (e.g., "The potion exploded!", "Academy Saved!"). Provides large, readable `Retry` and `Return to Lobby` buttons.

---

## 7. Layer Sorting Structure

| Layer Name | Order in Layer Range | Purpose / Contents |
| :--- | :--- | :--- |
| **Background** | -100 to -50 | Floor tiles, carpets, grates, static hazard indicators. |
| **GroundProps** | -49 to -10 | Low props (puddles, webs, floor scrolls, low chests). |
| **Characters** | 0 (Y-sorting enabled) | Players, enemies, NPCs, moveable props (e.g., stairs, cauldrons). |
| **HeldItems** | 1 to 5 | Ingredient icons floating above player heads. |
| **VFX** | 10 to 50 | Spell projectiles, explosions, shield bubbles, dust puffs. |
| **Foreground** | 60 to 100 | Tall walls, column overlays, hanging chandeliers. |
| **UI** | Screen Space Overlay | HUD, QTE prompts, menu screens, and modals. |

---

## 8. Unity Import Settings for 2D Pixel Art

All imported textures must strictly use the following settings in the Unity Inspector to prevent filtering artifacts:

```text
Texture Type: Sprite (2D and UI)
Sprite Mode: Single or Multiple (based on sheet)
Pixels Per Unit: 16 (or 32 for UI sprites)
Mesh Type: Tight
Extrude Edges: 1
Generate Mip Maps: Disabled (Off)
Filter Mode: Point (no filter)
Wrap Mode: Clamp
Compression: None
```

*All sprite sheets must be packed into a **Sprite Atlas** grouped by category (e.g., `Atlas_Characters`, `Atlas_UI`, `Atlas_Ingredients`, `Atlas_Environment`) to optimize draw calls.*

---

## 9. Folder Convention

All game assets must be placed inside the standard folder structure:

```text
Assets/
└── _Project/
    ├── Art/
    │   ├── Characters/     # Robed player sheets and animations
    │   ├── Enemies/        # Flying books, spiders, nests
    │   ├── Environment/    # Floor tilesets, wall assets, prop sheets
    │   ├── Ingredients/    # Ingredient sprites and icons
    │   ├── UI/             # HUD overlays, buttons, icons, modals
    │   └── VFX/            # Spell effects and particle textures
    ├── Documentation/
    │   └── Preproduction/  # Vision, Gameplay, Art Direction, Art Bible
    ...
```

---

## 10. Placeholder Asset List

For development phase, use these temporary placeholder colors/shapes:
1. **Player Placeholders:** 32x32 capsules colored Red, Blue, Green, Yellow with a white pointer facing direction.
2. **Cauldron Placeholder:** A 64x64 grey circle with a counter text in center.
3. **Recipe Book Placeholder:** A 32x32 brown square.
4. **Ingredient Placeholders:** 16x16 squares colored according to the color cues (e.g., Toxic Green for Spider Venom).
5. **Enemy Placeholders:** Purple squares for Flying Books, Orange circles for Spiders.
6. **VFX Placeholders:** Saturated colored circles (e.g., yellow circles for Lumos, blue arcs for Protego).

---

## 11. Production Pipeline

1. **Reference Check:** Generate AI concepts/references only as guides. Keep final production pixel art clean and original.
2. **IP Safety Check:** Verify that no visual symbols resemble protected franchises (no sorting hats, house crests, specific wand movements, or house scarves).
3. **Sprite Import:** Import PNG assets into Unity and apply the **Unity Import Settings** defined in Section 8.
4. **Animation Setup:** Build animation clips using the character naming conventions in Section 2, and compile them in the corresponding Animators.
5. **Prefab Assembly:** Update prefabs through controlled asset overrides in the editor. **Do not modify working scene structures or networking logic during art updates.**
6. **Retina & Layout QA:** Verify that the UI layouts scale cleanly on macOS Retina displays and do not blur during window scaling.

---

## 12. Non-Modification Constraint

> [!IMPORTANT]
> **This Art Bible is an additive configuration document.**  
> Already completed setup, networking logic, input management assemblies, and scene build mappings must **never** be renamed, refactored, or modified for art tasks. All visual testing must be done using separate Art/Test or Prototype prefabs until approved.
