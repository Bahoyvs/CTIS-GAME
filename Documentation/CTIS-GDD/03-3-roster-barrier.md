# 3.3 Roster — Barriers

_Hero names are working names. Final Passives are in development and not final._
_All Barriers can Block with Right Click (instant parry; see `03-hero-system.md`)._

---

## Erdem
- **Hero Type:** Barrier
- **Range:** Melee
- **Difficulty:** 4 / 5
- **Labels:** Forsaken, CTIS (Origins) · Catalyst (Class)
- **Primary Attack:** Duelist's Advance

### Feature
- Erdem instantly **Blocks** with Right Click and heals: a small amount if no damage is blocked, significantly more on a successful Block.
- **Garı** also Blocks, and heals Erdem when she blocks damage. Garı also Blocks while attached to an ally.

### Passive
- Erdem's abilities have no cooldowns, but every skill use costs a small percentage of his max HP. After each skill use there is a 1 s global delay before he can use another ability.
- Erdem fights alongside his companion **Garı**, his ram. Whenever Erdem attacks, Garı attacks too. Incoming damage is split between Erdem and Garı.
- Garı has her own HP. If she dies, she returns after 20 s; a countdown is shown on Erdem's portrait.
- Erdem's abilities change depending on whether Garı is with him, separated, or dead (see each skill).

### Final Passive (in development)
Every few seconds, a barrier spawns centered on an ally, expanding from zero radius and pushing enemies outward. When it reaches max range, allies inside gain a permanent 30% max HP increase. Zombies cannot enter the barriers; allies can stand in several overlapping barriers. _(Flagged by Kerem as questionable.)_

### Skill 1
- **With Garı:** Erdem slaps Garı on the rump, sending her leaping into a crowd of enemies; she lands and **Stuns** them in a circular area.
- **Without Garı (separated):**
  - **Mini-passive:** Erdem wields his uncle's butcher sword, temporarily increasing his attack power.
  - **Active:** He flies to Garı's location, invulnerable during the dash.
- **While Garı is dead:** the butcher sword mini-passive is empowered, and the active becomes a short dash toward the cursor.

### Skill 2
- **With Garı:** Erdem pings an ally, sending Garı to assist them. The ally gains Erdem's Garı passive (Garı attacks alongside them and damage is split between them).
- **Without Garı (separated):** Erdem commands Garı to move to a chosen location within range. While moving, Garı pushes all zombies in her path and briefly Stuns them.
- **While Garı is dead — Call Garı:** Erdem pays TBD (~25%) of his max HP to revive Garı early.

### Ultimate
- Garı returns to Erdem at extraordinary speed (if she is dead, she is revived). On arrival, she pushes all zombies away in a wide circle centered on Erdem.
- The circle becomes a moving barrier that zombies cannot enter (ranged enemies can still shoot into it).
- Allies inside the circle, Erdem included, gain max HP (amount TBD).
- Erdem's max HP is doubled for the Ultimate's duration.

---

