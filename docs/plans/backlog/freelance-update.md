# Freelance — the first update's ten

**Status:** later · space shaping · updated 2026-11-30 — after launch: bake `90_11`–`90_20`, write
their cards, and append them to chapter `90`. No code and no layout change.

**Bakes:** off the editor — U2 ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor),
`docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [launch](../in-progress/freelance-launch.md) ·
[release](../../design/release.md)

## Goal

The same freelance system grows from ten to twenty contracts in the first update. A save that played
the first ten keeps its stars.

## Decisions

- **The two dark slots ship here (moved from launch, 2026-11-30):** `90_13` (two-ship Curve fleet)
  and `90_17` (single), apart and not in a row. Each gets `HasSun = false` and one extra planet; the
  sun fields stay at their defaults with `SunRule.Any`, as the old dark `90_04` / `90_09` rows had.
  They ship in the same update as the story's dark jobs ([dark systems](dark-systems.md) U1–U2), so
  the sold star is one beat. Their cargo lines say the star was sold (reuse the dark lines written
  for `90_04` / `90_09`).
- A player who finished the story before the update will not replay 02_05 / 03_02, so the card line
  carries the joke for them.
- **Broken bodies in freelance (2026-12-01).** None of the launch ten use chapter 3's anchors or
  repulsors. Convert two or three of this update's rows to body briefs: they are new puzzles from
  mechanics the player already knows, for bake time only. What bakes, from chapter 3
  ([broken bodies](../../solutions/bake/broken-bodies.md)): single-ship anchors on the chord bake
  easily; a repulsor needs **one zone** (`PushesNeedOneZone`) and is field-sensitive, so scan more
  seeds; a body fleet bakes only through the body-aware anchor choice and costs ~150 s CPU a seed.
  Start with the singles (`90_11` takes a repulsor as a Clear, like 03_03; `90_12` an anchor), and
  keep the dark `90_13` / `90_17` sunless rather than adding bodies to them.

## Units

### U1 — the cards

- Ten client and cargo pairs, `level_90_11`…`_20` `_init_client` / `_init_cargo`, in the release's
  voice. Write them on the remote sheet first, then pull. Author no intro, manual, complete or fail
  keys.
- Extend `PuzzleFreelanceKeyTests` to the twenty.
- Exit: the key test is green after a pull.

### U2 — bake and list the ten (off the editor)

- The same scan and three commits as [launch](../in-progress/freelance-launch.md) U2. The rows are
  already in `PuzzleFreelanceContracts` (the hard half; `90_15`–`90_20` are three-ship fleets, so scan
  them first).
- Exit: `Chapters/90.asset` lists twenty in play order. `ShippedJobs_MeetTheContract` and
  `PuzzleJobChapterTests` are green.

### U3 — headset pass

- Play each new slot and rebake the ones that are not fun or fair.
- Check that a save with the launch ten solved keeps its stars, and that the pulse moves to `90_11`.
