# Freelance voice — Jim signs off, the card stays up

**Status:** now · flow · updated 2026-12-02 — U1–U2 code in: the card shows on graded `noIntro`
jobs and Jim signs off from a slot-rotating pool; the six lines are on the sheet and the clips in
`StreamingAssets` (2026-12-02); the headset read remains.

**Related:** [plans board](../README.md) · [freelance board](../../solutions/flow/freelance-board.md) ·
[freelance update](freelance-update.md) · [release](../../design/release.md)

## Goal

Today a freelance contract opens with no card and closes in silence (`PuzzleCompleteState.Speak`
passes a `level_90_xx_complete` cue that has no entries). After the story that reads as an empty
room. Two small things fix it: the contract card (client and cargo) stays up during the job like a story job's, and
Jim says one sign-off line when the contract is delivered.

## Decisions

- **A pool, not per-job lines.** Six shared lines, `freelance_complete_01`…`_06`, in Jim's voice
  booking the side work ("Off the books. Which means on mine."), with no expression suffix so Jim
  stays idle. The 1.1 contracts reuse them; no per-job complete key is authored, so
  `FreelanceCards_HaveNoStoryKeys` keeps guarding the chapter's listed slots.
- **Pick by slot, stable.** Slot ordinal (`LevelSelector.GetLevelOrdinal`, 1-based) → line
  `((ordinal - 1) % 6) + 1`: a job always says the same line, and consecutive slots differ. The map
  opens every contract, so this does not promise a repeat-free run when slots are skipped (`90_01`
  then `90_07` both say `_01`). Keys stay under 10 per pool: TTS matches a key by substring
  (`LocalizationUtil.GetKeysThatContain`), so `_01` must not be a substring of `_010`.
- **Fallback only.** The pool plays only when the job has no lines of its own
  (`!ttsPresenter.HasLines(puzzle.CompleteKey)`), it is a post-story job, and the run solved. Add
  `LevelSelector.IsPostStory(LevelData)` (the chapter id resolves through `postStoryChapters`); the
  existing lookups allocate or only walk the story chapters. Story jobs keep their complete keys, so
  they are untouched.
- **Fail stays silent.** Retries are quick and freelance is the quiet epilogue; the fallback sits in
  the solved branch only.
- **The card shows on graded `noIntro` jobs.** `PuzzleEditionState.ShowContract` hides the card for
  every `noIntro` job; freelance contracts set `noIntro` only to skip Jim's intro. Show when
  `!noIntro || !noGrade`. Job 1 (`noIntro`, ungraded) keeps no card. This is not the Exit prompt's
  rule: `ShowPrompts` also hides Exit on a restart, so keep that guard there and do not fold the two
  into one property. The card renders client and cargo; with no manual key it shows no rule line.
- **No new console beat.** A per-contract receipt line on the console was considered and dropped for
  now: the card and Jim's line are enough.

## Units

### U1 — the card during the job

- `PuzzleEditionState.ShowContract`: show for `!puzzle.noIntro || !puzzle.noGrade`. Name it once on
  `PuzzleData` if useful (for example `ShowsContract`), but the Exit prompt keeps its own `restart`
  guard (`(!puzzle.noIntro && !restart) || (puzzle.noIntro && !puzzle.noGrade)`,
  `PuzzleEditionState.cs:94`); do not reuse the card predicate there.
- Test (fast suite): load `Job_01_01_Puzzle` (no card), `Job_90_01_Puzzle` (card) and a story job
  such as `Job_02_01_Puzzle` (card) and assert `ShowsContract`; the scene wiring stays a headset
  check.
- Exit: in the editor, `90_01` shows its card (`JOB 90-01`, client, cargo, no manual) during play
  and the card does not cover the field or the stars.

### U2 — Jim's sign-off

- Lines: **first push every pending local `Levels_en`/`Global_en` change to the sheet** (the board's
  open tail: story-arc, fuel, job 1 manual, chapter 2, wire, the two bulletins); a pull before that
  overwrites them. Then write the six on the sheet, pull into `Levels Shared Data.asset` /
  `Levels_en.asset`, and add the six keys to `TableDownloader.keys` in `Downloader - OS.unity`
  (consecutive, in order) for the clip batch.
- `LevelSelector.IsPostStory(LevelData)`: the chapter id resolves through the `postStoryChapters`
  array. It lives in `_Modules` (a submodule), so it commits there before the parent pointer.
- A small domain type owns the pick, in `Assets/_Game/Features/Puzzles/Domain/Puzzle/`
  (`FreelanceSignOff.KeyFor(ordinal)` with the pool size as a const). `PuzzleCompleteState.Speak`
  only asks for the cue, in the solved branch: the job's own complete key, otherwise the pool key
  when `levelSelector.IsPostStory(puzzle)`.
- Tests: `KeyFor` rotates 1→`_01`…7→`_01`; `IsPostStory` is true for `90_01` and false for `01_01`
  in `LevelSelectorPostStoryTests` (the existing fixture); the six keys exist in `Levels_en`
  (`PuzzleFreelanceKeyTests`); per-job complete keys are still absent.
- Update the freelance row in [release](../../design/release.md) (~15 → ~17 min) and drop the "no
  intro or Jim lines" parenthetical there.
- Exit: fast suite green; solving `90_01` and `90_02` in the editor plays two different lines, then
  the map returns.

### U3 — headset read

1. After the ending, the map opens on `90_01` and entering it shows the contract card.
2. The card stays readable during play and does not hide the field, the cube or the stars.
3. Delivering a contract plays one Jim line, then the map returns with no extra wait.
4. Consecutive slots (`90_01`, `90_02`) play different lines; a skipped slot may repeat by design;
   failing a contract stays silent.
5. Story jobs still play their own complete lines; job 1 still has no card.
6. Decide: do six lines hold over twenty contracts after 1.1, or write a few more with the update?

## Progress (2026-12-01)

- U1 in: `PuzzleData.ShowsContract` and `PuzzleEditionState.ShowContract`; `PuzzleContractCardTests`
  green.
- U2 code in: `LevelSelector.IsPostStory`, `FreelanceSignOff.KeyFor` and the solved-branch fallback
  in `PuzzleCompleteState`; `FreelanceSignOffTests` and `LevelSelectorPostStoryTests` green; the
  release row reads ~17 min with Jim's sign-off.
- Lines in locally (2026-12-01): the six `freelance_complete_*` keys in `Levels Shared Data` /
  `Levels_en`, the `TableDownloader` keys in `Downloader - OS.unity`, and
  `PuzzleFreelanceKeyTests.SignOffPool_HasEveryLine`.
- Remaining: push the six lines to the remote sheet (a pull before that drops them), run the clip
  batch, then U3's headset read.
