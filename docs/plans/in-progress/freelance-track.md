# Freelance — the track

**Status:** now · flow · updated 2026-11-30 — U1–U3 in: the post-story selector, the composed map and
the focus seam; the fast suites green. Hidden until the ending; the headset checks wait for the jobs.
The map arc (chapter systems on an arc around the seat, [chapters](../../design/chapters.md)) is in; U2 builds on its layout.

**Related:** [plans board](../README.md) · [freelance board](../../solutions/flow/freelance-board.md) · [release](../../design/release.md) ·
[chapters](../../design/chapters.md#freelance-contracts-store-release)

## Goal

The map can grow one extra system after the story ends without touching the run: the ending, the
coverage count and the wire stay the story's. Content and bakes live in [freelance board](../../solutions/flow/freelance-board.md).

## Decisions

- **A post-story track, not chapter 4 of the run.** A new `LevelSelector.postStoryChapters` list with the
  same resolution as `modeChapters`: levels resolve by id, but the run's order, count, unlocks, ending
  and saved job count stay story-only (`LevelSelector.cs:10-12`, `LevelSelector.cs:73-84`). Appending
  the chapter to `chapters` would break the ending: it fires only when every level is solved
  (`RunEndingState.cs:35`, `RunProgress.cs:61`), and the seen flag compares totals, so a bigger run
  re-earns it (`RunProgressCookies.cs:110-133`).
- **The map composes it only after the ending.** The map is story levels plus post-story levels when
  `RunProgressCookies.HasSeenEnding` is true; before that there is no fourth system at all — no nodes,
  ring, title or card (`RunMap.cs:22-39`, `MapSystemOutlines.cs:45-58`, `MapChapterTitles.cs:28-53`,
  `MapSelectionReadout.cs:18-24`). The ending's own map stays story-only; the first map after it must
  **rebuild** the composed map, not adopt the ending's story-only one. The ending and the selection
  share one `PuzzleMapView` (`Game.unity` `view` and `RunEndingView.mapView` both point at it), and
  `PuzzleSelectionState.Enter` adopts a live map (`PuzzleSelectionState.cs:73-77`, `:133-140`), which
  would hide the chapter on that first return.
- **The whole chapter opens at once.** The map's post-story progress marks every job open; no
  `job_opened_*` cookies and no `unlocksAsGroup` (that flag only gates the levels panel,
  `LevelSelector.cs:35-46`; the map reads `RunProgress.IsOpened`, `RunJobs.cs:26-34`). Open jobs all
  carry `JobState.Current`, so they share the current tint; only the focus pulses
  (`MapNodeTint.cs:23-41`).
- **The focus marker is the chapter's first unsolved job**, not the highest current (`PuzzleMap.cs:43-59`),
  so the pulse does not sit on the last contract. Because every post-story job is `Current` once open,
  the map needs a focus index = first unsolved in the post-story group, not `HighestCurrentIndex`
  (which would be the last job); all solved falls back to the last solved, as today.
- **Story progress is untouched.** `RunEndingState`, `HasSeenEnding`, the sector readout and the wire
  keep the story build; only the map uses the composed one (`PuzzleSelectionState.cs:79-147`). Every
  completion still enters `RunEndingState`, which returns straight to the map after the ending.

## Units

### U1 — the selector track

- Add `postStoryChapters` to `LevelSelector`, resolved by id in **both** `GetChapter` overloads and in
  `GetLevelData`, excluded from `TotalLevelsCount`, the progression order and the levels panel. No new
  flag on `ChapterData` (`ChapterData.cs:10-13`). `GetChapter(LevelData)` is the one
  `PuzzleStartState.TryOpenChapter` dereferences (`chapter.IntroKey`, `PuzzleStartState.cs:59-63`), so a
  miss there crashes on entry. Expose a public read path for the track's levels/chapter: `RunMap` lives
  in `_Game`, the array does not.
- Tests: the total ignores a post-story chapter; `GetChapter(LevelData)`, `GetChapter(string)` and
  `GetLevelOrdinal` resolve its ids.

### U2 — the map composes it

- Build the map's levels as story + post-story when the ending is seen, and a map-only `RunProgress`
  over them: solved and stars from the level cookies, every post-story job open, current = its first
  unsolved. Keep `ReadLevels` / `RunMap.Build(levels, progress)` story-only for the ending's star total
  (`RunEndingView.cs:82`); add a separate composed read. Leave `RunProgressCookies.Build` (the run)
  story-only.
- Make the composer a pure function (selector + player data → levels/progress) so the suite tests it
  without a scene, in the fast `DigitalLove.Game.Persistence.Tests.EditMode` assembly (not the Creator
  suite).
- `PuzzleSelectionState` uses the composed progress for the map and the story progress for the bulletin,
  coverage and freshness (`PuzzleSelectionState.cs:79-147`): give `ShowMap` both (composed map, story
  sector count), so `SeeCoverage` does not count a freelance solve.
- On the first return after the ending, rebuild/`ShowMap` the composed map instead of `AdoptMap`; the
  ending's live map is story-only (see Decisions).
- Exit: EditMode tests — with a post-story fixture chapter, the composer yields no such jobs before
  `HasSeenEnding` and all of them current after; the ending's map stays story-only; the post-ending
  entry path yields the composed map.

### U3 — the focus and the seam

- `PuzzleMap`: add a focus index for the open post-story group (first unsolved, last solved when none)
  and have the renderer pulse that index (`MapFieldRenderer.cs:77-80`, `:95-96`); the composed builder
  (U2) passes it, so the map does not infer the `90` group, and the story build passes `-1` to keep
  `HighestCurrentIndex` (`PuzzleMap.cs:43-59`).
- Pull the ending decision out of `RunEndingState.Enter` into a pure predicate (`!IsComplete ||
  HasSeenEnding`) so it is testable (`RunEndingState.cs:35`).
- Exit: EditMode tests — the ending predicate still fires with an unsolved post-story chapter; a solved
  post-story job records and reloads its stars; the story's coverage count is unchanged; the focus
  index test.

## Review fixes (2026-11-30)

U1–U3 match the plan (commits `55a927c5` and `_Modules` `c127494`), and the fast suites are green.
To do:

1. **Split the map composer out of `RunProgressCookies`.** The file is at 248 lines, against the 250
   limit. `ReadSolved` repeats the cookie loop in `Build`. Move `BuildMap`, `CombineLevels`,
   `ReadSolved` and `FocusIndex` into their own type (for example `MapRunCookies`, next to it in
   `Persistence`), with one shared read of solves and stars that both builds use. No behaviour change;
   `MapRunTests` stays green.
2. **The live map is now always rebuilt.** `AdoptMap` was removed outright, not only for the first
   return after the ending. The ending was the only path that left a map live, so this is fine. Add a
   headset check (check 6 below): the map must not jump or flash when the ending hands back to the
   selection.

Applied (2026-11-30): `BuildMap`/`CombineLevels`/`FocusIndex` moved to `MapRunCookies`, and
`RunProgressCookies.Build` shares `MapRunCookies.ReadSolves`; check 6 is below.

## Checks

1. EditMode suite green with no content assets (fixtures only).
2. The ending plays once at the story's last job, post-story chapter present and unsolved; the ending's
   star total is the story's.
3. Before the ending, on a headset build with the real chapter, no freelance system, stars or titles
   appear and coverage reads the story's count.
4. On the first map after the ending the freelance system appears, the pulse sits on `90_01`, and
   coverage still reads the story's count after a freelance solve.
5. On the composed map, all ten post-story slots are `Current`, so `RunSlotView.breathe` acts on all
   of them while the focus pulse is on `90_01`; confirm that reads as ten open contracts, not ten focus
   markers.
6. When the ending finishes and hands back to the selection, the map rebuilds in place without a jump
   or flash.
