---
title: Freelance board — a post-story chapter of contracts beside the run
date: 2026-12-01
category: flow
module: space-shaping
problem_type: design_pattern
applies_when:
  - Adding playable content outside the story's run (contracts, extras, a later pool)
  - Authoring contract rows and listing baked slots in a chapter
  - Announcing new content on the map with a console bulletin
tags:
  - freelance
  - post-story
  - contracts
  - bulletin
  - bake
---

# Freelance board — a post-story chapter beside the run

## Context

The store release ships ten freelance contracts after the story (twenty with the first update):
1–3 stars, one client and cargo line each, no Jim intro, no manual. They sit on the map as one more system
but must not change the run's count, ending, coverage or wire.

## Guidance

**A post-story track, not another story chapter.** `LevelSelector.postStoryChapters` resolves its
levels by id like the story, but stays out of `TotalLevelsCount`, the progression order and the levels
panel. Appending to `chapters` would change the job count that the ending's seen flag compares against,
and players would earn the ending again. Only the map composes story and board (`MapRunCookies.BuildMap`).

**Give the chapter an id no story chapter will take.** The contracts use `90_xx`. Saves, cookies and
card keys use the job id, and `04_xx` would collide with a later story chapter 4 in players' saves.

**Keep the rows in a sibling contracts file.** `PuzzleFreelanceContracts` holds the twenty rows and
joins `PuzzleJobContracts.All`, so each type stays under 250 lines. Every row starts `Pending`, with
`Seed = 0`. A slot clears `Pending` in the same commit that lists it in `Chapters/90.asset`. A bake
never writes the chapter asset, so the chapter tests never see an enabled slot that isn't listed.

**Sun placement follows the ships.**
- **Singles:** keep the centred sun with `NoSunAnswer`.
- **Fleets:** use `OffCorridor`, since a centred sun cannot meet `NoSunAnswer` in a fleet.
- **Exceptions:** `90_02`, `90_03` and `90_05` use `OutOfZone`. A centred sun with Clear or two zones
  did not reach a fair window.

**A story-less job is a set of absent keys.** `noIntro` skips the opener. No manual, complete or fail
keys means no manual and no per-job voice cues. `PuzzleFreelanceKeyTests` asserts that
the client and cargo keys exist and that the story keys are absent. It takes the slot ids from
`Chapters/90.asset`, so it checks what ships and grows with the listing.

**A contract keeps its card and gets a sign-off.** The Edition card shows when
`PuzzleData.ShowsContract` (`!noIntro || !noGrade`), so a contract's client and cargo stay up during
play while job 1 shows none. On a solve with no complete key, `PuzzleCompleteState` asks
`FreelanceSignOff.KeyFor(ordinal)` for one of six `freelance_complete_*` lines when
`LevelSelector.IsPostStory`; a failed contract stays silent.

**Open a contract once the story has taught it.** `BoardGate` reads each contract's baked job (ships,
anchor, repulsor, sunless) and checks each trait against the first story job that carries it, so the
board appears mid-run (after 01_07 for the singles) instead of after the ending. The ending's unmapped
slot takes a fixed share (`MapRunCookies.UnmappedShare`, a story chapter's size), so it does not grow
when the board does.

**A graded `noIntro` job keeps its exit.** `noIntro` also hides the Exit gesture, so the prompt shows
on every entry of a graded `noIntro` job, and job 1 keeps no exit.

**Reuse the bulletin path for announcements.** The board bulletin is a second check beside the chapter
bulletin in `PuzzleSelectionState`, typed on the same `ConsoleScreen` before the map, once per save
(`board_bulletin_seen`). It has its own keys (`freelance_board_bulletin_*`), so it never mixes with a
chapter's first-solve bulletin.

**Don't count content in a line.** The first bulletin read "TEN JOBS"; the update makes it twenty, and a
save that first sees the board after the update would read the wrong count. Lines that outlive an update
name the thing, not its size.

**Take the fallback scope when you plan, not later.** Shipping ten at launch and ten in the update was
decided up front. The update only appends to the same chapter, so there is no code change and no
open risk in the plan.

## Evidence

- Track and map: `LevelSelector.postStoryChapters`, `MapRunCookies`, `RunMap`, `PuzzleMap` focus.
- Contracts and listing: `PuzzleFreelanceContracts`, `Chapters/90.asset`, `PuzzleJobChapterTests`.
- Cards and bulletin: `PuzzleFreelanceKeyTests`, `PuzzleSelectionState.TryPlayBoardBulletin`,
  `PuzzleEditionState.ShowPrompts`.
- When contracts open: `BoardGate`, `BoardGateTests`, `MapRunEndingTests`.
- Card and sign-off: `PuzzleContractCardTests`, `FreelanceSignOffTests`, `LevelSelectorPostStoryTests`.
