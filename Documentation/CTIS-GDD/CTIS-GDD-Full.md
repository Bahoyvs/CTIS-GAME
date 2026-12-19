# CTIS Game — Game Design Document (Full)

_All GDD files combined into one document, in index order. Source files: `Documentation/CTIS-GDD/`._


---

<!-- Source: 00-overview.md -->

# CTIS Game — GDD Overview & Index

## Project Overview
**Working title:** CTIS Game. Planned final title: **C.T.I.S.**, where "C" stands for Corruption / Corrupted (full expansion TBD).
**Genre:** 4-player cooperative, isometric action rogue-lite / horde shooter.
**Status:** Pre-production. Design documentation in progress; MVP implementation starting (see `08-mvp-scope.md`).

CTIS Game is a fast-paced, 4-player cooperative isometric action rogue-lite and horde shooter set within a nightmarish, reality-warping reimagining of an academic campus. Players must unite to hold the line against relentless enemy swarms across shifting thematic dimensions — from claustrophobic haunted domestic halls to fractured zero-gravity orbital corridors.

The core game loop demands high-tempo combat, tactical positioning, and deep team synergy. Across four escalating Stages, the squad collects Pixel Points from the horde, interacts with campus Vending Machines to summon and defeat Stage Bosses, and acquires experimental Teacher-Office Artifacts. The journey culminates in a dramatic final chapter requiring one hero's ultimate sacrifice to breach the enemy Portal Core.

Featuring a four-role hero roster, evolving Primary Attack skill-shots, draftable Origin & Class label synergies, and an adaptive diamond skill tree, the game fuses high-ceiling mechanical execution with rich rogue-lite build crafting.

## Design Principles
- **Audio cues:** every gameplay-relevant audio cue has a visual counterpart.
- **Label HUD:** Label bars and stacks are shown as small rings above the character, not in a corner of the HUD.

## Global Combat Rules
- **Stun Safety Rule:** if a player accumulates TBD s of Stun within a TBD s window, they break free and gain 2 s of Stun immunity. Exceptions: Frozen / Ice Shell (broken by the team) and Sinking Sands.
- **Primary Attack Stuns vs Bosses:** Stuns from Primary Attacks do not affect Stage Bosses; they deal a small bonus damage instead. Elite enemies have diminishing returns against them.
- **Boss Stagger:** Stuns fill a **Stagger** bar on Stage Bosses. When the bar is full, the boss becomes immune to Stuns for TBD s.
- **Executes vs Bosses:** Stage Bosses are immune to all executes.
- **% HP effects vs Bosses:** every effect that works on a percentage of HP (current or max) deals flat damage to Stage Bosses instead.
- **Forced movement vs Bosses:** Stage Bosses are immune to pulls, drags and forced walking unless a skill states otherwise.
- **Taunt vs Bosses:** Stage Bosses are immune to Taunt.
- **Roll:** 1 charge, 8 s cooldown (5 s for Commanders).
- **Block (Barrier):** Right Click instant parry, 1.5 s cooldown, halved on a successful Block.
- **No friendly fire:** only specific skills can damage allies or the user.

## Index
| File | Covers | Status |
|---|---|---|
| 01-stages.md | Stages (selection, run structure, boss fights, death rules, Final Stage) | Core structure documented |
| 01-stage-regular.md | Stage 1 — Regular Stage, boss Wall Weaver | Documented |
| 01-stage-forest.md | Themed Stage — Forest (enemies, hazards, Night Phase) | Documented; boss pending |
| 01-stage-void.md | Themed Stage — Void (Hull A/B, enemies, hazards) | Documented; boss pending |
| 01-stage-family.md | Themed Stage — Family (enemies, hazards, boss The Family) | Documented |
| 01-stage-desert.md | Themed Stage — Desert (enemies, hazards, Sunburn Bar) | Documented; boss pending |
| 01-stage-frozen.md | Themed Stage — Frozen (enemies, hazards, Frostbite Bar, boss The Frost Chanteuse) | Documented |
| 02-portals.md | Portals — concept only (may not ship) | Concept; on hold |
| 03-hero-system.md | Hero Types, abilities per hero, Features, Roll and Block rules, kit template, Final Passive direction, roster index | Core rules documented |
| 03-1-primary-attacks.md | 3.1 Primary Attack System — universal pool (4 Ranged, 5 Melee) and Stage upgrades | Documented; ranges and attack speeds TBD |
| 03-2-roster-gladiator.md | 3.2 Gladiator roster (Kerem, Yeliz, Bay, AP, Mui, Sta, Shi, Qiwaci) | Documented; placeholders open |
| 03-3-roster-barrier.md | 3.3 Barrier roster (Erdem, Zga, Ironworks, Ug, Drago, Güno, Horo, Elastikya) | Documented; placeholders open |
| 03-4-roster-commander.md | 3.4 Commander roster (Bahadır, OK, Barış, Scha, Anaporta, Locada) | Documented; placeholders open |
| 03-5-roster-guardian.md | 3.5 Guardian roster (CB, TL, Kart, Gobluna, Bult, Scy, Wiro) | Documented; placeholders open |
| 04-labels.md | Labels — rules, tiers, hero→label map, 12 Origins, 10 Classes | Documented |
| 05-items.md | Items — core rules, rarity & respawn, teacher items | In progress; many item effects TBD |
| 06-skill-tree.md | Skill Tree — leveling, diamond tree with four Hero Type sides | Concept |
| 07-enemies.md | Enemy manual (Regular Enemies, elites) | Regular Enemies documented |
| 08-mvp-scope.md | MVP scope — first playable demo (Stage 1 + Wall Weaver) | Agreed; in production |

Themed stage files follow the `01-stage-<name>.md` pattern. All five Themed Stages are documented. Roster files follow `03-<n>-roster-<type>.md`. The full current roster (29 heroes) is documented.

## Glossary (standardized terms)
Definitions are added only once confirmed. "TBD" = term exists, definition not yet documented.

### Run Structure
- **Stage** — One of the four escalating stages that make up a run (formerly "Section"). Stages 1–3 end with a Stage Boss; Stage 4 is the Final Stage.
- **Regular Stage** — Stage 1 of every run.
- **Themed Stage** — A stage with its own hazards, stage-specific enemies and a single boss (Family, Desert, Frozen, Void, Forest). Stages 2 and 3 are drawn at random from this pool and revealed before hero selection.
- **Stage-Specific Enemies** — Enemies that appear only in one Themed Stage.
- **Environmental Hazard** — A stage-specific map element that harms or affects players (e.g., Vine Webs, Toxic Ivy Walls).
- **Spawn Zone** — An area where the horde spawns. Visible to players (targeted by Bahadır's Rootkit).
- **Stage Boss** — The boss of Stages 1–3, summoned by spending Pixel Points at Vending Machines. The horde stops spawning during the fight.
- **Elite** — A tougher enemy that many hero effects treat differently from normal enemies (e.g., Seize, executes, Bodyguards). Regular Enemy elites are listed in `07-enemies.md`.
- **Stage Completion** — Pixel Points collected ÷ the Stage Boss summon cost. Used by CB's Faith Ally.
- **Boss Reward** — Granted to the whole team on defeating a Stage Boss; lasts until the end of the run (e.g., The Monolith Shard).
- **Final Stage** — Stage 4; ends at the Portal Core with the Defender sequence.
- **Portal Core** — The enemy objective in the Final Stage. Destroying it wins the run.

### Stage-Specific Systems
- **Night Phase** (Forest) — Random eclipse event: reduced vision, increased Attention, more spawns.
- **Hull A / Hull B** (Void) — The two halves of the orbital C Building, connected by Rift Portals.
- **Rift Portal** (Void) — Moves a player to the other Hull.
- **Emergency Rift Portal** (Void) — Spawns during a Vacuum Rupture; moves players to a random point in the same Hull.
- **Zero-G Launchpad** (Void) — Launches players into a frictionless slide into a Rift Portal.
- **Vacuum Rupture** (Void) — Every 90 s, a corridor or room decompresses and collapses; players left inside die.
- **Gravity Turbulence** (Void) — Map-wide event: everyone Slowed 40% and unable to attack or use skills/passives. Never overlaps a Vacuum Rupture.
- **Gravity Well** (Void) — Rift Singularity's growing well; explodes after 12 s, sends players inside for 4.5 s+ to the other Hull.
- **Mark of Guilt** (Family) — From Watcher Paintings: increased damage from the Family boss; Family Echoes spawn near the marked player.
- **Family Echoes** (Family) — Special enemies spawned by Mark of Guilt. Details TBD.
- **Family Bond** (Family) — A family member outside the bond radius has its recharge timers paused.
- **Rızık** (Family) — Created when the Father's wave cancels a mid-air player ability; heals a random family member and resets their cooldowns.
- **Sunburn Bar / Sunburned** (Desert) — Fills when using abilities, decays after 10 s without skills. When full: blurry vision, significantly increased damage taken.
- **Sandstorm** (Desert) — Twice per stage, 30–45 s: shrunken vision, slower movement, no item use, longer Slows/Stuns, more Bandits.
- **Frostbite Bar** (Frozen) — Fills over time and while not using abilities; abilities reduce it. When full: the player is Frozen and cooldowns restart.
- **Blizzard** (Frozen) — Twice per stage, 30–45 s: shrunken vision, slower movement, in-flight projectiles cancelled, shorter ranges, longer cooldowns, muffled sound.

### Resources & Interactables
- **Pixel Points** — Currency dropped by enemies. Spent at Vending Machines and to revive Glitched teammates.
- **Vending Machine** — Campus interactable where Pixel Points are spent to summon the Stage Boss.
- **Item** (lore name: **Teacher-Office Artifact**) — A one-time-use object with a powerful effect, representing a CTIS teacher and found in that teacher's office. Max 3 per character, used with keys 1 / 2 / 3. Can be dropped and picked up by any player; Glitched players cannot pick up or use items.
- **Teacher's Office** — A room in the C Building where an item is collected (e.g., Serpil Hoca's Office). Exists in every Stage for now.
- **Item Rarity** — Highest (once per run), High (once per Stage), High-Normal (TBD), Normal (120 s), Normal-Low (90 s), Low (60 s). Decides when an item respawns after being picked up.
- **Experience / Level** — Heroes gain experience and level up during a match (~20 levels per run); each level grants a Skill Tree pick.
- **Skill Tree** — Diamond-shaped upgrade tree with four sides (Barrier, Gladiator, Commander, Guardian). Players start at the center and unlock adjacent nodes outward; nodes get stronger farther out. Cross-picking allowed.
- **Border Node** (Skill Tree) — A hybrid node where two sides of the diamond meet, mixing both concepts.
- **Capstone** (Skill Tree) — A powerful, mechanic-changing node at one of the diamond's four tips.
- **Portal** — Occasional gateway to a separate challenge zone that grants rewards; players return to where they left off. Concept only, on hold.

