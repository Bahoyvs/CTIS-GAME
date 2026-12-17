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
