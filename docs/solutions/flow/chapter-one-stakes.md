---
title: Chapter one stakes — placement windows, the reset prompt, and stars at job 3
date: 2026-12-02
category: flow
module: space-shaping
problem_type: design_pattern
applies_when:
  - A teaching job reads as a precision test instead of the lesson it is meant to teach
  - Players get stuck on a bad edit and need a way back
  - Deciding when the stars and the fail switch on in a chapter
tags:
  - chapter-1
  - placement
  - reset
  - stars
  - answer-window
---

# Chapter one stakes

## A teaching job needs a wide window

A job reads as **placement** only if its stored answer tolerates a loose hand. Job 4 (the move lesson)
had a window of `0.080` and played as precision; a rescan pinned seed 158 at `0.166`. Aim for a window
of **≥ 0.15** on any job whose lesson is "choose where", and scan for it rather than touching the
budget: `entropyBudget` is derived and only moves the star bar ([jobs](../../design/jobs.md) §The
ramp). The window lives in the stored answer (`PuzzleCreator/Answers/<id>.asset`); compare it with
the chapter's other jobs before a headset read. 01_05 still reads `0.015` and rescans if it plays as
precision.

## Reset is exit and re-enter, labelled

The shipped game has no reset control and does not need one: exiting returns to the map on the same
job, the field rebuilds fresh, and Jim's intro does not replay in the session. What players lacked was
knowing that. The exit prompt now says it — *"> TWO PINCHES TOGETHER TO EXIT. RE-ENTER TO RESET."* —
and `GesturePromptPanel` grows its frame for a wrapped caption. A reset button would add a
hand-tracked target a mid-pinch hand can hit, wiping a good attempt; bring one back only if players
still get stuck with the prompt in. Say "re-enter", never "relaunch".

## The stars turn on at job 3

Job 1 is the only no-fail job; the fail is live at job 2 and the grade at job 3 (the first
`NoGrade = false`). The entropy bar is always shown; only the stars and their notches unlock at job 3,
and the manual carries the rule (*"Stars are the entropy left."*) because Jim never explains a
mechanic. A run-wide entropy bar was rejected: it punishes learning and double-counts the stars.
