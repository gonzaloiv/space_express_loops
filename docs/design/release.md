# Release — the first paid store version

**Status:** design · release.
**Date:** 2026-11-18.
**Revised:** 2026-11-30.

**Related:** [chapters](chapters.md) · [jobs](jobs.md) · [lore](world/lore.md) ·
[plans board](../plans/README.md)

## Goal

A **€4 Meta store release on 2026-12-06**, about **45–60 minutes** of story. The harder new jobs
carry most of that time. A set of freelance contracts comes after it as a bonus: **10 at launch, 10 in the first update**
(decided 2026-11-26). **Decided 2026-11-18:** ~21 story jobs plus a freelance bonus is the content for
€4. The daily contract is left out. Today the 11
jobs play in 15–20 minutes. **Updated 2026-11-30:** 21 story jobs (chapter 2 at eight after 02_08 was
parked, chapter 3 on anchored bodies and repulsors, 3-5/3-6 at one zone).

## Store framing — Part One: Space (decided 2026-12-01)

The release is **Part One: Space**, sold as a complete part that grows through free updates:

| Version | Adds | Price |
|---|---|---|
| **1.0** (the release) | Chapters 1–3 (21 story jobs) and 10 freelance contracts | ~€4 |
| **1.1** (free) | 10 more freelance contracts ([freelance update](../plans/in-progress/freelance-update.md)) | — |
| **1.2** (free) | Chapter 4, the collapsed body; it closes Part One ([later chapters](../ideas/later-chapters.md)) | — |
| **Part Two: Time** | Chapters 5–6 | similar to Part One; how it is sold is decided later |

- The store page says what is in today and that **free updates add chapters**; it promises no dates.
- The game says it too: the release's ending closes on `END OF PART ONE` and a contract that will not
  open yet ([Part One finale](../plans/in-progress/part-one-finale.md)).
- The 6 Dec date is a personal goal, not a red line.

### Store text (draft for 1.0)

The current page predates chapter 2's fleet and chapter 3: it says *eleven jobs across two chapters*
and *about a minute* a job. The draft below is for store readers, ready to paste as is; update it again for 1.2.

```markdown
**Bend spacetime with your bare hands.**

*Our Space — Part One: Space* puts a miniature universe in your real room. Sit down, reach out, and
run an interstellar delivery company where the shortest route is the one you build yourself.

### One cube, the whole universe

Your only tool is **the cube**. Move it over the map, pinch inside it with both hands, and pull: the
space inside stretches or shrinks, the planets spread and grow, and the ship's predicted path swings
with every move. Shrink a zone into a shortcut, clear a crowded lane, then let go and watch the cargo
arrive.

### Every delivery counts

- **Entropy is your budget.** Bending space costs energy. Spend it all before you solve and the job
  fails.
- **Save it for a better eco rating.** Arrive with entropy to spare and earn your stars.
- **Every job adds an idea.** Scaling, clearing, moving the cube, steering a whole fleet with one
  pinch, and delivering through broken space, where some planets will not change and some push back.

### Built for your hands and your space

- **Fully hand-tracked.** Pinch and grab the whole way through; no controllers needed.
- **Seated mixed reality.** The universe floats over your desk, table or sofa, all within arm's reach.
- **21 story jobs across three chapters**, plus 10 freelance contracts once the story is done. Learn
  the ropes with Jim, take charge of the fleet, then keep the deliveries running through the damage.
- **Free updates add more.** More contracts and a fourth chapter complete Part One.

Shrink space, not the ship.
```

## Where we are

Status and dates live on the [plans board](../plans/README.md). Two facts this definition depends
on: store validation **passed** (2026-11-25), so the release is a build upload with no review wait and
anything late ships as an update; and the Meta Platform is init only (`MetaPlatformClient`), with **no
entitlement check yet**.

## Content: the story first, then the freelance contracts

**The story is the game: about +10 jobs, for 21 in total.** These are not taught yet:

