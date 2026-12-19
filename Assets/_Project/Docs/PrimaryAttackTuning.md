# Primary Attack Tuning (MVP)

_2026-12-19. Provisional values for the GDD's TBD Primary Attack ranges and attack speeds (`08-mvp-scope.md`: "TBD values: filled with provisional values in a single tuning table, kept in data"). Change them after playtests, here and in the data assets listed in the "Where" column._

## Damage scale
Damage values are **10× the earlier placeholders**: enemy HP sits around 500–2800 (most regulars ~900–1600), so 10–45 damage per hit made a single hero need ~60 hits per regular. At 10×, one hero kills a ~1000 HP regular in roughly 3–6 s with their Primary Attack alone (3–4 players share the horde; with 3 players enemies have 80% HP).

> Skill / Ultimate damage has **not** been scaled yet; it still uses the old scale.

## MVP Wave 1 (base forms only, no Stage upgrades)

| Hero | Primary Attack | Range | Interval (s) | Attacks/s | Damage per hit | Single-target DPS | Where |
|---|---|---|---|---|---|---|---|
| Bahadır | Pierce Bolt | 13 (speed 26) | 0.55 | 1.8 | 140 | ~255 | `HeroStats_Bahadır.AttackCooldown`, `Del_PierceBolt_Sec1` (maxRange/speed/pierceCount 3), `Fx_PierceBolt.damage` |
| Ironworks | Impact Slam | 3.1 (spot 1.8 ahead, radius 1.3) | 1.2 | 0.8 | 400 hit / 160 splash (40%) | ~335 | `HeroStats_Ironworks.AttackCooldown`, `IronworksBasicAttack.slamReach/slamRadius` (prefab), `Fx_Ironworks_SlamHit/SlamSplash` |
| Ironworks | Passive beam (deployment active) | Line delivery | 1.2 | 0.8 | 300 | ~250 | `Fx_Ironworks_BeamDamage` |
| Gobluna | Bounce Orb | 10 (speed 12) | 0.9 | 1.1 | 180, splash radius 1.2 per hit | ~200 | `HeroStats_Gobluna.AttackCooldown`, `Del_BounceOrb_Sec1` (maxBounces 2, bounceRadius 3.5, splashRadius 1.2), `Fx_BounceOrb_Damage` |
| Kerem | Show Your Weakness (unique) | 12 (speed 22) | 0.45 | 2.2 | 80 per needle (3 needles, pierce 2) | ~180 per needle, up to ~530 if all 3 land | `HeroStats_Kerem.AttackCooldown`, `Del_Kerem_Primary`, `Fx_Kerem_PrimaryDamage` |
| Kerem | Seize slam (hold) | — | — | — | 150 | — | `KeremBasicAttackController.slamDamage` (prefab) |

`HeroStatsData.AttackCooldown` is the real attack interval (CooldownManager reads it every trigger). `HeroStatsData.AttackRange` is **not read by code**; it mirrors the effective range above for reference only.

## Other archetypes (Stage 1 base form; no MVP hero uses them yet)

All assets live in `Data/BasicAttacks/<Archetype>/`. The interval is not in the archetype assets: it is the hero's `HeroStatsData.AttackCooldown`, so set it on each hero that gets the archetype.

| Archetype | Hook up on the hero | Range | Interval to set (s) | Damage per hit | Assets / notes |
|---|---|---|---|---|---|
| Rapid Needle | `ComposedBasicAttackBehaviour` → `CA_RapidNeedle_Sec1` | 11 (speed 24) | 0.22 | 60 | `Del_RapidNeedle_Sec1`, `Fx_RapidNeedle`. GDD: high attack speed |
| Flak Shot | `ComposedBasicAttackBehaviour` → `CA_FlakShot_Sec1` | 10 (speed 16) | 1.0 | 240 + 30% splash (radius 2) | `Del_FlakShot_Sec1` (pierceCount 1, explosionDamageMultiplier 0.3, explodeAtMaxRange off), `PF_FlakShot` (registered network prefab, placeholder: orange-tinted needle sprite) |
| Cleave Sweep | `ComposedBasicAttackBehaviour` → `CA_CleaveSweep_Sec1` | 2.6, 180° | 0.8 | 160, knockback 3 | `Del_CleaveSweep_Sec1` (Arc), `Fx_CleaveSweep` |
| Recycler Claws | `ComposedBasicAttackBehaviour` → `CA_RecyclerClaws_Sec1` | 2.0, 60° | 0.3 | 70 | `Del_RecyclerClaws_Sec1` (Arc), `Fx_RecyclerClaws`. GDD: fairly high attack speed |
| Trinity Brawler | `ComboBasicAttackBehaviour` → `Combo_TrinityBrawler_Sec1` | arcs 2.4 (135°, offset ±22.5°), punch 4.0 × 1.2 | 0.5 per hit (combo 1.5 s) | 100 / 100 / 280 | 3rd hit: `Fx_TrinityBrawler_PunchStun` (Stun 1 s; Stage Bosses take +50 damage instead). Combo resets after 1.2 s idle |
| Duelist's Advance | `ComboBasicAttackBehaviour` → `Combo_DuelistsAdvance_Sec1` | thrust line 3.2 × 1.0 (with +1.5 micro-dash), bash arc 2.4 / 160° (with −1.0 backstep) | 0.55 | 150 | Lunges are owner-side moves sent by the server (one RTT late on clients) |

Flak note: the explosion triggers on the first enemy hit and on walls; it does not trigger when the shell simply reaches max range (`explodeAtMaxRange` off).

## Shared Primary Attack rules in code
- **Primary Attack Stuns vs bosses:** `PrimaryAttackStunEffectSO` — Stage Bosses take bonus damage instead of the Stun. Elite diminishing returns: **not implemented yet**.
- **Stage upgrades:** every archetype has a `_Sec1` asset; Stage 2/3 upgrades are added later as `_Sec2/_Sec3` assets in the behaviour's Section slots (null = falls back to the previous Section).
