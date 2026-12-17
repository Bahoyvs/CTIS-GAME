# 3.2 Roster — Gladiators

_Hero names are working names. Final Passives are in development and not final. Some Stage upgrades are not yet designed (TBD)._

---

## Kerem
- **Hero Type:** Gladiator
- **Range:** Ranged / Melee
- **Difficulty:** 2 / 5
- **Labels:** Fate, CTIS (Origins) · Enchanter (Class)

### Feature — Show Your Weakness (Primary Attack)
Kerem fires 3 sharp, fast-moving magical projectiles in a tight triangular formation (one toward the cursor, one slightly right, one slightly left). Each projectile pierces only the first enemy it strikes and dissipates on hitting a second target.
- Enemies struck gain a 4-segment geometric icon beneath them.
- **Seize:** holding the Primary Attack button for more than 0.3 s telekinetically seizes all seizable enemies with a complete 4-segment icon inside a circle around the cursor (radius TBD). Shorter presses fire normally. If no seizable enemy is in range, holding keeps firing normally (if technically feasible).
- While holding, Kerem drags the seized enemies along with his mouse movement. On release, they are slammed into the ground, taking minor displacement damage.
- Stage Bosses cannot be seized. Elites can be seized but are released automatically after 2 s; normal enemies stay held until release.
- **Stage 2:** Each filled segment slightly increases the damage the enemy takes from Kerem. When he completes a 4-segment icon, he heals.
- **Stage 3:** When Kerem left-clicks an enemy within melee range, he performs a melee attack instead. The melee attack has noticeably higher attack speed and instantly fills all 4 segments. _(Balance fallback: fill 2 segments instead if too strong.)_

### Passive — Chain Malfunction
- When Kerem kills an enemy, it explodes and deals damage, and all his skills' charge recharge times are reduced by TBD (~0.2) s.
- The kill also releases little spirits, one per filled segment on the slain enemy. Spirits project themselves onto the nearest different enemies in range, dealing damage and **Slow** on impact. They repeat this every 3 s and live for 12 s. If an enemy dies while a spirit is on it, the spirit's 12 s is renewed.
- Max 8 active spirits at once.
- _Note: spirits may be removed if the kit feels too busy in playtests._

### Final Passive (in development)
When an ally kills a unit, the dead enemy explodes, dealing damage to nearby enemies.

### Skill 1 — Arcane
- Up to 6 charges; 1.5 s internal cooldown between consecutive casts.
- Launches a volatile energy orb that pierces all enemies in a straight line until max range, triggering rapid micro-explosions around every enemy it passes through.

### Skill 2 — Convergence
- Up to 3 charges.
- Pulls all nearby enemies into a tight, straight line directly in front of Kerem, then immediately pushes them away. Enemies are **Stunned** where they land after the push. Enemies that hit a wall take damage and are Stunned longer.

### Ultimate — Singularity
_Name intent: in Ultimate Mode, Kerem himself becomes a singularity-level threat._
- Kerem leaps to a target location, leaving a burning zone where he stood. While airborne, he leaves a rapidly fading burning trail that deals immense damage and ignites enemies. On landing, he pushes nearby enemies away and enters **Ultimate Mode**.
- During Ultimate Mode, his passive, every skill and every Primary Attack leave a burning trace.
- A special bar appears on the UI and fills as Kerem deals damage, uses skills and moves. When full, pressing the Ultimate button again unleashes a massive explosion that deals heavy area damage and pushes all enemies away. The bar empties and can be filled again.
- Ultimate Mode lasts TBD s; then the Ultimate ends and goes on cooldown.

---

## Yeliz ("Yelpaze Yeliz")
- **Hero Type:** Gladiator
- **Range:** Melee
- **Difficulty:** 3.5 / 5
- **Labels:** Ronin (Origin) · Warrior (Class)

### Feature (Primary Attack)
- Yeliz's Primary Attack deals damage in a rectangular area in front of her.
- If the player attacks again before the next normal attack is available, her second attack becomes a more powerful strike that deals damage in a fan-shaped area in front of her.
- Her Primary Attacks **Slow** enemies; her second attacks Slow them more.
- **Stage 2:** Her 5th Primary Attack deals damage in a circular area around her for 1 s (she spins her fans).
- **Stage 3:** When she opens the fan with her second attack, she also throws a mini fan-blade forward. If it hits an enemy, it bounces between enemies 2 times (3 hits total).

