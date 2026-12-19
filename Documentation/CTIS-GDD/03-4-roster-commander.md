# 3.4 Roster — Commanders

_Hero names are working names. Final Passives are in development and not final._
_A Commander's Feature is a modification of their Roll (see `03-hero-system.md`)._

---

## Bahadır
- **Hero Type:** Commander
- **Range:** Ranged
- **Difficulty:** 4 / 5
- **Labels:** Techno, CTIS (Origins) · Enchanter (Class)
- **Primary Attack:** Pierce Bolt

### Feature — Infiltration (Roll modification)
Bahadır enters invisibility, gaining a significant movement speed boost and 100% **Ghost Effect**. During this stealth period (duration TBD), he **Stuns** any enemy he passes directly through. Stage Bosses are not Stunned by Infiltration.

### Passive — Network Sync
- **Speed Sync:** If Bahadır successfully triggers a **Spyware** recovery (this has a cooldown), or if he is near an ally, he and nearby allies gain a movement speed boost.
- **Packet Stacks:** Bahadır gains 2 **Packet Stacks** each time he uses Skill 1, Skill 2 or his Ultimate, and 1 each time he uses his Roll (Infiltration). Max 10; gains above the cap are lost.
- **Ping:** While Bahadır has 5 or more Packet Stacks, his Primary Attack becomes **Ping**. Each Left Click spends 1 Packet Stack and marks the enemy inside the cursor circle (Ping range TBD). Holding Left Click repeats Ping at the Ping interval (TBD). The same enemy can be Pinged multiple times; its count is shown as a single counter ring above it.
  - A Ping session starts at 5 or more stacks and lasts until his stacks reach 0; he cannot leave it earlier. He cannot gain Packet Stacks during a session.
  - If no enemy is inside the cursor circle, the Primary Attack fires a normal Pierce Bolt instead (no stack is spent), except during the Rootkit hack, when he can only Ping.
