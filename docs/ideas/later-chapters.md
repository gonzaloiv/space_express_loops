# Later chapters — after the instrument

**Status:** idea · cross-area · updated 2026-11-30 — the game in two parts (space 1–4, time 5–6) and
other ways to grow it after the store release; [chapters](../design/chapters.md) owns chapters 1–3 and
the freelance contracts.

## The shape: two parts (decided 2026-11-30, for now)

**Part one, Space: chapters 1–4.** Chapters 1–3 ship in the store release (1.0); chapter 4 is more
broken space and closes the part, as the **free 1.2 update** (decided 2026-12-01,
[release](../design/release.md) §Store framing). **Part two, Time: chapters 5–6.** Time is already promised in the game (the
ending's slogan, *"Today the space. Tomorrow the time."*, and `sector_wire_20`, *TIME WRAP PROTOTYPE
DELAYED*), so it is the second half, not one chapter. Fragile cargo and stops are no longer chapters:
they can be modifiers inside the time chapters or freelance contracts.

## Chapter 4 — more broken space

What bakes, from the chapter 3 scans (2026-11-30): bodies placed **on the run's chord** bake well
(anchors pass 6–23 of 200 seeds); bodies that must sit in a band **beside** it are field-sensitive
(repulsors fail mostly on `NoPushCandidate`, 0–4 of 200). Fleet bodies have not baked yet. So prefer
bodies the search already understands and the choice puts on the chord.

**The chapter's lesson is the collapsed body** (decided 2026-11-30): the best spectacle for the cost.

- **What it is:** a tiny sphere in a deep lattice funnel, mass decoupled from size; the closest the
  game gets to a black hole.
- **Teaches:** size is not mass; read the lattice, not the sphere.
- **Why it bakes:** positive strength, so it stays attractive and the search treats it like a normal
  planet; the choice puts it on or near the chord, like an anchor.