### Passive
- Whenever Yeliz hits a Slowed enemy with her skills, she gains movement speed and heals. (Primary Attacks do not trigger this.)
- Her Primary Attacks and skills that strike with an open fan shape can **Block** enemy attacks. Blocked enemies are marked as **Stabbed**.
- When a Stabbed enemy takes damage from Yeliz, the fan stuck in it opens, automatically performing her second attack's fan-shaped strike. Strikes from opening fans do not apply Stabbed.

### Final Passive (in development)
All allies' Primary Attacks have a 15% chance to fire a mini fan wave forward, dealing bonus area damage, slightly Slowing enemies, and Blocking.

### Skill 1
- **Mini-passive:** When Yeliz's second attack hits 5 or more enemies, this skill's cooldown resets.
- **Active:** Yeliz throws two open fans that follow hypnotic whirlpool paths, moving across the ground in opposite directions and damaging enemies they pass through.

### Skill 2
- Yeliz opens a large fan in a 90° cone toward the cursor. For 1 s, she **Blocks** all damage coming from that direction. If she blocks enough damage during that second, she heals.
- After blocking, she closes her fan, striking the remaining 270° in sequence and damaging enemies in each area.

### Ultimate
- For 3 s, Yeliz gains a slight movement speed boost and throws closed fans at all enemies within a moving circle around her (target cap TBD). The fans stick to enemies and deal damage.
- After 3 s, the stuck fans open, automatically performing her second attack's fan-shaped strike.
- Enemies that are already Stabbed spread the Stabbed effect to new enemies hit by the opening fans. This chain only applies to fans created during the Ultimate.

---

## Bay ("Bıçak Bay")
- **Hero Type:** Gladiator
- **Range:** Ranged
- **Difficulty:** 3 / 5
- **Labels:** Forsaken, Ronin (Origins) · Executioner (Class)

### Feature (Primary Attack)
- Every 5th Primary Attack or skill transforms Bay's next Primary Attack into a special spinning strike that deals damage around him for 0.5 s.
- **Stage 2:** TBD.
- **Stage 3:** TBD.

### Passive
Enemies that take any damage from Bay start to **Bleed**. Bleeding enemies are instantly **executed** if their HP drops below 10% (elites: below 5%). Stage Bosses are immune to executes (global rule).

### Final Passive (in development)
All enemies start to Bleed whenever they take any form of damage.

### Skill 1
- **Mini-passive:** Whenever Bay executes an enemy or kills an elite, this skill's cooldown resets.
- **Active:** Bay instantly jumps to a nearby location. If there are enemies near his landing spot, he jumps directly to the lowest-HP one and delivers a Primary Attack. Each use grants a stacking attack speed bonus.
- After using this skill, Bay's Feature counter is instantly maxed, guaranteeing a spinning strike on his next attack.

### Skill 2
- Bay throws a thin, sharp, fast-moving blade forward that damages all enemies it passes through.
- No cooldown: it can be used again once the blade disappears.
- If the blade hits a wall, it embeds there for 2 s before disappearing.
- If Skill 1 is used while the blade is in the air or embedded in a wall, Bay instantly teleports to the blade's location and performs Skill 1's attack. The blade then disappears.

### Ultimate
- Bay targets the lowest-HP enemy within range and makes it Bleed if it isn't already. He immediately jumps to it and rapidly deals damage for 1–1.5 s, immune to incoming damage during the attack.
- If the target dies, the Ultimate reactivates, chaining to the next lowest-HP enemy. Max 7 jumps.
- Whenever an enemy dies or drops below 10% HP from the Ultimate's damage, Bay heals for 20% of his max HP.

---

## AP ("Antik Prens")
- **Hero Type:** Gladiator
- **Range:** Ranged
- **Difficulty:** 4 / 5
- **Labels:** Royal, Ancient (Origins) · Tempo (Class)
- _Design intent: a late-game carry — deliberately weak in Stage 1 and hard to kill._

