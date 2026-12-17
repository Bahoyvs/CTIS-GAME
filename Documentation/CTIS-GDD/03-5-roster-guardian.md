# 3.5 Roster — Guardians

_Hero names are working names. Final Passives are in development and not final._
_A Guardian's Feature is a teleport to an ally (Space). Each Guardian adds a unique effect when using it on an ally (see `03-hero-system.md`)._

---

## CB
- **Hero Type:** Guardian
- **Range:** Ranged
- **Difficulty:** 4 / 5
- **Labels:** Witch, Ancient (Origins) · Catalyst (Class)
- **Primary Attack:** TBD

### Feature
When CB teleports to an ally, she creates spikes around herself, damaging nearby enemies.

### Passive — Faith Ally
- At the start of each Stage, CB nominates one ally as her **Faith Ally**. The ally must accept the **Vow**; if they decline, CB nominates another ally.
- The Faith Ally begins the Stage with reduced max HP, movement speed, attack speed and damage (values TBD).
- At 50% **Stage Completion**, the Faith Ally's stats become double their base values (HP, movement speed, attack speed, damage).
- At 75% Stage Completion, the Faith Ally is fully healed and all their ability cooldowns are reset. From then until the end of the Stage, every ability the Faith Ally uses is **Double Cast**; their Ultimate is Double Cast only once.
- **Stage Completion** = Pixel Points collected ÷ the Stage Boss summon cost.
- **Double Cast rule:**
  - Instant effects repeat once, 0.3 s later, at the same target or in the same direction.
  - Duration-based, mode-changing and toggle abilities are not cast a second time; they gain +50% duration instead.
  - Charges and resource gains (stacks, points) are not doubled.

### Final Passive (in development)
All allies gain a **Faith Bar** that fills as they deal or receive damage. When an ally's Faith Bar is full, they receive a small healing burst and temporarily enter a **Second Faith Form**, gaining the same benefits as a Faith Ally for a limited time.

### Skill 1
- CB grants an ally a massive **Shield** for 20 s.
- While the Shield is active, it slowly deals damage directly to the ally's HP (not to the Shield). This damage cannot drop the ally below 1 HP.
- If the shielded ally deals TBD damage while the Shield is active, they recover the HP lost to the Shield's damage.

### Skill 2
- CB **Neutralizes** an ally for 12 s and creates a **Spirit Ally** copy of them.
- The Spirit Ally can attack and use skills as normal, and is immune to all damage and negative effects. Enemies ignore the Spirit Ally and target the real body.
- The ally's real, Neutralized body remains vulnerable: it can still be attacked and crowd-controlled. If the body dies, the ally dies and the Spirit Ally disappears.

### Ultimate
- CB unleashes her full energy, immediately **Cleansing** all negative effects from all allies, including Neutralized, Crush and other debuffs. Cleansing Neutralized ends Skill 2 immediately (an intentional risk: CB can end her own Skill 2 to save a body she cannot protect).
- She grants invulnerability to herself and the Faith Ally for TBD s.
- During this time, CB drains HP from all nearby enemies and distributes the healing among herself and the rest of the team (excluding the Faith Ally).

---

## TL
- **Hero Type:** Guardian
- **Range:** Ranged
- **Difficulty:** 3 / 5
- **Labels:** Ebonwood (Origin) · Tempo (Class)
- **Primary Attack:** Rapid Needle

### Feature
When TL teleports to an ally, that ally receives +30% healing from all sources for 4 s.

### Passive — Hit Streak
- TL has a circle around her, with a much larger radius than OK's.
- **Hit Streak:** consecutive Primary Attack hits on the same target. Both hits of a Tempo double attack count.
  - If the target dies, the streak carries over to the next target TL hits within 1 s.
  - Switching from a living target to another target breaks the streak.
- **3 hits:** TL deals increased damage to that target, heals herself with every Primary Attack, and her circle's radius increases slightly. These bonuses are lost when the streak breaks.
- **7 hits:** TL and all allies within her circle receive continuous healing for TBD s. This does not stack; every further 7 consecutive hits refresh its duration.

### Final Passive (in development)
All allies heal themselves and their nearest ally when they hit the same target 3 times with Primary Attacks.