- **Cost:** about 1 day. A strength multiplier through the same hops as `pushes` (contract, seed,
  `PuzzleSource`, `SourceSpecs`, `SourceSpec.Scaled`), a look in `NodeBody`'s mark lists, the choice
  and a validator count. Spike first (half a day): one collapsed body in a test field, read the funnel
  and the slingshot on the headset, time one bake. Two risks: the lattice caps a well's depth
  (`WellPull`'s `maxFraction * gap`), so the funnel may need its own depth rule; and a strong well
  around a tiny radius may need smaller sim steps, which slows every bake that has one.

A ramp could be: collapsed body on the line → collapsed body next to a big decoy (size lies) → two
collapsed bodies → collapsed body with an anchor → collapsed body with a repulsor → capstone (single
ship; a fleet only once fleet bodies bake). A dark system with a collapsed core at its centre (below)
can carry one of the middle jobs.

**Dark systems are a variant, not a lesson** (2026-11-30): a system whose star was sold; the paid
release converts 02_05 and 03_02 and adds two freelance slots ([dark systems](../solutions/bake/dark-systems.md)). `HasSun =
false` is already a contract knob, so any chapter can use one for variety, like the edge sun. Needs a
remnant marker on the map and one line at the first dark job. Once the collapsed body exists, a dark
system can keep the star's collapsed core at its centre.

**Odd bodies make the field non-obvious** (2026-12-02, after seeing anchors and repulsors with
their own models): a field with several bodies that break the usual rule reads as a puzzle to study,
not a path to trace. So later chapters should lean on **more of them per field**, not only one per
job: two or three anchors and repulsors mixed with plain planets, and each new body (collapsed,
husk, debris) added to that mix rather than taught alone. Each kind wears its own model in the
planets' colour, so the shape tells the rule. Watch the bake: body briefs need a second probe, and
repulsors beside the chord pass few seeds, so size the scan before planning a chapter on them.

**Later options:**

- **Debris:** a tight cluster of 3–5 fragments, each a kind (normal, anchor, husk, collapsed), so one
  pinch reshapes it unevenly. About 2–3 days: a cluster generator, more sources (bake time), tiny-body
  cues and lattice cost on the Quest; single-ship.
- **The husk (dead body):** no gravity, still solid (strength 0, radius kept). The cheapest body (the
  integrator crashes on `Radius` alone, `TrajectoryIntegrator.NearestCrashSource`; `WellPull` draws no
  well at strength 0), but a flat hole is the least spectacular idea: a debris fragment, not a lesson.
- **Inverted bodies** (cheap plumbing, hard to read at a glance) and **tears** as free volumes (a new
  obstacle type in the integrator and the search).

## Intermission — the rival (between space and time)

A short interlude between chapter 4 and chapter 5 that **inverts the main mechanic**: until now every
edit rescues a ship; here the edit delivers yours **and** knocks a rival's ship off its line, so it
misses. The greed made playable: the firm stops just delivering and starts interfering. Jim books it
as "competitive positioning"; the rival ships are unmanned cargo, so it stays satire, not harm. A rival
firm (cheaper, greener, undercutting Our Space Corp) gives the absurd clients a counterpart.

- **Why it bakes:** it reuses the fleet path (several ships, one field, one edit). A fleet rescue is a
  ship that misses on the pristine field and arrives on the edited one (`PuzzleShipScan.Rescues`); a
  rival is the inverse, a ship that arrives pristine and misses edited. The scan already computes both
  outcomes.
- **Cost:** about 2–3 days: a rival count in the contract, the inverted check in the fleet scan and
  the validator, and a rival look (colour, route line).
- **Size:** 2–3 jobs, then the time part opens.

**The race (time part).** Both ships arrive, but yours must arrive first. It is an arrival-order rule,
so it belongs to chapter 5, and it needs arrival times compared between ships (the integrator counts
steps; nothing compares them yet). It could open the time part: arrival order taught with a reason to
care.

**Later — mid-air collisions.** A rival's new route hits your ship, or must be kept from hitting it.
Ships do not interact today (each trajectory is simulated alone), so it needs a time-synced
ship-to-ship check in the sim and the bake. Kept for the future.

## Chapters 5–6 — time

Each adds **one requirement on the delivery**, keeping the cube and gravity. The Wrap already dilates
time in code: a zone's scale stretches the ship's step budget (`PuzzleStepBudget.ZoneFactor`).

| Ch | Theme | New rule | Field cue | Lore hook |
|---|---|---|---|---|
| 5 | **On time** | an arrival window: too early or too late fails; fleets can be asked to arrive together or in order | a window marker at the destination | the time prototype ships; the clients start billing by the minute |
| 6 | **Whose clock** | the client's clock and the ship's clock disagree; the Wrap's dilation is the lever | the ship's clock beside the client's | "Revenue is relative" finally earns its place ([lore](../design/world/lore.md)) |

Planets on orbits would fit Time, but a moving well breaks the static field the flight is integrated
over ([field elements](element-pack.md) §Rules): that is new physics, its own decision, and a candidate
for a later time chapter.

Six chapters of 6–8 jobs (~40–50 designed jobs) is the size for a ~€10–15 game.

## Broken physics — fixing the universe

The story's long arc ([lore](../design/world/lore.md) §Episodes): after something breaks, the job
turns from delivering cargo to repairing spacetime with the Wrap.

- **The first broken bodies are in the store release** (2026-11-25). Chapter 3 presents the scramble
  as damage and teaches anchored planets and repulsors ([chapters](../design/chapters.md) §Chapter 3).
  What follows builds on the same idea: every body has its own response to the Wrap.
- **Debris.** A broken planet: a tight cluster of small fragments, closer together than the cube's
  smallest size, so the player cannot edit them one at a time. Each fragment is its own kind (normal,
  anchored, repulsor), so one pinch reshapes the cluster unevenly and the player reads which fragments
  matter. Costs: bake time (more sources; treat the cluster as one zone candidate), a cue that reads at
  fragment size, and lattice/frame cost on the Quest.
- **Inverted bodies.** A body that does the opposite of the pinch: it grows when you shrink. Hard to
  read at a glance; add it only if a playtest of the broken bodies asks for more.
- **Other broken laws.** A well that bends the wrong way, a tear the ship cannot cross. Each needs new
  physics, a field cue and bake support.

## Other options

- **Sold stars — dark systems on purpose.** The firm sells off stars (Slightly Used Stars Ltd. is a
  star dealer); from one job on, a system with no sun means "this one's star was sold". Needs a line or
  card at the first dark job, a deliberate starless node on the map (a burnt-out remnant marker, not
  empty space: the map anchors every job on its sun today), and a rule for which later jobs stay dark.
  For the store release every system keeps a star (decided 2026-11-26); this could carry chapter 3's
  damage or a later episode.
- **Many clients at once (2026-12-02).** A fleet job today is one client sending several parcels.
  Instead, each ship could carry a different client's order: the firm, short on Wrap, squeezes several
  customers into one shared edit. The card lists one client and cargo per route (in its route colour),
  and the comedy comes from who gets bundled together; it also sells the cost-cutting the lore is about.
  Needs a card with a row per route and per-route keys (`_client_02`…), and Jim's lines must not
  assume one customer. Fits the fleets from chapter 2 on and the freelance three-ship contracts.
- **A delivery round: one ship, several stops (2026-12-02).** The many-clients idea for a single
  ship: it lands at the first client, relaunches to the next, and ends at the last. Each leg is an
  ordinary run (launch from a planet, arrive at a planet), so a round is runs chained end to start,
  flown in order by one ship, on one cube and one budget. Most of it exists: fleets already share a
  cube and a budget, and a shared endpoint is how fan-out and converge work. New: a `Chain` ship
  relation (run *n* starts where run *n − 1* ends), the ship flying its legs in sequence instead of
  in parallel (a short stop at each client), one marker per stop, and a card row per stop (client
  and cargo). The bake treats it like a two-ship fleet with a shared endpoint, which already bakes
  (02_05, 02_06). About a day plus a bake check. Not this version: fly-bys, where one curved path must
  thread several stops without landing; a new mechanic whose staged search would pass few seeds.
- **Ghost of your best path.** A faint line of your previous best trajectory on retry; makes chasing
  3★ readable.
- **Hard versions of solved jobs.** Same field, budget at 1.5× the solution instead of 3×. It breaks
  the "never tighten the budget" rule, so it is opt-in only.
- **Player-made contracts.** A player creator and seed-code sharing. Needs a lighter solvability check
  than the editor bake; far future.
