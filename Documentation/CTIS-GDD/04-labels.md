# Labels (Origin & Class)

Labels are a separate system from Hero Types.

## Core Rules
- Each hero has at least 2 and at most 3 Labels. Two of them must be:
  1. **Origin Label** (who they are) — identity, background or legacy.
  2. **Class Label** (what they do) — combat style or functional specialty.
- The optional third Label can be another Origin or another Class.
- If at least 2 heroes on the same team share a Label, those heroes gain a buff. No Label works with a single holder.
- **Tiers:** values written as `a/b/c` correspond to **2/3/4 holders** on the team.
- The same hero cannot be picked twice on a team. Some Labels currently have fewer holders than tiers; their higher tiers (and single-holder Labels) will become reachable as new heroes are added.
- **HUD:** Label bars and stacks are shown as small rings above the character, not in a corner of the HUD.
- _Hero names below are working names._

## Hero → Label Map
| Hero | Origin(s) | Class(es) |
|---|---|---|
| CB | Witch, Ancient | Catalyst |
| Ug | Witch, Mistral | Captain |
| AP | Ancient, Royal | Tempo |
| Drago | Ancient | Warrior |
| Locada | Ancient | Warrior |
| Ironworks | Royal, Techno | Engineer |
| Kart | Royal | Phantom |
| Erdem | Forsaken, CTIS | Catalyst |
| Bay | Forsaken, Ronin | Executioner |
| Bahadır | Techno, CTIS | Enchanter |
| Barış | Techno, CTIS | Engineer |
| Horo | Techno | Warrior |
| Bult | Techno | TBD |
| Zga | Fate | Fracturer |
| Kerem | Fate, CTIS | Enchanter |
| Gobluna | Fate | Siphoner |
| Yeliz | Ronin | Warrior |
| OK | Ebonwood | Captain |
| TL | Ebonwood | Tempo |
| Mui | Swordsman, Mistral | Phantom |
| Scha | Swordsman | Fracturer |
| Shi | Swordsman | Executioner |
| Güno | Swordsman, Etherborn | Captain |
| Scy | Swordsman | Fracturer |
| Sta | Etherborn | Enchanter |
| Elastikya | Anomaly | Fracturer |
| Qiwaci | Etherborn | Fracturer |
| Anaporta | Anomaly (tentative) | TBD |
| Wiro | Mistral | TBD |

## Origin Labels

### Witch — CB, Ug
- At the start of every Stage, a **Coven Bar** appears. It fills when Witches use skills or when an enemy dies within a Witch's range.
- When the bar fills, the **Coven Queen** (x/2x/3x HP) is summoned at the center of the map.
- The Coven Queen is a melee attacker with an aura that **Slows** enemies.
- Every 7/5/3 s, she sends a blast through the entire floor that heals allies. Allies hit by the blast apply burning damage with their next attack.

### Ancient — CB, AP, Drago, Locada
- 15/20/30% crowd control resistance.
- The first time each Stage that an Ancient drops below 30% HP, they gain a **Shield**.

### Royal — AP, Ironworks, Kart
- Each Royal starts with 1/2/3 **Knights** in front of them (2 Royals → 1 Knight, 3 → 2, 4 → 3). Knights block incoming damage and die when their HP reaches 0.
- When a Knight dies, all Royals gain a short movement speed boost.
- _Label Knights must look visually distinct from AP's passive and Final Passive Knights._

### Forsaken — Erdem, Bay
- When a teammate dies, Forsakens gain increased damage, movement speed and Life Steal.
- The buffs last TBD s after the death and decay over time, independent of revives.

### Techno — Bahadır, Barış, Ironworks, Horo, Bult
- Every 12/6/3 s, Technos receive the data of the most dangerous enemy (selection rule TBD).
- Hitting that enemy gathers Pixel Points; killing it gathers extra Pixel Points.
- Pixel Points gathered from a single enemy are capped at 3× that enemy's normal Pixel Point drop.

