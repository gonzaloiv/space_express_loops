# Freelance — the first update's ten

**Status:** next · space shaping · updated 2027-01-02 — planned for this week. All ten are baked; the card
texts, the listing and the playtest are left.

**Bakes:** off the editor — only a contract U3 finds unfair or dull.

**Related:** [plans board](../README.md) · [freelance board](../../solutions/flow/freelance-board.md) ·
[release](../../design/release.md)

## Goal

The freelance system grows from ten to twenty contracts. A save that played the first ten keeps its
stars. No runtime code and no layout change.

| Slot | What it is | Seed | Opens after |
|---|---|---|---|
| `90_11` | one ship, repulsor | 200 | chapter 3 |
| `90_12` | one ship, anchor | 86 | chapter 3 |
| `90_13` | two ships, sold star | 98 | chapter 2 |
| `90_14` | two ships | 65 | chapter 2 |
| `90_15`, `90_16` | three ships | 0, 96 | chapter 2 |
| `90_17` | one ship, sold star | 145 | chapter 2 |
| `90_18`, `90_19`, `90_20` | three ships | 197, 17, 47 | chapter 2 |

## Units

### U1 — the cards

- Ten client and cargo pairs: `level_90_11`…`_20` with `_init_client` and `_init_cargo`, in the release's
  voice. On the line sheet first, then pull.
- `90_13` and `90_17` say the star was sold, echoing "star included" on `90_04` and `90_09`.
- No intro, manual, complete or fail keys.
- Exit: the fast `PuzzleFreelanceKeyTests` is green after the pull.

### U2 — list the ten

- In one commit: clear `Pending` on the ten rows in `PuzzleFreelanceContracts.cs` and list the ten jobs in
  `Chapters/90.asset` in play order.
- Exit: `PuzzleFreelanceKeyTests` now checks twenty and is green, and so are the Creator suite's
  `ShippedJobs_MeetTheContract`, `PuzzleJobChapterTests` and `PuzzleFreelanceContractTests`.

### U3 — headset pass

1. A save with the first ten solved keeps its stars, and the pulse moves to `90_11`.
2. A save mid-story sees the new ten locked until their chapters are passed.
3. Play each one. `90_13` (window 0.558) and `90_12` (0.427) may be too easy; `90_17` (0.121) is the
   narrowest.
4. Note the ones that play easy: two of them become
   [collapsed-body contracts](collapsed-body-jobs.md).

If they all play easy, raise the scramble, planets or depth and rebake. Never tighten the budget: it only
moves the star bar ([core loop](../../design/core-loop.md) §3).