### Skill 1
- Up to 2 charges.
- TL throws a thorn projectile that passes through enemies, damaging them and dragging each enemy along its path (Stage Bosses are immune to forced movement).
- **If it hits a wall:** it sticks into the wall and lasts 5 s; the dragged enemies are **Stunned** for 1.5 s and take one more damage instance.
- **If no wall is hit:** it travels to max range and lasts 3 s; the dragged enemies are **Rooted** in place until it disappears.
- While the thorn is active, TL can hit it with her Primary Attack: each hit damages all enemies within the thorn's range and heals all allies within TL's circle. Switching to the thorn breaks her current Hit Streak, but the thorn counts as a target, so consecutive hits on it build a new streak.
- If all dragged enemies die before the thorn disappears: allies within TL's circle gain a significant heal and a small **Shield**; allies outside the circle receive a smaller heal.

### Skill 2 — Seed of Retribution
- TL plants a **Seed** on her current Hit Streak target.
- When her Hit Streak on that target reaches 7 hits, or when the target dies, the Seed bursts: vines erupt from the target in 8 directions, **Stunning** enemies they hit and healing allies they touch.

### Ultimate
- TL takes flight; the camera pulls out to show much more of the map. _(If too complex, the camera change can be implemented later.)_
- Her Primary Attacks target allies instead of enemies:
  - The targeted ally receives a heal and a **Shield**.
  - Enemies around the targeted ally are **Slowed** and take small damage.
  - Allies around the targeted ally gain a smaller Shield.
  - Shields from the Ultimate do not stack; a new one refreshes the existing one.
  - Her Hit Streak also works on allies during the Ultimate (3 and 7 consecutive hits on the same ally).
- She cannot use her other abilities during this time, and cannot take damage while airborne.

---

## Kart
- **Hero Type:** Guardian
- **Range:** Ranged
- **Difficulty:** TBD
- **Labels:** Royal (Origin) · Phantom (Class)
- **Primary Attack:** Card deck, defined by his Passive. _(Exception, like Zga: a non-Gladiator whose Primary Attack is defined by his Passive.)_

### Feature
When Kart teleports to an ally, he and the ally become invisible, and their next attack is a triple attack.

### Passive — The Deck
- Kart carries a 52-card deck: 13 Clubs, 13 Hearts, 13 Spades and 13 Diamonds.
- His Primary Attacks deal small damage and have low attack speed. Each attack throws 3 random cards from the deck. Each card hits a separate target: the first card goes to the clicked target, and each bounce goes to the nearest unit (enemy or ally) not yet hit by that throw. If there aren't 3 targets in range, the remaining cards return to Kart.
- **Deck Preview:** the next 3 cards are shown on the HUD.
- **Poker Hands:** each 3-card throw is evaluated as a hand and announced on screen.
  - **Pair** (two cards of the same rank): the throw is +50% stronger.
  - **Flush** (all three the same suit): the suit's effect spreads in an area.
  - **Three of a Kind:** a bonus burst.
- When the deck runs out, he reloads. While reloading, he gains movement speed and his Feature cooldown resets.
- Each suit has an effect on enemies, on allies, and when the affected enemy dies (durations TBD):

| Suit | On an enemy | On an ally | When the affected enemy dies |
|---|---|---|---|
| **Clubs** | **Slow** and attack speed decrease | Movement speed, attack speed and a heal | The Slow and attack speed decrease spread to the 2 closest enemies |
| **Hearts** | Area damage; the enemies take increased damage | Damage boost and a heal | The enemy explodes, damaging enemies around it |
| **Spades** | Cannot attack for a short duration | −0.25 s on Skill 1 and Skill 2 cooldowns, and a heal | If an ally killed it: that ally and Kart become invisible briefly |
| **Diamonds** | **Stun** | A heal; breaks a Stun if the ally is Stunned, otherwise grants a stun shield | If an ally killed it: that ally's next ability Stuns |

### Final Passive
_TBD._

### Skill 1
- Up to 3 charges.
- Kart drops 4 cards from his deck (one of each suit, if available) onto the heads of 4 random enemies.

### Skill 2
- Kart uses 5 random cards from his deck to deploy a clone, jumps back, becomes invisible and is Cleansed of all Slows. The clone **Taunts** nearby enemies.
- When his invisibility ends, the clone starts taking damage. When it has taken enough, it explodes, throwing the 5 cards at the closest enemies, and triggers the invisibility and Slow cleanse again.

### Ultimate
- Kart pulls the missing cards back into his deck and adds an extra 52-card deck (gold cards).
- He gains movement speed, and all of these cards (the missing cards plus the extra deck) fly out on their own (not as Primary Attacks) toward many nearby enemies and allies, or to random spots around him.
- When the Ultimate ends, Kart has a full 52-card deck.

---