### Fate (Blessed / Cursed) — Zga, Kerem, Gobluna
At the start of the game, each Fate hero individually becomes either Blessed or Cursed.
- **Blessed:** TBD/TBD/TBD skill and Primary Attack range increase, and 10/20/35% cooldown reduction.
- **Cursed:** TBD/TBD/TBD movement speed and 5/7/10% Life Steal. Extra damage when they Stun an enemy, and invisibility for 2 s when they Stun 5+ enemies with a single ability.

### Ronin — Yeliz, Bay
- When Ronins fight alone, they gain increased damage and Life Steal.

### Ebonwood — OK, TL
- Ebonwoods' circular area effects (radius-based zones, such as OK's Passive, Flashburst and Sky Shatter Volley, or TL's Passive circle) have 15/30% increased range.

### CTIS — Erdem, Kerem, Bahadır, Barış
- When a CTIS hero uses their Ultimate, all other CTIS heroes gain 30/50/100% Ultimate cooldown reduction (with a cooldown per Ultimate) and movement speed.

### Swordsman — Mui, Scha, Shi, Güno, Scy
- At the start of every Stage, Swordsmen begin gaining armor penetration (up to 15/20/30%) and Life Steal (up to 10/15/25%) for every TBD m they move.

### Etherborn — Sta, Güno, Qiwaci
- Etherborns have a circle around them with a range of x/2x/3x. Enemy projectiles inside it are **Slowed** by 30% (their own projectiles are not affected).
- When an Etherborn uses their Ultimate, all Etherborns deal y/2y/3y damage within their circle.

### Anomaly — Elastikya, Anaporta (tentative)
- _TBD._

### Mistral — Wiro, Ug, Mui
_Wind / air / mist-themed Origin._
- _TBD._

## Class Labels

### Enchanter — Kerem, Bahadır, Sta
- Every skill use increases the effects of the following skill by 4/6/10%. Stacks up to 5/7/12.
- Stacks reset to 0 after TBD s without using a skill.

### Catalyst — Erdem, CB
- Catalysts have a bar that fills with Catalyst Points, earned when their own skills damage allies or themselves. (There is no general friendly fire; only specific skills can damage allies or the user.)
- The bar fills at 400/300/150 Catalyst Points. When full, the Catalyst emits a shockwave that damages and **Slows** enemies.

### Captain — OK, Ug, Güno
- Captains emit a **Captain Aura** around and behind them.
- Every 5 s inside the aura grants 3/5/10% damage reduction and 3/5/10 s Ultimate cooldown reduction.

### Warrior — Yeliz, Drago, Horo, Locada
- Warriors have a bar that fills with Warrior Points, earned by dealing damage, taking damage or blocking. It slowly drains when doing none of these.
- The bar fills at 1000/850/500 Warrior Points. When full, Warriors gain HP and the bar starts to drain over 4/6/10 s; until it is empty, they gain increased damage and Life Steal.

### Executioner — Bay, Shi
- When Executioners **execute** an enemy, they heal and gain 3/5/15 s cooldown reduction on skills and Ultimate.
- The cooldown reduction from executions has its own cooldown (TBD s).
- An execution is a kill made through a specific, skill-defined execute condition (e.g., an enemy dropping below a set HP threshold from a specific ability). Ordinary kills are not executions.
- Executioners deal more damage to enemies with more missing HP (this part does not scale with the number of Executioners).

### Tempo — AP, TL
- Every 4th/3rd/2nd Primary Attack is a double Primary Attack and grants movement speed.

### Engineer — Barış, Ironworks
- All deployments and traces last 35/50/75% longer.

### Phantom — Mui, Kart
_Formerly "Elusive"._
- On leaving invisibility, Phantoms gain movement speed and, for 2/3/4 s, a 60/70/85% dodge chance. Their first attack deals 15% more damage.
- This effect has its own cooldown (TBD s).

### Fracturer — Zga, Scha, Scy, Qiwaci, Elastikya
- When Fracturers displace enemies, they gain HP scaling with how far the enemy was moved.

### Siphoner — Gobluna
- When a Siphoner converts damage into healing, that healing is then dealt as damage to the closest enemy at 50/65% effectiveness.
