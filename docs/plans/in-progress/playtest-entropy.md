# Playtest — entropy you cannot miss

**Status:** now · presentation · updated 2026-12-28 — the pinch shows its cost live, below zero
included, and the whole room carries the warning. Built; the headset pass remains.

**Related:** [plans board](../README.md) · [core loop](../../design/core-loop.md) §3 · after
[the pinch](playtest-pinch.md) · idea: [when the Wrap runs out](../../ideas/entropy-out.md)

## Goal

A first-time player sees what an edit will cost, and that it is too much, before letting go.

## Decision — what happens at zero (agreed 2026-12-28)

**Keep the rule, show it live.** While the hands hold, nothing is spent: the bar may go below zero, and
bringing the hands back refunds all of it. Letting go below zero is the **last launch**: it solves if
the ship arrives, otherwise the job fails and restarts, as today. Starting a pinch once committed
spend has reached the budget stays refused as it is (`SpaceShapingController.TrackGesture`,
`ZoneRefusal.OutOfEntropy`) — the last launch is the pinch already held.

| Option | Why not |
|---|---|
| Refuse a release below zero, free | A player with a sliver of budget left can neither solve nor fail |
| Stop the cube at zero | Hides the line the player was looking for, and feels like broken tracking |
| Give the last edit back | Probing becomes free and the fail unreachable (core loop §3) |
| Reset when the job is no longer solvable | Needs a solution search after each edit: the bake takes about 1 s of desktop CPU for one ship, 43 s for two, 132 s for three. It would also tell the player the answer is gone |

## Units

### U1 — below zero on the post

- `EntropyBar` (`Views/Shared/EntropyBar.cs`) clamps the pending cost to what remains and keeps only an
  `Overflow` flag. Add the overshoot to `EntropyPost` (`Domain/Puzzle/EntropyPost.cs`) as a fraction of
  the budget, computed in `EntropyBar.From` from the unclamped `EntropySpent + EntropyPending` before
  the clamps (so a release past zero keeps the danger during the flight, and hands returning shrink it
  to zero). It must be zero when the job is `NoFail` (see U2), and so must `Overflow`, the danger
  colour and the over-budget label: job 1 has a budget (`1.548`) but its bar is informational.
- Draw it as a danger segment **below the post's foot**, on a new `LineRenderer` child under
  `FieldMeter` in `Puzzle.prefab`, wired to a new serialized field on `FieldEdgeMeterView` and laid
  from the foot downward; keep it short (at most 0.15 of the post: the first
  try, up to a full post height, was far too long), hide it at zero. It shrinks back
  as the hands return. **To confirm** on the headset: the segment stays in the seated view, clear of
  the labels and the room floor.
- Make the post, notches and stars thicker and larger; start at 1.5× (`Puzzle.prefab`: Post and Notch
  `widthMultiplier` 0.004 / 0.0018 m and Post Stars scale 0.0006; `FieldEdgeMeterView` `notchLength`
  0.012 and `starSide` 0.022). Line widths are world metres and ignore the scene root's 0.75 scale.
- Exit: `EntropyPostTests` (fast suite `Tests/EditMode`) cover under, at and past zero, the return to
  zero, and `NoFail` staying at zero.

### U2 — the room is the meter

- `PassthroughEntropyView` reads only committed spend (`EntropyBar.Remaining`) and starts strain at half
  the budget (`stressStartRemaining`, 0.5 in code and `Puzzle.prefab`). Remove `stressStartRemaining`
  from the view and the prefab; drive the room from a plain strain curve that starts at the first spend
  and includes the pinch in flight (`EntropySpent + EntropyPending`), so the room drains and recovers
  with the hands. Put the curve in the Domain assembly (`Domain/Puzzle/`, e.g. `EntropyStrain`) so the
  fast suite can test it. It needs the unclamped spend + pending (`PuzzleReadout.Strain` clamps at 1
  and ignores `NoFail`); leave the field's `Strain` as it is.
- **Job 1 is exempt from the fail**, so it gets no strain and no danger. The readout has no such flag
  today: add `NoFail` to `PuzzleReadout` (from a new `SpaceShapingSession.NoFail` property, and include
  it in `Equals` and `GetHashCode`). Note job 2 is `NoGrade` but not `NoFail`, so it still strains and
  fails.
- Much stronger: near zero the room is almost grey and clearly darker (raise `maxSaturationDrop` toward
  1 and add a brightness drop). Below zero it takes the danger tint. The field keeps its own colours
  (`SpaceShapingView.ShowReadout`'s `readout.Strain` path is untouched). **To confirm:** the scene's
  `OVRPassthroughLayer` is in `ColorAdjustment` mode (`Game.unity:11768`, `colorMapEditorType: 4`),
  which only does brightness/contrast/saturation and cannot tint hue; a tint needs switching the
  layer's colour map (e.g. `SetColorMap` or a grayscale-to-colour gradient). Save the baseline
  `colorMapEditorType` on enable and restore it, with the other baselines, in `OnDisable`.
- **Built:** the tint is the layer's own colour scale (`colorScale`), so the colour map stays in
  `ColorAdjustment`; both are restored on disable. The curve is `EntropyStrain`.
- Ease every change; no flicker or strobing across the whole view. The old flash on losing a star band
  is gone for that reason: the drain already moves with the spend.
- Start a job neutral. On enable the view seeds `stress` from `view.Readout`, which is still the
  previous job's or failed retry's readout because `SpaceShapingView.Hide()` does not clear it, so the
  room would open strained and fade out over `easeSecs`. Clear or reset the readout when the field
  hides (or start the view at rest instead of seeding from it).
- Exit: the strain curve has tests in the fast suite (job 1 / `NoFail`, pending, past zero, return);
  the fast suite is green.

### U3 — docs

- Update core loop §3 ("The bar is the meter") with the below-zero segment and the room; fix the same
  "in-field bar" wording in [the cube](../../design/systems/cube.md) §Feedback and §Tuning.

## Manual check (headset)

1. Pinch slowly on 01_03: the bar and the room drain together.
2. Bring the hands back without letting go: both recover fully.
3. Pull past zero: the segment below the post and the danger tint are obvious without looking for them.
4. Let go past zero on a miss: the ship flies, then the job fails and restarts.
5. Let go past zero on a line that arrives: the job is solved.
6. Job 1: the room has no strain or danger tint, the post has no danger segment or over-budget label,
   and the pinch never fails.
7. Leave a job while strained: the room returns to normal on the map.
8. Retry after a failed job: the room starts neutral, with no carried-over strain.
9. Comfort: the darkest room still feels safe to sit in. Lower the strength if not.
10. Ask someone new what the room is telling them, without a hint.
