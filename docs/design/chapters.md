# Chapters

**Status:** design · content · chapters.
**Date:** 2026-11-07.
**Revised:** 2027-01-02.

**Related:** [jobs](jobs.md) · [progression](systems/progression.md) · [the cube](systems/cube.md) ·
[vision](vision.md) §6 · [plans board](../plans/README.md)

## Goal

The shape of the game's chapters. **1.0 is out** with chapters 1–3 and the freelance contracts
([release](release.md)). Chapters beyond 3 are ideas ([later chapters](../ideas/later-chapters.md)).

## Rules

- **One idea per chapter.** A chapter teaches one new idea at low scramble, then tests it. ~2 teaching
  jobs, the rest use it; the in-between jobs are curated from several bakes per contract row.
- **Numbers restart per chapter** (`01_01`…, `02_01`…). The map joins the chapters into one ordered
  run; a chapter opens when the previous one's last job is solved.
- **Same budget rule everywhere** ([core loop](core-loop.md) §3). Difficulty comes from scramble, planet
  count and depth, never a tighter budget.
- **No revenue gate (2026-12-01).** Chapters open on solves, never on money: a revenue goal adds a
  second tracked number and slides toward the management layer the vision excludes
  ([vision](vision.md) §5, §8). If a chapter should feel earned, Jim narrates it.

## Chapter 1 — the Wrap (store release)

The seven-job first chapter is in [jobs](jobs.md); its lessons and fields are that table's.
**Chapter 1 stays seven jobs** (decided 2026-11-11): chapter 2 ships in v1, and a job added behind
solved jobs would never become current, so there is no job 8. **Mixed** (shrink the blocker with one
zone, grow a well with the other) is not a lesson (decided 2026-11-25): players already try it on jobs
with more than one route, so it does not read as a new idea.

## Chapter 2 — the fleet (v1, then the store release)

Several ships share one field and one entropy budget; the job solves only when **every ship arrives**.
No new verb. The ramp restarts: low scramble, Ring shape. Fields and budgets per job are in
[jobs](jobs.md) (the source); this table keeps the lessons. **Play order** (2026-11-26): 2-1 to 2-9 in order,
with 2-8 parked (2026-11-27); the ids follow it (`02_01`…`02_09`, renumbered 2026-11-26), and the
capstone 2-9 closes the chapter.

| # | Lesson | Why |
|---|---|---|
| 2-1 | **One pinch, two ships** | The fixed cube near the shared origin bends both paths at once. |
| 2-2 | **One zone between** | One zone placed between two runs rescues both. |
| 2-3 | **Two ships** | One field, two runs; each ship has its own fix. |
| 2-4, 2-8 | **Clear with a fleet** | One obstacle in more than one ship's path: one blocker → among decoys. 2-8 is parked (2026-11-27) because it repeats 2-4; the old two-blocker variant never baked. |
| 2-5 | **Fan-out** | An edit near the shared origin bends both paths. |
| 2-6 | **Converge** | The planet by the shared destination fixes both approaches. |
| 2-7 | **Three ships** | One Wrap carries three ships; the field carries more than one ship. |
| 2-9 | **Fleet capstone** | Placement, shared paths and the field across every ship. |

**Where the star sits** (2026-11-26): chapter 1 keeps the sun at the system's centre; chapter 2 puts it at
the edge, level with the planets, never the answer (`SunPlacement`, `NoSunAnswer`). Two story jobs have
no star at all, because the firm sold it: 2-5 and 3-2 ([dark systems](../solutions/bake/dark-systems.md)).
The map anchors each job on its system's centre, not its star.

The ids follow play order (renumbered 2026-11-26; the original four are now 2-3 and 2-5 to 2-7; the Clear fleet moved up to 2-4 on 2026-12-01, so the two-ship jobs climb by what they share — a blocker, an origin, a destination — before the three-ship jobs)
([lessons](../lessons.md), 2026-11-27). Multi-ship bakes need ≥ 9 planets, use
one cube (fixed or movable), and can request Curve or Clear; the bake checks the role, and the shipped
answer is replayed by `ShippedJobs_MeetTheContract`. **Slightly Used Stars Ltd.** returns at 2-5.

**The original four (now 2-3, 2-5 to 2-7) moved into v1** (decided 2026-11-11, after the two-ship headset test: the fleet bakes play
better than the single-ship jobs). They ship as episode 2 of the story ([lore](world/lore.md)
§Episodes); **The Very Small Opera** is 2-7 and the fleet capstone is 2-9. Headset pass done 2026-11-15.

