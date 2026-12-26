# Kerem art

Kerem: male enchanter, Gladiator hero. Unity isometric horde game, 4 players. Use the `pixelfx` skill
(checkout at `../../pixelfx`) for every effect. The owner describes each ability; draw and wire the whole
batch, sending GIFs along the way.

## Sprite specs

| | |
|---|---|
| Height **H** | 63 px (hair tip to soles), in a 64x64 cell |
| Pixel density | 64 px = 1 world unit; 1 effect pixel = 1 sprite pixel |
| Outline | 1 px near-black `#0B0A10` round the silhouette and between parts; flat 2-3 step ramps, no dithering or AA |
| Light | from above, slightly top-left (the W facing is a mirror of E) |
| Facings | sheet `_0` S, `_1` E, `_2` N, `_3` W; diagonals use E / W |

All effect sizes are multiples of H. pixelfx's stock actor is 24x38, so rescale by about 1.66.

## VFX rules

- Palette dark to bright: `#071B2E #0B3F5C #0E6E8C #14A7B5 #36D8D0 #8FF5E6 #EFFFFC`. Violet shadow `#241F52`
  for orb cores only. Stay cyan-leaning, never pure green.
- Signature shapes: orbs with a dark core and thin bright rim; sharp triangular shards; a 4-segment diamond sigil;
  thin counter-rotating rings with small gaps (mood reference: Syndra from LoL, original art only).
- Light in 3 reads: white-cyan hot point, saturated aquamarine body, deep teal edge. Light buffer for a tight
  halo, never a wide fog.
- Crisp: clean silhouettes, solid ramp bands. Dither only on the last frames of a fade. No soft blur, noise clouds
  or stray single pixels.
- Smooth: 30 fps, anticipation before big hits, ease-out on bursts, particles shrink before vanishing. Loops
  seamless, one-shots end empty.
- Isometric: everything on the floor is a 2:1 ellipse or diamond. Directional effects face right.
- Enemies and their telegraphs must stay readable through the effects.

## Scripts

- `python Tools/KeremArt/kerem_export.py`: sheet + `.meta` into `Assets/_Project/Art/Sprites/Hero/Kerem/`
- `python Tools/KeremArt/kerem_preview.py <out_dir>`: contact sheet and turnaround GIF
- Unity menu **CBuilding/Heroes/Apply Kerem Sprite**: puts the sheet on `Hero_Kerem.prefab`
- `python Tools/KeremArt/kerem_fx.py <effect> [...] | all`: renders `fx/<effect>.js` in the pixelfx checkout, checks it and
  writes the sheet + `.meta` into `Assets/_Project/Art/Sprites/VFX/Kerem/<group>/`. New effects go in `EFFECTS`, which also
  says whether one has pre-drawn `angles`, `variants`, is `tiled`, or `packed` (each frame cut to its pixels, for the big ones)
- `python Tools/KeremArt/kerem_fx_preview.py cast-flick <out.gif>`: a hand effect on Kerem, real speed then slowed
- `python Tools/KeremArt/kerem_sheet.py primary|passive|skill1|skill2|ultimate <out.gif>`: every effect of an ability side by side
- Unity menu **CBuilding/Heroes/Apply Kerem VFX**: builds the prefabs, his bolt and orb (`PF_Kerem_Shard`,
  `PF_Kerem_Orb`), the burning zones (`PF_Kerem_Burn_*`), all registered as network prefabs, and wires everything on `Hero_Kerem` (add new effects to `KeremVfxBuilder.Effects`)

## Primary: Show Your Weakness

| | Effect | Where it is played |
|---|---|---|
| K01 | `cast-flick` | `KeremVfx`, once per volley |
| K02 | `shard-bolt`, 16 angles | `PF_Kerem_Shard`; `KeremShardVisual` makes it leave his hand |
| K03, K04 | `shard-pierce`, `shard-shatter` | `AbilityProjectileVfx` on the bolt: pierce if it goes on, shatter where it ends |
| K05 | `sigil`, `sigil-full`, `sigil-tick`, `sigil-complete` | `KeremSigilVfx`, from the replicated mark stacks |
| K06 | `seize-charge` | `KeremVfx`; starts 0.08 s into a press so taps don't show it, ends when the hold begins |
| K07 | `seize-area` | `KeremSeizeArea`, drawn at runtime at the attack's `grabRadius`; only its own player sees it |
| K08, K09 | `tether`, `seize-grip`, `seize-drag` | `KeremSeizeVfx`, from the replicated `GrabbedIds`; sized to the enemy's body |
| K10, K11 | `seize-slam`, `seize-break` | `KeremSeizeVfx`, from `OnSeizeEnded` (released / broke free) |

## Passive: Chain Malfunction

All in `KeremPassiveVfx`, from `KeremPassiveController`'s replicated `SpiritStates` and its two events.

| | Effect | When |
|---|---|---|
| K16 | `malfunction-burst`, 3 seeds | an enemy he killed explodes (`OnMalfunction`); a chain goes off 0.04 s apart; sized to the body |
| K17 | `recharge-tick` | a kill shortened a running cooldown (`OnRecharged`); only its own player sees it, one at a time |
| K18 | `spirit-birth`, `spirit-fade` | a spirit appears in / leaves `SpiritStates`; birth ends where `spirit-idle` starts |
| K19 | `spirit-idle` | waiting beside its enemy, fanned out when several share one |
| K20 | `spirit-dash` (16 angles), `spirit-hit` | `Jumps` went up. The damage is dealt when the jump starts, the hit is drawn when it lands |
| K21 | `spirit-renew` | `Renewals` went up; it waits for the ring before jumping on |

## Skill 1: Arcane