## Gobluna
- **Hero Type:** Guardian
- **Range:** Ranged
- **Difficulty:** 2 / 5
- **Labels:** Fate (Origin) · Siphoner (Class)
- **Primary Attack:** Bounce Orb

### Feature
When Gobluna teleports to an ally, she creates a small circle around that ally that lasts TBD s and heals any ally inside.

### Passive
Whenever Gobluna deals damage, allies around the damaged spot heal, scaling with the damage dealt.

### Final Passive (in development)
Enemies are always under **Green Fire**.

### Skill 1
- Very low cooldown (~1 s). Holding the key casts it automatically.
- Gobluna sends three darts that pierce through enemies and allies. They heal allies and damage enemies.

### Skill 2
- No cooldown.
- Gobluna sets enemies in a large semicircle in front of her on **Green Fire**: chip damage that lasts indefinitely.
- Skill 2 can be reused only when no enemies remain under her Green Fire, or through Step 2:
  - **Step 2:** while enemies are still burning, a bar appears. It fills mostly through Gobluna's healing and slowly over time. When it is full, reactivating Skill 2 consumes all Green Fire and **Stuns** every enemy that was burning for 1.5 s.

### Ultimate
- Gobluna sends a powerful, slow-moving blast to the nearest ally. It bounces between allies, wherever they are, for ~18 s. Each time it reaches an ally, it heals them; enemies it passes through take damage.
- She sends a new blast every ~5 s. Sending a blast heals her for 40% of her max HP.
- During the Ultimate, Skill 1's cooldown becomes ~0.4 s.

---

## Bult
- **Hero Type:** Guardian
- **Range:** Ranged
- **Difficulty:** 4 / 5
- **Labels:** Techno (Origin) · Class TBD
- **Primary Attack:** Pierce Bolt

### Feature
When Bult teleports to an ally, he and the ally each gain a **Friend Bot**. A Friend Bot is not given to a hero who is at full HP or already has one.

### Passive
- When one of Bult's bots **Reverts**, the skill it belongs to is refunded, and he gains movement speed and a **Shield**.
  - For skills with charges, 1 charge is restored and the current recharge timer keeps running (e.g., 1 charge with 3 s left on the second → 2 charges with 3 s left on the third).
  - For the Feature, its cooldown resets.
- Max 10 bots present at once.

### Final Passive
_TBD._

### Skill 1
- Up to 4 charges. Bult targets an enemy or an ally.
- **Enemy — Hostile Bot:**
  - The bot reveals the enemy and deals chip damage to it while attached.
  - The enemy deals ~35% less damage to allies and ~75% less damage to Bult.
  - Allies who damage the enemy or move toward it gain movement speed.
  - If an ally kills the enemy, that ally receives an immediate large heal followed by slow healing over time, and the Hostile Bot Reverts.
- **Ally — Friend Bot:**
  - The bot heals the ally while attached.
  - The ally deals greatly increased damage to enemies carrying a Hostile Bot.
  - Bult can use his Feature on an ally carrying a Friend Bot even while the Feature is on cooldown.
  - The Friend Bot Reverts when the ally is fully healed. It cannot be given to an ally at full HP or to an ally who already has one.
- Max Hostile and Friend Bots present: TBD (x).

### Skill 2
- Up to 3 charges.
- Bult plants a **Mine Bot** that activates after TBD s. The same Mine Bot has a different effect depending on who walks over it.
- **An ally walks over it:** it creates an area that heals on creation. Allies in the area gain a **Range Bot**:
  - Range increase. _(If this is hard to implement, it can be changed.)_
  - When the ally deals damage, the Range Bot deals small extra damage scaling with the enemy's distance.
  - Range Bots Revert after dealing enough damage (all Range Bots count as one shared pool).
- **An enemy walks over it:** that enemy and enemies around it are **Crushed** and gain **Stun Bots**:
  - Whenever they take damage, they are **Stunned**. This has a cooldown, during which the Stun Bots sleep.
  - Stun Bots Revert after Stunning enough times.

### Ultimate
- Bult gains a **Beam Bot** for TBD s. Each bot present creates beams to its 3 nearest bots. The beams heal allies and damage and **Slow** enemies passing through them.
- If a bot Reverts while the beams are active, it explodes as it Reverts, healing allies and damaging enemies, then drops a **Shimmer**. Allies who pass through a Shimmer heal and gain movement speed. Each such Revert also extends the Beam Bot's duration.
- When the Beam Bot Reverts, it does not trigger the Passive's refund, but Bult gains more movement speed and a larger Shield.