**On the map**, each chapter is its own system on the arc around the seat, with an episode title and a
fainter route hop (`PuzzleMapLayout.Systems`; kept after the headset pass 2026-11-15).

## Chapter 3 — broken bodies (store release)

The damage shows in the bodies themselves (decided 2026-11-25). No new gesture: the same pinch meets
bodies that no longer behave. ~6 jobs ([broken bodies](../solutions/bake/broken-bodies.md) for the
mechanics, [jobs](jobs.md) §Chapter 3 for the jobs).

| Lesson | Body | Teaches | Cost |
|---|---|---|---|
| **Anchored** | a planet fused in place; the Wrap does not change it | work around what you cannot touch: bend the line with its neighbours | low–medium |
| **Repulsor** | a body that pushes instead of pulls; the lattice bulges up | the same verbs, read backwards: shrink it to open a gap, grow it to shove a ship aside | medium |

The ramp: an anchor on the line → among decoys → a repulsor to shrink → a repulsor to grow → both →
a capstone (with a fleet). A second sun is not an option: one sun is assumed across the validator and the field.

**Episode 3 — the damage** (named 2026-11-25; manual release *DAMAGE CONTROL*). The clients stay
absurd; the damage stays in the bodies.

| # | Lesson |
|---|---|
| 3-1 | anchor on the line |
| 3-2 | anchor among decoys |
| 3-3 | repulsor to shrink |
| 3-4 | repulsor to grow |
| 3-5 | repulsor and anchor |
| 3-6 | capstone: both, with a fleet |

Clients and cargo are in [jobs](jobs.md) §Chapter 3.

The sector audit is the frame: Jim calls it routine; the player sees what it is.

**Planned for 1.2:** a collapsed body (tiny, with a huge pull) takes the anchor's place in 3-2 and 3-5
([plan](../plans/backlog/collapsed-body-jobs.md)).

**The sun is picked per job at bake.** A single-ship job may keep it centred (chapter 1's rule) or put
it at the edge (chapter 2's); the contract pins `SunPlacement`, `SunOnChord` and `SunRule` from the seed,
so neither look is fixed for the chapter. A centred star cannot meet `NoSunAnswer` in a fleet.

**Future options** ([later chapters](../ideas/later-chapters.md) §Broken physics): **debris** (a broken
planet's tight cluster of fragments, each its own kind, so one pinch reshapes it unevenly) and
**inverted** bodies (grow when you shrink).

## Later — the instrument

The cube itself grows. **Resize is not a lesson yet** (2026-11-25): with a movable cube, two small
pinches do what one big one does, so a bigger cube is a shortcut the player never needs. It needs a
reason (a cost rule, or a field where the pieces must change together) before it gets a chapter.

| Lesson | Gesture | Teaches | Cost |
|---|---|---|---|
| **Resize** | grab the frame's corners (`[1×, 2×]`) | size is **scope**, not precision: a bigger cube touches more per pinch | low — the mechanic works; it needs the explanation and `resizable` rows |
| **Rotate** | rotate the content inside the cube | aim a well or open a gap by turning the covered zone | high — new gesture, code and bake support for rotated solutions |

The rotation details are to be folded in from the earlier rotation idea when this chapter is planned.

## Freelance contracts (store release)

**1.0 ships 10 hand-curated contracts and the first update adds another 10**
([release](release.md), [freelance board](../solutions/flow/freelance-board.md)): one extra system on the
map, each contract opening once the story has taught what it uses, ordered easy → hard, 1–3 stars, one client and cargo line each, no Jim intro. It is a
track beside the story, outside the run's count and ending, so coverage and the wire stay the story's. Playing
them replaces an automatic quality filter. No tiers, no daily contract.

**After the release (not scheduled):** a larger pool (~150 prebaked jobs) in tiers that follow the
lessons (Ring / Spiral / Cluster, 1–3 ships, 1–2 zones), a finer score (the exact entropy left), a
quality filter on the bake, and a daily contract ranked on Meta's leaderboards. Lore stays a pool of
absurd clients and cargo; no economy ([vision](vision.md) §5).

## Tuning

- **Length:** the target is ~3 min a story job, about an hour for the 21, and about 15 minutes for ten
  contracts.
- **The demo** is the Meta store's own demo option; no separate build.

## Open questions

- **Cost and the cube's size.** Should an edit cost more when the zone covers more (planets, volume)?
  Decide before resize enters, since a bigger cube touches more per pinch.
- **The daily leaderboard's tie-breaker.** Entropy left will tie often on easy contracts; what breaks a
  tie without becoming a move count?