### Feature (Primary Attack)
- AP's Primary Attack damage and speed increase through the Stages. His Primary Attacks have longer range than normal and hit only the targeted enemy.
- AP cannot attack while moving, except while mounted (Skill 2).
- Each Primary Attack grants AP **Royalty Points**; both hits of a Tempo double attack count.
- He starts the game with very low attack speed, which increases for every 10 Royalty Points collected. Gains have diminishing returns past TBD.
- Royalty Points persist across Stages.
- **Stage 2:** His attacks also automatically fire at the two enemies closest to his target.
- **Stage 3:** In addition, his attacks fire at the three farthest enemies within range behind the target. If there are fewer enemies nearby, the extra shots are redirected to the primary target.
- Extra shots do not count as Primary Attacks and do not grant Royalty Points.

### Passive
- Whenever AP's HP drops below 15%, Royal Knights emerge from him, pushing away all nearby enemies, and AP becomes invulnerable for a few seconds.
- The Knights then stay around him for a short duration, walking with him and pushing enemies they encounter.
- Long cooldown; resets at the start of each Stage.
- _These Knights must look visually distinct from the Royal Label's Knights and the Final Passive Knight._

### Final Passive (in development)
When an ally is about to take lethal damage, a Royal Knight emerges from their back and blocks the fatal blow. If the Knight survives, it stays on the battlefield for a while, attacking nearby enemies. Each ally can be saved only once.

### Skill 1
- AP fires a small projectile at a single enemy, dealing minor damage and granting himself a small **Shield**.
- The enemy is marked. AP's attack speed against the marked enemy increases significantly.
- If the marked enemy dies, AP regains the small Shield.

### Skill 2
- AP summons his **Royal Horse**, gaining a movement speed boost and the ability to shoot while moving.
- The horse stays for a duration or until it dies.
- If AP dismounts willingly before the horse dies, he regains a small amount of Skill 2's cooldown.
- When the horse is gone (either way), AP heals a small amount.

### Ultimate
- AP gives up his crossbow, leaving it behind to fire at enemies automatically, using AP's current attack speed (including Royalty Point gains).
- While the crossbow keeps shooting, AP channels ancient royal sorcery: by holding the Primary Attack button, he projects a continuous beam at a target, dealing sustained area damage around the target location. AP cannot move while channeling. The beam does not grant Royalty Points.
- Pushing waves emerge from AP's body, slightly pushing enemies away.

---

## Mui
- **Hero Type:** Gladiator
- **Range:** Melee
- **Difficulty:** 5 / 5
- **Labels:** Swordsman, Mistral (Origins) · Phantom (Class)

### Feature (Primary Attack)
- Wide, half-circle melee slashes.
- **Stage 2:** At max Momentum, each slash leaves an afterimage that repeats it 0.3 s later at 50% damage.
- **Stage 3:** At max Momentum, slashes release a short-range crescent wave.

### Passive — Momentum
- Every 2 s of uninterrupted movement (no stopping, no attacking, no skills), Mui gains a movement speed stack (max 3).
- At max stacks: if an incoming attack would deal TBD–TBD% of his current HP, he instantly phases behind the attacker, dodging the hit. (The lower bound keeps chip damage from triggering it; the upper bound keeps it from being broken.) He also gains +25% **Ghost Effect**.
- Running at max Momentum reduces his Ultimate cooldown.
- Damage Mui deals slowly adds Ghost Effect to him (e.g., +0.005% per 1 damage), max 50%.

### Final Passive
_TBD._

### Skill 1
- Damage from this skill **executes** enemies below 5% HP.
- On press, Mui jumps toward the cursor like a normal jump; the second jump, an insta-jump to the cursor location, triggers automatically. It strikes the enemies there with one half-circle slash from the front and one from the back: a full circle of damage in two quick actions.

### Skill 2
- Mui creates a misty area and becomes invisible for a duration.
- His first Primary Attack from invisibility is ranged and phases him to the targeted enemy.
- After that, invisibility comes and goes every TBD s until the mist disappears.
- If used during Skill 1's execution, the mist appears immediately after the insta-jump.

