# Primary Attack Tuning (MVP)

_2026-12-19. Provisional values for the GDD's TBD Primary Attack ranges and attack speeds (`08-mvp-scope.md`: "TBD values: filled with provisional values in a single tuning table, kept in data"). Change them after playtests, here and in the data assets listed in the "Where" column._

## Damage scale
Damage values are **10× the earlier placeholders**: enemy HP sits around 500–2800 (most regulars ~900–1600), so 10–45 damage per hit made a single hero need ~60 hits per regular. At 10×, one hero kills a ~1000 HP regular in roughly 3–6 s with their Primary Attack alone (3–4 players share the horde; with 3 players enemies have 80% HP).

> Skill / Ultimate damage has **not** been scaled yet; it still uses the old scale.

## MVP Wave 1 (base forms only, no Stage upgrades)

| Hero | Primary Attack | Range | Interval (s, from the attack asset) | Attacks/s | Damage per hit | Single-target DPS | Where |
|---|---|---|---|---|---|---|---|
| Bahadır | Pierce Bolt | 13 (speed 26) | 0.55 | 1.8 | 140 | ~255 | `CA_PierceBolt_Sec1.attackInterval`, `Del_PierceBolt_Sec1` (maxRange/speed/pierceCount 3), `Fx_PierceBolt.damage` |
| Ironworks | Impact Slam | 3.1 (spot 1.8 ahead, radius 1.3) | 1.2 | 0.8 | 400 hit / 160 splash (40%) | ~335 | `CA_Ironworks_SlamHit.attackInterval`, `IronworksBasicAttack.slamReach/slamRadius` (prefab), `Fx_Ironworks_SlamHit/SlamSplash` |
| Ironworks | Passive beam (deployment active) | Line delivery | 1.2 | 0.8 | 300 | ~250 | `Fx_Ironworks_BeamDamage` |
| Gobluna | Bounce Orb | 10 (speed 12) | 0.9 | 1.1 | 180, splash radius 1.2 per hit | ~200 | `CA_BounceOrb_Sec1.attackInterval`, `Del_BounceOrb_Sec1` (maxBounces 2, bounceRadius 3.5, splashRadius 1.2), `Fx_BounceOrb_Damage` |
| Kerem | Show Your Weakness (unique) | 12 (speed 22) | 0.45 | 2.2 | 80 per needle (3 needles, pierce 2) | ~180 per needle, up to ~530 if all 3 land | `CA_Kerem_Primary.attackInterval`, `Del_Kerem_Primary`, `Fx_Kerem_PrimaryDamage` |
| Kerem | Seize slam (hold) | — | — | — | 150 | — | `KeremBasicAttackController.slamDamage` (prefab) |

**Attack speed belongs to the Primary Attack.** Its interval is the `attackInterval` field of the archetype asset (`ComposedAbilitySO`, or `ComboAttackSO` for combos; for Ironworks `CA_Ironworks_SlamHit`, for Kerem `CA_Kerem_Primary`). `HeroStatsData.AttackCooldown` is an **override only**: 0 (the default) = use the Primary Attack's interval; set it > 0 only for a hero that should attack at a different speed than its archetype. Items/buffs (and AP's Royalty Points) apply on top of whichever base is used. Stage 2/3 assets carry their own `attackInterval`, so a Stage upgrade can change attack speed (e.g. Rapid Needle S3).

`HeroStatsData.AttackRange` is **not read by code**; it mirrors the effective range above for reference only.

## Other archetypes (Stage 1 base form; no MVP hero uses them yet)

All assets live in `Data/BasicAttacks/<Archetype>/`. Each asset already carries its attack interval; leave the hero's `HeroStatsData.AttackCooldown` at 0 unless that hero needs an override.

| Archetype | Hook up on the hero | Range | Interval (s, in the asset) | Damage per hit | Assets / notes |
|---|---|---|---|---|---|
| Rapid Needle | `ComposedBasicAttackBehaviour` → `CA_RapidNeedle_Sec1` | 11 (speed 24) | 0.22 | 60 | `Del_RapidNeedle_Sec1`, `Fx_RapidNeedle`. GDD: high attack speed |
| Flak Shot | `ComposedBasicAttackBehaviour` → `CA_FlakShot_Sec1` | 10 (speed 16) | 1.0 | 240 + 30% splash (radius 2) | `Del_FlakShot_Sec1` (pierceCount 1, explosionDamageMultiplier 0.3, explodeAtMaxRange off), `PF_FlakShot` (registered network prefab, placeholder: orange-tinted needle sprite) |
| Cleave Sweep | `ComposedBasicAttackBehaviour` → `CA_CleaveSweep_Sec1` | 2.6, 180° | 0.8 | 160, knockback 3 | `Del_CleaveSweep_Sec1` (Arc), `Fx_CleaveSweep` |
| Recycler Claws | `ComposedBasicAttackBehaviour` → `CA_RecyclerClaws_Sec1` | 2.0, 60° | 0.3 | 70 | `Del_RecyclerClaws_Sec1` (Arc), `Fx_RecyclerClaws`. GDD: fairly high attack speed |
| Trinity Brawler | `ComboBasicAttackBehaviour` → `Combo_TrinityBrawler_Sec1` | arcs 2.4 (135°, offset ±22.5°), punch 4.0 × 1.2 | 0.5 per hit (combo 1.5 s) | 100 / 100 / 280 | 3rd hit: `Fx_TrinityBrawler_PunchStun` (Stun 1 s; Stage Bosses take +50 damage instead). Combo resets after 1.2 s idle |
| Duelist's Advance | `ComboBasicAttackBehaviour` → `Combo_DuelistsAdvance_Sec1` | thrust line 3.2 × 1.0 (with +1.5 micro-dash), bash arc 2.4 / 160° (with −1.0 backstep) | 0.55 | 150 | Lunges are owner-side moves sent by the server (one RTT late on clients) |

Flak note: the explosion triggers on the first enemy hit and on walls; it does not trigger when the shell simply reaches max range (`explodeAtMaxRange` off).

## Ironworks Stage 2/3 (dormant in the MVP's Stage 1)

Read from `SectionManager.CurrentSection`; the beam inherits the same upgrades. All values are provisional.

| Stage | Main target | Splash | Where |
|---|---|---|---|
| 2 | Stun 0.8 s (Stage Bosses take bonus damage instead) | as Stage 1 | `Fx_Ironworks_Stage2Stun`, `Effect_Ironworks_SlamStun` |
| 3 | Crush: Stun 0.8 s, then Slow to 60% speed for 1.5 s | radius 1.8, damage x1.5, Slow to 70% speed for 1.5 s | `Fx_Ironworks_Stage3Crush`, `Fx_Ironworks_Stage3SplashSlow`, `IronworksBasicAttack.stage3SplashRadius/stage3SplashDamageMultiplier` (prefab) |

## Shared Primary Attack rules in code
- **Primary Attack Stuns vs bosses:** `PrimaryAttackStunEffectSO` — Stage Bosses take bonus damage instead of the Stun. Elite diminishing returns: **not implemented yet**.
- **Stage upgrades:** every archetype has a `_Sec1` asset; Stage 2/3 upgrades are added later as `_Sec2/_Sec3` assets in the behaviour's Section slots (null = falls back to the previous Section).
