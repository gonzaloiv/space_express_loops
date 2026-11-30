# Freelance — the launch ten

**Status:** now · space shaping · updated 2026-11-30 — U1 in: the 21 keys are on the remote sheet and
`PuzzleFreelanceKeyTests` is green. U2 bakes the ten and wires chapter `90`; U3 plays them on the
headset. The rows, chapter, exit and card keys are in ([jobs](freelance-jobs.md)), and so is the track
([track](freelance-track.md)).

**Bakes:** off the editor — U2 (a seed scan and a bake per slot, ~2 attempts each)
([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor), `docs/tools/bake.ps1`).

**Related:** [plans board](../README.md) · [jobs](freelance-jobs.md) · [track](freelance-track.md) ·
[first update](../backlog/freelance-update.md) · [release](../../design/release.md)

## Goal

Ten freelance contracts that play well, open on the map after the story's ending, ready for the
6 Dec build.

## Decisions (carried from the jobs plan)

- **Three commits per slot** ([AGENTS](../../../AGENTS.md#bakes-run-off-the-editor)):
  1. On `our-space`, pin the passing `Seed` (`Attempts = 1`, still `Pending`) and merge it into `bake`.
  2. On `bake`, bake and commit the job asset, the answer and their `.meta` files, then merge back.
  3. On `our-space`, in one commit, clear `Pending` and list the slot in `Chapters/90.asset` in play
     order.

  The contract file is edited only on `our-space`, and a bake commit never carries `Chapters/90.asset`.
- **Fleets first.** `90_06`–`90_10` are two-ship slots and the slow scans; start them first. The two
  dark slots (no sun) are `90_04` (one ship) and `90_09` (a fleet).
- **Wire the chapter with its first slot.** An empty chapter `90` must never reach the map, so it joins
  `postStoryChapters` (`Chapters/LevelSelector.asset`) in the same commit that lists the first baked
  slot.

## Units

### U1 — the sheet keys (done 2026-11-30)

- The 21 keys are on the remote Levels sheet; a pull preserves them. `PuzzleFreelanceKeyTests` is green,
  including the absent-key assertions.

### U2 — scan, pin, bake and list the ten (off the editor)

- Per slot: `bake.ps1 -Job 90_xx -Mode scan -Seeds 200`, then the three commits above
  (`-Mode bake` on `bake`).
- Exit:
  - `Chapters/90.asset` lists the ten in play order on `our-space`.
  - `Chapters/LevelSelector.asset` has `Chapters/90.asset` in `postStoryChapters`.
  - `ShippedJobs_MeetTheContract` and `PuzzleJobChapterTests` are green after each enable commit.
  - The fast and Persistence suites stay green.

### U3 — play and tune on the headset

- Play each slot. If one is not fun or fair, change its seed or field and bake the same slot again
  (~2 attempts a slot) with the same three commits.
- Then the manual check below and the timing pass. The build and upload follow the release plan.
- Exit: the manual check passes and five contracts are timed.

## Manual check (headset)

1. Before the ending, there is no fourth system and no freelance stars, and coverage reads the story's
   count.
2. Solve the story's last job: the ending plays once, and the map does not jump or flash when it
   returns.
3. On the next map, the freelance system appears with all ten open, and the pulse is on `90_01`.
4. No Jim line or card on entry. The map card shows `JOB 90-xx`, client and cargo, and no manual rule.
5. Enter a contract and use the Exit gesture: it returns to the map without a star.
6. Solving a contract returns to the map and stamps stars. The tally survives a restart.
7. A failed contract restarts in place, still offers Exit, and no clip delays the return.
8. Coverage and the wire stay story-only after a freelance solve.
9. All ten slots breathe as open while only `90_01` pulses; it reads as ten open contracts.
10. Time five contracts: about 1.5 min each.