### Ultimate
Mui enters an Ultimate state for TBD s, upgrading his abilities:
- **Passive:** He gains 50% Ghost Effect and instantly reaches 3 Momentum stacks; attacking or stopping no longer breaks Momentum.
- **Reactive dash:** Incoming heavy attacks (hits above TBD% of his current HP; no upper bound) trigger a side-dash left or right, based on the attack's origin. Where he dodges, he deals damage and pushes enemies. The attack source is then highlighted and Mui levitates for 2 s; clicking the highlighted attacker in this window instantly phases him next to it. Mui can attack during the levitation, but attacking ends it. His first attack after this dodge is Skill 1's second phase.
- **Skill 1:** The first step leaves a rectangular damage area at the first jump location for 2 s. The second phase executes enemies below 10% HP, and deals increased damage if it hits only one enemy.
- **Skill 2:** Keeps the invisibility and adds immunity to chip damage (hits under 5% of his HP) while invisible.

---

## Sta
- **Hero Type:** Gladiator
- **Range:** Ranged
- **Difficulty:** 3 / 5
- **Labels:** Etherborn (Origin) · Enchanter (Class)

### Feature (Primary Attack)
- Sta's Primary Attacks are not projectiles. When she attacks, a spark appears and grows at the cursor location; after a short delay it explodes, dealing area damage.
- **Stage 2:** After the explosion, the same explosion triggers again at the same spot and counts as a Primary Attack.
- **Stage 3:** After the second explosion, a star remains at that spot (duration TBD). Any damage from Sta touching it triggers her passive collision explosion.

### Passive
- Whenever two or more of Sta's damage sources collide (e.g., Primary Attack + projectile, or skill + skill), an explosion is triggered at the collision point. Colliding projectiles stop at the explosion point.
- The explosion's radius, damage and **Slow** scale with the total collided damage.
- If the combined damage exceeds TBD, the collision creates a temporary **black hole** instead: it deals no damage and pulls nearby enemies inward over a short time. Its radius and duration scale with the damage that caused it.

### Final Passive (in development)
Every projectile has a star attached. When the projectile hits something, the star explodes at that point. Every 4th star explosion creates a temporary black hole (no damage; pulls nearby enemies inward; radius and duration scale with the damage that caused it).

### Skill 1
Three separate presses; each press counts as a separate skill use:
1. Fires a slow projectile that curves right (speed x).
2. Fires a medium-speed projectile that curves left (speed 2x).
3. Fires a fast, linear projectile (speed 4x).
- While aiming, a trajectory preview shows the projectiles' paths, including predicted meeting points.

### Skill 2
Sta instantly pulls enemies in a small circular area around her, then jumps backward a medium distance. After a delay, she deals area damage at the point she jumped from.

### Ultimate
- Sta quick-jumps to a target point ahead of her facing direction, leaving a **Star Anchor** there.
- Each Star Anchor fires 3 shots toward the cursor, 2 s apart.
- The cycle (jump + new Star Anchor) repeats every 3 s, 6 cycles total. Because cycles overlap, shots from earlier anchors keep firing from where those cycles started.

---

## Shi
- **Hero Type:** Gladiator (Commander considered)
- **Range:** Ranged / Melee
- **Difficulty:** 4.5 / 5
- **Labels:** Swordsman (Origin) · Executioner (Class)

### Feature (Primary Attack)
- Left-clicking an enemy marks it and makes Shi instantly dash to it, perform a melee strike and pin his blade into it (**Pin**).
- While pinned: he injects Poison every TBD s and remains attached. He can detach by moving; when detaching, he jumps a short distance in the direction he moved. If he detaches immediately, he gains bonus movement speed.
- If the pinned enemy dies, Shi detaches automatically.
- Distance Shi is carried while pinned does not count toward the Swordsman Label.
- **Stage 2:** If the pinned enemy dies, Shi heals (TBD) and instantly re-pins, for free, to the nearest Poisoned enemy within TBD m (once per Primary Attack).
- **Stage 3:** Detaching leaves a Poison cloud at the pinned spot that applies Poison stacks.

