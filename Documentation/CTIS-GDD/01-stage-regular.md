# Stage 1 — Regular Stage

The first Stage of every run. Enemy pool: Regular Enemies (see `07-enemies.md`).

## Map
- The C Building across 5 floors: **Basement, Ground, Floor 1, Floor 2, Roof**.
- Floors are connected by staircases. Floor transitions are team-wide: all living heroes must be in the transition zone, and Glitched heroes travel with the team.
- The **Roof** is the Stage Boss arena, reached when the boss is summoned.

## Stage Boss: Wall Weaver
_Currently the only Regular Stage boss; more may be added later._

### Core Mechanics
Earth manipulation, battlefield isolation and movement punishment. The boss forces players to constantly watch their feet, breaks team cohesion with physical walls, and brutally executes isolated or Stunned targets.

> **Balance note:** If abilities can chain Stuns, balance through cooldown tuning and shorter Stun durations.

### Abilities

**Basic Attack — Tectonic Slam**
Slams its fists into the ground, dealing moderate AoE damage in a circular radius around itself and applying a 0.25 s **Micro-Stun** to all caught players.
- Can be Blocked, including by player barriers.

**Seismic Expanse**
Stomps violently, releasing an earthen shockwave in a wide 180° frontal arc.
- Infinite range: travels the full length of the arena until it reaches the map boundary.
- Passes through walls, including player barriers (e.g., Hex Barrier, Sky Bastion).
- Players hit take moderate damage and are **Stunned** for 1.5 s.

**Concentric Spikes**
Executed 3 times back-to-back in rapid succession; each cast targets a different player (if fewer players are alive, a player may be targeted again). The ground beneath the target location ripples with dust trails. Each cast:
1. After a short delay, a massive earthen spike erupts at the center point, dealing heavy burst damage and **Stunning** the player.
2. 1 s later, 4 concentric circles of smaller spikes erupt sequentially outward from the center.
- The main spike and the spike circles remain on the battlefield for a short duration. Walking over them deals continuous damage and applies a heavy **Slow**. The closer to the center, the higher the damage and Slow percentage.

**Focal Fire**
Unleashes 4 slow-moving, closely spaced parallel seismic lines that travel together along the ground in a target direction.
- A player struck takes minor damage and is **Stunned** for 3 s.
- The boss immediately locks aggro onto the Stunned victim and rapidly fires 3 high-velocity explosive artillery rocks at them, each dealing devastating AoE damage.
- The rocks are projectiles and can be **Blocked** (see hero blocking mechanic), including by player barriers.
- After the 3 shots, the victim is freed from the Stun.

**Monolith Conjure**
Channels briefly, then instantly raises 3 massive, impassable stone walls near the players, positioned to separate players from each other — cutting off escape routes and splitting the team's line of sight.

**Demolition**
Usable only while walls from Monolith Conjure are active. The boss targets one active wall and performs a high-speed, unstoppable **Dash** toward it.
- On collision, the wall shatters into shrapnel: players near the wall take massive **Crush** damage and are **Knocked Back**.
- Players along the dash path take lower damage and are also Knocked Back.
- The dash breaks any player barrier in its path. The shrapnel can be Blocked.

**Siphon Bulwark**
Conjures an energy-absorbing earthen barrier in front of itself for exactly 4 s, intercepting and consuming all incoming player projectiles.
- The barrier has a **Fortification Points (FP)** bar.
- If players deplete the FP within 4 s, the barrier falls.
- If not, the barrier falls and any remaining FP is instantly converted into a permanent **Shield** for the boss.

### Boss Reward — The Monolith Shard
- Knockback effects on players deal 25% less damage and have 15% less knockback distance.
- When Knocked Back, players receive a small Shield.