| | Effect | Where it is played |
|---|---|---|
| K22 | `arcane-cast`, 16 angles | `KeremVfx.PlayArcaneCast`, called by the orb when it spawns. It fires on frame 3, so `KeremShardVisual` keeps the orb hidden for 0.1 s and then lets it leave his hand |
| K23 | `arcane-orb` (16 angles), `arcane-smoke` (5 seeds, big to small) | `PF_Kerem_Orb`: a stretched comet. The smoke stays in the world: `KeremStamps` scatters a puff every 0.17 units |
| K24 | `arcane-micro`, 3 seeds | `AbilityProjectileVfx` on the orb: three per pierced enemy, 0.12 s apart, starting from a random seed, 0.07 s late, when the visible orb gets there |
| K25 | `arcane-collapse` | `AbilityProjectileVfx`, at max range or on a wall |

## Skill 2: Convergence

`KeremConvergeVfx`: the server sends one message per cast (where, which enemies, where each lands), and every client plays
the sequence with the skill's own `pullDuration` and `pushDuration`. K26-K29 and the sweep have no sheets: he can aim anywhere, so
`KeremGroundFx` draws them at the real angle, line length and distance to the wall. It is a port of `fx/converge-*.js`:
change the drawing there first, then in the port.

| | Effect | When |
|---|---|---|
| K26 | `converge-preview` | only his own player: a charge is ready and somebody is within pull range |
| K27 | `converge-pull`, `pull-streak` (16 angles) | the pull closes as the enemies arrive; a streak on each one until it lands. With nobody in range only this and the thread play |
| | `converge-sweep` | with the pull: arcs round him at the real `pullRadius`, open towards the aim, streams racing along them to the front |
| K28 | `converge-line` | 0.1 s before the push |
| K29 | `converge-push` | the push; the wave runs 3/4 of `pushDistance` past the line and stops at a wall |
| K30 | `converge-land`, `converge-wall` | where each enemy lands; at most 3 wall bursts per cast, spread along the wall |

## Ultimate: Singularity

`KeremUltimateController` tells every client about the leap, the wind-up and the explosion; the mode and the bar are replicated.
`KeremUltimateVfx` plays it all, except where noted.

| | Effect | When |
|---|---|---|
| K31 | `sing-target` | at the destination, from take-off until he lands (the skill has no aiming state) |
| K32 | `sing-takeoff` | where he takes off; his sprite hops in an arc, cosmetic only |
| K33 | `sing-pyre`, `sing-pyre-out` | `KeremBurnZone` on `PF_Kerem_Burn_Pyre`, with a ring of K39 patches out to the zone's real radius |
| K34 | `sing-streak` | `KeremGroundFx`: follows his real progress along the leap, so it stops where he is stopped |
| K35 | `ignite` | `KeremIgniteVfx`, on every enemy with the replicated burn status; sized to the body |
| K36 | `sing-impact` (ground, front), `sing-shock` | he lands; the shock ring runs out to the landing push's real radius |
| K37 | `sing-ascend` | 0.2 s after the landing; its burst hands over to the aura |
| K38 | `sing-aura` (back, front) | the whole mode, while he is alive |
| K39 | `burn-trace-thin`, `-medium`, `-patch` | `KeremStamps`, in the mode: thin under bolts, medium under the orb, Convergence's thread and the leap, a patch under passive explosions and on `PF_Kerem_Burn_Trace`. Only the pyre, the leap and the traces where he hits somebody really burn |
| K40 | `sing-overlay` on bolt and orb (16 angles) | `KeremShardVisual`, while he is in the mode |
| K41 | `sing-ready`, `sing-ready-glint` | the bar is full; only his own player sees it |
| K42 | `sing-gather` (ground, front) | the second press: `explosionWindup` (0.35 s) in the ultimate's data; 0 = explode at once |
| K43 | `sing-nova` (ground, front), `sing-shock` | the explosion, with the ring out to its real radius |
| K44 | `sing-end` | the mode ends |

The leap passes over enemies and teammates (`excludeLayers` on his CharacterController while he is in the air); only the
level stops it. Only real hits leave a burning trace: not burn ticks (`DamageFlags.DoT`), not the fire on the ground
(`AbilityZone.IsPulsing`), or the fire would keep lighting itself.

## Icons and HUD

Icons are 72 px, one pixel to a HUD pixel at 1080p; the passive's is 50 px because the HUD shows it at 0.7. All are drawn by
`fx/icon.js` on the plate in `fx/_icon.js` (cut corners; gold rim only for the ultimate). Sheets go to
`Art/Sprites/UI/Icons/Kerem` and `Art/Sprites/UI/Kerem`. **Apply Kerem VFX** sets them on the ability assets, `HeroStats_Kerem`
and `KeremHud`, the component on `Hero_Kerem` that adds his own parts to the shared ability bar.

| | Art | Where |
|---|---|---|
| I01, I02 | `icon-primary`, `icon-seize` | the first circle (he has no right-click skill); Seize while a fully marked enemy is in reach or held |
| I03 | `icon-passive` | left of the bar; flashes on a kill |
| I04, I05 | `icon-arcane`, `icon-converge` | their circles; dark only when a press would do nothing (no charge, or Arcane's pause between casts) |
| I06, I07 | `icon-ult`, `icon-nova` | the ultimate's circle; the second one in Ultimate Mode, uncovered as the bar fills |
| U01 | `ui-charge-orb`, `ui-charge-diamond` | under Arcane (6) and Convergence (3), at 2x. Frames: 0 empty, 1-8 filling, 9 full, 10-17 gained |
| U02 | `ui-sing-bar-frame`, `-fill`, `-tip`, `-full` | above the bar during Ultimate Mode, at 3x |
| U03 | `cursor-aim`, `cursor-claw` | the system cursor, 32x32; the claw snaps shut while he holds somebody |