### Passive
- Shi has significantly low attack speed and low max HP.
- Every damage instance injects **Poison**. Poison stacks last a long time (1 min). Poison deals chip damage and applies **Slow** and **Damage Decrease**; all three scale with the stack amount.
- Every 5th time a Poisoned enemy deals damage, it is **Stunned**.
- The Poison amount is shown under the enemy's HP bar. When the Poison amount equals the enemy's current HP, the enemy dies instantly (**execute**). Elites are executed only below TBD% HP. Stage Bosses are immune to executes (global rule).
- When Shi dies, all the Poison he applied while alive scatters to the enemies in that area.

### Final Passive
_TBD._

### Skill 1
- Up to 2 charges. Resets the Primary Attack.
- Shi jumps to a location. If he hits a wall, he clings to it for TBD (~2) s and his next Primary Attack dash has increased range. If not, he gets a 50% cooldown refund.

### Skill 2
- Up to 2 charges. Resets the Primary Attack.
- Shi quickly levitates and can move slowly. He takes no damage while rising, and gains 75% damage reduction while levitating.
- He can levitate for up to TBD (~5) s. He comes down when the time ends, or by cutting it short with a Primary Attack: he spins around the enemy for TBD (~2) s, staying attached as in his Feature, dealing more damage and injecting more Poison.

### Ultimate
- Shi vanishes briefly and reappears at a chosen location.
- For TBD s, a large aura moves with him:
  - Enemies inside continuously gain Poison stacks.
  - Allies inside gain attack speed and a small Life Steal.
  - Shi gains movement speed and an increased Poison application rate.
- If Shi executes a target inside the aura, 50% of the Poison it had spreads to nearby enemies.

---

## Qiwaci
- **Hero Type:** Gladiator
- **Range:** Mid-Range / Ranged
- **Difficulty:** 3.5 / 5
- **Labels:** Etherborn (Origin) · Fracturer (Class)

### Feature (Primary Attack)
- Qiwaci fights with a dynamic, flowing **Water Ring** that constantly surrounds him. His Primary Attacks extend the ring outward like a whip, dealing sharp splash damage in a soft, rounded cone.
- **Stage 2:** Unlocks a ranged mode on the same Left Click: clicking an enemy within melee range performs the whip; clicking an enemy at range performs a ranged attack with a fixed, lower attack speed that cannot be modified. He uses the Water Ring as a liquid rope to latch onto the distant enemy and instantly pull (dash) himself to it. Every 4th attack grants him a **Hydro-Sphere**.
- **Stage 3:** The ranged attack heals him instantly on cast (before the dash). On arriving at the enemy, he gains an attack speed boost for TBD s. All his Primary Attacks inflict **Bleed**.

### Passive
- The Water Ring deals continuous minor damage to any enemy that touches it.
- Qiwaci gains bonus movement speed when moving directly toward enemies.
- Bleeding enemies take significantly increased damage from him.
- Whenever he uses a skill, he gains 4 **Hydro-Spheres** (water balloons) that orbit him (max 10). Whenever one of his Primary Attacks hits, one sphere automatically flies to the target and explodes, dealing AoE damage and **Slowing** surrounding enemies.

### Final Passive
_TBD._

### Skill 1
- Qiwaci targets an area and summons a storm cloud whose electric shock instantly **Stuns** enemies caught inside.
- After a short delay, a powerful lightning bolt strikes down from the cloud, dealing heavy area damage.
- If the lightning also hits Qiwaci, he gains movement speed and his Water Ring becomes **Electrified** for 5 s: enemies touching it take bonus shock damage and are **Micro-Stunned** (at most once per second per enemy; Stage Bosses included).

### Skill 2
- Qiwaci instantly pulls enemies around him in a circle toward himself and **Slows** them.
- If the button is held, the circle expands for as long as it is held, turning into a swirling tornado of ice shards that continuously damages and inflicts **Bleed** on all enemies inside. While holding, he cannot move or attack.
- If held until the maximum duration (TBD s), the tornado violently shatters, dealing a massive secondary burst of damage to everyone inside.

### Ultimate
- Qiwaci massively expands the Water Ring, freezing its edges into a high-speed spinning water-saw.
- For the duration (TBD s), he glides fluidly toward the cursor, shredding through enemies with massive continuous damage and violently pushing away any surviving enemies he collides with. A Stage Boss can be pushed only once per Ultimate.
