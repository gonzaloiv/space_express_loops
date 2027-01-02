# Later chapters — after the instrument

**Status:** idea · cross-area · updated 2027-01-02 — the game in two parts (space 1–4, time 5–6) and
other ways to grow it after the store release; [chapters](../design/chapters.md) owns chapters 1–3 and
the freelance contracts.

## The shape: two parts (decided 2026-11-30, for now)

**Part one, Space: chapters 1–4.** Chapters 1–3 shipped in 1.0; chapter 4
(rounds) closes the part as a **free update** (1.3 since 2027-01-02; decided 2026-12-01,
[release](../design/release.md) §Store framing). **Part two, Time: chapters 5–6.** Time is already promised in the game (the
ending's slogan, *"Today the space. Tomorrow the time."*, and `sector_wire_20`, *TIME WRAP PROTOTYPE
DELAYED*), so it is the second half, not one chapter. Fragile cargo and stops are no longer chapters:
they can be modifiers inside the time chapters or freelance contracts.

## A chapter changes the job, a body changes the field (2027-01-02)

Chapters 1 and 2 change what the player does; chapter 3 mostly puts stranger planets in the same job. So
from here a chapter needs a new kind of job, and bodies (anchors, repulsors, the collapsed body, dark
systems) are ingredients: taught once in an easy job, then mixed in anywhere, freelance included.
Chapter 3 keeps its place as the damage episode, where the player learns those tools.

## Chapter 4 — rounds, from chaos to equilibrium

**The idea:** one ship, several legs, one field: A → B, then B → C. It starts from the delivery round of
2026-12-02 and replaces the collapsed body as this chapter's lesson. [The test](../plans/backlog/rounds-test.md)
decides it.

- **The feeling to aim for:** the field starts in chaos, every route broken, and the player brings it to
  an equilibrium where everything flows. It fits the fiction: order here is paid for in entropy.
- **Mixed with fleets:** several ships, each on its own round, sharing one field and one budget. Few
  edits settle many legs; fixing one may break another.
- **Closed loops:** a round that returns to A can keep flying once solved, so the reward is a small
  system running by itself.
- **The stop is the puzzle:** B is a target and a launch pad. Growing it may catch leg 1 and bend leg 2
  away. Without that tension, a round is only a fleet flown in turn.
- **No editing between legs:** one field must solve everything.

A ramp could be: leg 1 works, fix leg 2 → one pinch for both legs → the stop that helps one leg and hurts
the other → the round trip, A → B → A → a stop that is an anchor → two ships, two rounds → capstone:
everything broken, settled into loops.

**Bake:** a round is close to a two-ship fleet with a shared planet, which already bakes (02_05, 02_06).
Each leg costs about as much as a ship, so two ships with two legs is beyond today's three-ship scan
(~132 s a seed). Time it before planning the capstone.

## The collapsed body — an ingredient, not a chapter

A tiny sphere in a deep funnel: size is not mass, so read the lattice, not the sphere. It was chapter 4's
lesson (2026-11-30); since 2027-01-02 it joins chapter 3 as a third kind of damage, then freelance. Plans:
[the mechanic](../plans/backlog/collapsed-body-mechanic.md), then
[the jobs](../plans/backlog/collapsed-body-jobs.md).

## Other bodies

Placement, from the chapter 3 scans (2026-11-30): bodies **on the run's chord** bake well (anchors pass
6–23 of 200 seeds); bodies in a band **beside** it are field-sensitive (repulsors 0–4 of 200).

**Dark systems are a variant, not a lesson** (2026-11-30): a system whose star was sold; 02_05 and
03_02 are dark, and the first update adds two freelance ones ([dark systems](../solutions/bake/dark-systems.md)). `HasSun =
false` is already a contract knob, so any chapter can use one for variety, like the edge sun. Once the collapsed body exists, a dark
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
- **Inverted bodies** that grow when you shrink (cheap plumbing, hard to read at a glance) and **tears** as free volumes (a new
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

- **The first broken bodies are in 1.0** (2026-11-25). Chapter 3 presents the scramble
  as damage and teaches anchored planets and repulsors ([chapters](../design/chapters.md) §Chapter 3).
  What follows builds on the same idea: every body has its own response to the Wrap.
- **Other broken laws.** A well that bends the wrong way, a tear the ship cannot cross. Each needs new
  physics, a field cue and bake support.

## Other options

- **Many clients at once (2026-12-02).** A fleet job today is one client sending several parcels.
  Instead, each ship could carry a different client's order: the firm, short on Wrap, squeezes several
  customers into one shared edit. The card lists one client and cargo per route (in its route colour),
  and the comedy comes from who gets bundled together; it also sells the cost-cutting the lore is about.
  Needs a card with a row per route and per-route keys (`_client_02`…), and Jim's lines must not
  assume one customer. Fits the fleets from chapter 2 on and the freelance three-ship contracts.
- **Fly-bys.** A round whose stops are threaded in one curved path, without landing. Its staged search
  would pass few seeds.
- **Ghost of your best path.** A faint line of your previous best trajectory on retry; makes chasing
  3★ readable.
- **Player-made contracts.** A player creator and seed-code sharing. Needs a lighter solvability check
  than the editor bake; far future.
