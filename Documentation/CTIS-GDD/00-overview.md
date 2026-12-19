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
