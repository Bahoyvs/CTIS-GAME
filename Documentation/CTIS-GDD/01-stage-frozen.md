# Themed Stage — Frozen

## Setting — Crystalline Ice Keep
The C Building becomes a crystalline ice keep, its brutalist lines recast in frosted marble. Every surface shimmers with frost, but lurking cold will freeze unwary travelers in place.

## Stage-Specific Enemies

| Enemy | Role | HP | Behavior |
|---|---|---|---|
| **Shaman Woman** | Extreme-Range Disrupter | 520 | Deals no damage. Continuously **Stuns** players for 0.25 s in a loop (interval TBD), always targeting a different player. A player casting a skill when Stunned has it interrupted and cancelled. (Cancelled abilities do not reduce the Frostbite Bar.) A visible targeting beam reveals her position. |
| **Ice Archer** | Ranged | 830 | The first time a player takes damage from an Ice Archer, they are **Frozen** (small Ice Shell). This resets if the player is Frozen by the Frostbite Bar. |
| **Troll** | Heavy Melee Off-Tank | 2000 | Each hit applies a stacking **Anti-Heal** debuff. |
| **Froster** | Ranged | 650 | Hits **Slow** players. Hitting a Frozen player fortifies their Ice Shell. |
| **Behemoth** | Melee Tank | 3600 | Slow but massive attacks. Each attack sends a shockwave that creates or cracks ice tiles and deals small damage. If its attack breaks a cracking ice tile, its attack cooldown resets. |
| **Glacial Wolf** | High-Damage Melee Hunter | 1300 | Gains double movement speed and increased damage against a **Stranded** player. Its hits ignore the Ice Shell of Frozen players and deal double damage to them. |

## Environmental Hazards

**Cracking Ice Floors**
Certain icy zones are covered in fragile frost that cracks more with repeated walking. The player who breaks it becomes **Frozen** until they take damage equal to 30% of their current HP.

**Blizzard**
Twice per stage, each lasting 30–45 s:
- Vision radius and general vision shrink significantly.
- All players' movement speed is reduced.
- All projectiles in the air are cancelled when the Blizzard starts.
- Projectile and ability ranges are shortened.
- All skill cooldowns are slightly increased.
- Sound becomes distorted and muffled.

**Frostbite Bar**
Every player has a Frostbite Bar throughout this stage. It slowly fills over time and while not using abilities; using any ability reduces it slightly. When it fills completely:
- The player is **Frozen**: a Stun that lasts until enough damage is dealt to the Ice Shell. Enemy damage also counts, but the Ice Shell takes reduced damage from enemies.
- The player's skill and Ultimate cooldowns restart, and their first next use of each has a slightly longer cooldown.

**Falling Icicles**
Icicles form above the battlefield and drop periodically, dealing heavy damage to a player they land on. Just before falling, an icicle emits a sharp cracking sound. The lower the floor a player is on, the more icicles target their area.

## Stage Boss — The Frost Chanteuse

### Core Mechanics
A shamanic ice queen whose haunting, melodic chant controls the temperature of the battlefield. She accelerates players' Frostbite Bars, shatters Frozen targets with acoustic shockwaves, and forces the team to coordinate to break allies out of Ice Shells before her crescendo unleashes catastrophic damage.

### Abilities

**Passive — Scream of Cold Desperation**
- At 50% HP: a 4 s sonic scream dealing continuous area damage, **Stunning** and deafening all players within a medium circular radius around her.
- At 15% HP: a final, desperate 7 s scream dealing higher damage and continuously Stunning anyone within the medium radius.
- Each scream is preceded by a 1.5 s inhale telegraph, giving players time to leave the radius.

**Basic Attack — Glacial Glissando**
Gestures with her crystalline staff, unleashing a cluster of 3 piercing ice needles in a narrow line. Each hit deals light damage and adds TBD (~10%) directly to the target's Frostbite Bar.

**Glacial Isolation**
Encases a target player in a thick Ice Shell, **Freezing** them in place. She then sings a room-wide aria for 8 s; every 2 s, it emits a visible acoustic shockwave that slightly **Knocks Back** and deals heavy AoE damage to all players.

**Freezing Bellow**
Exhales a massive cone of deep-freeze breath in a large triangular area in front of her. Players inside are immediately **Stunned**. Player projectiles flying through the zone are frozen in mid-air and decay into ice dust.

**Aurora Manifestation**
Summons Northern Lights across the ceiling. While the Aurora shines, her ability cooldowns tick 35% faster and she continuously regenerates a small percentage of her max HP. The Aurora is fed by breakable crystals on the ceiling; destroying them ends the Aurora (crystal count and HP TBD).

**Cryo-Cocoon**
Encases herself in a massive sphere of solid ice and rapidly regenerates HP. The cocoon has a **Fortification Points (FP)** bar; once depleted, it shatters and her healing stops immediately. She cannot attack or take damage while inside.

**Winter Tracker**
Launches a creeping frost line that homes in on two players. On reaching them, it **Stuns** them and violently drags them to different far edges of the arena, leaving them **Stranded**.

**Storm of Cold Lightning**
Strikes the ground, raining lightning bolts randomly across the battlefield. Each bolt raises an Ice Shard from the floor that acts as a wall, then melts after a duration.

**Field of Frozen Spikes**
Summons giant ice shards across a massive area of the room for several seconds. Players moving through the zone suffer a 99% **Slow** and take heavy ticking damage every 2 s.

**Fragment Burst**
Scatters dozens of tiny, unpredictable ice shards in a 360° radius around her.

**Conditional Attack — Ice-Shock Bolt**
If she identifies a **Stranded** player, she instantly fires a blindingly fast bolt of glacial lightning: massive single-target burst damage and a **Micro-Stun**.

### Boss Reward — Tuning Fork of the Ice Queen
Whenever a player breaks an ally out of a Freeze, Stun or other crowd control effect, they emit an acoustic healing pulse that grants a small heal and movement speed.
