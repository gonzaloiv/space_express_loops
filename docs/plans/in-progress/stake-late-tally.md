# Stake — the late tally on the map

**Status:** now · presentation · updated 2026-12-01 — a budget fail is remembered: each job counts its
late deliveries in the save, and the map's chapter line reads `JOBS 5/7 · STARS 9/15 · LATE 12`.

**Related:** [plans board](../README.md) · [stake pass](stake-pass.md) · [core loop](../../design/core-loop.md) §3 · [progression](../../design/systems/progression.md)

## Goal

Failing stays free — the retry is unchanged and nothing is taken away — but the firm keeps the record.
The map's chapter tally shows how many deliveries ran late, so a fail has weight without a penalty.

## Decisions

- **Only a budget fail counts** (`SpaceShapingSession.IsFailed`: over budget and not all arrived — the
  path to `PuzzleRunResult.Solved == false`). A reset, an exit or a crash mid-try is not late.
- **Record, then save, on every fail.** `OpenNext` returns before saving on the last job, an
  already-solved next job, or a replay (`nextIndex <= CurrentIndex`); the fail records first and saves
  on its own change even when no job opened.
- **Only before the first solve (2026-12-01).** `LateDeliveryCookies.Record` skips a job that already
  has its complete cookie: replaying a solved job for more stars is free, so its fails stay off the
  ledger. The fail saves only when the count or the opened job changed.
- **One number per chapter, not per node.** The nodes stay clean (stars only); a per-node count would
  read as a grade and punish replays for 3★.
- **"LATE", not "FAILS":** the firm's ledger, not the game judging the player.
- **Always shown**, `LATE 0` included: the column is part of the ledger from the first map.
- Stored per job as a cookie (`job_late_<id>`, the count in its metadata), so story and freelance jobs
  both count and the chapter sum is the map's job.
- The ending line that reads the total is not here: it belongs to the
  [script pass](../in-progress/script-pass.md).
- [The free retry](../../design/core-loop.md) is unchanged: a fail still opens the next job and
  restarts this one.

## Where it plugs in

- The fail reaches `PuzzleCompleteState.Enter` with `PuzzleRunResult.Solved == false` (from
  `PuzzleEditionState.OnFailed` → `SpaceShapingController.FinishRun`). `OpenNext` returns `None` before
  saving on the last job, an already-solved next job, or a replay (`nextIndex <= CurrentIndex`), so the
  fail must record and set `pendingSave` on the record's change, independent of `open.Changed`.
- Map data flows `RunProgressCookies.Build` / `MapRunCookies.BuildMap` → `RunProgress.FromTallies` →
  `RunJobs.FromLevels` → `JobEntry` → `PuzzleMap` → `MapChapterTitles.Tally`. Both builders must read
  the late counts, or the post-story map drops them.
- `RunProgressCookies` is 187 lines: put the cookie in a focused `LateDeliveryCookies` (Persistence)
  — `Record`, `Count`, and `Read(playerData, levels, late)` filling a parallel array like
  `MapRunCookies.ReadSolves` — not in it. Cookie API as `SeeCoverage` uses it (`GetOrCreateCookie`,
  `metadata`, `SetMetadata`). Keep its members `public`; do not copy `ReadSolves`'s `internal`
  (no cross-type internal calls).
- Five params stay the limit. Keep `FromSolved` unchanged (the 19 test/builder call sites do not move)
  and add `FromTallies(count, currentIndex, solvedFlags, RunTallies tallies, highestOpened = -1)`.
  `RunTallies` bundles the star and late arrays (one copy helper) and replaces the private ctor's
  `int[] stars` so it stays at five. `JobEntry` takes a `JobTally` (stars, late, noGrade) as one
  argument, forwarding `Stars`/`NoGrade` so callers do not change.

## Units

### U1 — record and read the count

- `LateDeliveryCookies.Record` runs first in `PuzzleCompleteState`; the fail then opens and saves,
  setting `pendingSave` whenever the count changed — never only when `open.Changed`.
- `RunProgress.Late(index)`, `JobEntry.Late`, `PuzzleMap.LateIn(chapter)` (a sum like `StarsIn`).
- Tests (`RunProgressCookiesTests`, `PuzzleMapTests`): a record increments and survives a rebuild,
  a builder carries it, `LateIn` sums only the chapter's jobs. Add a post-story case in `MapRunTests`
  proving `BuildMap`'s combined array keeps the count.
- Exit: `DigitalLove.Game.SpaceShaping.Tests.EditMode` and the Persistence / PuzzleSelection suites
  green.

### U2 — the chapter line

- `map_chapter_tally` gains `· LATE {4}` (Global_en); `MapChapterTitles.Tally` passes `LateIn`.
- Mirror the key to the line sheet before the next sync (board §Open tails, the sheet mirror).
- Exit: a formatted-string test passes (five args, `Global_en`), and a seeded `job_late_<id>` cookie
  shows the count on the map; confirm on the headset.