- **Packet Drop:** No Drop falls during the session. When his stacks reach 0, the Drops start falling 0.5 s later, in click order, in quick succession (interval TBD), beginning with the first Pinged target. Each Drop locks onto its target's position when it starts falling (fall time TBD), shows a ring on the ground, and deals small area damage (damage and radius TBD).
  - Walking, Rolling and using skills do not interrupt a Ping session.
  - Packet Drop deals damage only (no Stun). Spyware's increased damage applies, and Spyware recovery on death works as normal.
  - If a Pinged enemy dies or despawns before the Drops launch (before his stacks reach 0), the stacks spent on it return to Bahadır. Once the 0.5 s countdown has started, a Drop whose target has died or despawned lands at its last position.
  - Bodyguards and allies cannot be Pinged and are never damaged (no friendly fire).
  - Stage Bosses can be Pinged; damage is flat.
  - Packet Drop is not a projectile: it falls from above, so effects that intercept or Block projectiles (e.g., Wall Weaver's Siphon Bulwark) do not stop it.
  - Pending Pings are cleared, and their stacks refunded, on a floor transition.

### Final Passive (in development)
When allies kill a zombie, their ability recharge times are reduced by 2 s and they gain movement speed.

### Skill 1 — Binary World
Skill 1 has two forms, **0** and **1**. Using one form automatically switches to the other.
- **Form 0:** Bahadır throws a "0" that **Stuns** every enemy it passes through and makes them **Bugged**. A Bugged enemy that later receives Spyware becomes Bahadır's **Bodyguard**, taking slow damage over time until it dies. Elites and Stage Bosses cannot become Bodyguards.
  - Double-pressing the skill during Form 0 makes Bahadır hop onto the thrown "0" and ride it.
- **Form 1:** Bahadır throws a "1" that stabs into an enemy, dealing damage and **Slowing** it. If the target has Spyware, every enemy carrying Spyware within range (TBD) is stabbed at the same time.

### Skill 2 — Insecure Payload
- Up to 4 charges.
- Bahadır uploads a **Spyware** virus onto a target enemy. While infected, the enemy takes significantly increased damage from all sources and suffers continuous minor chip damage.
- When an infected enemy dies, the Spyware returns to Bahadır, instantly reducing all his active ability and Ultimate cooldowns by 2 s.
- The returning Spyware hovers around Bahadır for 3 s. If he Stuns an enemy during this window, the Spyware automatically uploads itself to that target.

### Ultimate — Rootkit
Bahadır roots himself in place to hack a target (hack time TBD). The target can be a spawn zone or a Stage Boss.
- **While hacking:** A Stun pauses the hack, and it resumes when the Stun ends. If Bahadır dies, the hack is cancelled. Using the Ultimate grants his Packet Stacks immediately. During the hack he cannot use other skills or his normal Primary Attack; the only action available is Ping (if he has 5 or more Packet Stacks).
- **Spawn zone** (spawn zones are visible to players): once the hack is complete, all enemies emerging from that zone spawn pre-infected with Spyware (duration of the effect TBD). This Spyware does not return to Bahadır and grants no cooldown reduction.
- **Stage Boss:** the boss becomes **Hacked** for TBD s. Its next 2 ability casts are cancelled, and it takes damage on each cancelled cast. A visible Hacked overlay shows the remaining cancels.
- **Root Access:** Once the hack is complete (on either target type), Bahadır enters **Root Access** for TBD s (~10 s). Nothing of Root Access is active during the hack, so his allies must protect him while he is rooted.
  - **Firewalls:** Two Firewalls orbit Bahadır. When an enemy projectile collides with a Firewall, it is Blocked. Firewalls cannot be damaged and disappear when Root Access ends.
  - He and nearby allies gain movement speed (TBD; radius TBD). Only his Roll cooldown is reduced (TBD).
  - His Roll becomes a teleport with the same range as his normal Roll, and he can teleport through walls. If the destination is not a valid standing position, he lands at the nearest valid one. Infiltration still applies: he turns invisible with 100% **Ghost Effect** and gains its movement speed boost for its normal duration, and every enemy on the straight line between his start and end points is **Stunned** (Stage Bosses are not).

---

## OK
- **Hero Type:** Commander
- **Range:** Ranged
- **Difficulty:** 3 / 5
- **Labels:** Ebonwood (Origin) · Captain (Class)
- **Primary Attack:** Flak Shot

### Feature — Instinct Trigger (Roll modification)
OK and her **Bonded** allies perform a Primary Attack immediately after using an ability, and automatically fire a Primary Attack while Rolling.

### Passive — Suppression of the Woods
Every 5 s, enemies within a radius of OK (TBD) that are at or below 20% HP cannot attack and are **Slowed** by 99% for TBD (~2) s.

### Final Passive (in development)
Primary Attacks become instant double attacks that **Blind** enemies for 0.5 s.

### Skill 1 — Flashburst
- OK charges a light arrow in her bow and detonates it instantly without firing it. The sparkling explosion deals moderate area damage in a circle (radius TBD), **Blinds** all nearby enemies for a duration, and fully illuminates darkened environments.
- Afterwards, her next 4 Primary Attacks briefly **Stun** enemies, and the very next one is fired as an instant 3-shot.

### Skill 2 — Forest Bond
- **If no allies are Bonded:** OK bonds herself to the other allies. A bond breaks and reconnects depending on the distance between OK and that ally (range TBD). When a bond first connects, the ally gains a small heal and a small Shield.
- **While allies are Bonded:**
  - **Mini-passive:**
    - When OK uses Skill 1, her Bonded allies' next 4 Primary Attacks change the same way (brief Stun), and their next 3 Primary Attacks are instant 3-shots.
    - After OK's Ultimate, the same arrow rain falls for Bonded allies too, with the same range and damage (location TBD).
    - OK and her Bonded allies constantly light up a small area around themselves.
  - **Active:** Bonded allies are pulled behind OK and **Cleansed** of all harmful effects. OK's Passive activates.

### Ultimate — Sky Shatter Volley
- OK's Passive activates.
- She fires an arrow into the sky, starting a rapid arrow rain around her for 5 s (radius TBD).
- The rain's damage is based on enemies' current HP: up to 80% of their current HP over 3 s. Elites take at most 30% of their current HP. Stage Bosses take flat damage instead (value TBD).
- Shorter cooldown than other Ultimates.
- OK's Passive triggers once more when the Ultimate ends.

---

## Barış
- **Hero Type:** Commander
- **Range:** Ranged
- **Difficulty:** 3 / 5
- **Labels:** Techno, CTIS (Origins) · Engineer (Class)
- **Primary Attack:** Pierce Bolt
- Barış fights with a gravity-manipulating **watch**.

### Feature — Phase Step (Roll modification)
Barış's Roll is a short teleport that leaves an **X Trace** at the departure point.

### Passive
- At the start of each Stage and before each Stage Boss fight, Barış picks one **Improvement** from three options offered by his watch (e.g., damage, health, cooldown/recharge time, speed).
- His skills have upgrade levels (Upgrade 1, Upgrade 2). Each level requires 2 **upgrade points**. Upgrade points come from his Ultimate (see below; other sources TBD).

### Final Passive (in development)
Everyone gains Barış's Improvements.

### Skill 1
All effects work within a range (TBD).
- **Base:** If Barış targets enemies, his watch's gravity pushes them away from him. If he targets a location, he dashes there.
- **Upgrade 1:** If he targets enemies, he can move them anywhere, and pushes them farther. If he targets a location, he teleports there instead.
- **Upgrade 2:** Whenever Barış teleports, dashes or leaps (walking does not count), he becomes invulnerable for 2–3 s. Whenever an enemy within range teleports, dashes or leaps (walking does not count), Barış drains a percentage of its HP and gives it to himself.

### Skill 2
- **Base:** Barış fires an X-shaped blast from his watch, dealing damage. The X leaves an **X Trace** on the ground. Whenever he uses this skill again, zombies standing on existing traces take burn damage and are **Slowed**.
  - **Mini-passive:** the farther a burned enemy is from Barış, the more burn damage and Slow it takes.
- **Upgrade 1:** When Barış fires, the X detonates immediately with the same effect as a trace, then leaves a trace.
- **Upgrade 2:** **Mini-passive:** whenever an enemy is hit by Barış 3 times, it teleports to the X Trace farthest from Barış and keeps taking burn damage.

### Ultimate
- Barış fuses with his watch and fires a beam from his forehead, activating every X Trace it hits.
- Each cast grants 1 upgrade point (half of an upgrade level).

---

## Scha
- **Hero Type:** Commander
- **Range:** Melee
- **Difficulty:** 5 / 5
- **Labels:** Swordsman (Origin) · Fracturer (Class)
- **Primary Attack:** TBD
- Scha fights with a pair of giant scissors that can be **assembled** or **split** into two blades.

### Feature (Roll modification)
_TBD._

### Passive
- **Bump:** when Scha hits a charging enemy that is about to collide (with her or an ally) with a Primary Attack, she bumps it backward, **Stunning** it and completely cancelling the impact. After a Bump, her next Primary Attack becomes a crescent-shaped cleave with bonus damage.
- While her scissors are split, she gains movement speed that scales with the time spent split.
- Reassembling the scissors grants **Shields** to herself and nearby allies.
- Passing through an ally with movement or dashes grants that ally a small Shield (per-ally cooldown).

### Final Passive
_TBD._

### Skill 1
Scha dashes to a medium-long range location. If her scissors are assembled, she splits them for a duration, then reassembles them.

### Skill 2
A three-step combo; each step is activated by pressing Skill 2 again within a time window. If the scissors reassemble during the combo, it immediately jumps to Step 3.
- **Step 1:** Scha throws one blade to a long-range location.
  - If it hits no enemy, she pulls herself to it and reassembles the scissors.
  - If it hits enemies, it deals damage and applies a heavy **Slow**. She can continue within 4 s; otherwise, the enemies hit are automatically pulled toward her and the scissors reassemble.
- **Step 2:** She throws the other blade.
  - If it hits no enemy, she pulls herself to that location, pulls the enemies from Step 1, and reassembles the scissors.
  - If it hits enemies, it deals damage, then pulls all enemies from Steps 1 and 2 to Scha (spinning them), reassembles the scissors and emits a sonic burst on landing that **Slows** enemies and deals cut damage, marking them to take extra damage for TBD s.
- **Step 3:** Scha damages a triangular area in front of her and Slows the enemies hit.
- Enemies pulled during this combo count as "charging", so her Bump can trigger on them.

### Ultimate
- On activation, Scha gains 6 Ultimate stacks. The Ultimate goes on cooldown immediately, and the Ultimate ends after a duration whether or not all stacks are used.
- **Each stack:** creates a large circular zone at a target location, with her split scissors as its two endpoints. Enemies inside take increased damage and are Slowed. Scha becomes invisible and gains bonus movement speed for a short duration.
- If she uses an ability that needs her scissors (e.g., Skill 2), or uses another Ultimate stack while the zone exists, the zone ends immediately, the scissors reassemble, and she loses the Ultimate's invisibility and speed.
- During the Ultimate, each time she reassembles her scissors: enemies in a small radius around her are **Crushed**, nearby allies receive a larger Shield, and enemies inside the closing zone are damaged and **Stunned**.

---

## Anaporta
- **Hero Type:** Commander
- **Range:** Melee
- **Difficulty:** 4.5 / 5
- **Labels:** Anomaly (Origin, tentative) · Class TBD
- **Primary Attack:** Recycler Claws

### Feature (Roll modification)
Anaporta's Roll is a **ghost jump** (teleport). Up to 2 charges.

### Passive
Whenever Anaporta moves by any means (walking, Rolling, teleporting), she leaves lingering **Portal Amalgams** on the battlefield. She collects them by walking over them, building a stackable resource pool.

### Final Passive
_TBD._

### Skill 1
- Anaporta opens a spatial portal directly in front of her for 0.6 s that absorbs and nullifies all incoming enemy damage. If it absorbs any damage, she heals. If it absorbs nothing, 40% of its cooldown is refunded.
- **Energy Bar:** Skill 1 has its own bar (e.g., 2500 max capacity), filled by the damage the portal absorbs and by the Portal Amalgams she collects. When the bar reaches activation capacity, Skill 1 gains its evolved form. She can still use the portal parry normally while the bar is full (input for triggering the evolved form TBD).
- **Laser Array (evolved):** consumes all collected Portal Amalgams. Mini-portals open in front of Anaporta and every ally within a large radius, each firing a continuous energy beam in the direction that hero is facing for TBD s. Overcharging the bar extends the duration (e.g., 2500 energy = 2.5 s, 3000 = 3 s), up to a cap (TBD; ~5 s). The beams rotate as the heroes turn. They deal heavy damage to enemies and continuously grant minor healing to the beam's origin hero and to any ally the beam hits.

### Skill 2
- Up to 2 charges. Its cast range scales with the number of Portal Amalgams she currently holds.
- Can be cast while Stunned, instantly removing the Stun.
- **Location:** she opens a mini-portal, teleports there and gains a **Shield**.
- **Ally:** she teleports to the ally, instantly Cleansing any Stun or crowd control on them. A second mini-portal opens beside them, and she teleports both of them to the cursor location.
- **Enemy:** she teleports to the enemy. As she arrives, a new portal opens in the same line as her jump; she grabs the enemy, pulls both through it, and deposits the enemy far away along that line. Pressing Skill 2 again blinks her back to her starting point. (Stage Bosses are immune to forced movement.)

### Ultimate
- Anaporta tears open a massive, unstable black-hole portal at a target area for 2 s. During this time, it pulls in and banishes all enemies within its large radius, holding them in a pocket dimension for up to 4 s.
- After 4 s, or when she presses the Ultimate again, she hurls all trapped enemies out of the portal at a chosen target location, slamming them into the ground for massive area damage and a **Stun**.

---

## Locada
- **Hero Type:** Commander
- **Range:** Melee
- **Difficulty:** 4 / 5
- **Labels:** Ancient (Origin) · Warrior (Class)
- **Primary Attack:** Duelist's Advance

### Feature — Tactical Backflip (Roll modification)
For TBD s after casting any skill, Locada can perform a **Tactical Backflip** instead of her Roll. It moves her straight backward from the direction she is facing when pressed. After the backflip, her normal Roll returns and resumes its cooldown where it was.

### Passive — Harmony
- Locada gains **Destruction Stacks** from Skill 2 and **Creation Stacks** from her Ultimate, in proportion to each skill's cooldown. Example: if Skill 2's cooldown is x and the Ultimate's is 2x, each Skill 2 grants y Destruction Stacks and each Ultimate grants 2y Creation Stacks — using both on cooldown keeps them balanced.
- When her Destruction and Creation Stacks are equal or close (e.g., within 2–3), she enters **Harmony**: she heals on entering it, and while in Harmony gains increased damage and movement speed.

### Final Passive
_TBD._

### Skill 1
- Locada lunges forward into a spinning dance of three 1.5 s phases (4.5 s total). During each spin she holds her shield outward, **Blocking** all incoming damage.
- At the end of each spin, she delivers an instant sword slash in front of her before moving into the next spin.
- The third slash checks her stacks and refunds part of the cooldown of whichever skill (Skill 2 or the Ultimate) is behind.
- **In Harmony, Skill 1 changes:** Locada separates her Creation (shield) and Destruction (sword). She throws her shield at a target enemy, embedding it and dealing minor damage and Slow. Reactivating Skill 1 makes her dash to the target with her sword, dealing heavy burst damage and resetting Skill 1's cooldown. If the enemy dies while the shield is embedded, the shield violently returns to her, releasing a massive healing wave to all allies in a wide radius. The healing wave has its own cooldown (TBD).

### Skill 2
Grants Destruction Stacks. Can target an enemy or herself.
- **Enemy:** instantly **executes** the target. If the target is an elite, it instead deals flat damage equal to 50% of its max HP. A massive triangular cone then erupts behind the target: enemies inside have their Shields permanently shattered and become **Vulnerable** (taking increased damage from all sources). Enemies in the cone above 50% HP also suffer a 3 s damage-over-time that forces their HP down to exactly 50%; healing received during those 3 s does not offset it. Elites suffer this drain at 50% effectiveness; Stage Bosses take flat damage instead (global rule).
- **Self (or anywhere other than an enemy):** Locada slams the floor, creating a large circular zone that instantly damages and **Stuns** all enemies inside. For the next 3 s they are heavily **Slowed**; then the zone detonates, damaging and Stunning them a second time.

### Ultimate — Relics
- Grants Creation Stacks. Shorter cooldown than other Ultimates.
- The game reads Locada's situation and summons a matching **Relic**. Pressing the Ultimate again activates it.
- The Ultimate icon shows, live, which Relic would currently be summoned.
- If several conditions are met, a fixed priority order decides (order TBD).
- What happens when no condition is met: TBD (an empty summon should be avoided).

| Condition | Relic | Effect |
|---|---|---|
| Locada below 40% HP | Vitality | Bursts into a massive healing aura for the team. |
| 5+ enemies in melee range | Anvil | Falls directly where she stands as soon as it is summoned. |
| Nearest targeted enemy is far away | Boomerang | Thrown at the closest enemy, damaging enemies in between on the way out and back. Knocks Locada back when used. |
| A nearby ally is at or below 20% HP | Phoenix | Used on the ally; while carrying it for TBD s, the ally cannot drop below 1 HP. |
| A nearby ally is crowd-controlled | Purifying | Usable while crowd-controlled. Locada and nearby allies are Cleansed and gain crowd control immunity for 3 s. |
| No teammates nearby | Tether | Pulls all teammates across the map to her. |
| Stealthed / invisible enemies nearby | Oracle | Lights up a circle around her; all stealthed enemies are revealed and Stunned. |
| 8+ projectiles in the air | Vortex | Sucks all projectiles into the relic for 3 s. |
| Environmental hazards are hurting allies heavily | Terraform | She selects an area that becomes blessed for a duration, immune to environmental hazards. |
| Allies' Ultimates are on cooldown | Chronos | Refunds part of her allies' Ultimate cooldowns (not Locada's own). |
| A Stage Boss or elite is nearby | Executioner | Deals damage to a single enemy, scaling with its max HP (Stage Bosses take flat damage instead — global rule). |
| Very fast enemies are rapidly approaching the team | Gravity | Creates a massive gravity well; enemies inside cannot dash, leap or teleport, and their movement speed is hard-capped very low. |
