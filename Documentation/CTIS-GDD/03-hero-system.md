# Hero System

## Hero Types
| Type | Role | Figma color |
|---|---|---|
| **Barrier** | Tanks | Yellow |
| **Gladiator** | Duelists and main damage dealers | Red |
| **Commander** | Battlefield controllers | Blue |
| **Guardian** | Supports and healers | Green |

Hero Types are separate from Labels (see `04-labels.md`).

## Abilities per Hero

**Primary Attack (Left Click)**
The hero's standard attack, melee or ranged. Barrier, Commander and Guardian heroes each use one archetype from the universal Primary Attack pool; Gladiators have unique Primary Attacks. Full system: `03-1-primary-attacks.md`.
- _Exceptions: Zga (Barrier, cannonball weapon) and Kart (Guardian, card deck) have unique Primary Attacks defined by their Passives._

**Roll (Shift)**
A forward dash. Every hero has one. 1 charge, 8 s cooldown (5 s for Commanders).

**Feature**
A special modification that depends on the Hero Type:
| Type | Feature |
|---|---|
| Gladiator | A unique Primary Attack, with its own upgrades in each Stage. |
| Commander | Roll modification. |
| Barrier | **Block** added on Right Click. |
| Guardian | Teleport to an ally (Space). Each Guardian adds a unique effect when using it on an ally. |

- **Space** is used only by Guardians, for now.
- **Block (Barrier, Right Click):** an instant parry (window TBD) with a 1.5 s cooldown. A successful Block halves the cooldown. Only Barriers can Block with Right Click; heroes of other types may still have Block effects inside their skill kits.

**Passive**
Always on, or triggered automatically by conditions.

**Final Passive**
Activated when the hero sacrifices themselves. Can buff and empower surviving allies, and can include actives. _In development: no hero has an established Final Passive yet._

**Skill 1 & Skill 2**
Activated abilities with cooldowns. Each can have its own mini-passive.

**Ultimate**
A strong, high-cooldown ability. Each Ultimate is flagged **Stealable** or **Non-Stealable** (whether the Family boss's Youngest can steal it).

## Crowd Control Tools
- **Cleanse:** some heroes can remove crowd control effects (e.g., Stun) from allies (e.g., OK's Forest Bond, Anaporta's Skill 2, Locada's Purifying Relic, CB's Ultimate).

## Final Passive — Direction (details pending)
The sacrifice concept is being reworked so the sacrificed player stays in the game:
- The sacrificed hero still leaves a passive to the remaining teammates.
- They also gain a limited active kit — one skill and one ultimate-like ability — cast from an elevated, overhead perspective (reference: Hela in Marvel Rivals).

## Hero Kit Template
- Hero Type, Range, Difficulty & Labels
- Feature
- Primary Attack (pool archetype, or unique for Gladiators)
- Passive
- Final Passive
- Skill 1 (+ mini-passive)
- Skill 2 (+ mini-passive)
- Ultimate (Stealable / Non-Stealable)

## Roster
| Hero Type | File | Documented heroes |
|---|---|---|
| Gladiator | `03-2-roster-gladiator.md` | Kerem, Yeliz, Bay, AP, Mui, Sta, Shi, Qiwaci |
| Barrier | `03-3-roster-barrier.md` | Erdem, Zga, Ironworks, Ug, Drago, Güno, Horo, Elastikya |
| Commander | `03-4-roster-commander.md` | Bahadır, OK, Barış, Scha, Anaporta, Locada |
| Guardian | `03-5-roster-guardian.md` | CB, TL, Kart, Gobluna, Bult, Scy, Wiro |