| New job | What it asks | Cost |
|---|---|---|
| Fixed-cube fleet (chapter 2 intro) | One pinch on a fixed cube moves two ships | Low: the multi-ship bake already ships a fixed frame |
| Fleet capstone (2-9) | 3 ships, fan-out, high scramble | Low — the sun answer is fixed |
| Clear with a fleet | Shrink an obstacle that blocks more than one ship | Low — the fleet bake can request `Clear`; 2-4 ships it |
| Anchored bodies (chapter 3) | A planet the Wrap cannot change; bend the line with its neighbours | Low: `fixedMass`, marking, look and validator rule are in |
| Repulsors (chapter 3) | A body that pushes; shrink it to open a gap, grow it to shove a ship | Medium: a negative strength, a raised lattice bump, a look, bake support |

- **Chapter 2 grows to eight jobs.** Two fixed-cube fleet jobs open it (2-1, 2-2), then 2-3, the Clear fleet (2-4),
  2-5 to 2-7, and the capstone (2-9); 2-8 is parked.
- **A new chapter 3 has ~6 jobs on broken bodies** (decided 2026-11-25): anchored planets, then
  repulsors, then both, with its own episode and client rows. **Its fields are presented as damage**
  (decided 2026-11-18): the scramble is spacetime torn, and the player's Wraps put the route back;
  some bodies no longer behave. Jim plays it down: it's all broken, but just do your job; it probably has
  nothing to do with our machine ([lore](world/lore.md) §Episodes). If repulsors are not working in
  the editor by 1 Dec, chapter 3 ships with anchored jobs and repulsors come in an update.
- **One zone (2026-11-30).** 3-5 and 3-6 ship at one zone: a two-zone repulsor job is rejected
  (`PushesNeedOneZone`) and a two-zone fleet is unsupported, so 3-5 is one-zone `Clear` and 3-6 is
  one-zone `Any`.
- **Dropped (2026-11-25):** multi-zone fleets (`zones = ships`) and Mixed as lessons. With a movable
  cube, one zone per ship is what the player already does in 2-3; the rule only lives in the
  validator. Mixed (grow one, shrink another) is something players already try on jobs with more
  than one route, so it does not read as a new idea. Resize too: with a movable cube, two small
  pinches do what one big one does, so the bigger cube is a shortcut, not a lesson.

**Freelance: 10 contracts at launch, 10 in the first update, opened after the story ends.** The design
is in [chapters](chapters.md) §Freelance; the release scope is two prebaked, curated batches, one extra
system hidden until the ending, and no tiers, job board or Jim intro.

**Time estimate.** Today's ~1.5 min per job is the average of mostly teaching jobs. The new jobs are
harder (capstones, Clear with a fleet, broken bodies), so they should take longer: estimate ~3 min each
(the two fixed-fleet intro jobs are shorter).

| Part | Jobs | Estimate |
|---|---|---|
| Current story | 11 | 15–20 min |
| New story jobs | ~10 | ~30 min |
| Freelance at launch (for players who play it) | 10 | ~17 min (no intro; one Jim sign-off per delivery: ~1.7 min each) |

The story alone should reach 45–60 min, so freelance is a bonus rather than needed to hit the target.
Without an intro, a freelance job is mostly solving time plus Jim's short sign-off, so they stay short.
Time the first new jobs on the headset. If they run long, chapter 3 can shrink; if they run short,
freelance fills the gap.

## Story arc

The arc and its three turns live in [lore](world/lore.md) §Episodes; each job's manual and lore skin
is in [jobs](jobs.md) §The manual's arc. What this release needs from them: the damage is in the
bodies (anchors and repulsors), Jim's frame is denial, and chapter 3's close is the release's ending;
freelance plays as the epilogue. The ending's lines live in `Levels_en`
(see [story arc](../solutions/narrative/story-arc.md)).

## Scope

**In:**
- Chapters 1–3 (story) and Jim's lines for the new jobs
- 10 freelance contracts at launch, 10 in the first update
- Entitlement check
- Store page and the Meta demo option
- Release build

**Out:** the daily contract and leaderboards, freelance tiers and scores, resize and rotate, debris
and inverted bodies ([later chapters](../ideas/later-chapters.md)), and chapters beyond 3.

## Schedule

On the [plans board](../plans/README.md) (Now → Next). The release date, 6 Dec, is a personal goal; freelance
ships in two batches, 10 at launch and 10 in the first update.