---

## Scy
- **Hero Type:** Guardian
- **Range:** Melee
- **Difficulty:** 4 / 5
- **Labels:** Swordsman (Origin) · Fracturer (Class)
- **Primary Attack:** Recycler Claws

### Feature
When Scy teleports to an ally, he and the ally gain greatly increased attack speed for TBD s.

### Passive
- Scy's Primary Attacks emit healing circles for allies, but not for himself. The healing does not scale with damage. An ally can be healed by these circles at most once per 0.5 s.
- **Scythe Throw:** every 5th Primary Attack is ranged. He throws his spinning scythe; it stays at range, spinning and dealing damage, for ~2 s, then returns. Scy cannot Primary Attack until it returns, unless he attacks the enemy the scythe is currently damaging: he then immediately dashes to that enemy and **Stuns** it, and his next Primary Attack is a double attack.
- Whenever Scy uses a skill or his Feature, he gains an attack speed stack for a duration. Stacks are capped; when the duration ends, they decay one at a time instead of resetting to 0.

### Final Passive
_TBD._

### Skill 1
A two-step skill.
- **Step 1:** Scy spins the scythe in his hands, **Blocking** incoming damage.
- **Step 2:** he projects a 120° wave that pushes enemies and heals allies it passes through. The more damage he Blocked in Step 1, the stronger and farther the push.

### Skill 2
- Up to 2 charges. Long range.
- Scy targets an enemy and jumps to it. On arrival he **Stuns** it, then performs a Primary Attack that pushes it. If the enemy is attacking an ally, it is pushed away from that ally.
- This Primary Attack counts toward the 5th-attack Scythe Throw counter.

### Ultimate
- Shorter cooldown than other Ultimates.
- Scy jumps to an enemy and deals high damage. If the enemy dies within 3 s, the Ultimate resets.
- Whenever the target dies (within 3 s or later), a healing area appears that lasts TBD s.

---

## Wiro
- **Hero Type:** Guardian
- **Range:** Ranged
- **Difficulty:** 3.5 / 5
- **Labels:** Mistral (Origin) · Class TBD
- **Primary Attack:** Flak Shot (tentative)
- _Wiro fights with a pinwheel._

### Feature
When Wiro teleports to an ally, she and the ally gain a **Shield**, and her Skill 2 cooldown resets.

### Passive — Gust
- Wiro gains **Gust** stacks by using skills and Primary Attacks, up to a cap of 150. After 5 s without gaining Gust, the stacks decrease one at a time.
- Her healing power scales with her Gust.
- **Gale:** at 120+ Gust, every heal she makes also gives the target a small Shield and slightly pushes enemies around them. This bonus triggers at most once per second on the same ally.
- **Sources:**
  - Primary Attack (she swings her pinwheel): +5.
  - Skill 1: +10.
  - Skill 2, Step 1 and Step 2: +10 each.
  - Skill 2 beam: +7 per Primary Attack (see Skill 2).
  - **Boingos:** two Boingos fly behind her. Each gives her +10 every 15 s while with her.

### Final Passive
_TBD._

### Skill 1
- Usable only while Wiro has at least one Boingo with her.
- She gives one Boingo to an ally. The ally receives a Shield and a heal, and heals over time while the Boingo stays on them (up to TBD s). An ally can carry 2 Boingos; attaching the second resets the first one's timer.
- **Hold** (0.3 s) on an ally carrying Boingos: Wiro instantly jumps to that ally (max range TBD, not too short) and takes her Boingos back. Retrieving them gives the ally the same heal and Shield as giving them.
- Giving a Boingo and retrieving Boingos both put Skill 1 on cooldown (TBD).
- If the carrying ally dies, the Boingos return to Wiro.
- When Boingos return to her (by retrieval, when their duration ends, or when the carrier dies), their 15 s Gust timer resets.

### Skill 2
- **Step 1:** Wiro spins, pushing enemies around her.
- **Step 2:** she and allies carrying Boingos gain movement speed and attack speed. Her Primary Attack becomes a beam for TBD s that pierces through enemies and allies (not walls), healing allies and damaging enemies. Each beam Primary Attack grants +7 Gust.

### Ultimate
- Wiro blows on her pinwheel for up to 6 s (holding the button), gaining Gust the whole time. She can walk at reduced movement speed (50%).
- While blowing, she faces the cursor. She and the allies in the wind cone are healed. Enemies and enemy projectiles inside the cone are **Slowed**.
- During the Ultimate, her Gust cap rises to 200.
