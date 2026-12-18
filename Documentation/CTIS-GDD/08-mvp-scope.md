# MVP Scope — First Playable Demo

_Agreed 2026-12-18. This file defines what the first playable build contains. Anything not listed here is out of scope for the MVP._

## Goal
3–4 players start a run, each picks a hero, play the **Regular Stage** (Stage 1), collect Pixel Points, summon and defeat **Wall Weaver**, and see the **Demo Complete** screen. If the whole team dies, the run ends in **Game Over**.

- **Target length:** 12–15 min (~10 min horde, ~4 min boss fight).
- **Players:** 3–4 (plus a development-only solo mode for testing).
- **Player-count scaling:** with 3 players, all enemies, including Wall Weaver, have 80% HP and deal 80% damage.

## Heroes
Full kits (Feature, Primary Attack, Passive, Skill 1, Skill 2, Ultimate). **No Final Passive.**

| Wave | Gladiator | Barrier | Commander | Guardian |
|---|---|---|---|---|
| Wave 1 | Kerem | Ironworks | Bahadır | Gobluna |
| Wave 2 (later) | AP | Ug | OK | TL |

- **Primary Attacks:** base forms only (Stage 1). No Stage 2/3 upgrades, including the Gladiators' unique Primary Attacks.
- **MVP-only adjustments:**
  - AP gains Royalty Points 2× faster (his design is a late-game carry and the MVP contains only Stage 1).
  - TL's Ultimate camera pull-out is deferred.
- **TBD values:** filled with provisional values in a single tuning table, kept in data (not hard-coded) so they can change after playtests.

## Combat Rules in the MVP
- Roll (8 s; 5 s for Commanders), Block (Barriers), no friendly fire.
- **Stun Safety Rule:** MVP values — 4 s of accumulated Stun within 6 s → break free + 2 s Stun immunity.
- **Boss Stagger:** MVP value — 6 s of Stun immunity when the bar is full.
- All Stage Boss immunities from the Global Combat Rules (executes, % HP effects, forced movement, Taunt, Primary Attack Stuns).

## Map & Flow
- **Floors:** Basement, Ground, Floor 1, Floor 2, Roof. Transitions are team-wide (see `01-stage-regular.md`).
- **Per-floor risk/reward:** Basement and Floor 2 have a harder enemy mix and drop more Pixel Points (proposal: ×1.5); Ground and Floor 1 are the baseline. Values subject to tuning.
- **Vending Machine:** one, on the Ground floor, with a single team-wide Pixel Point pool.
- **Boss summon:**
  1. When the pool reaches the summon cost, the machine becomes **Ready**. Summoning is not automatic, so the team can revive allies first.
  2. A player holds Interact at the machine to summon.
  3. A 5 s countdown appears on all screens.
  4. The whole team (Glitched heroes included) is teleported to the Roof arena. The horde despawns and stops spawning.
- The Roof is reachable only through the boss summon (for now).

## Stage Boss — Wall Weaver
- All 7 abilities as written in `01-stage-regular.md`: Tectonic Slam, Seismic Expanse, Concentric Spikes, Focal Fire, Monolith Conjure, Demolition, Siphon Bulwark.
- Tuned to a balanced range. HP scales with player count (see above).

## Death & Revive
- **Glitch Form:** movement only, invisible to enemies.
- **Revive:** hold Interact next to a Glitched ally for 3 s and pay Pixel Points (base cost TBD). Each revive doubles that hero's next revive cost (resets each Stage). Disabled during the boss fight.
- **Wipe:** immediate Game Over.

## Enemies
| Phase | Enemies |
|---|---|
| Early (0–4 min) | The Shambler, The Leaper, The Spit Bile, The Tri-Archer, The Grunt |
| Mid (4–8 min) | Vanguard Vanguardian, Blood-Hound, Void Invoker, Poison Weaver, Fission Spawn |
| Late (8 min+) | Alarm-Bringer, Phoenix-Ghoul, The Ground-Slammer |

Elites are defined in `07-enemies.md`.

## Results Screens
- **Demo Complete** (Wall Weaver defeated) and **Game Over** (wipe). Both return to the lobby.

## Out of Scope
Items and Teacher's Offices · XP and Skill Tree · Labels · Stages 2–4 and Primary Attack Stage Upgrades · Boss Reward effects · Portals · Final Passive and Final Stage · Attention system · Wave 2 heroes until Wave 1 is complete.