### Heroes
- **Hero Type** — One of four roles: **Barrier** (tanks), **Gladiator** (duelists / main damage dealers), **Commander** (battlefield controllers), **Guardian** (supports / healers). Separate from Labels.
- **Difficulty** — A hero's execution difficulty on a 1–5 scale.
- **Label** — A tag on heroes. Each hero has 2–3 Labels: one Origin, one Class, and optionally a third of either kind. If at least 2 heroes on a team share a Label, they gain a buff.
- **Label Tier** — Label values written `a/b/c` apply at 2/3/4 holders on the team.
- **Origin Label** — Who a hero is: identity, background or legacy (e.g., Witch, Ancient, CTIS).
- **Class Label** — What a hero does: combat style or functional specialty (e.g., Enchanter, Warrior, Captain).
- **Primary Attack** — A hero's standard attack on Left Click, melee or ranged (formerly "Basic Attack").
- **Primary Attack Archetype** — One of the 9 universal Primary Attacks (Ranged: Pierce Bolt, Bounce Orb, Rapid Needle, Flak Shot; Melee: Cleave Sweep, Impact Slam, Trinity Brawler, Recycler Claws, Duelist's Advance). Each non-Gladiator hero uses one (exceptions: Zga, Kart).
- **Stage Upgrade** — The upgrade a Primary Attack receives on entering Stage 2 and Stage 3.
- **Basic Attack** — Reserved for enemies and bosses: their standard attack. Heroes use "Primary Attack".
- **Roll** — Every hero's forward dash, on Shift (formerly "Universal Dash"). 1 charge, 8 s cooldown (5 s for Commanders). Commanders' Features modify it.
- **Feature** — A Hero Type–specific modification: Gladiator — unique Primary Attack with its own Stage upgrades; Commander — Roll modification; Barrier — Block (Right Click); Guardian — teleport to an ally (Space), with a unique effect per Guardian.
- **Block** — Negates incoming damage from the blocked direction. Barriers Block with Right Click: an instant parry with a 1.5 s cooldown, halved on a successful Block. Other heroes may have Block effects in their skill kits or Primary Attacks (e.g., Cleave Sweep).
- **Reflect** — Returns a portion of incoming damage to its source (Horo's Ultimate, Elastikya's Feature and Skill 2).
- **Cleanse** — Removes harmful effects (e.g., Stun) from allies. Available on some heroes (OK's Forest Bond, Anaporta's Skill 2, Locada's Purifying Relic, CB's Ultimate).
- **Charges** — Some skills store multiple uses (e.g., Kerem's Arcane, up to 6).
- **Mini-passive** — A passive attached to a specific Skill 1 or Skill 2.
- **Deployment** — An object a hero places on the battlefield with a skill (e.g., Ironworks' Hex Barrier and Magnetic Pylon). Ironworks can pick his up for a cooldown refund.
- **Ultimate Mode / Ultimate State** — An Ultimate that transforms the hero's kit for a duration (e.g., Kerem, Mui).
- **Stealable / Non-Stealable** — Flag on each hero Ultimate: whether the Family boss's Youngest can steal it.
- **Final Passive** — Activated when a hero sacrifices themselves; buffs/empowers surviving allies and can include actives. In development.
- **Glitch Form / Glitched** — A dead hero's state: a corrupted, flickering pixel ghost, invisible to enemies, that can only move. Lasts until the next Stage or a revive.
- **Revive** — Bringing a Glitched hero back: hold Interact next to them for 3 s and pay Pixel Points. Each revive doubles that hero's next revive cost (resets each Stage). Disabled during Stage Boss fights.
- **Wipe** — All heroes Glitched at the same time; the run ends immediately (Game Over).

### Hero Mechanics
- **Royalty Points** (AP) — Gained with each of AP's Primary Attacks (both hits of a Tempo double attack count); every 10 increase his attack speed, with diminishing returns past TBD. Persist across Stages. Extra shots and the Ultimate beam do not grant them.
- **Seize** (Kerem) — Holding Primary Attack (>0.3 s) to telekinetically grab and drag enemies with a complete 4-segment icon. Not usable on Stage Bosses; elites are released after 2 s.
- **Momentum** (Mui) — Movement speed stacks (max 3) gained every 2 s of uninterrupted movement (no stopping, attacking or skills).
- **Black Hole** (Sta) — Created by a high-damage collision of Sta's damage sources; deals no damage and pulls nearby enemies inward.
- **Star Anchor** (Sta) — Point left by each cycle of Sta's Ultimate; fires 3 shots toward the cursor, 2 s apart.
- **Royal Horse** (AP) — Mount summoned by AP's Skill 2; lets him shoot while moving.
- **Pin** (Shi) — Shi's Primary Attack dashes to the clicked enemy and pins his blade into it, keeping him attached until he moves away or the enemy dies.
- **Water Ring** (Qiwaci) — Permanent water circle around Qiwaci that damages enemies on contact and extends as his Primary Attack.
- **Hydro-Spheres** (Qiwaci) — Orbiting water balloons (max 10) that fly to targets hit by his Primary Attacks and explode for AoE damage and Slow.
- **Electrified** (Qiwaci) — Water Ring state after Qiwaci is hit by his own lightning: shock damage and Micro-Stuns on contact (once per second per enemy), 5 s.
- **Garı** (Erdem) — Erdem's ram companion. Attacks with him, shares incoming damage, Blocks, and can be sent to enemies or allies. Has her own HP; when killed she returns after 20 s, or earlier through Call Garı or Erdem's Ultimate.
- **Weapon Parts** (Zga) — Body, chain and cannonball; dropped at the three nearest allies by Zga's Ultimate and claimed by walking over them, each granting a unique passive.
- **Zephyr Stacks** (Ug) — Gained per successful Block or blocked Knockback (max 4); movement speed and stronger umbrella pushes; at 4 stacks, the next Primary Attack creates a pulling wind tunnel.
- **Windborne** (Ug) — Ug is immune to Knockback; each Knockback she would suffer grants a Zephyr Stack instead.
- **Wind Current** (Ug) — Trail Ug leaves after 2 s of continuous movement; allies on it gain her movement speed bonus.
- **Dragon** (Drago) — Drago's companion: breathes fire (Skill 1), forms a spinning circle with FP (Skill 2), carries him in flight (Ultimate).
- **Meditation** (Güno) — State Güno enters after 4 s of inactivity; heals him and creates a circle granting allies Shields and a damage increase that grows from 5% by 2% per second, up to 25%.
- **Hologram Copy** (Horo) — Light-blue silhouette of Horo with 50% of her max HP, lasting 15 s (max 4). Fights a targeted enemy, parries when Horo Blocks (damage negation only), mirrors her Skill 1 and (weakened) Ultimate, and receives 80% of her Shields. Not an ally.
- **Holed** (Elastikya) — Emergency state after a 35%+ max HP burst within 1 s: cannot die from it, gains a Shield equal to the damage, heavy self-Slow and rapid regeneration; ends when the burst is regenerated or the Shield breaks.
- **Spyware** (Bahadır) — Virus uploaded by Bahadır's Skill 2. Infected enemies take significantly increased damage from all sources and minor chip damage; on death, the virus returns to Bahadır and cuts his cooldowns by 2 s (except Spyware applied by Rootkit).
- **Binary Forms** (Bahadır) — Skill 1 alternates between Form 0 (Stun + Bugged) and Form 1 (stab + Slow; hits Spyware carriers within range).
- **Bugged** (Bahadır) — Mark applied by Form 0. A Bugged enemy that receives Spyware becomes a Bodyguard.
- **Bodyguard** (Bahadır) — A Bugged, Spyware-infected enemy that fights for Bahadır, losing HP over time until it dies. Elites and Stage Bosses cannot become Bodyguards.
- **Hacked** (Bahadır) — State a Stage Boss enters when Rootkit completes on it: its next 2 ability casts are cancelled, and it takes damage on each cancelled cast.
- **Packet Stacks** (Bahadır) — Resource gained from Skill 1, Skill 2 and the Ultimate (2 each) and Roll (1); max 10. At 5 or more, his Primary Attack becomes Ping.
- **Ping** (Bahadır) — His Primary Attack while he has 5 or more Packet Stacks: spends 1 stack to mark an enemy under the cursor; the same enemy can be Pinged repeatedly. A Ping session lasts until his stacks reach 0.
- **Packet Drop** (Bahadır) — The area strike that falls on each Pinged enemy, in click order, starting 0.5 s after his stacks reach 0.
- **Firewalls** (Bahadır) — Two guards orbiting Bahadır during Root Access; they Block enemy projectiles that collide with them.
- **Root Access** (Bahadır) — Mode after a completed Rootkit hack: Firewalls, movement speed (shared with nearby allies), reduced Roll cooldown, and his Roll becomes a Stunning teleport.
- **Bonded / Forest Bond** (OK) — Allies linked to OK by Skill 2; they share her Feature and her Skill 1 and Ultimate effects, and can be pulled behind her and Cleansed.
- **Suppression** (OK) — Every 5 s, enemies near OK at or below 20% HP cannot attack and are Slowed by 99%.
- **X Trace** (Barış) — Lingering X mark left by Barış's Skill 2 and his Roll (Phase Step); burns and Slows enemies on it when he recasts Skill 2 or hits it with his Ultimate beam.
- **Improvements** (Barış) — Stat upgrades Barış picks from three options offered by his watch at the start of each Stage and before each Stage Boss fight.
- **Upgrade Points** (Barış) — 2 points unlock one skill upgrade level; each Ultimate cast grants 1.
- **Bump** (Scha) — Hitting a charging enemy with a Primary Attack bumps it back, Stuns it and cancels its impact; her next Primary Attack becomes an empowered crescent cleave.
- **Assembled / Split** (Scha) — States of Scha's scissors. Split grants growing movement speed; reassembling grants Shields to her and nearby allies.
- **Portal Amalgams** (Anaporta) — Resource Anaporta leaves behind while moving and collects by walking over; fills her Energy Bar and extends Skill 2's range.
- **Energy Bar / Laser Array** (Anaporta) — Skill 1's bar, filled by absorbed damage and collected Portal Amalgams; when full, Skill 1 gains its evolved form, Laser Array (beams from Anaporta and nearby allies along their facing), while the portal parry stays usable. Overcharge extends Laser Array up to a cap.
- **Pocket Dimension** (Anaporta) — Where Anaporta's Ultimate holds banished enemies for up to 4 s before hurling them out.
- **Tactical Backflip** (Locada) — Backward dash available for a short time after any skill, used instead of the Roll without spending it.
- **Harmony / Destruction & Creation Stacks** (Locada) — Destruction Stacks come from Skill 2, Creation Stacks from the Ultimate, in proportion to each skill's cooldown; when they are equal or close, Locada enters Harmony (heal on entry, damage and movement speed).
- **Relic** (Locada) — Situational item summoned by Locada's Ultimate based on battlefield conditions (fixed priority, no randomness; the Ultimate icon previews the current Relic), activated by pressing the Ultimate again.
- **Faith Ally / Vow** (CB) — The ally CB nominates at the start of each Stage; they must accept the Vow. Weakened at first, stats at 2× base at 50% Stage Completion, then fully healed, cooldowns reset and every ability Double Cast from 75% (Ultimate once).
- **Double Cast** (CB) — Instant effects repeat once 0.3 s later at the same target/direction; duration, mode and toggle abilities gain +50% duration instead; charges and resource gains are not doubled.
- **Neutralized / Spirit Ally** (CB) — CB's Skill 2: for 12 s the ally fights as a Spirit Ally copy immune to all damage and negative effects, while their Neutralized real body stays vulnerable and is targeted by enemies. If the body dies, the ally dies. Cleansing Neutralized ends it.
- **Hit Streak** (TL) — Consecutive Primary Attack hits on the same target (Tempo doubles count as 2); carries over on a kill to the next target hit within 1 s; breaks when switching between living targets. Bonuses at 3 and 7 hits.
- **Seed of Retribution** (TL) — Seed planted on TL's Hit Streak target by Skill 2; bursts into 8-direction vines (Stun enemies, heal allies) at 7 hits or when the target dies.
- **The Deck / Suits** (Kart) — Kart's 52-card deck (Clubs, Hearts, Spades, Diamonds). Each card hits a separate target and applies its suit's effect to the enemy or ally it hits, plus an on-death effect. Empty deck → reload.
- **Deck Preview / Poker Hands** (Kart) — The next 3 cards are shown on the HUD. Each 3-card throw is evaluated as a hand: Pair (+50%), Flush (suit effect spreads in an area), Three of a Kind (bonus burst).
- **Green Fire** (Gobluna) — Indefinite chip-damage burn applied by Gobluna's Skill 2; Skill 2's Step 2 consumes it to Stun every burning enemy for 1.5 s.
- **Bots / Revert** (Bult) — Bult's attachable bots: Friend Bot (ally, heals), Hostile Bot (enemy, weakens and reveals), Mine Bot (planted; effect depends on whether an ally or an enemy steps on it), Range Bot (ally, from a Mine Bot), Stun Bot (enemy, from a Mine Bot) and Beam Bot (Ultimate). A bot **Reverts** when its job is done, refunding the skill it belongs to (1 charge for skills with charges; a cooldown reset for the Feature). Max 10 bots.
- **Shimmer** (Bult) — Dropped by a bot that Reverts during Bult's Ultimate; allies passing through heal and gain movement speed.
- **Gust / Gale** (Wiro) — Gust: stacks Wiro gains from Primary Attacks, skills and her Boingos (cap 150; 200 during her Ultimate); her healing scales with them. Gale: at 120+ Gust, her heals also grant a small Shield and push enemies around the target (once per second per ally).
- **Boingo** (Wiro) — One of Wiro's two flying companions. Each grants Gust every 15 s while with her; given to allies by Skill 1, they heal over time and can be retrieved.
- **Scythe Throw** (Scy) — Every 5th Primary Attack: the scythe spins at range for ~2 s. Attacking the enemy it is hitting makes Scy dash to it and Stun it.

### Label Mechanics
- **Coven Bar / Coven Queen** (Witch) — Bar filled by Witch skills and enemy deaths near Witches; when full, summons the Coven Queen, a melee summon with a Slowing aura and periodic floor-wide healing blasts.
- **Knight** (Royal) — Damage-blocking escort in front of a Royal; its death gives all Royals movement speed. Visually distinct from AP's Knights.
- **Blessed / Cursed** (Fate) — The two fates each Fate hero individually rolls at the start of the game.
- **Catalyst Points / Catalyst Bar** (Catalyst) — Bar filled when a Catalyst's own skills damage allies or themselves; when full, triggers a damaging, Slowing shockwave.
- **Captain Aura** (Captain) — Aura around and behind a Captain granting damage reduction and Ultimate cooldown reduction over time.
- **Warrior Points / Warrior Bar** (Warrior) — Bar filled by dealing, taking or blocking damage; when full, grants HP, then damage and Life Steal while it drains.
- **Mistral** (Label) — Wind / air / mist-themed Origin held by Wiro, Ug and Mui. Ability TBD.
- **Circle (Ebonwood)** — A circular, radius-based area effect. Ebonwood increases the range of these.
- **Execute** (Executioner and others) — An instant kill triggered by a specific, skill-defined condition (e.g., Bay's Bleeding enemies below 10% HP, Mui's Skill 1 below 5%, Shi's Poison amount reaching current HP, Locada's Skill 2). Ordinary kills are not executions. Stage Bosses are immune.

### Final Stage Roles & Outcomes
- **Defender** — The player chosen by vote to stay at the Portal Core and protect the bomb.
- **Runners** — The remaining players, who enter the Escape Sequence.
- **Escape Sequence** — The Runners' final corridor run, filled with obstacles and hazards, ending at the extraction point.
- **Flawless Victory** — Outcome where the Defender holds until all Runners escape. Full rewards.
- **Early Collapse** — Outcome where the Defender falls before all Runners escape. Still a win; base rewards only.

### Status Effects & Combat Terms
- **Stun** — TBD (prevents action; durations vary by source). Limited by the Stun Safety Rule (players) and Boss Stagger (Stage Bosses).
- **Stagger** — Bar on Stage Bosses filled by Stuns; when full, the boss is Stun-immune for TBD s.
- **Micro-Stun** — A very short Stun (e.g., 0.25 s on Tectonic Slam).
- **Crush** — A Stun that also applies a Slow when it ends. (Written "Crash/Crashed" in some source notes.)
- **Smoldering** — While Smoldering, the next damage an enemy takes Stuns it and deals a little extra damage; Smoldering is then consumed (Drago). Duration TBD. Formerly "Corked".
- **Taunt** — TBD (forces nearby enemies to target the taunting hero or unit; Ironworks' Ultimate, Horo's Skill 1, Kart's clone). Stage Bosses are immune.
- **Frozen / Ice Shell** — A Stun that lasts until enough damage breaks the player's Ice Shell. Enemy damage also counts but is reduced against the shell (Frozen stage).
- **Slow** — TBD (movement speed reduction; percentage varies by source).
- **Root** — TBD (used by Vine Webs, TL's Skill 1).
- **Silence** — TBD (used by Spitting Cobra).
- **Blind** — On players: obscured screen (Toybox Scatters, the Youngest's Toybox). On enemies: they lose their target and their attacks miss (OK).
- **Vulnerable** — Takes increased damage from all sources (Locada's Skill 2). Value TBD. Not the same as Vulnerable to Nature.
- **Isolated** — Sensory effect: the player sees and hears nothing but themselves (Mother's snap).
- **Stranded** — Positional state: a player separated from their teammates (Glacial Wolf, Winter Tracker, Ice-Shock Bolt).
- **Stitched** — Two players tethered together, unable to move more than 3 m apart (Seamstress).
- **Stabbed** — Mark applied by Yeliz to enemies she Blocks. When a Stabbed enemy takes damage from Yeliz, the stuck fan opens and performs her fan-shaped strike (which does not apply Stabbed); it also spreads through her Ultimate.
- **Knockback** — Displaces the target away from the source.
- **Burn / Burning** — TBD (damage over time from fire; Kerem's Ultimate, Coven Queen blast, Barış's X Traces, Gobluna's Green Fire).
- **Poison** — Damage-over-time debuff (stacking on Poison Weaver). Shi's Poison also has a visible Poison amount under the HP bar that executes the enemy when it equals current HP, and Stuns a Poisoned enemy every 5th time it deals damage.
- **Scarab Poison** — Damage-over-time whose stacks add duration, not damage (Scarab).
- **Bleed** — TBD (damage-over-time; used by Vine Webs, Duelist's Advance, Bay, Qiwaci).
- **Anti-Heal** — Debuff that reduces healing received (Curse-Binder, Troll). Exact value TBD.
- **Damage Decrease** — Debuff reducing the damage a unit deals (Curse-Binder, Toxic Ivy Walls, Shi's Poison).
- **Vulnerable to Nature** — Debuff: +50% damage taken from environmental hazards (Dart Hunter).
- **Sporevision** — HUD completely distorted and shaking (Hallucinogenic Spores).
- **Enrage** — Enemy state change with boosted stats (The Grizzly).
- **Life Steal** — Heals the attacker for a percentage of damage dealt.
- **Shield** — Temporary extra HP that absorbs damage before HP.
- **Invisibility** — TBD (Mui's Skill 2, Fate Cursed, Phantom, Bahadır's Infiltration, Scha's Ultimate, Kart's Feature and Skill 2).
- **Attention** — TBD (generated by players, e.g., by casting skills; increased during Night Phase).
- **Ghost Effect** — The percentage of collision a unit ignores. 100% Ghost Effect = no collision with enemies or allies (Mui, Bahadır's Infiltration). Not related to Glitch Form.
- **Fortification Points (FP)** — TBD. Currently used as the durability bar of Wall Weaver's Siphon Bulwark, the Frost Chanteuse's Cryo-Cocoon, Ironworks' Hex Barrier and Drago's Dragon circle.

## Open Questions
- **Items — rules:** High-Normal respawn time; whether the Get Together Poster takes one of the 3 slots and who receives it.
- **Items — rarity names (proposal, under consideration):** Bilkent letter grades — AA (Highest), BA (High), BB (High-Normal / Normal), CB (Normal-Low), CC (Low). Kept as-is for now.
- **Items — placeholders:** effects for Leyla, Seyid, Oumout, Serkan, Cüneyt, Hamdi, Neşe and Burcu Hoca's items; Social Distance Mask duration (~15 s) and push radius; cookie heal amount and throw interval; perfume smoke duration (~10 s) and radius.
- **Skill Tree:** XP sources; node list (incl. Border Nodes and the four Capstones); how picks are made mid-combat.
- **Skill Tree — Quick Pick (proposal, revisit after the first playtest):** on level up, 3 reachable nodes are offered as cards and picked with a key; the full tree view stays available.
- **Portals:** on hold. If they ship, the name may need to be distinguished from Rift Portals (Void), the Portal Core and Anaporta's portals.
- **Guardian Feature:** teleport range and cooldown.
- **Boss Stagger:** how much each Stun fills the bar; immunity duration (MVP uses 6 s, to be confirmed in playtests).
- **CB:** Primary Attack archetype; Faith Ally starting (reduced) stat values; Skill 1 damage threshold for recovering lost HP; Ultimate duration and drain values.
- **TL:** circle radius; 7-hit healing duration; Seed of Retribution vine range and Stun duration; Ultimate duration and range.
- **Kart:** Difficulty; suit effect durations; Poker Hand values; reload time; Skill 1 targeting area; Ultimate duration and card count per second.
- **Gobluna:** Feature circle duration and radius; Passive heal ratio and radius (kept as-is until playtests show a scaling problem with Green Fire); Skill 1 cooldown (~1 s); Green Fire damage; Step 2 bar fill rates; Ultimate duration (~18 s), blast interval (~5 s), ally heal amount and Skill 1 cooldown during it (~0.4 s).
- **Bult:** Class Label (Engineer considered, not adopted: bots Revert when their job is done, so longer duration adds little); Final Passive; max Hostile and Friend Bots; Hostile Bot damage reductions (~35% / ~75%); Mine Bot arming time; Range Bot range increase (may be replaced if hard to implement) and Revert damage pool; Stun Bot cooldown and Stun count before Revert; Beam Bot duration and cap on its extensions.
- **Bult — Hostile Bot movement speed (fallback proposal):** Kerem's "allies who move toward the enemy" is tried first; if it proves unclear, use "allies within X m of the enemy".
- **Scy:** Feature attack speed duration; Scythe Throw duration (~2 s); attack speed stack cap and duration; Skill 1 step timings; Skill 2 push direction when the target isn't attacking an ally; Ultimate damage (not enough to one-shot most enemies) and healing area duration; Final Passive.
- **Wiro:** Class Label (not Captain or Fracturer); Primary Attack (Flak Shot, tentative); Skill 1 cooldown, Boingo duration and jump range; Skill 2 step window and beam duration.
- **Mistral Label:** ability TBD (proposals discussed: Updraft, Slipstream, Crosswind).
- **Locada:** backflip window; Skill 1's 4.5 s full Block; Harmony healing-wave cooldown; Relic priority order; how Relic conditions are measured; the Ultimate stays pressable when no condition is met — fallback effect TBD.
- **Anaporta:** Class Label; Anomaly confirmation (to be revisited by Kerem); Portal Amalgam drop rate, cap and lifetime; Energy Bar overcharge cap value (~5 s); input for triggering Laser Array while the parry stays available; Skill 2 range scaling; Ultimate radius.
- **Anomaly Label:** now has two holders (Elastikya, Anaporta) — its ability is still TBD.
- **Siphoner Label:** single holder (Gobluna), so currently inactive; no changes for now.
- **Scha:** Feature (Roll modification) missing; Primary Attack; Skill 2 step window and mark duration/value; Ultimate duration.
- **Bahadır:** Bodyguard cap; Form 1 range; Infiltration duration; Rootkit hack time and effect duration; Hacked duration and per-cancel damage; Ping range, Ping interval, Packet Drop interval, fall time, damage and radius; Root Access duration, movement speed (and its ally radius) and Roll cooldown; Firewall size and orbit speed.
- **OK:** radii (Passive, Skill 1, Ultimate); Bonded allies' arrow rain location; Ultimate damage timing (5 s rain vs "80% over 3 s"); flat damage value vs Stage Bosses; whether Bonded allies getting 3 instant 3-shots (vs OK's 1) is intentional. Kept as-is for now, to revisit if too strong: overlapping arrow rains stacking, Suppression on Stage Bosses, pulling channeling/pinned allies.
- **Barış:** which skill receives upgrade points (player choice?); other upgrade point sources; Improvement options.
- **Horo:** Skill 1 damage-reduction duration; Ultimate duration and Reflect %.
- **Elastikya:** Holed cooldown; whether an ally can high-five more than once per cast; hand-follow duration; Skill 1 movement while spinning; Ultimate duration.
- **Ug:** values: Zephyr tunnel duration, umbrella mode duration, Skill 1 Shield threshold (~40%), attack speed buff duration, Skill 2 and Ultimate durations. Her Final Passive (double jump) relies on removed jumping.
- **Erdem:** max HP gained inside the Ultimate; Call Garı HP cost (~25%).
- **Ironworks:** whether Skills 1 and 2 are disabled during the Ultimate; Hex Barrier FP; Range label (Melee vs Melee / Ranged).
- **Drago:** Primary Attack archetype; Difficulty; Smoldering duration; movement speed cap; Dragon FP; walking-heal interval; whether he is targetable while ascended.
- **Güno:** Primary Attack archetype; Feature blocked-damage threshold and cooldown reduction amount; Skill 2 guard duration and Block interval; Ultimate spot duration.
- **Unblockable boss attacks (Kerem's idea, for later):** some boss attacks may become Unblockable. No changes for now.
- **Shield cap:** deliberately not added for now; revisit if shield stacking proves excessive in playtests.
- **Block:** parry window length.
- **Shi — pin carry (pending):** whether Shi is carried when the pinned enemy moves fast or far.
- **Shi:** Hero Type (Gladiator vs Commander); elite execute threshold; Stage 2 heal amount and re-pin range; pin Poison interval; Ultimate duration.
- **Qiwaci:** values (attack speed boost, Skill 2 max hold, Ultimate duration).
- **Executioner & Phantom:** cooldown lengths.
- **Pending Labels:** Anaporta's Class; Bult's Class; Wiro's Class.
- **Label terms to confirm:** "traces" (Engineer) — likely lingering ground marks such as Barış's X Traces. Also still to define: armor / armor penetration (Swordsman), "most dangerous enemy" selection (Techno), "fight alone" (Ronin).
- **Label placeholders:** Coven Queen HP (x), Fate range bonuses, Swordsman distance per stack, Etherborn circle range (x) and damage (y), Ronin values, Forsaken values and duration, Enchanter reset time.
- **Bounce Orb (Kerem's idea, endorsed, awaiting confirmation):** each orb can bounce to a given ally or enemy only once.
- **Stun Safety Rule values:** accumulated Stun threshold and window length (MVP uses 4 s within 6 s, to be confirmed in playtests).
- **Primary Attack placeholders:** ranges and attack speeds for all 9 archetypes; Bounce Orb low-HP threshold; Rapid Needle mark duration.
- **Gladiator placeholders:** Kerem — passive CDR (~0.2 s), Seize radius, skill charge recharge times, Ultimate Mode duration; Yeliz — Ultimate target cap; Bay — Feature Stage 2/3 upgrades; AP — Royalty Point diminishing-returns threshold; Mui — momentum dodge HP range (x–y%), heavy-attack threshold, Skill 2 invisibility cycle, Ultimate duration, Final Passive; Sta — Stage 3 star duration, black hole damage threshold.
- **Future stat idea (Kerem):** a Luck stat that Cleave Sweep's Block chance could scale with.
- **Final Stage & sacrifice rework:** How does the Final Passive relate to the Defender / Runners sequence — is the sacrificed hero the Defender, or is it a separate moment?
- **Glitch Form abilities (Kerem's idea, undecided):** each of the 4 Hero Types gets one small ability while Glitched (e.g., Gladiator deals damage, Guardian heals). Revive base Pixel Point cost TBD.
- **Attention system:** What is Attention, and is there an enemy awareness / stealth / fog-of-war system? (Referenced by Night Phase, Dart Hunter, Spore-Mine.)
- **Multi-floor maps:** the Regular Stage has 5 floors with team-wide stair transitions (see `01-stage-regular.md`). Still open for Themed Stages (Falling Icicles target lower floors more).
- **Forest placeholders:** Vine Webs durability type (FP or HP), Matriarch movement speed threshold, Night Phase max duration, Sporevision accessibility solution (shorter duration or settings toggle).
- **Void placeholders:** Gravity Turbulence duration.
- **Family placeholders:** Rusty Oven HP, Family Echoes, Family Bond radius, and boss timers (Father wave interval/Slow duration, Mother snap interval/Isolation duration, retaliation snap cooldown, Middle-child pull interval, trap count, Youngest Toybox interval, Ultimate theft cooldown).
- **Desert placeholders:** Highwayman stolen Pixel Point amount, Sphinx hurricane interval, Prophet tunnel interval and duration.
- **Frozen placeholders:** Shaman Woman stun loop interval, Glacial Glissando Frostbite fill (~10%), Aurora crystal count and HP.
- **Forest, Void & Desert bosses:** not yet designed.
- **Enemy placeholders:** Wyrmling breath duration/interval, Stalker-Stitch reveal radius and possible audio cue, Screamer shriek interval, Juggernaut Blender damage cap.

## Changelog
- 2026-12-19 — Bahadır: Packet Stacks cannot be gained during a Ping session; stack pip display and Glitched loss line removed (display to be designed separately); Firewall description trimmed to rely on the Block rules.
- 2026-12-19 — Bahadır: Root Access movement speed is shared with nearby allies; Packet Drop is not a projectile (Siphon Bulwark does not intercept it).
- 2026-12-19 — Bahadır: Rootkit hack is paused by a Stun and cancelled by his death; while hacking he cannot use other skills or Pierce Bolt, only Ping (with 5+ Packet Stacks).
- 2026-12-19 — Bahadır: Ultimate also grants Packet Stacks; stacks spent on a Pinged enemy return if it dies before the Drops launch. Rootkit gains Root Access after a completed hack (Firewalls Block enemy projectiles, movement speed, reduced Roll cooldown, Roll becomes a Stunning teleport). Glossary: Firewalls, Root Access.
- 2026-12-19 — Bahadır: Passive extended with Packet Stacks (Skill 1/2 +2, Roll +1, max 10), Ping (Primary Attack at 5+ stacks, session lasts until stacks reach 0) and Packet Drop (falls 0.5 s after stacks reach 0, in click order). Glossary: Packet Stacks, Ping, Packet Drop.
- 2026-12-18 — MVP scope agreed (08-mvp-scope.md): Stage 1 + Wall Weaver, 3–4 players, Wave 1 heroes Kerem, Ironworks, Bahadır, Gobluna (Wave 2: AP, Ug, OK, TL), base Primary Attacks only, 3-player enemy scaling to 80%, MVP Stun Safety (4 s / 6 s) and Stagger (6 s) values.
- 2026-12-18 — Death rules: revive by holding Interact 3 s + Pixel Points, cost doubles per revive of the same hero (resets each Stage), disabled during boss fights; wipe = immediate Game Over. Glossary: Revive, Wipe.
- 2026-12-18 — Global Combat Rules: Stage Bosses are immune to Taunt.
- 2026-12-18 — Wall Weaver vs player barriers: Seismic Expanse passes through them; Tectonic Slam and Focal Fire rocks can be Blocked by them; Demolition's dash breaks them, its shrapnel can be Blocked.
- 2026-12-18 — Regular Stage map: 5 floors (Basement, Ground, Floor 1, Floor 2, Roof), team-wide floor transitions, Roof as the boss arena.
- 2026-12-18 — Enemies: elites defined (Ground-Slammer, Big Bertha, Alarm-Bringer, Greedy, Contented, Juggernaut Blender). Glossary: Elite.
- 2026-10-29 — New Mistral Label (Origin, ability TBD) for Wiro, Ug and Mui; Mui's Executioner (?) removed. Wiro: Difficulty 3.5; Wind Stacks renamed Gust (Gale at 120+), Wind Boingos renamed Boingos; Gust values (Primary +5, skills +10, beam +7 per attack, Boingos +10 per 15 s, cap 150, decay after 5 s); Gale bonus once per second per ally; Skill 1 cooldown on give and retrieve, 0.3 s hold, Boingos return if the carrier dies; beam doesn't pass walls; Ultimate max 6 s, 50% movement, cone Slows enemies and projectiles, Gust cap 200. Glossary: Gust / Gale, Boingo, Mistral.
- 2026-10-29 — Documented new Guardian Wiro (03-5-roster-guardian.md); Labels TBD. Glossary: Wind Stacks, Wind Boingo (working names).
- 2026-10-27 — Skill Tree structure: ~20 levels per run; start at the center, unlock adjacent nodes outward, stronger farther out; home-side first node unlocked; free cross-picking; Border Nodes; Capstones at the tips. Glossary: Border Node, Capstone.
- 2026-10-27 — Items: Hatice Hoca's Cookies named; Serpil Hoca's Debugger now only revives dead allies at 50% HP (unusable if none are dead); Extra Life removed.
- 2026-10-27 — Documented Skill Tree concept (06-skill-tree.md) and Portals concept, on hold (02-portals.md).
- 2026-10-27 — Items: Item = Teacher-Office Artifact (lore name); keys 1/2/3; drop and pick up by any player; Glitched players can't pick up or use items; respawn by rarity (Highest once per run, High once per Stage, Normal 120 s, Normal-Low 90 s, Low 60 s); new High-Normal rarity; Duygu Hoca's Social Distance Mask; cookies go to the lowest-HP ally, launcher indestructible Deployment; Perfume invisibility not broken by attacking, bosses can't see in; placeholder items for Seyid, Oumout, Serkan, Cüneyt, Hamdi, Neşe, Burcu.
- 2026-10-27 — Documented Items: core rules (max 3 per character, one-time use, found in teachers' offices, rarity-based respawn) and the first teacher items (05-items.md). Glossary: Item, Teacher's Office, Item Rarity, Extra Life.
- 2026-10-23 — Guardian roster complete (CB, TL, Kart, Gobluna, Bult, Scy); full current roster of 28 heroes documented.
- 2026-10-23 — Scy: one circle heal per ally per 0.5 s; Skill 1 push scales with blocked damage, Step 2 wave heals allies; Skill 2 pushes the target away from the ally it is attacking and counts toward the Scythe Throw counter.
- 2026-10-23 — Bult: Primary Attack Pierce Bolt; Difficulty 4; Friend Bots not given to full-HP heroes or those who already have one (Feature included); Revert refunds 1 charge (recharge timer keeps running); max 10 bots; Ultimate bots link to their 3 nearest bots; one Mine Bot with ally/enemy effects.
- 2026-10-23 — Gobluna: Difficulty 2; Skill 1 auto-casts while held; Skill 2 Step 2 consumes Green Fire, 1.5 s Stun; Ultimate blast heals each ally it reaches, self-heal per send 40% max HP.
- 2026-10-23 — TL: Skill 2 replaced by Seed of Retribution.
- 2026-10-23 — Documented Guardians Gobluna, Bult, Scy (03-5-roster-guardian.md). Bult added to the Techno Label. Glossary: Green Fire, Bots / Revert, Shimmer, Scythe Throw.
- 2026-10-23 — Kart: Royal Label confirmed; each card hits a separate target with nearest-unit bounces; Deck Preview; Poker Hands (Pair, Flush, Three of a Kind); Skill 1 and Skill 2 draw from the deck; clone Taunts; Ultimate cards fly out on their own (gold extra deck) and end with a full deck.
- 2026-10-23 — TL: Feature +30% healing for 4 s; Hit Streak carries over on kills, Tempo doubles count as 2; 7-hit healing refreshes instead of stacking; Skill 1 thorn counts as a streak target, 3 s / 5 s in a wall, 1.5 s wall Stun, bonus when all dragged enemies die; Skill 2 under rework; Ultimate Shields refresh and the Hit Streak works on allies.
- 2026-10-23 — CB: Faith Ally must accept the Vow; stats become 2× base at 50%; Stage Completion = Pixel Points ÷ boss summon cost; Double Cast rule; Skill 1 can't drop below 1 HP, HP recovered by dealing damage; Skill 2 lasts 12 s, enemies target the body, body death kills the ally; Ultimate Cleanse ends Skill 2.
- 2026-10-23 — Hero System: Guardian Feature confirmed as teleport to an ally (Space).
- 2026-10-23 — Documented first Guardians: CB, TL, Kart (03-5-roster-guardian.md). Kart's Primary Attack is a Passive-defined exception (like Zga); Kart's Royal Label marked tentative. Glossary: Faith Ally, Neutralized / Spirit Ally, The Deck / Suits, Stage Completion.
- 2026-10-23 — Global Combat Rules: % HP effects deal flat damage to Stage Bosses; Boss Stagger bar (Stuns fill it; when full, Stun immunity for TBD s).
- 2026-10-23 — Roll finalized: 1 charge, 8 s cooldown (5 s for Commanders).
- 2026-10-23 — Bahadır: Rootkit can target a Stage Boss — Hacked (next 2 casts cancelled, damage per cancel).
- 2026-10-23 — Scha: Bump wording confirmed (charging enemy).
- 2026-10-23 — Anaporta: portal parry stays usable when the Energy Bar is full; Laser Array overcharge capped (~5 s).
- 2026-10-23 — Locada: stacks proportional to cooldowns (Skill 2 → y Destruction, Ultimate → 2y Creation); Skill 2 cone drain at 50% on elites, flat on bosses; Harmony healing wave has its own cooldown; Relics use a fixed priority with a live icon preview; Ultimate pressable with no condition met (fallback TBD); Chronos excludes Locada's own Ultimate.
- 2026-10-23 — Documented Commanders Scha, Anaporta, Locada (03-4-roster-commander.md); Commander roster complete. Glossary: Bump, Assembled / Split, Portal Amalgams, Energy Bar / Laser Array, Pocket Dimension, Tactical Backflip, Harmony, Relic, Vulnerable.
- 2026-10-23 — Roll: 1 charge; cooldown tentatively ~25 s (~10 s for Commanders), under discussion.
- 2026-10-23 — Bahadır: "glitched" → Bugged; Difficulty 4; Infiltration doesn't Stun Stage Bosses; elites and bosses can't become Bodyguards; Form 1 has a range; Rootkit Spyware doesn't return or grant CDR; spawn zones visible.
- 2026-10-23 — OK: Ultimate deals flat damage to Stage Bosses and at most 30% current HP to elites. Blind on enemies defined. Ebonwood "circles" confirmed as radius-based areas.
- 2026-10-23 — Barış: watch name stays "watch"; Feature Phase Step; Primary Attack Pierce Bolt; Difficulty 3; Improvements at each Stage start and before each Stage Boss fight; Upgrade Points (2 per level, 1 per Ultimate); Skill 1 Upgrade 2 limited to dashes, leaps and teleports; Skill 2 Upgrade 2 sends enemies to the farthest X Trace.
- 2026-10-23 — Horo: Hologram Copy parries only negate damage (no Feature trigger).
- 2026-10-23 — Documented first Commanders: Bahadır, OK, Barış (03-4-roster-commander.md). Glossary: Spyware, Binary Forms, Bodyguard, Bonded / Forest Bond, Suppression, X Trace, Improvements.
- 2026-10-23 — Ug: Windborne (Knockback immunity → Zephyr Stack) replaces floating.
- 2026-10-23 — Horo: Primary Attack Impact Slam; Difficulty 3.5; slightly lower base max HP; Hologram Copies are light-blue silhouettes with 50% max HP, 15 s, max 4, parry when she Blocks, mirror Skill 1 and a weakened Ultimate (25% Reflect, no max HP), receive 80% of Shields, are not allies, fill her Warrior Bar at 50%; Ultimate max HP permanent, capped at +5% per cast.
- 2026-10-23 — Elastikya: Class Fracturer; Holed ends on regeneration or Shield break; Skill 2 max 2 wall bounces.
- 2026-10-23 — Documented Barriers Horo and Elastikya (03-3-roster-barrier.md). Glossary: Hologram Copy, Holed, Reflect.
- 2026-10-23 — Global Combat Rules: Stage Bosses are immune to forced movement unless stated otherwise.
- 2026-10-23 — Erdem: Primary Attack Duelist's Advance; Garı respawns after 20 s with a portrait countdown; dead-Garı versions of Skill 1 and Skill 2 (Call Garı); Ultimate revives Garı.
- 2026-10-23 — Zga: Skill 2 ends early on a further press after the grab; Ultimate parts land at the three nearest allies, claimed within 3 s, unclaimed parts return to Zga.
- 2026-10-23 — Ug: floating removed (jumping between floors no longer exists); Ghost Effect removed; Difficulty 3.5; Skill 2 cooldown to be tuned to its strength.
- 2026-10-23 — Drago: Corked renamed Smoldering, consumed when triggered; Ultimate landing Shield absorbs movement speed above the cap.
- 2026-10-23 — Güno: Class Captain; Difficulty 3; Feature requires a high-damage Block (no internal cooldown); Meditation after 4 s, not broken by damage, damage increase 5% +2%/s up to 25%; Skill 1 re-grant clarified; Ultimate spots near allies.
- 2026-10-23 — Documented Barriers Ug, Drago, Güno (03-3-roster-barrier.md). Glossary: Corked, Zephyr Stacks, Wind Current, Dragon, Meditation.
- 2026-10-23 — Block rules: Right Click instant parry, 1.5 s cooldown, halved on a successful Block.
- 2026-10-23 — Erdem: Feature heal split (small without a block, large on a successful Block); Garı is a ram with her own HP and a respawn delay; Ultimate doubles Erdem's max HP for its duration and grants max HP to allies inside; ranged enemies can shoot into the circle.
- 2026-10-23 — Zga: signature weapon kept as an exception (defined by his Passive); Stun heal 1–5% per enemy; Skill 2 early end; Ultimate chain part Stuns on every 3rd ability use; punches grant ~0.5 permanent max HP each.
- 2026-10-23 — Ironworks: beams inherit Impact Slam's Stage upgrades; Hex Barrier forms an FP barrier before pickup; deployments can be picked up during the Ultimate.
- 2026-10-23 — Documented first Barriers: Erdem, Zga, Ironworks (03-3-roster-barrier.md). Glossary: Garı, Weapon Parts, Deployment, Taunt.
- 2026-10-23 — Global Combat Rules: Stage Bosses are immune to all executes.
- 2026-10-23 — Shi: Left Click marks + dashes; auto-detach on target death; carried distance doesn't count for Swordsman; Stage 2 heal + free re-pin; Stage 3 Poison cloud on detach; Stun clarified (5th time a Poisoned enemy deals damage); elite execute threshold; Skill 2 invulnerable while rising, 75% DR while levitating; Ultimate spreads 50% Poison.
- 2026-10-23 — Qiwaci: Labels Etherborn / Fracturer; Difficulty 3.5; Stage 2 contextual Left Click ranged mode; Hydro-Spheres only on Primary hits, max 10; Skill 1 electric shock; Electrified Micro-Stun once/s incl. bosses; Skill 2 no move/attack while holding; Ultimate pushes a boss once.
- 2026-10-23 — Kerem: elites released from Seize after 2 s. Yeliz: opening-fan strikes don't apply Stabbed.
- 2026-10-23 — Documented Gladiators Shi and Qiwaci (03-2-roster-gladiator.md).
- 2026-10-23 — AP: cannot attack while moving except mounted; Tempo doubles grant Royalty Points; RP diminishing returns, persist across Stages; Skill 1 Shield on marked kill; Ultimate crossbow uses current attack speed, beam grants no RP, no movement while channeling; Knight visuals distinct.
- 2026-10-23 — Mui: Feature Stage 2 afterimage, Stage 3 crescent wave; Momentum every 2 s (skills also break it); Skill 1 jump flow; Ultimate heavy-attack threshold and levitation rule. Glossary: Ghost Effect defined.
- 2026-10-23 — Sta: Stage 3 lingering star; Skill 1 three separate presses (each a skill use) with trajectory preview; Ultimate Star Anchors.
- 2026-10-23 — Labels: Etherborn slows enemy projectiles only; Phantom effect has its own cooldown.
- 2026-10-23 — Documented Gladiators AP, Mui, Sta (03-2-roster-gladiator.md). Glossary: Royalty Points, Ghost Effect, hero mechanics.
- 2026-10-23 — Kerem: Seize hold threshold 0.3 s, fallback to firing, cursor-circle area, bosses unseizable / elites seizable; Stage 3 melee on clicking a melee-range enemy; spirit cap 8; CDR reduces charge recharge; Convergence Stun clarified.
- 2026-10-23 — Yeliz: Range → Melee; Stage 3 mini fan-blade; passive heal from skills only; Stabbed enemies pop fan strike when hit by Yeliz; Skill 1 threshold 5; Skill 2 90° cursor cone; Ultimate target cap.
- 2026-10-23 — Bay: execute excludes bosses, elites below 5%; Skill 1 resets on executions or elite kills; Skill 2 blade embeds in walls for 2 s; Ultimate max 7 jumps.
- 2026-10-23 — Labels: CTIS 30/50/100%; Swordsman 15/20/30% armor pen, 10/15/25% Life Steal; Techno cap 3× normal drop; Executioner CDR has its own cooldown.
- 2026-10-23 — Documented first Gladiators: Kerem, Yeliz, Bay (03-2-roster-gladiator.md); Hero System roster index added.
- 2026-10-23 — Labels: tiers = 2/3/4 holders; Royal Knight scaling; Techno 12/6/3 s with per-enemy Pixel Point cap; Fate rolls per hero; Enchanter stacks reset; Forsaken buff duration/decay; Catalyst points from own skills; Execute defined; Elusive renamed Phantom (60/70/85%); "Elasticyarrak" corrected to Elastikya.
- 2026-10-23 — Design Principles: Label bars shown as rings above the character. Global rule: no friendly fire.
- 2026-10-23 — Primary Attacks: Rapid Needle Stage 3 reworked (attack speed, 3 mark stacks, mark jumps on death with 1 stack); Recycler Claws 0.15 s per swing; boss reaction to Primary Attack Stuns = small bonus damage.
- 2026-10-22 — Documented Labels: rules, hero→label map, 12 Origin and 10 Class Labels (04-labels.md).
- 2026-10-22 — Glossary: Crush defined (Stun + Slow on expiry); Block = negate damage from the blocked direction; Label mechanics added.
- 2026-10-22 — Primary Attacks: boss rule for Primary Attack Stuns; Pierce Bolt S2 damage per pierce; Bounce Orb low-HP priority; Rapid Needle mark duration, multiple marks; Impact Slam Stun shorter than attack interval; Trinity Brawler S2 arcs → 180°; Recycler Claws CDR per swing.
- 2026-10-22 — Documented 3.1 Primary Attack System: 9-archetype universal pool with Stage 2/3 upgrades; Gladiators use unique Primary Attacks (03-1-primary-attacks.md).
- 2026-10-22 — Labels: core rule (2+ heroes sharing a Label gain a buff); Labels are separate from Hero Types (04-labels.md).
- 2026-10-22 — Hero System: Space used only by Guardians; Block on Right Click is Barrier-only, other heroes may have Block in their kits.
- 2026-10-22 — Desert: mashing Space in Sinking Sands does not trigger the Guardian teleport.
- 2026-10-22 — Global Combat Rules: Stun Safety Rule (accumulated Stun within a window; Frozen and Sinking Sands excepted).
- 2026-10-22 — Documented Hero System core rules: Hero Types, abilities per hero, Roll, Features by type, Cleanse (03-hero-system.md). "Universal Dash" renamed "Roll"; Block is the Barrier Feature.
- 2026-10-22 — Glossary: added "Stranded" (positional); "Isolated" stays the Mother's sensory effect. Frozen updated to use Stranded.
- 2026-10-22 — Frozen: Shaman Woman targeting beam; 1.5 s inhale telegraph before each Scream of Cold Desperation; Aurora fed by breakable ceiling crystals.
- 2026-10-22 — Desert: Bandit stays visible for 5 s with a glowing loot marker after stealing.
- 2026-10-22 — Design Principles: every audio cue has a visual counterpart.
- 2026-10-22 — Documented Themed Stage Frozen, incl. boss The Frost Chanteuse and reward Tuning Fork of the Ice Queen (01-stage-frozen.md).
- 2026-10-22 — Documented Themed Stage Desert (01-stage-desert.md).
- 2026-10-22 — Family: Rusty Oven capture effect; Family Physician heal designed; Seamstress Stitch 3 m; Mother retaliation snap limited per player; Youngest "ready to steal" state; Family Bond rule; readability note; Nightmare Ghost voices → haunting whispers.
- 2026-10-22 — Hero System: Ultimates flagged Stealable / Non-Stealable.
- 2026-10-22 — Void: 230-PLT Stuns every 2nd Basic Attack; Space Ranger callnames (Marksman, Striker, Bulwark); Xenomorph split threshold 300, clones can't split; Electrostatic telegraph + 1.5 s Stun; Gravity Turbulence warning + no overlap with Vacuum Rupture; Emergency Rift Portal destination random.
- 2026-10-22 — Documented Themed Stage Family, incl. boss The Family and reward Family Portrait (01-stage-family.md).
- 2026-10-22 — Documented Themed Stage Void: Hull A/B, enemies, hazards (01-stage-void.md).
- 2026-10-22 — Forest: Matriarch threshold uses movement speed stat (dashes/teleports excluded); Mushroom Giant cloud lasts 4 s; Snap-Log tripwire glints and log also hits enemies; Sporevision accessibility flagged; Nightstalker Predatory renamed Night Predator.
- 2026-10-22 — Documented Themed Stage Forest: stage-specific enemies, environmental hazards, Night Phase (01-stage-forest.md).
- 2026-10-22 — Wall Weaver: Concentric Spikes targets a different player per cast; Focal Fire rocks are Blockable; Monolith Conjure walls separate players; Siphon Core renamed Siphon Bulwark; stun-chain balance note.
- 2026-10-22 — Enemies: Rail-Spitter is Ranged; Juggernaut Blender damage cap added (value TBD); Stalker-Stitch possible audio cue noted.
- 2026-10-22 — Stages: themed stage selection and pre-hero-select reveal, no horde during boss fights, Boss Reward scope, Glitch Form.
- 2026-10-22 — Hero System: Universal Dash and Block recorded.
- 2026-10-22 — Glossary: "Basic Attack" reserved for enemies/bosses; added Glitch Form and new status effects.
- 2026-10-22 — Renamed "Section" to "Stage" across the GDD (01-sections.md → 01-stages.md).
- 2026-10-22 — Renamed "Basic Attack" to "Primary Attack" for heroes.
- 2026-10-22 — Added death-state and Pixel Point revive rules to Stages.
- 2026-10-22 — Recorded Final Passive rework direction in Hero System.
- 2026-10-22 — Documented Regular Stage and boss Wall Weaver (01-stage-regular.md).
- 2026-10-22 — Created enemy manual with Regular Enemies (07-enemies.md).
- 2026-10-22 — Added project overview; expanded glossary (run structure, resources, Final Stage terms).
- 2026-10-22 — Documented stage structure, death rules and Final Stage Defender sequence.
- 2026-10-22 — GDD skeleton created.

---

<!-- Source: 01-stages.md -->

# Stages

_Renamed from "Sections" on 2026-10-22._

A run consists of **4 Stages** of escalating difficulty.

## Stage Selection
- Stage 1 is always the **Regular Stage**.
- Stages 2 and 3 are drawn at random from the **Themed Stage** pool: **Family, Desert, Frozen, Void, Forest**.
- The randomly selected stages are revealed before the run starts — before players pick their heroes.

## Stage 1 — Regular Stage
- Full design: `01-stage-regular.md`.
- Core loop:
  - Fight enemies and collect **Pixel Points**.
  - Spend Pixel Points at **Vending Machines** to summon the **Stage Boss**.
  - Defeat the Stage Boss.

## Stages 2 & 3 — Themed Stages
- Same core loop as Stage 1.
- Adds **environmental hazards** and **stage-specific enemies**.
- Each Themed Stage has exactly **one** Stage Boss of its own. (The Regular Stage may receive additional bosses later.)
- Documented: Forest (`01-stage-forest.md`), Void (`01-stage-void.md`), Family (`01-stage-family.md`), Desert (`01-stage-desert.md`), Frozen (`01-stage-frozen.md`).

## Boss Fights & Rewards
- The horde stops spawning during a Stage Boss fight.
- **Boss Reward:** granted to the whole team on defeating a Stage Boss; lasts until the end of the run.

## Death Rules
- A dead hero stays dead until the next Stage starts, unless revived.
- **Glitch Form:** the dead hero becomes a corrupted, flickering pixel ghost — invisible to enemies, free to roam the map. Movement is its only action.
- **Revive:** teammates can revive a Glitched hero by holding Interact next to them for 3 s and spending Pixel Points (base cost TBD).
  - Each revive doubles that hero's next revive cost; the cost resets at the start of each Stage.
  - Revive is disabled during Stage Boss fights.
- **Wipe:** if all heroes are dead (Glitched) at the same time, the run ends immediately (Game Over).

## Stage 4 — Final Stage

> **Note:** The sacrifice / Final Passive concept is being reworked (see `03-hero-system.md`). How it connects to the Defender sequence below is an open question.

### Overview
All four players reach the **Portal Core**. A bomb is planted, and the team must make a critical decision: one player stays behind to defend the bomb while the other three attempt to escape.

### Phase 1 — Voting
- On reaching the Portal Core, a voting UI appears.
- Players vote on who becomes the **Defender**.
- **Tie-breaker:** If the vote ties (e.g., 2 votes for Player A, 2 for Player B), the player with the highest current HP at that moment is selected.

### Phase 2 — The Split
- **Defender:** Stays at the Portal Core and fights relentless waves of special enemies to protect the bomb and survive.
- **Runners (other 3 players):** Enter the **Escape Sequence**, navigating a final corridor of obstacles and hazards to reach the extraction point.

### Phase 3 — Outcomes & Rewards
**Scenario A — Flawless Victory**
- Condition: The Defender protects the bomb until all 3 Runners reach the exit.
- Result: Once the Runners are safe, the Defender detonates the bomb, destroying the Portal Core.
- Reward: 100% of the loot, including rare items or cosmetics. The Defender is honored as MVP / Hero on the victory screen.

**Scenario B — Early Collapse (Partial Victory)**
- Condition: The Defender is killed before all 3 Runners escape.
- Result: The Portal Core collapses unstably; the explosion also kills the Runners still in the escape corridor.
- Reward: The run still counts as a win (the Core is destroyed), but without Flawless bonus rewards. Base XP and standard loot only.

---

<!-- Source: 01-stage-regular.md -->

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

---

<!-- Source: 01-stage-forest.md -->

# Themed Stage — Forest

## Setting
Once concrete and steel, the C Building is now a living arboreal temple — vines, roots and mushrooms entwine every surface, concealing both wonders and deadly wildlife.

## Stage-Specific Enemies

| Enemy | Role | HP | Behavior |
|---|---|---|---|
| **Tribe Leader** | Ranged Summoner | 1050 | Throws spears from long range. Every 10 s, blows his horn to summon 3–4 **Tribe Members** to his side. Tribe Member: 550 HP, 60% of the leader's damage, throws smaller spears from range. |
| **Matriarch** | Ranged Disrupter | 820 | Standard long-range attacks. If she detects a player outside her attack range whose movement speed stat exceeds a threshold (value TBD), she instantly sends **Seeking Roots** through the ground that track that player across the map. Dashes and teleports do not count toward the threshold. On impact: **Stun** for 2 s; if the player's Ultimate is ready, drains 15% of its cooldown bar. |
| **Spitting Cobra** | Ranged Area Denier | 900 | Fires ranged spits. Every 8 s, breathes a toxic cloud in a wide frontal half-circle (her field of view), **Silencing** all players inside for 3 s. |
| **Mushroom Giant** | Healer Tank | 2500 | Very slow, heavy-hitting melee tank. Every 10 s, detonates the fungal clusters on its shoulders to release a **Spore Cloud** lasting 4 s that heals all zombies inside for 5% of their max HP per second and slightly **Slows** players inside. |
| **Dart Hunter** | Sniper | 540 | Low HP; extremely long vision and attack range. Fires stealthy blowpipe darts from the fog of war. Hits apply **Vulnerable to Nature**: +50% damage taken from all environmental hazards for 6 s. |
| **The Grizzly** | Melee Off-Tank Vanguard | 1850 | Slow, high-damage claw swipes. The first time its HP drops below 30%, it roars and **Enrages**: switches from claws to bites, gains +40% attack speed and 20% **Life Steal**. |
| **Night Predator** | Melee Skirmisher | 1000 | If any player stays completely motionless for 5 s, it lunges out of the shadows at mid-range, moving at high speed, and locks onto that player with a flurry of rapid claw attacks. |

## Environmental Hazards

**Vine Webs**
Thick, thorny vine walls blocking narrow corridors or doorways. Stepping into them **Roots** the player for 2 s and deals light **Bleed** damage. Can be destroyed by dealing enough damage, forcing the team to clear paths. Durability type (FP or HP bar): TBD.

**Spore Pockets**
Glowing mushrooms spawn across the map. Players pop them with Primary Attacks, releasing a cloud where the mushroom was. The outcome is deliberately a gamble, like eating wild mushrooms:
- 50% — **Healing Vapor:** restores 150 HP per second to allies inside.
- 50% — **Hallucinogenic Spores:** **Stun** for 0.5 s and **Sporevision** (HUD completely distorted and shaking) for 5 s.
- _Accessibility: Sporevision needs a motion-sickness solution (shorter duration or a settings toggle) — TBD._

**Sunbeam Clearings**
Rare circular shafts of sunlight breaking through the canopy. Standing inside grants a slow, continuous heal.

**Toxic Ivy Walls**
Purple-veined toxic plants growing along the concrete walls. A player within 1.5 m triggers a **Gas Burst**: continuous **Poison** damage and a 25% **Damage Decrease** for 4 s.

**Booby Traps**
- **Snap-Log Trap:** a hidden tripwire swings a massive log from the ceiling across the hallway, dealing heavy damage and **Crush** to everything in its trajectory — players and enemies alike (players can bait enemies into it). The tripwire glints when a player is nearby.
- **Spore-Mine:** camouflaged fungal floor trap. Triggers a blinding explosion: minor damage, white screen flash, and instantly alerts all nearby enemies to the player's exact location.

## Night Phase
No day–night cycle. Nights are rarer than daytime and appear and disappear at random, with a maximum duration (value TBD). An abrupt eclipse plunges the forest into darkness:
- Players' vision radius is reduced by 60%.
- **Attention** generated by casting skills is increased by 60%.
- Stage-specific enemy spawn rate is increased; ambusher and stealth enemies are increased further.

## Stage Boss
_Not yet designed._

### Boss Reward
_TBD._

---

<!-- Source: 01-stage-void.md -->

# Themed Stage — Void

## Setting
The C Building has been ripped into orbit and halved. Exposed corridors drift in zero-G, debris floats through broken windows, and every step must be anchored.

## Map Structure — Hull A & Hull B
The building is split into two halves, **Hull A** and **Hull B**, connected by **Rift Portals**. Passing through a Rift Portal moves the player to the other Hull.

## Stage-Specific Enemies

| Enemy | Role | HP | Behavior |
|---|---|---|---|
| **Space Ranger "Marksman" – Unit 555-LZr** | Ranged | 750 | Locks onto a target with a visible tracking laser line. After a 1.5 s lock-on delay, fires a piercing, heavy Beam. The target and any players standing between them take damage. |
| **Space Ranger "Striker" – Unit FX5-ZPL** | Melee High-Mobility Skirmisher | 930 | Overloaded magnetic thrust boots. On spotting a player, violently lunges/leaps onto them and executes a heavy melee swipe on impact, then immediately leaps backward or sideways to a new safe position, repeating this erratic hit-and-run pattern. |
| **Space Ranger "Bulwark" – Unit 230-PLT** | Melee Tank | 2200 | Massive, heavily armored vanguard. Every 2nd Basic Attack **Stuns** the player for 1 s. Takes 0 damage from Primary Attacks. |
| **Wraithframe Drone** | Long-Range Disrupter | 600 | Fires bullets that deal minor damage and **Knock Back**. If a player is knocked back into a wall, debris falls from the wall onto them, dealing more damage and a 2 s **Stun**. |
| **Xenomorph Strain** | Melee Swarmer | 620 | Slashes rapidly in melee range. If a single Xenomorph Strain deals a cumulative 300 damage to any player, it immediately splits into an identical, full-HP clone of itself. Clones cannot split. |
| **Rift Singularity** | Crowd Controller | 900 | No Basic Attack. If no well of its own exists, creates a small **Gravity Well**, then channels into it to make it grow. After 12 s, the well explodes for high damage. Players who stay inside the well for more than 4.5 s are sent to the other Hull. |

## Environmental Hazards

**Vacuum Ruptures**
Every 90 s, alarms blare and an entire corridor or room in Hull A or Hull B begins catastrophic decompression. The walkable floor rapidly collapses inward from the outer edges into the void. A glowing **Emergency Rift Portal** spawns somewhere in the zone; entering it transports players safely to a random point in the same Hull. Anyone still in the zone when it fully vanishes dies.

**Electrostatic Conduits**
Shattered walls and exposed wiring across both Hulls randomly spew volatile cosmic sparks and arc lightning. Each spark line shows a 0.75 s charge-up spark telegraph before it fires. Stepping into an active spark line deals electrical damage and **Stuns** for 1.5 s.

**Debris Showers**
UI warning indicators show an incoming trajectory along the X or Y axis. Debris blocks sweep across the room. A player hit is dragged along with the debris until it hits a solid structure, taking **Crush** damage along the way.

**Gravity Turbulence**
An unpredictable, map-wide gravitational shudder temporarily locks down the area, preceded by a 1.5 s warning. During Turbulence, all players and zombies are **Slowed** by 40% and cannot use skills, Primary/Basic Attacks or passives. Duration TBD. Never overlaps a Vacuum Rupture.

**Zero-G Air-Locks**
Certain Rift Portals have a **Zero-G Launchpad** in front of them. Stepping on it launches the player into a high-speed, frictionless slide into the Rift Portal, sending them to the other Hull.

## Stage Boss
_Not yet designed._

### Boss Reward
_TBD._

---

<!-- Source: 01-stage-family.md -->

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

---

<!-- Source: 01-stage-desert.md -->

# Themed Stage — Desert

## Setting
The C Building has been transformed into a sun-baked desert outpost, half-buried in dunes. Scorching winds whip through cracked concrete walls and shattered louvers, hiding shifting sands and ancient mirages.

## Stage-Specific Enemies

| Enemy | Role | HP | Behavior |
|---|---|---|---|
| **Bandit** | Stealth Melee Thief | 900 | Completely invisible until hit by a skill. On getting close to a player, steals an item, deals light damage and dashes away at high speed. After stealing, it stays visible for 5 s with a glowing loot marker. If not killed within those 5 s, it goes invisible again and the item is permanently lost. |
| **Highwayman** | Melee Off-Tank | 1300 | Its first hit on a player steals Pixel Points from the team (amount TBD). Damaging it returns Pixel Points in proportion to the damage dealt; killing it returns all stolen points. |
| **Sphinx** | Elite Melee Tank | 1900 | Appears with a mini sand hurricane (1–2 s) that deals area damage. The hurricane recharges and activates every TBD s alongside its Basic Attack. Invulnerable while the hurricane lasts. |
| **Scarab** | Poisonous Melee Bug | 1200 | Every hit adds duration (not damage) to a stacking **Scarab Poison** damage-over-time. On death, bursts into 4 Tiny Scarabs (80 HP each) whose hits also add to the Scarab Poison stack. |
| **Scorpion** | Fast Melee Skirmisher | 300 | Each Basic Attack is a double hit. |
| **Mummy** | Ranged Debuffer | 700 | Throws cursed wrappings that load swarms of flies onto targets. Flies apply audio suppression (sound distortion) and damage over time; both stack. Flies die off naturally over time. |
| **Desert Worm** | Ambush Tank | 2600 | Emerges from Sinking Sands zones, or beneath players during Sandstorms; the eruption damages players caught above it. Cannot be targeted until it surfaces. |
| **Prophet** | Ranged Support | 550 | Every TBD s, summons wind tunnels over the 4 highest-HP enemies. Tunnels last TBD s and heal all enemies inside over time. |

## Environmental Hazards

**Sinking Sands**
In certain loose-sand zones, standing too still or moving too slowly makes players start sinking (sinking players are Stunned):
1. **Waist-deep:** mash Space within a short time limit to escape.
2. **Neck-deep:** if that fails, a more intense Space-mash is required.
3. **Swallowed:** if that also fails, the player is swallowed for 3 s and re-emerges with critically low HP. (Swallowed time does not affect the Sunburn Bar.)
- Mashing Space while sinking does not trigger the Guardian teleport.

**Sandstorms**
Twice per stage, each lasting 30–45 s:
- Vision radius and general vision shrink significantly.
- All players' movement speed is slightly reduced.
- Items cannot be used.
- Slow and Stun effects last longer.
- Bandits appear more frequently.

**Sunburn Bar**
Every player has a Sunburn Bar throughout this stage. It builds when using abilities and begins to decay after 10 s without using a skill. When it fills completely, the player is **Sunburned**:
- Vision becomes blurry/faint.
- Damage taken is significantly increased.
- Sunburn wears off slowly over time or when healed.

**Mirage Traps**
Occasionally, mirage objects appear (false healing items, gear, ability pickups, etc.). They look real but are non-interactable until a player hits one with a skill or walks over it. Interacting with a mirage trap deals damage.

## Stage Boss
_Not yet designed._

### Boss Reward
_TBD._

---

<!-- Source: 01-stage-frozen.md -->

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

---

<!-- Source: 02-portals.md -->

# Portals

_Concept only. Portal mechanics are still in the design phase; no work is planned on them for now, and they may not be part of the initial release._

- Portals occasionally appear.
- Entering a portal sends players to a different zone.
- Completing portal challenges grants rewards.
- Players return to exactly where the game was left off.

---

<!-- Source: 03-hero-system.md -->

# Hero System

## Hero Types
| Type | Role | Figma color |
|---|---|---|
| **Barrier** | Tanks | Yellow |
| **Gladiator** | Duelists and main damage dealers | Red |
| **Commander** | Battlefield controllers | Blue |
| **Guardian** | Supports and healers | Green |

Hero Types are separate from Labels (see `04-labels.md`).

## Abilities per Hero

**Primary Attack (Left Click)**
The hero's standard attack, melee or ranged. Barrier, Commander and Guardian heroes each use one archetype from the universal Primary Attack pool; Gladiators have unique Primary Attacks. Full system: `03-1-primary-attacks.md`.
- _Exceptions: Zga (Barrier, cannonball weapon) and Kart (Guardian, card deck) have unique Primary Attacks defined by their Passives._

**Roll (Shift)**
A forward dash. Every hero has one. 1 charge, 8 s cooldown (5 s for Commanders).

**Feature**
A special modification that depends on the Hero Type:
| Type | Feature |
|---|---|
| Gladiator | A unique Primary Attack, with its own upgrades in each Stage. |
| Commander | Roll modification. |
| Barrier | **Block** added on Right Click. |
| Guardian | Teleport to an ally (Space). Each Guardian adds a unique effect when using it on an ally. |

- **Space** is used only by Guardians, for now.
- **Block (Barrier, Right Click):** an instant parry (window TBD) with a 1.5 s cooldown. A successful Block halves the cooldown. Only Barriers can Block with Right Click; heroes of other types may still have Block effects inside their skill kits.

**Passive**
Always on, or triggered automatically by conditions.

**Final Passive**
Activated when the hero sacrifices themselves. Can buff and empower surviving allies, and can include actives. _In development: no hero has an established Final Passive yet._

**Skill 1 & Skill 2**
Activated abilities with cooldowns. Each can have its own mini-passive.

**Ultimate**
A strong, high-cooldown ability. Each Ultimate is flagged **Stealable** or **Non-Stealable** (whether the Family boss's Youngest can steal it).

## Crowd Control Tools
- **Cleanse:** some heroes can remove crowd control effects (e.g., Stun) from allies (e.g., OK's Forest Bond, Anaporta's Skill 2, Locada's Purifying Relic, CB's Ultimate).

## Final Passive — Direction (details pending)
The sacrifice concept is being reworked so the sacrificed player stays in the game:
- The sacrificed hero still leaves a passive to the remaining teammates.
- They also gain a limited active kit — one skill and one ultimate-like ability — cast from an elevated, overhead perspective (reference: Hela in Marvel Rivals).

## Hero Kit Template
- Hero Type, Range, Difficulty & Labels
- Feature
- Primary Attack (pool archetype, or unique for Gladiators)
- Passive
- Final Passive
- Skill 1 (+ mini-passive)
- Skill 2 (+ mini-passive)
- Ultimate (Stealable / Non-Stealable)

## Roster
| Hero Type | File | Documented heroes |
|---|---|---|
| Gladiator | `03-2-roster-gladiator.md` | Kerem, Yeliz, Bay, AP, Mui, Sta, Shi, Qiwaci |
| Barrier | `03-3-roster-barrier.md` | Erdem, Zga, Ironworks, Ug, Drago, Güno, Horo, Elastikya |
| Commander | `03-4-roster-commander.md` | Bahadır, OK, Barış, Scha, Anaporta, Locada |
| Guardian | `03-5-roster-guardian.md` | CB, TL, Kart, Gobluna, Bult, Scy, Wiro |

---

<!-- Source: 03-1-primary-attacks.md -->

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

---

<!-- Source: 03-2-roster-gladiator.md -->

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

---

<!-- Source: 03-3-roster-barrier.md -->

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

---

<!-- Source: 03-4-roster-commander.md -->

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

---

<!-- Source: 03-5-roster-guardian.md -->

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

---

<!-- Source: 04-labels.md -->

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

---

<!-- Source: 05-items.md -->

# Items

_Items represent the teachers of the CTIS department. The game takes place in the CTIS department building (C Building). In lore, items are called **Teacher-Office Artifacts**._

## Core Rules
- Each character can carry up to **3 items**, used with keys **1 / 2 / 3**.
- Items are found in **teachers' offices**. For now, offices exist in every Stage; if an office cannot be placed in a Stage, its item is found somewhere else.
- Items are **one-time use** and have powerful effects.
- When a player picks up an item, it respawns in its office according to its **rarity**.
- Any player can drop an item on the ground; any player can pick up a dropped item.
- **Glitched** players cannot pick up or use items.
- Some rare items have a limited number of uses across the whole game.

## Rarity & Respawn
| Rarity | Respawn | Items |
|---|---|---|
| Highest | Once per run | Erkan Hoca's Get Together Poster |
| High | Once per Stage | Serpil Hoca's Debugger |
| High-Normal | TBD | Duygu Hoca's Social Distance Mask; Seyid, Oumout, Serkan, Cüneyt and Hamdi Hoca's items (TBD) |
| Normal | 120 s | Ceren Hoca's Perfume; Neşe and Burcu Hoca's items (TBD) |
| Normal-Low | 90 s | Leyla Hoca's item (TBD) |
| Low | 60 s | Hatice Hoca's Cookies |

## Item List
_More items will be added._

### Erkan Hoca's Get Together Poster
- **Rarity:** Highest
- **Obtained:** given to one player at the end of Stage 3 (the Stage before the Final Stage).
- **Use:** must be used at the beginning of the Final Stage, and can only be used then.
- **Effect:** brings all other players to the player who uses it.
- _A cinematic item rather than a combat item (Erkan Hoca is the head of the department)._

### Serpil Hoca's Debugger
- **Rarity:** High
- **Obtained:** collected in Serpil Hoca's Office. Spawns once per Stage.
- **Effect:** revives all dead (Glitched) allies at 50% HP. If no ally is dead, it cannot be used.
- _Theme: Glitched allies are "bugged"; the Debugger fixes them._

### Duygu Hoca's Social Distance Mask
- **Rarity:** High-Normal
- **Obtained:** collected in Duygu Hoca's Office.
- **Effect:** pushes enemies around the user away every 2 s, for ~15 s.

### Hatice Hoca's Cookies
- **Rarity:** Low
- **Obtained:** collected in Hatice Hoca's Office.
- **Effect:** deploys a cookie launcher that throws 12 cookies. Each cookie goes to the ally with the lowest current HP at the moment it is thrown, and heals a large amount.
- The launcher is a **Deployment** and cannot be destroyed by enemies.

### Ceren Hoca's Perfume
- **Rarity:** Normal
- **Obtained:** collected in Ceren Hoca's Office.
- **Effect:** the broken perfume releases smoke. Allies inside the smoke are invisible to enemies for ~10 s. Attacking from inside the smoke does not break the invisibility. Stage Bosses cannot see into the smoke either.

### Leyla Hoca's item (TBD)
- **Rarity:** Normal-Low
- **Obtained:** collected in Leyla Hoca's Office.
- **Effect:** _TBD._

### Placeholder items (effects TBD)
| Item | Rarity | Obtained |
|---|---|---|
| Seyid Hoca's item | High-Normal | Seyid Hoca's Office |
| Oumout Hoca's item | High-Normal | Oumout Hoca's Office |
| Serkan Hoca's item | High-Normal | Serkan Hoca's Office |
| Cüneyt Hoca's item | High-Normal | Cüneyt Hoca's Office |
| Hamdi Hoca's item | High-Normal | Hamdi Hoca's Office |
| Neşe Hoca's item | Normal | Neşe Hoca's Office |
| Burcu Hoca's item | Normal | Burcu Hoca's Office |

---

<!-- Source: 06-skill-tree.md -->

# Skill Tree (Leveling System)

_Concept stage: structure agreed, nodes not yet designed._

## Leveling
- Heroes level up during a match by gaining experience.
- On each level up, the player chooses an upgrade / add-on from a **diamond-shaped skill tree**.
- About **20 levels per run**.

## Structure
- The diamond has four sides, each a different concept corresponding to a Hero Type role:
  - **Barrier** (Tank)
  - **Gladiator** (Damage)
  - **Commander** (Control)
  - **Guardian** (Support)
- **Border nodes:** where two sides meet, their concepts mix into hybrid nodes. This is the core reason for the diamond shape.
- **Unlocking:** every player starts at the center. A node can be unlocked only if it is adjacent to a node already owned. Outer nodes are not available at the start; they open up as the player progresses outward. Nodes get stronger the farther they are from the center.
- **Home side:** the first node on the player's own Hero Type side starts unlocked.
- **Cross-picking** is allowed and free: players progress in whichever area they want (e.g., Yeliz, a Gladiator, can go for a tank build).
- **Capstones:** each tip of the diamond is a Capstone, a powerful, mechanic-changing node.
- _Reference: a diamond-shaped grid in Figma — a central core with four colored quadrants expanding outward._

---

<!-- Source: 07-enemies.md -->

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

---

<!-- Source: 08-mvp-scope.md -->

# MVP Scope — First Playable Demo

_Agreed 2026-12-18. This file defines what the first playable build contains. Anything not listed here is out of scope for the MVP._

## Goal
3–4 players start a run, each picks a hero, play the **Regular Stage** (Stage 1), collect Pixel Points, summon and defeat **Wall Weaver**, and see the **Demo Complete** screen. If the whole team dies, the run ends in **Game Over**.

- **Target length:** 12–15 min (~10 min horde, ~4 min boss fight).
- **Players:** 3–4 (plus a development-only solo mode for testing).
- **Player-count scaling:** with 3 players, all enemies, including Wall Weaver, have 80% HP and deal 80% damage.

## Heroes
Full kits (Feature, Primary Attack, Passive, Skill 1, Skill 2, Ultimate). **No Final Passive.**

| Wave | Gladiator | Barrier | Commander | Guardian |
|---|---|---|---|---|
| Wave 1 | Kerem | Ironworks | Bahadır | Gobluna |
| Wave 2 (later) | AP | Ug | OK | TL |

- **Primary Attacks:** base forms only (Stage 1). No Stage 2/3 upgrades, including the Gladiators' unique Primary Attacks.
- **MVP-only adjustments:**
  - AP gains Royalty Points 2× faster (his design is a late-game carry and the MVP contains only Stage 1).
  - TL's Ultimate camera pull-out is deferred.
- **TBD values:** filled with provisional values in a single tuning table, kept in data (not hard-coded) so they can change after playtests.

## Combat Rules in the MVP
- Roll (8 s; 5 s for Commanders), Block (Barriers), no friendly fire.
- **Stun Safety Rule:** MVP values — 4 s of accumulated Stun within 6 s → break free + 2 s Stun immunity.
- **Boss Stagger:** MVP value — 6 s of Stun immunity when the bar is full.
- All Stage Boss immunities from the Global Combat Rules (executes, % HP effects, forced movement, Taunt, Primary Attack Stuns).

## Map & Flow
- **Floors:** Basement, Ground, Floor 1, Floor 2, Roof. Transitions are team-wide (see `01-stage-regular.md`).
- **Per-floor risk/reward:** Basement and Floor 2 have a harder enemy mix and drop more Pixel Points (proposal: ×1.5); Ground and Floor 1 are the baseline. Values subject to tuning.
- **Vending Machine:** one, on the Ground floor, with a single team-wide Pixel Point pool.
- **Boss summon:**
  1. When the pool reaches the summon cost, the machine becomes **Ready**. Summoning is not automatic, so the team can revive allies first.
  2. A player holds Interact at the machine to summon.
  3. A 5 s countdown appears on all screens.
  4. The whole team (Glitched heroes included) is teleported to the Roof arena. The horde despawns and stops spawning.
- The Roof is reachable only through the boss summon (for now).

## Stage Boss — Wall Weaver
- All 7 abilities as written in `01-stage-regular.md`: Tectonic Slam, Seismic Expanse, Concentric Spikes, Focal Fire, Monolith Conjure, Demolition, Siphon Bulwark.
- Tuned to a balanced range. HP scales with player count (see above).

## Death & Revive
- **Glitch Form:** movement only, invisible to enemies.
- **Revive:** hold Interact next to a Glitched ally for 3 s and pay Pixel Points (base cost TBD). Each revive doubles that hero's next revive cost (resets each Stage). Disabled during the boss fight.
- **Wipe:** immediate Game Over.

## Enemies
| Phase | Enemies |
|---|---|
| Early (0–4 min) | The Shambler, The Leaper, The Spit Bile, The Tri-Archer, The Grunt |
| Mid (4–8 min) | Vanguard Vanguardian, Blood-Hound, Void Invoker, Poison Weaver, Fission Spawn |
| Late (8 min+) | Alarm-Bringer, Phoenix-Ghoul, The Ground-Slammer |

Elites are defined in `07-enemies.md`.

## Results Screens
- **Demo Complete** (Wall Weaver defeated) and **Game Over** (wipe). Both return to the lobby.

## Out of Scope
Items and Teacher's Offices · XP and Skill Tree · Labels · Stages 2–4 and Primary Attack Stage Upgrades · Boss Reward effects · Portals · Final Passive and Final Stage · Attention system · Wave 2 heroes until Wave 1 is complete.
