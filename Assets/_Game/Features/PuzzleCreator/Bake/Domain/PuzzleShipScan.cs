using System.Collections.Generic;
using DigitalLove.Game.Spatial;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    // The inverted search's primitive: given one candidate zone, which runs does it rescue? A run is an
    // ordered planet pair that misses (or crashes) on the pristine field and arrives once the zone is
    // applied, with clearance. The ships of a multi-ship puzzle are the rescued runs of the edited field.
    //
    // A pair's pristine outcome does not depend on the zone, so it is computed once per field; a sweep
    // can then test many zones against the same field cheaply. It reads a FleetField snapshot, so the
    // whole sweep runs off the editor thread.
    public sealed class PuzzleShipScan
    {
        private readonly FleetField fleet;
        private readonly PuzzleSimSettings settings;
        private readonly float clearance;
        private readonly SpaceShapingSetup setup;
        private readonly ShipLaunch launch = new();
        private readonly TrajectoryIntegrator integrator = new();
        private readonly FieldView start;
        private readonly bool[] startArrives;
        private int[] runI;
        private int[] runJ;
        private int runCount;
        private readonly int count;
        private readonly PuzzleScanTimings timings;

        public PuzzleShipScan(
            PuzzleData puzzle, PuzzleSimSettings settings, float clearance,
            PuzzleScanTimings timings = null, IReadOnlyList<PuzzleShip> ships = null)
            : this(FleetField.From(puzzle, settings), clearance, timings, ships)
        {
        }

        public PuzzleShipScan(
            FleetField fleet, float clearance, PuzzleScanTimings timings = null,
            IReadOnlyList<PuzzleShip> ships = null)
        {
            this.fleet = fleet;
            this.clearance = clearance;
            this.timings = timings;
            settings = fleet.Settings;
            count = fleet.Sources.Length;
            startArrives = new bool[count * count];
            BuildRuns(ships);
            if (count < 2)
                return;

            long started = timings != null ? timings.Start() : 0;
            setup = fleet.ToSetup();
            launch.LaunchSpeed = setup.LaunchSpeed;
            start = FieldView.Build(setup, null);
            CacheStart();
            timings?.Add(PuzzleScanTimings.StartCache, started);
        }

        // Runtime semantics: a zone buys time (its scale inflates the step budget).
        public List<PuzzleShipRescue> Rescued(PuzzleZone zone) => Run(zone, true);

        // Field-only: the step budget is held fixed, so only the edit itself can rescue a run.
        public List<PuzzleShipRescue> RescuedFixed(PuzzleZone zone) => Run(zone, false);

        // Independent re-check of a chosen ship set: every ship misses on the pristine field and arrives
        // with the zone applied. The bake uses this to confirm what the rescue scan found.
        public bool Rescues(PuzzleZone zone, IReadOnlyList<PuzzleShip> ships)
        {
            if (count < 2 || ships == null || ships.Count == 0)
                return false;

            FieldView edited = FieldView.Build(setup, zone);
            for (int i = 0; i < ships.Count; i++)
            {
                if (!Rescues(edited, ships[i]))
                    return false;
            }

            return true;
        }

        private bool Rescues(FieldView edited, PuzzleShip ship)
        {
            float capture = ship.captureRadius;
            if (capture <= 0f)
                return false;

            if (Run(start, ship.origin, ship.destination, capture, false).Outcome
                == TrajectoryOutcome.Arrive)
                return false;

            return Run(edited, ship.origin, ship.destination, capture, true).Outcome
                == TrajectoryOutcome.Arrive;
        }

        private void BuildRuns(IReadOnlyList<PuzzleShip> ships)
        {
            List<int> from = new();
            List<int> to = new();
            if (ships == null || ships.Count == 0)
                AllRuns(from, to);
            else
                ChosenRuns(ships, from, to);

            runI = from.ToArray();
            runJ = to.ToArray();
            runCount = from.Count;
        }

        private void AllRuns(List<int> from, List<int> to)
        {
            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < count; j++)
                {
                    if (IsRun(i, j))
                        AddRun(from, to, i, j);
                }
            }
        }

        private void ChosenRuns(IReadOnlyList<PuzzleShip> ships, List<int> from, List<int> to)
        {
            for (int k = 0; k < ships.Count; k++)
            {
                int i = HomeIndex(ships[k].origin);
                int j = HomeIndex(ships[k].destination);
                if (i >= 0 && j >= 0 && IsRun(i, j))
                    AddRun(from, to, i, j);
            }
        }

        private static void AddRun(List<int> from, List<int> to, int i, int j)
        {
            for (int k = 0; k < from.Count; k++)
            {
                if (from[k] == i && to[k] == j)
                    return;
            }

            from.Add(i);
            to.Add(j);
        }

        private int HomeIndex(Vector3 home)
        {
            for (int i = 0; i < count; i++)
            {
                if ((fleet.Sources[i].home - home).sqrMagnitude < 1e-6f)
                    return i;
            }

            return -1;
        }

        private void CacheStart()
        {
            for (int r = 0; r < runCount; r++)
            {
                int i = runI[r];
                int j = runJ[r];
                float capture = fleet.Sources[j].scale * 0.5f;
                if (capture <= 0f)
                    continue;

                timings?.CountSimulation();
                startArrives[i * count + j] =
                    Run(start, i, j, capture, false).Outcome == TrajectoryOutcome.Arrive;
            }
        }

        private List<PuzzleShipRescue> Run(PuzzleZone zone, bool timeDilation)
        {
            List<PuzzleShipRescue> rescued = new();
            if (count < 2 || runCount == 0)
                return rescued;

            long started = timings != null ? timings.Start() : 0;
            FieldView edited = FieldView.Build(setup, zone);
            for (int r = 0; r < runCount; r++)
                Consider(edited, zone, runI[r], runJ[r], timeDilation, rescued);

            timings?.Add(PuzzleScanTimings.Probe, started);
            return rescued;
        }

        private void Consider(
            FieldView edited, PuzzleZone zone, int i, int j, bool timeDilation,
            List<PuzzleShipRescue> rescued)
        {
            if (!IsRun(i, j) || startArrives[i * count + j])
                return;

            Vector3 origin = fleet.Sources[i].home;
            Vector3 destination = fleet.Sources[j].home;
            float capture = fleet.Sources[j].scale * 0.5f;
            if (capture <= 0f || zone.Contains(origin) || zone.Contains(destination))
                return;

            timings?.CountSimulation();
            TrajectoryResult result = Run(edited, i, j, capture, timeDilation);
            if (result.Outcome != TrajectoryOutcome.Arrive)
                return;

            float margin = capture - result.ClosestApproach(destination);
            if (margin >= clearance)
                rescued.Add(new PuzzleShipRescue(origin, destination, margin));
        }

        // A ship flies between two different planets; the sun (the centre-only source) is never an end.
        private bool IsRun(int i, int j) =>
            i != j && !fleet.Sources[i].centreOnly && !fleet.Sources[j].centreOnly;

        private TrajectoryResult Run(FieldView view, int i, int j, float capture, bool timeDilation) =>
            Run(view, fleet.Sources[i].home, fleet.Sources[j].home, capture, timeDilation);

        private TrajectoryResult Run(
            FieldView view, Vector3 origin, Vector3 destination, float capture, bool timeDilation)
        {
            TrajectorySettings trajectory = new()
            {
                Destination = destination,
                CaptureRadius = capture,
                ShipClearance = settings.ShipClearance,
                StepSecs = settings.StepSecs,
                MaxSteps = Budget(view.Zones, timeDilation),
                Zones = view.Zones
            };

            return launch.Simulate(view.Field, origin, destination, trajectory, integrator);
        }

        private int Budget(IReadOnlyList<SpaceZone> zones, bool timeDilation)
        {
            float factor = timeDilation ? PuzzleStepBudget.ZoneFactor(zones) : 1f;
            return PuzzleStepBudget.Scaled(setup.MaxSteps, factor);
        }

        private readonly struct FieldView
        {
            public readonly SpacetimeField Field;
            public readonly IReadOnlyList<SpaceZone> Zones;

            private FieldView(SpacetimeField field, IReadOnlyList<SpaceZone> zones)
            {
                Field = field;
                Zones = zones;
            }

            public static FieldView Build(SpaceShapingSetup setup, PuzzleZone? zone)
            {
                SpaceShapingSession session = new(setup);
                if (zone.HasValue)
                    session.ApplyZone(zone.Value.ToSpaceZone());

                return new FieldView(session.BuildField(), session.Zones);
            }
        }
    }
}