## Zga
- **Hero Type:** Barrier
- **Range:** Semi-Melee
- **Difficulty:** 3 / 5
- **Labels:** Fate (Origin) · Fracturer (Class)
- **Primary Attack:** Unique cannonball weapon, defined by his Passive. _(Exception for now: Gladiators get unique Primary Attacks through their Feature; Zga's comes from his Passive.)_

### Feature
- After a Right Click instant Block (successful or not), his next Primary Attack becomes a ground punch that deals area damage and **Crushes** enemies in a small radius around him.
- Zga can Right Click an ally to leap to their position and instantly enter a blocking stance, shielding them from enemy attacks.

### Passive
- Zga's weapon has three parts: the **cannonball**, the **chain** and the **body**.
- His Primary Attacks have very slow attack speed but deal area damage and have longer range than typical melee. After hitting an enemy, the cannonball must return to the weapon's body before he can attack again.
- Every 4th Primary Attack swings the cannonball in a wide cone centered on the target, hitting all enemies in the cone.
- His Primary Attacks **Stun** enemies briefly (0.25–0.5 s). For each enemy Zga Stuns, he heals for 1–5% of his max HP, scaling with the Stun's length.

### Final Passive (in development)
When Zga sacrifices himself, all remaining allies permanently gain the passive benefits of his weapon parts, empowering their attacks, crowd control and mobility.

### Skill 1
- Zga becomes immobile and gathers energy while holding the skill button. On release, he jumps and slams the ground, **Stunning** all enemies in a circle at the landing location.
- The longer he holds (up to 5 s), the larger the radius and the longer the Stun. If charged for more than 4 s, enemies are **Crushed**, Slowed by 50–75% after the Stun ends.

### Skill 2
- Zga detaches the cannonball and moves around while connected to it by the chain. During this time he cannot use Primary Attacks or other skills.
- While separated, pressing Skill 2 again grabs zombies along the chain, making them immobile and unable to attack.
- After the grab, pressing Skill 2 once more ends the separation early.
- When the separation ends (7–10 s, or early), Zga is rapidly pulled back to the cannonball, dragging captured zombies with him. On arrival, they are Slowed by 90% for 3.5 s.

### Ultimate
- Zga instantly gains a **Shield** of 15–20% of his max HP and dismantles his weapon. The three parts land at the feet of the three nearest allies; an ally claims a part by walking over it within 3 s. Each part grants a unique passive for 15–20 s. Unclaimed parts return to Zga, and he gains their passives himself.
- During this time Zga cannot use his weapon attacks or skills; he fights with rapid close-range punches. Each punch that lands permanently grants him a very small amount of max HP (~0.5).
- **Body:** the holder's Primary Attacks become stronger and slightly faster, dealing bonus damage after every hit.
- **Chain:** after every 2 ability uses, the holder's next ability **Stuns** all enemies hit. If that ability already Stuns, it **Crushes** instead.
- **Cannonball:** the holder gains movement speed; allies moving toward the holder also gain movement speed. Every 3–4 s, the cannonball heals its holder and the closest ally; if either is at full HP, they gain extra movement speed instead.
- When the Ultimate ends, Zga recalls all parts and reforms his weapon.

---

## Ironworks
- **Hero Type:** Barrier
- **Range:** Melee
- **Difficulty:** 3.5 / 5
- **Labels:** Techno, Royal (Origins) · Engineer (Class)
- **Primary Attack:** Impact Slam

### Feature — Aegis Feedback
Successful Blocks instantly grant Ironworks a small **Shield**.

### Passive — Adaptive Shield Systems
- Ironworks automatically gains a Shield every 6 s.
- While any Shield is active, taking damage makes him emit a small energy wave that heals him and nearby allies for 10% of the damage the Shield absorbed.
- His Skill 1 and Skill 2 deployments can be picked up by walking over them and recasting the ability, refunding part of that skill's cooldown.
- While at least one deployment is active, his Primary Attacks become long-range beams that push enemies back. The beams inherit Impact Slam's Stage upgrades (Stage 2: the primary target is Stunned; Stage 3: Crush, and splash Slow). This ends when all deployments are picked up or destroyed.

### Final Passive (in development) — Field Drone Armada
On his sacrifice, Ironworks releases up to 3 Field Drones in one coordinated swarm. Each Drone:
- Seeks out a different ally and latches on (if fewer than 3 allies are alive, the extras gather around the ally who needs them most).
- While attached, emits a 6 m aura that heals its host for 1% max HP per second and grants +5% movement speed.
- Persists until the end of the chapter.

### Skill 1 — Hex Barrier
- Ironworks tosses a hex-shaped barrier to a target location. While deployed, it forms a barrier with **Fortification Points (FP)** (TBD) that prevents enemies and enemy skills from entering.
- If picked up, teammates standing inside the barrier's zone instantly gain 30% damage reduction for a short duration.

### Skill 2 — Magnetic Pylon
- Ironworks tosses a pylon that creates a long-range energy tether to him and all nearby teammates.
- While connected, the pylon gives each connected ally a small **Shield** every 2 s. Enemies crossing a tether line are heavily **Slowed**.
- If Ironworks picks up the pylon, all connected teammates instantly gain a movement speed boost and a large Shield.

### Ultimate — Overdrive Overlord
- Ironworks enters Overdrive for a duration, gaining high movement speed.
- His passive Shield interval drops from 6 s to 3 s, and the heal from absorbed damage rises from 10% to 25%.
- He cannot use Primary Attacks (Skills 1 and 2 may also be disabled if too strong). Deployments can still be picked up.
- He automatically **Taunts** all nearby enemies every 3 s.
- While running, he drops mini-barriers behind him that block enemies and disappear after a short duration.
- The first time he takes lethal damage during the Ultimate, he cheats death: he returns with 1 HP and a Shield of 50% of his max HP, and the Ultimate continues until its duration ends.

---

## Ug
- **Hero Type:** Barrier
- **Range:** Melee (ranged while her umbrella is open)
- **Difficulty:** 3.5 / 5
- **Labels:** Witch, Mistral (Origins) · Captain (Class)
- **Primary Attack:** Cleave Sweep

### Feature — Aero Draft
- Each successful Block grants Ug a **Zephyr Stack** (max 4). Each stack grants +5% movement speed and increases the push distance of her umbrella attacks (see Passive).
- At max stacks, her next Primary Attack consumes all stacks to create a small wind tunnel that pulls enemies in and stays for TBD s.

### Passive — Gale Force
- **Windborne:** Ug is immune to **Knockback**. Whenever an effect would knock her back, she gains a Zephyr Stack instead. _(Replaces the former floating mechanic, removed along with jumping between floors.)_
- After using an ability, her Primary Attacks change for TBD s and become ranged: she opens her umbrella and each attack pushes enemies in a small rectangle in front of her.
- Moving continuously for 2 s grants her +20% movement speed and leaves a **Wind Current** on the ground behind her until she attacks. Allies walking on it gain the same movement speed bonus.

### Final Passive (in development)
All allies gain a double jump. Each double jump emits a small wave that pushes nearby enemies slightly away. _(Relies on jumping, which has been removed — to be revisited.)_

### Skill 1 — Aero Charge / Umbrella Bash
- Up to 2 charges.
- **Tap:** Ug gains a **Shield** that scales with her missing HP. If she already has more Shield than TBD (~40%) of her max HP, all her Shield is converted into HP instead. She also grants herself and nearby allies an attack speed buff for TBD s.
- **Hold:** Ug charges forward in a dash; the distance scales with how long the button is held.

### Skill 2 — Sky Bastion
- Ug opens her umbrella, creating a large barrier in front of her. The barrier has no FP and blocks unlimited damage.
- Allies standing behind the barrier heal slowly over time.
- While the barrier is up, Ug cannot use her other skills or her Feature, and her attacks become ranged.
- The barrier closes after TBD s or when Skill 2 is pressed again.
- Its cooldown will be tuned to its strength (TBD).

### Ultimate
- Ug creates a massive, long rectangular wind tunnel for TBD s. If it hits a wall or obstacle, it bounces and continues in another direction.
- The tunnel continuously pushes all enemies aside; enemies cannot remain inside.
- Allies inside the tunnel gain a Shield that grows over the duration.

---

## Drago
- **Hero Type:** Barrier
- **Range:** Melee
- **Difficulty:** TBD
- **Labels:** Ancient (Origin) · Warrior (Class)
- **Primary Attack:** TBD
- Drago fights with his **Dragon** companion.

### Feature
When Drago successfully Blocks, his Dragon flutters: Drago gains an instant movement speed boost and the closest enemy becomes **Smoldering**.

### Passive
- Drago heals while walking, every TBD (~2) s of walking, scaling with his movement speed.
- When healed by someone else, he gains movement speed.
- His movement speed has a cap (TBD). While at the cap, any further movement speed he would gain is converted into a **Shield** for himself and teammates within a radius. This Shield does not stack with itself.

### Final Passive
_TBD._

### Skill 1
- His Dragon breathes fire in a cone for TBD (~2) s. Drago can move while it breathes. The fire deals very little damage.
- Enemies burned for TBD (~1) s become **Smoldering** for a duration.

### Skill 2
- The Dragon uncoils and spins around Drago, forming a circle that starts small and grows over time.
- During this, Drago's movement speed is greatly reduced, he cannot use skills or Primary Attacks, and he takes greatly reduced damage.
- Enemies that enter the circle take a little damage every second and are forced to walk toward Drago until it ends (Stage Bosses are immune to forced movement). Stunned enemies are pulled too, and take damage while being pulled.
- It ends after TBD (~6) s, when the Dragon's **FP** is depleted, or when Skill 2 is pressed again.
- On ending, scaling with how long it lasted: enemies still inside take damage, are **Crushed** and become **Smoldering**; Drago and his allies gain a Shield.

### Ultimate
- Drago and his Dragon ascend. His passive movement speed cap is removed during the ascent. The Dragon carries him at incredible movement speed.
- Activating the Ultimate again makes them descend, dealing area damage at the landing spot and granting a Shield to allies there and to Drago. All of his movement speed above the cap converts into this landing Shield.
- His first use of Skill 1 and Skill 2 afterwards has doubled duration and range.
- _Presentation: on ascent, the camera tilts up / pulls out slightly; on landing, strong camera shake with smoke and fire particles._

---

## Güno
- **Hero Type:** Barrier
- **Range:** Melee (Skill 2 has longer range)
- **Difficulty:** 3 / 5
- **Labels:** Swordsman, Etherborn (Origins) · Captain (Class)
- **Primary Attack:** TBD

### Feature
When Güno successfully Blocks a high enough amount of damage (threshold TBD), he reduces all skill cooldowns (Ultimate included) by TBD (~2) s for himself and every ally who currently has a Shield.

### Passive — Meditation
- After 4 s of inactivity (no skills, no Primary Attacks, no movement), Güno starts to meditate: he heals himself and manifests a circle around him.
- Every TBD (~2) s, allies inside the circle gain a small Shield and a damage increase. The damage increase starts at 5% and grows by 2% per second of meditation, up to a 25% cap.
- Moving or using a skill stops meditation. Blocking and taking damage do not.

### Final Passive
_TBD._

### Skill 1
- Güno gives himself and a selected ally a **Shield** for a duration.
- The first time the Shield breaks on Güno, both get it again. The first time it breaks on the ally, both get it again. (At most two re-grants per cast.)

### Skill 2
Longer range. Güno targets an ally or an enemy.
- **Enemy:** he runs to the target, **Stunning** every enemy he passes along the way, then damages and **Crushes** the target. His next Primary Attack deals area damage and Crushes enemies.
- **Ally:** he runs to the ally even faster, Stunning every enemy along the way, and gives the ally a Shield on arrival. He then stands in front of that ally in a guard state for TBD (~5) s, during which his Blocks become a large half-circle sword sweep he can perform every TBD (~0.5) s.

### Ultimate
- Up to 2 charges.
- Güno creates 3 large spots of sunlight near allies (close to them, not directly beneath them) for TBD (~10) s.
- Allies inside a spot get the maximum Meditation damage increase (25%), gain a Shield every 1 s, and heal every time they use a skill.

---

## Horo
- **Hero Type:** Barrier
- **Range:** Melee
- **Difficulty:** 3.5 / 5
- **Labels:** Techno (Origin) · Warrior (Class)
- **Primary Attack:** Impact Slam
- **Base max HP:** slightly lower than other Barriers.

### Feature
- When Horo successfully Blocks, she gives a **Shield** to herself and the closest ally, scaling with the damage she blocked.
- A successful Block also reduces Skill 2's cooldown.

### Passive
Every 2nd Primary Attack is a half-circle kick that pushes enemies slightly.

### Final Passive (in development)
Permanent Hologram Copies for everyone? _(Idea stage.)_

### Skill 1
- Horo dashes and gains reduced incoming damage for TBD s.
- **Second use:** she deals small area damage around herself and sends out a projectile. Enemies hit by this skill are **Taunted** to her (they attack only her).

### Skill 2
- Up to 3 charges.
- Horo targets an enemy and creates a **Hologram Copy** of herself — a light-blue silhouette of Horo — next to it. The copy performs Primary Attacks on that enemy; when the enemy dies, the copy targets the closest enemy and continues.
- A Hologram Copy has 50% of Horo's max HP and lasts 15 s, or until its HP reaches 0. Max 4 copies at once.
- Copies have her Passive, and parry whenever Horo Blocks. A copy's parry only negates damage: it does not trigger Horo's Feature (no Shields, no Skill 2 cooldown reduction).
- Copies perform Skill 1 whenever Horo does (in the same direction). They also mirror her Ultimate, but with 25% Reflect and no max HP gain.
- Copies receive 80% of any Shield Horo gains.
- Copies are not allies. Damage dealt by copies fills Horo's Warrior Bar at 50% effectiveness.

### Ultimate
- For TBD s, whenever Horo takes damage, she returns TBD (~50%) of it to the source enemy (**Reflect**).
- When the duration ends, she permanently gains max HP scaling with the total damage she reflected, capped at +5% max HP per cast.

---

## Elastikya
- **Hero Type:** Barrier
- **Range:** Melee
- **Difficulty:** 3.5 / 5 (tentative)
- **Labels:** Anomaly (Origin) · Fracturer (Class)
- **Primary Attack:** Trinity Brawler

### Feature
- When Elastikya successfully Blocks an attack, he **Reflects** a portion of the damage back to the attacker.
- His Block cooldown is slightly longer than other Barriers'.

### Passive — Rubber Body
- He takes reduced damage scaling with his current HP: the healthier he is, the thicker his rubber skin (e.g., 20% damage reduction at 90–100% HP, scaling down to 2% at 0–10% HP).
- **Holed:** if he takes burst damage of 35% or more of his max HP within 1 s, he cannot drop below 1 HP from it and instantly gains a **Shield** equal to the damage taken. His body fills with cartoonish holes and he suffers a heavy self-Slow while rapidly regenerating HP.
- Holed ends when he has regenerated HP equal to the burst, or when the Shield breaks (in that case the Slow ends and regeneration stops). This effect has a cooldown (TBD).

### Final Passive (in development)
_TBD. (The Figma card currently repeats Horo's "Permanent hologram copies for everyone?" idea.)_

### Skill 1
- Elastikya wildly lengthens his right arm and spins 360° five times. Enemies hit by the spinning arm are **Slowed** and take moderate damage.
- After the 5th spin, his fist grows to giant size and he slams it into the ground, **Crushing** enemies in the impact zone.

### Skill 2
- He bends his legs into a loaded arch and leaps across the battlefield. While airborne, his rubbery skin **Reflects** all incoming projectile damage.
- On landing, he sprouts several stretching arms that reach toward allies in range; each hand follows its ally within a larger range. If an ally "high-fives" a hand by hitting it with a Primary Attack, both Elastikya and that ally instantly gain a **Shield**. The hand then rapidly retracts, **Micro-Stunning** enemies along its path.
- If he hits a wall during the leap, he ricochets, bounces again and repeats the landing effects. Max 2 wall bounces per cast.
- Can be cast while Skill 1 or the Ultimate is active.

### Ultimate
- Elastikya anchors his arms and starts stretching them outward at incredible speed. A visible circular boundary on the ground shows his reach and keeps expanding for TBD s.
- He can move freely while his arms stretch. While he moves, the circle stops expanding but follows him.
- When the duration ends or the Ultimate button is pressed again, his arms snap shut, grabbing every enemy inside the circle, dragging them directly in front of his current position and dropping them in a pile. (Stage Bosses are immune to forced movement.)
