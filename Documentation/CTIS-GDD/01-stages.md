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
