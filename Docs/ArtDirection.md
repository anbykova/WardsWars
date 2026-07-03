# Art Direction – Wand Wars: Potion Panic

**Location:** `Docs/ArtDirection.md`
**Purpose:** Define the visual direction before producing assets. The aim is a clear, original 16-bit-inspired pixel-art magic academy style that works in a top-down/angled 2D view, is readable in online chaos, and is feasible for a solo developer or tiny team.

---

## Visual Positioning

- **Not a clone of Harry Potter** – Use generic magic academy fantasy, no protected names, house crests, music, characters, or direct visual symbols.
- **Inspired by Overcooked-like games** – Readability and cooperative chaos presented in 2D pixel art.
- **Tone** – Cute, tense, funny, magical, readable, slightly spooky in dangerous zones.
- **Production Goal** – Assets must be simple enough to create, animate, and replace in Unity without large rework.

---

## Camera and Composition

| Area | Decision |
|------|----------|
| **Camera Type** | 2D top-down or slight top-down perspective (not complex isometric 3D). |
| **Pixel Perfect** | Use **Pixel Perfect Camera**. Pick one PPU target and keep it consistent. |
| **View Priority** | Gameplay readability over decorative detail. |
| **Level Framing** | Each level should fit mostly within one screen or use a camera that keeps all players readable. |
| **UI** | HUD must remain readable on Retina and 16:10 MacBook screens. |

---

## Pixel-Art Target

| Asset Type | Suggested Size | Notes |
|-------------|----------------|-------|
| **Player Sprite** | 24x24 or 32x32 px | Large head/robe silhouette, clear color identity. |
| **Ingredient Icon** | 16x16 px | Readable above head and in HUD. |
| **Tile** | 16x16 px | Classic 16-bit tile size; use 2D Tilemap. |
| **Large Prop** | 32x32 to 64x64 px | Cauldron, bookcases, stairs, altars. |
| **Spell VFX** | 16x16 to 64x64 px sheet | Simple flashes, circles, projectiles, bubbles. |
| **UI Icon** | 16x16 or 24x24 px | Hearts, spells, QTE arrows, ingredients. |

---

## Color Direction

| Theme | Palette Direction | Usage |
|-------|-------------------|-------|
| **Magic Academy** | Warm browns, gold, dark red, muted purple. | Main menu, central hall, cozy magic identity. |
| **Forbidden Library** | Brown, burgundy, gold, candle yellow, dusty violet. | Bookshelves, old floors, animated books. |
| **Spider Dungeon** | Dark blue, green, purple, sickly cyan. | Danger, hidden spiders, Lumos contrast. |
| **Moving Stairs Hall** | Stone gray, blue shadows, gold signs, magic glow. | Navigation and moving-platform readability. |
| **Players** | Red, blue, green, yellow. | Immediate 2-4 player recognition. |
| **Danger** | Red/orange pulses. | Trap warning, explosion, low health. |

---

## Character Style

- **Design** – Small magical students with oversized heads and clear robe silhouettes.
- **Colors** – Each player has a distinct robe color: red, blue, green, yellow.
- **Avoid** – Direct resemblance to known franchise characters. Use generic hair, hats, scarves, glasses, and wand shapes.
- **Animation Priority** – Readability: idle, run (4-direction), carry, cast, hurt/death.
- **Held Ingredient** – The icon above the head is more important than detailed hand animation.

---

## Environment Style

- **Structure** – Levels are tilemap-based rooms connected by corridors.
- **Readability** – Backgrounds should support gameplay routes: floors, walls, obstacles, and danger zones must be easy to distinguish.
- **Decoration** – Allowed only if it does not hide ingredients, enemies, or players.
- **Modularity** – Use repeated modular tiles: floor, wall, corner, door, shelf, web, stair, magic sign, window, candle.

---

## VFX and Feedback Style

| Action | Visual Feedback |
|--------|-----------------|
| **Pickup** | Small sparkle and item icon appears above player. |
| **Throw** | Short motion trail or dust puff. |
| **Correct Ingredient** | Cauldron bubble, slot glow, counter update. |
| **Wrong Ingredient** | Red puff, reject bounce, small warning sound. |
| **QTE Start** | Screen overlay, cauldron glow, input icon. |
| **Explosion** | Bright circular burst, smoke cloud, camera shake, knockback. |
| **Lumos** | Soft circular light around player. |
| **Protego** | Arc shield in front of player. |
| **Stupefy** | Fast projectile flash. |
| **Leviosa** | Upward swirl and floating shadow. |

---

## AI Concept Prompt Templates

Use AI-generated art as concept/reference only. Final production assets must be checked for consistency, readability, and IP safety.

- **Character Prompt** – "cute original pixel art magic academy student, top-down 2D game sprite, 32x32, colorful robe, small wand, readable silhouette, no famous characters, no franchise symbols, transparent background".
- **Library Prompt** – "16-bit pixel art magical library level, top-down 2D tilemap, warm candle light, bookshelves, readable paths, cozy chaotic co-op game environment, original fantasy academy".
- **Dungeon Prompt** – "dark blue and purple pixel art spider dungeon, 2D tilemap, glowing mushrooms, webs, readable paths, small hazards, original fantasy game".
- **UI Prompt** – "pixel art co-op game HUD icons, hearts, potion ingredients, spell icons, QTE arrows, clean readable 16-bit style, transparent background".

---

## Technical Specification

1. Create **ArtDirection.md** under `Docs` or `Assets/_Project/Documentation`.
2. Define camera, pixel size, PPU direction, palette, character style, environment style, VFX style, and UI readability rules.
3. Create a small moodboard folder under `Assets/_Project/Art/References` or outside `Assets` if references should not be imported.
4. Generate or collect 3-5 concept references for each major category: characters, library, dungeon, stairs, UI.
5. Reject any reference that looks too close to protected franchise material.
6. Do not replace existing Unity prefabs yet; this task approves style only.

---

## Acceptance Criteria

- [ ] **ArtDirection.md** exists.
- [ ] Visual style is defined as original 16-bit/top-down pixel art.
- [ ] Camera and pixel-art scale direction are documented.
- [ ] Palette direction is defined for players and all 3 levels.
- [ ] AI prompt templates are included.
- [ ] IP safety rules are included.
- [ ] No existing completed Unity setup/networking files are modified.

---

## macOS Notes

- **Readability** – Check art readability on MacBook Retina scaling, not only 1920x1080 screenshots.
- **UI Text** – Avoid tiny UI text; pixel fonts must remain readable at 1440x900 and 1728x1117 window sizes.
- **Pixel Perfect Camera** – Confirm it does not blur when resizing macOS windows.

---

*The document is now complete and ready for review. All subsequent art and design work should reference this file to ensure alignment with the visual direction and acceptance criteria.*