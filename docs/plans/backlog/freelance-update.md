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
