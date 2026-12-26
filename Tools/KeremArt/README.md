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
  says whether one has pre-drawn `angles`, `variants` or is `tiled`
- `python Tools/KeremArt/kerem_fx_preview.py cast-flick <out.gif>`: a hand effect on Kerem, real speed then slowed
- `python Tools/KeremArt/kerem_sheet.py primary|passive|skill1|skill2 <out.gif>`: every effect of an ability side by side
- Unity menu **CBuilding/Heroes/Apply Kerem VFX**: builds the prefabs, his bolt and orb (`PF_Kerem_Shard`,
  `PF_Kerem_Orb`, also registered as network prefabs) and wires everything on `Hero_Kerem` (add new effects to `KeremVfxBuilder.Effects`)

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
| K23 | `arcane-orb` over `arcane-wake` (16 angles) | `PF_Kerem_Orb`; one drawing, exported in two parts because only the wake has a direction |
| K24 | `arcane-micro`, 3 seeds | `AbilityProjectileVfx` on the orb: a random seed per pierced enemy, 0.07 s late, when the visible orb gets there |
| K25 | `arcane-collapse` | `AbilityProjectileVfx`, at max range or on a wall |

## Skill 2: Convergence

`KeremConvergeVfx`: the server sends one message per cast (where, which enemies, where each lands), and every client plays
the sequence with the skill's own `pullDuration` and `pushDuration`. K26-K29 have no sheets: he can aim anywhere, so
`KeremGroundFx` draws them at the real angle, line length and distance to the wall. It is a port of `fx/converge-*.js`:
change the drawing there first, then in the port.

| | Effect | When |
|---|---|---|
| K26 | `converge-preview` | only his own player: a charge is ready and somebody is within pull range |
| K27 | `converge-pull`, `pull-streak` (16 angles) | the pull closes as the enemies arrive; a streak on each one until it lands. With nobody in range only this and the thread play |
| K28 | `converge-line` | 0.1 s before the push |
| K29 | `converge-push` | the push; the wave runs 3/4 of `pushDistance` past the line and stops at a wall |
| K30 | `converge-land`, `converge-wall` | where each enemy lands; at most 3 wall bursts per cast, spread along the wall |
