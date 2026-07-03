# Vision — Wand Wars: Potion Panic

> **Single source of truth for product direction.**  
> Every design, art, and engineering decision should trace back to this document.

---

## Elevator Pitch

**Wand Wars: Potion Panic** is a 2D online co-op chaos game for 2–4 players.  
A group of students in a magical academy must find recipes, collect unstable ingredients, survive enemies and traps, and brew dangerous potions together under time pressure.  
The fun comes from communication, panic, mistakes, recovery, and shared victory.

---

## Core Pillars

| Pillar | Meaning | Design Implication |
|--------|---------|---------------------|
| **Cooperation** | Players must coordinate roles and movement. | Objectives should be hard to complete alone but simple to understand. |
| **Chaos** | The level constantly creates small emergencies. | Enemies, traps, moving stairs, and wrong ingredients create *recoverable* problems. |
| **Readability** | The game must be understandable at a glance. | Large icons, clear player colors, visible QTE prompts, simple feedback. |
| **Magic Fantasy** | Theme creates nostalgia without copying protected IP. | Generic magic academy, potions, spellbooks, floating books, spiders, enchanted halls. |
| **Fast MVP** | First version must be playable quickly. | 3 levels, 8 ingredients, 4 spells, placeholder art, no tutorial/pause. |

---

## Target Audience

- Fans of cooperative chaos games: *Overcooked, Moving Out, Unrailed*, chaotic party co-op sessions.  
- Small friend groups wanting short 3–5 minute rounds with laughing, shouting, and mistakes.  
- Players who like cozy magical-school fantasy but **don't** require complex RPG progression.  
- Desktop players on **macOS and Windows** using keyboard controls.

---

## MVP Scope

| Area | MVP Decision |
|------|--------------|
| **Players** | 2–4 online players. |
| **Connection** | Create room, join by code (Direct IP / LAN for MVP; cloud services optional). |
| **Levels** | 3 levels available immediately: **Forbidden Library**, **Spider Dungeon**, **Moving Stairs Hall**. |
| **Core Interaction** | Move, pick up, throw, read recipe, add ingredient to cauldron. |
| **Potion Loop** | Recipe revealed by book → 4 ingredients → cauldron counter 0/4 → QTE → victory or explosion. |
| **Player Health** | 5 hearts per player. A player reaching 0 hearts triggers defeat. |
| **Spells** | Lumos, Protego, Stupefy, Leviosa. |
| **Enemies / Traps** | Flying books, spiders, spider nests, moving stairs. |
| **Progress** | Store number of completed levels / completed level IDs locally. |

---

## Out of Scope for MVP

- ❌ No dedicated server. Direct/LAN connection is used for initial MVP connectivity; one client still coordinates authority in Netcode for GameObjects.  
- ❌ No PlayStation build.  
- ❌ No tutorial flow.  
- ❌ No pause feature during online gameplay.  
- ❌ No character classes or permanent RPG progression.  
- ❌ No official franchise names, music, symbols, house emblems, or recognizable protected characters.  
- ❌ No custom account system beyond Unity anonymous authentication.  
- ❌ No procedural generation for MVP. Random ingredient spawn points are enough.

---

## Legal / IP Safety Note

**Use original magic-school identity only.**  
All names, visual motifs, spells, enemies, level themes, and lore must be generic fantasy tropes (e.g., "Forbidden Library," "Stupefy," "floating spellbooks," "spider nests"). No direct references to *Harry Potter*, *Little Witch Academia*, *Magicka*, or any other protected franchise. Music, icons, and UI must be original or sourced from CC0 / Unity Asset Store packages with clear commercial licenses.

---

## Success Criteria (Testable in a Real Build)

- [ ] A new player can understand the goal within **20 seconds**: find recipe → collect ingredients → brew potion.  
- [ ] Two players can **create a room, join by code, start any of the 3 levels**, and finish with **Victory or Defeat**.  
- [ ] The **first full loop** works without developer intervention:  
  `Lobby → Level → Recipe → Ingredients → QTE → Result Modal`.  
- [ ] Game feel communicates **chaos without becoming unreadable**.  
- [ ] Visual direction feels like an **original magical academy**, not a copy of an existing franchise.  
- [ ] The MVP builds and runs on **macOS as a `.app`** (and Windows as `.exe`).

---

## Technical Specification (for Documentation Task)

1. This file lives at `Docs/Vision.md` (also mirrored under `Assets/_Project/Documentation/Vision.md` if preferred).  
2. It contains the final elevator pitch, core pillars, MVP scope, out-of-scope list, IP safety note, and success criteria.  
3. **No Unity scene, prefab, or code changes** are required by this task.  
4. This document is **additive only** — it does not modify any completed technical work from the WND-001 – WND-008 range.

---

## Acceptance Criteria (for this Document)

- [ ] `Vision.md` exists in the repository.  
- [ ] Core pillars are listed and accepted.  
- [ ] MVP scope is explicit and testable.  
- [ ] Out-of-scope list prevents feature creep.  
- [ ] IP safety note is included.  
- [ ] No existing completed setup/networking work is modified.

---

## Non-Breaking Rules for Already Completed Technical Tasks

- Do **not** restructure existing Unity folders unless there is a clear broken state. Add art/pre-production files under the existing `_Project` structure when possible.  
- Do **not** rename scenes already created in the completed setup phase unless all Build Settings and references are updated intentionally.  
- Do **not** change Relay / Lobby / Authentication code for visual pre-production tasks.  
- Do **not** change `NetworkObject` prefabs only to test visual concepts. Use separate `Art/Test` or `Prototype` prefabs until the style is approved.  
- Use **additive documentation and placeholder assets first**. Replace placeholders with final art later through controlled Unity prefab updates.