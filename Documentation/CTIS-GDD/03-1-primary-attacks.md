# 3.1 Primary Attack System

The Primary Attack System is the mechanical core of the game's combat rhythm: it dictates how heroes interact with the horde outside of their ability cooldowns. Bound globally to **Left Click (LMB)**.

## Rules
- **Gladiators** do not use this pool. Each Gladiator has a unique, hero-specific Primary Attack with its own Stage upgrades, built into their kit as their Feature.
- **All other heroes** (Barrier, Commander, Guardian) each use one archetype from the universal pool below, divided into **Ranged** and **Melee**.
- **Stage Upgrades:** archetypes evolve as the team breaks through the world. On entering Stage 2 and Stage 3, each archetype receives an upgrade.
- **Primary Attack Stuns vs Bosses:** Stuns from Primary Attacks do not affect Stage Bosses; against bosses they deal a small bonus damage instead. Elite enemies have diminishing returns against Primary Attack Stuns.

## Ranged Archetypes

### Pierce Bolt
- **Mechanic:** Fires a high-velocity, narrow energy projectile in a straight line. It pierces up to 3 enemies before dissipating. It also disappears on hitting a wall or reaching max range.
- **Stage 2:** Projectile speed increased. Pierces up to 4 enemies. Damage increases for each enemy pierced.
- **Stage 3:** The projectile passes through walls.
- **Range:** TBD · **Attack Speed:** TBD

### Bounce Orb
- **Mechanic:** Launches a slow-moving, heavy orb. On striking an enemy, it bounces to the nearest different enemy within a small radius (up to 2 bounces total), dealing light AoE damage on each bounce.
- **Stage 2:** Up to 4 bounces. It can also bounce to the user, healing them.
- **Stage 3:** Up to 5 bounces. It can also bounce off walls and to allies, healing them.
- **Low-HP priority:** if an eligible healing target (the user from Stage 2, allies from Stage 3) below TBD% HP is within bounce range, the orb always bounces to them.
- **Range:** TBD · **Attack Speed:** TBD

### Rapid Needle
- **Mechanic:** Fires light, needle-like projectiles with low base damage.
- **Stage 2:** Every 5th shot on the same target marks it. Whenever the user or an ally hits a marked target, it deals damage and heals both the user and the ally who hit it. Marks last TBD s; the user can have multiple marked targets at once.
- **Stage 3:** Attack speed increased. Marks stack up to 3 per enemy. When a marked enemy dies, its mark jumps to the nearest target, carrying 1 stack.
- **Range:** TBD · **Attack Speed:** TBD (high)

### Flak Shot
- **Mechanic:** Fires a volatile shell at moderate projectile speed. It travels until it strikes the first enemy, then detonates: full damage to the primary target and 30% splash damage to all enemies in a small circle around it.
- **Stage 2:** Enemies hit or caught in the splash are **Slowed** by 25% for 1.5 s.
- **Stage 3:** The enemy hit is **Stunned**. Enemies caught in the splash are slightly pushed.
- **Range:** TBD · **Attack Speed:** TBD

## Melee Archetypes

### Cleave Sweep
- **Mechanic:** Swings a heavy melee weapon in a wide 180° frontal arc, hitting all enemies inside for moderate damage and applying a soft knock-aside to keep the horde from wrapping around the hero.
- **Stage 2:** Every 3rd attack becomes a 360° arc. Knock-aside slightly increased.
- **Stage 3:** The 180°/360° arc has a 35% chance to **Block** (negate incoming damage from the covered direction). May scale with a future Luck stat.
- **Range:** TBD · **Attack Speed:** TBD

### Impact Slam
- **Mechanic:** Slams the weapon onto a target spot directly in front of the hero. Deals higher damage to that enemy and cracks the ground in a small AoE, dealing 40% splash damage to surrounding targets.
- **Stage 2:** The single-target hit **Stuns** the target. The Stun duration is always shorter than the attack interval, so Impact Slam cannot permanently Stun a target.
- **Stage 3:** The single-target hit applies **Crush**. Splash range and damage are increased, and the splash **Slows** enemies.
- **Range:** TBD · **Attack Speed:** TBD

### Trinity Brawler
- **Mechanic:** A strict 3-hit martial combo loop:
  1. Swings from the right, hitting enemies in a 135° right arc.
  2. Swings from the left, hitting enemies in a 135° left arc.
  3. A heavy straight punch in a long rectangular line, dealing high damage and **Stunning** all enemies hit for 1 s.
- **Stage 2:** The 1st and 2nd hits' arcs extend 45° further back, becoming 180° arcs.
- **Stage 3:** The 3rd hit deals more damage and grants the user a **Shield**.
- **Range:** TBD · **Attack Speed:** TBD

### Recycler Claws
- **Mechanic:** Slashes rapidly in a 60° frontal arc.
- **Stage 2:** Every 3rd consecutive Primary Attack triggers a Double Hit.
- **Stage 3:** Every 3rd Double Hit grants the user movement speed for 2 s. Each swing (not each enemy hit) reduces Skill 1 and Skill 2 cooldowns by 0.15 s.
- **Range:** TBD · **Attack Speed:** TBD (fairly high)

### Duelist's Advance
- **Mechanic:** A fluid, 2-hit agile combat loop:
  1. A lightning-fast forward thrust that closes a short distance (micro-dash) to stab the enemy.
  2. A wide horizontal bash while simultaneously stepping backward (micro-backstep).
- **Stage 2:** The 1st hit grants a little **Life Steal**; the 2nd hit grants a small **Shield**.
- **Stage 3:** Life Steal and Shield effects increased. The 1st hit applies **Bleed**; the 2nd hit **Stuns**.
- **Range:** TBD · **Attack Speed:** TBD
