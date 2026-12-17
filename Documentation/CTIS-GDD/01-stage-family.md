# Themed Stage — Family

## Setting
An old, warm, house-like version of the C Building. The environment feels cozy, but it hides one of the darkest encounters in the game: a corrupted family of five that must be taken down as a unit. Muffled arguments between the "parents" echo behind the walls.

## Stage-Specific Enemies

| Enemy | Role | HP | Behavior |
|---|---|---|---|
| **Housekeeper** | Ranged Artillery | 700 | Attacks from long range at a very high fire rate, throwing porcelain plates one after another. Whether a plate hits a player or breaks against a wall, it leaves a zone of porcelain shards on the floor for 5 s; players standing on it are **Slowed** and take high damage until they step off. After 12 plates, she reloads for 3 s. |
| **The Chef** | Ambush Tank | 1550 | On spotting a player from extreme distance, instantly deploys a stationary **Rusty Oven** at his spawn location, gains a massive movement speed boost and charges the player. On reaching them, he grabs the player and drags them back toward the oven at moderate speed. A player delivered into the oven is **Stunned** and takes burning damage over time until teammates destroy the oven (oven HP TBD). If his HP falls below 350 during the charge or drag, the capture fails: he gains 400 HP, permanently drops the grab, switches to his melee spatula and performs slow, heavy Basic Attacks. |
| **Seamstress** | Ranged Disrupter | 850 | Throws a linear thread at a high fire rate that bounces off walls and players up to 4 times, slowing with every bounce. If the same thread hits 2 players, they are **Stitched** together for 6 s: they cannot move more than 3 m apart. |
| **Family Physician** | Combat Medic | 1100 | High base movement speed. Every second, scans for the lowest-health, highest-rarity zombie and moves toward it; +50% additional movement speed when the target is a Stage-Specific Enemy. On arrival, channels a 1.5 s heal that restores 30% of the target's max HP. The channel is cancelled by **Stun** or **Knockback**. The same unit cannot be healed again for 8 s, and the Physician cannot heal himself. |
| **Ceiling Spider** | Stealth Jumper | 400 | Clings to the ceiling, invisible to players until it strikes. Fast, low-damage Basic Attacks that apply a minor, stacking **Slow**. |
| **Porcelain Doll** | Melee Off-Tank | 1250 | Attack speed and Basic Attack damage increase with missing HP. On death, deals AoE damage around itself. |
| **Nightmare Ghost** | Disrupter | 100 | From long range, selects a player and disrupts their vision and hearing with haunting whispers until it is killed. |

## Environmental Hazards

**Watcher Paintings**
Wall-mounted family portraits whose eyes seem to follow the players. A player who stays too long in a painting's gaze radius receives a **Mark of Guilt**: they take increased damage from the Family boss, and from time to time **Family Echoes** emerge near them, whispering "We saw what you did."

**Looping Halls**
Certain hallways loop infinitely if players walk through normally. The only way out is to notice the change and all walk backwards together.

**Toybox Scatters**
Small toyboxes periodically spawn in walkways, hall corners or near interactables. A player who walks too close or touches one triggers a high-pitched laugh and an explosion: short Blind and a 0.5 s **Stun**.

**Room Lock + Exit Displacement**
When a player enters a room, the door slams shut behind them. When they exit, they MAY reappear somewhere else in the building.

## Stage Boss — The Family

### Core Mechanics
A zombie family of five: **Mother, Father** and three children — **First-born, Middle-child, Youngest** — each with their own role, abilities and behavior.
- **Family Bond:** the family stays together. A family member outside the bond radius (TBD m) has its recharge timers paused.
- The parents cannot be killed until all three children have been defeated.
- Whenever a family member dies, the remaining members' recharge times are reduced.
- Stuns pause a member's individual recharge timers; they resume when the Stun ends.

> **Readability note:** Each family member needs its own distinct color and sound language. The Middle-child's current Equipment must be readable from her silhouette.

### Father
Every TBD s, emits a reality-breaking wave. Players hit cannot use skills or passives and are **Slowed** (duration TBD). If the wave hits a player ability in mid-air, it cancels it and converts it into **Rızık**. Rızık returns to random family members, healing them and instantly resetting their ability cooldowns.

### Mother
Every TBD s, teleports sequentially next to players — 4 times total, regardless of how many players are alive. After each teleport she snaps her fingers instantly unless interrupted; the player cannot tell from which side she will appear. If the snap goes off, the nearby player is **Isolated**: they see and hear nothing but themselves for TBD s.
- **Retaliation snap:** if a player attacks her children, she immediately snaps on them, regardless of cooldown. This triggers at most once per player every TBD s.

### First-born
The family's main damage dealer, wielding a soul-fire sword. Always targets the player with the highest % HP.
- On first contact, leaps and thrusts downward, dealing rectangular AoE damage that hits the target and anyone behind them.
- After landing, sticks to that target with Basic Attacks until another player has a higher % HP.
- His attacks scale with the target's HP and heal his siblings.

### Middle-child
Every TBD s, pulls 2 abilities: 1 Creation and 1 Equipment.
- **Creations:**
  - 5 drones that attach to each family member; whenever a family member interacts with a player, the drone deals additional damage.
  - 4 cages that slam down onto player locations.
  - TBD (~10) explosive traps placed randomly near the family.
- **Equipment:**
  - Dashes to the lowest-health player and slashes rapidly.
  - Bazooka: fires an explosive round.
  - Massive frontal shield: blocks damage to her and her siblings.

### Youngest
- **Toybox:** Every TBD s, throws a Toybox into a zone. If a player uses Skill 1 or Skill 2 within its range, the Toybox **Stuns** them, jumpscares them (short Blind), cancels the ability and steals it. The Youngest then casts that ability on a loop, at its original cooldown, for a short duration.
- **Ultimate theft:** When a player casts their Ultimate, the Youngest teleports to them, cancels it and casts it himself in the same spot, then returns to his position. Once every TBD s.
  - While Ultimate theft is off cooldown, the Youngest shows a visible "ready to steal" state (a glowing toy in hand).
  - Each hero Ultimate is flagged as **Stealable** or **Non-Stealable** (see Hero System).

### Boss Reward — Family Portrait
Grants damage reduction that scales with ally proximity: the closer players are to one another, the less damage they take.
