# Enemies

## Regular Enemies
Base enemy roster. Stage-specific enemies are documented in each stage's file.
"TBD" marks values not yet set.

| Enemy | Role | HP | Behavior |
|---|---|---|---|
| **The Shambler** | Melee | 900 | Basic melee attacks at normal attack speed. |
| **The Leaper** | Fast Melee Skirmisher | 700 | High-speed runner. Lunges forward at mid-range, dealing light damage and applying a 20% Slow. |
| **The Spit Bile** | Ranged Area Denier | 550 | Fires slow green acid projectiles that leave a temporary micro-puddle on the floor that Slows players. |
| **The Grunt** | Melee Brawler | 1600 | Slow-moving melee off-tank. |
| **Vanguard Vanguardian** | Frontline Shield-Bearer | 540 + 500 Shield | Spawns with a physical armor shield. While the shield is active, it blocks 50% of incoming frontal damage. Once broken, the armor shatters permanently. |
| **The Tri-Archer** | Ranged Spread-Shooter | 640 | Fires 3 arrows simultaneously in a tight cone (center, left, right). |
| **Rail-Spitter** | Ranged Skirmisher | 830 | Fires high-velocity plasma slugs that pierce through all players and obstacles in a straight line. |
| **Void Invoker** | Ranged Artillery Caster | 900 | Channels a ritual that drops meteor-like void blasts onto targeted player locations. Impact zones are telegraphed on the ground, allowing a tight dodge window. |
| **Poison Weaver** | Ranged DoT Applier | 870 | Spits venomous darts. Hits apply a stacking **Poison** debuff that deals damage over time. |
| **Phoenix-Ghoul** | Mid-Range AoE | 1030 | Launches 3 fireballs at mid-range that explode in a small radius. On lethal damage, collapses into a **Fiery Egg** for 2.5 s; if the egg is not destroyed in time, it is reborn at 100% HP. |
| **Curse-Binder** | Ranged Debuffer | 850 | Fires psychic bolts that apply **Anti-Heal** and a **Damage Decrease** for 4 s. Lower attack speed. |
| **Heavy Gunner** | Ranged Off-Tank | 1260 | Bulky ranged zombie with a scrap-metal gatling gun. Moves slowly but suppresses players from mid-range with continuous heavy fire. |
| **Hyper-Sprinter** | Hyper-Fast Ranged Assassin | 380 | Moves at blistering speed across the map, kiting players while rapidly firing light projectiles. Hard to hit without crowd control. |
| **The Ground-Slammer** | Vanguard Crowd-Controller | 2300 | Every 8 s, slams the ground, creating a rectangular frontal shockwave that **Stuns** all caught players for 1.5 s. |
| **Big Bertha** | Reactive Berserker Tank | 2800 | Very slow basic melee swings. The first time a player hits it, it gains +100% attack speed for 10 s. |
| **Blood-Hound** | Aggro-Shifting Chaser | 920 | Gains +60% movement speed while running toward a new target, until it successfully damages that player. |
| **Wyrmling** | Melee Cone-Burner Off-Tank | 1320 | Mutated draconic creature. Every TBD s, halts and breathes a continuous stream of fire in a frontal cone for TBD s. |
| **Fission Spawn** | Splitting Melee Swarmer | 1500 | Low attack speed. On death, splits into 2 Micro-Spawns (500 HP each); each Micro-Spawn splits on death into 2 Tiny-Spawns (250 HP each; 4 total). Each split halves damage and doubles attack speed. |
| **Sweeper-Claw** | Disrupting Off-Tank | 1650 | Every 6 s, or whenever it switches to a new target, its next sweeping attack deals heavy damage and **Stuns** the primary target and anyone in a cone behind them. |
| **Stalker-Stitch** | Stealth Melee Assassin | 750 | Fully invisible until within a TBD-meter radius of a player, where it becomes visible. Higher damage. An audio cue on approach may be added (undecided). |
| **Bile-Vomiter** | Mid-Range Corrosive Support | 950 | Spews a stream of toxic vomit; the puddle lasts 5 s and deals continuous damage to anyone inside. |
| **Juggernaut Blender** | Scaling Melee AoE Threat | 1310 | Spins chained blades in a continuous circle, dealing AoE damage around itself. Damage scales exponentially the longer it spins, up to a cap (value TBD); it keeps spinning as long as it is dealing damage. Resets to base damage when it stops or is interrupted. |
| **Alarm-Bringer** | Shielding Catalyst Melee | 1100 | Slow. Every 15 s, the first time it takes damage, it sounds a siren granting a 450 HP Shield to itself and a 250 HP Shield to all surrounding zombies. |
| **The Screamer** | Ranged Aggro-Buffing Support | 560 | Every TBD s, emits a shriek granting all surrounding basic zombies +30% movement speed and Slow immunity for 4 s. |
| **The Greedy** | Blocking Tank | 2100 | Completely blocks ("eats") any single incoming hit greater than 700 damage. |
| **The Contented** | Blocking Tank | 2750 | Completely blocks ("eats") any single incoming hit smaller than 550 damage. |
| **Pegasus** | Melee Transporter | 1390 | Fast. Carries up to 3 enemy units. When a player enters its range while carrying, it drops its passengers and grants them a short movement speed boost. |

## Elites
The following Regular Enemies are **elites**; every rule that treats elites differently (e.g., Seize, executes, Bodyguards, % HP caps) applies to them:
- The Ground-Slammer
- Big Bertha
- Alarm-Bringer
- The Greedy
- The Contented
- Juggernaut Blender
