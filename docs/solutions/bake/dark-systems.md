---
title: Dark systems — a sold star as a contract variant, converted in place
date: 2026-12-02
category: bake
module: space-shaping
problem_type: design_pattern
applies_when:
  - Making a job sunless (a dark system) or any variant that removes a body from a baked job
  - Converting a shipped story job rather than inserting a new one
  - Gating a freelance contract on a trait the story must show first
tags:
  - dark-system
  - sun
  - contract
  - rebake
  - board-gate
---

# Dark systems

A dark system is a field whose star was sold: a **variant, not a lesson**, like the edge sun. It reads
as the firm's greed and recurs through the release (02_05, 03_02, and the update's `90_13`/`90_17`).

- **No runtime code.** `HasSun = false` is a contract knob the bake and the field already support. A
  dark row must also set `SunRule = PuzzleSunRule.Any`: `PuzzleSunRuleCheck.Matches` rejects every
  other rule when there is no sun. Placement and chord settings go unchecked once the sun is gone.
- **One planet more.** A sunless field has one body less; add a planet to keep the body count. Both
  conversions baked easily (02_05: 161 of 200 seeds, seed 113, window 0.533; 03_02: 29 of 200, seed
  181, window 0.503).
- **Convert, do not add.** Rebake the story job in place: the asset keeps its guid and chapter slot,
  so the job count, the wire, the ending and the play-order ids stay as they are, and
  `ShippedJobs_MeetTheContract` checks the new asset.
- **The story shows it first.** `BoardGate` checks each trait against its own first story job, so a
  dark contract opens only after the chapter of the first dark story job with the same traits: the
  two-ship `90_13` needs the two-ship dark 02_05. Bake the story's dark job before the contract; the
  gate reads the baked asset, not the row.
- **The line lives on the card.** 02_05's manual entry carries it (*"The star was sold separately."*);
  no clip needed.
- **Open:** a sold-star marker on the map node, only if the headset read says a dark node looks broken.
  It needs a "no sun at all" test, not `HasCentredSun` (false for every edge sun too).
