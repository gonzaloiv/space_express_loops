using System.Collections.Generic;
using DigitalLove.Game.Spatial;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    public class SpaceShapingSession
    {
        private readonly SpaceShapingSetup setup;
        private readonly Vector3[] positions;
        private readonly float[] scales;
        private readonly SourceSpec[] specs;
        private readonly ShipSpec[] ships;
        private readonly ZoneCommandLog log = new();

        public SpaceShapingSession(SpaceShapingSetup setup)
        {
            this.setup = setup;
            positions = new Vector3[setup.Sources.Length];
            scales = new float[setup.Sources.Length];
            specs = new SourceSpec[setup.Sources.Length];
            ships = ShipSpecs.Resolve(setup);
            Reset();
        }

        public int SourceCount => positions.Length;

        public int ShipCount => ships.Length;

        public float StepSecs => setup.Sim.StepSecs;

        public int MaxSteps => setup.MaxSteps;

        public ShipSpec Ship(int index) => ships[index];

        public Vector3 Origin => setup.Origin;

        public Vector3 Destination => setup.Destination;

        // The source sitting at a point, or -1 when none does.
        public int IndexOf(Vector3 point)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                if ((setup.Sources[i].Home - point).sqrMagnitude < 0.000001f)
                    return i;
            }

            return -1;
        }

        // The first ship that starts or ends at a source, or -1 when it is no ship's endpoint.
        public int ShipEndingAt(int sourceIndex)
        {
            for (int i = 0; i < ships.Length; i++)
            {
                if (IndexOf(ships[i].Origin) == sourceIndex || IndexOf(ships[i].Destination) == sourceIndex)
                    return i;
            }

            return -1;
        }

        // The source sitting at a ship endpoint point, or -1 when the point is not an endpoint.
        public int EndpointSource(Vector3 point)
        {
            int source = IndexOf(point);
            return source >= 0 && ShipEndingAt(source) >= 0 ? source : -1;
        }

        // The planet radius at a point (0 if no planet sits there). A source's scale is its diameter:
        // the sphere is scaled by the full source scale, matching the radius the field integrates with.
        public float RadiusAt(Vector3 point)
        {
            int index = IndexOf(point);
            return index >= 0 ? scales[index] * 0.5f : 0f;
        }

        public IReadOnlyList<SpaceZone> Zones => log.Zones;

        public int CommandCount => log.Count;

        public bool HasLastEdit => log.HasCommands;

        public float LastEditCost => log.LastCost;

        public Vector3 LastEditCentre => log.LastCentre;

        public float EntropySpent => log.Spent;

        public float EntropyCommitted => log.Committed;

        public float PendingEntropy => log.Pending;

        public float EntropyBudget => setup.EntropyBudget;

        public bool IsOverBudget => !setup.NoFail && setup.EntropyBudget > 0f
            && log.Committed >= setup.EntropyBudget;

        public bool NoGrade => setup.NoGrade;

        public Vector3 Home(int index) => setup.Sources[index].Home;

        public string Name(int index) => setup.Sources[index].Name;

        public float HomeScale(int index) => setup.Sources[index].InitialScale;

        public bool IsSun(int index) => setup.Sources[index].CentreOnly;

        public SourceSpec Source(int index) => setup.Sources[index];

        public Vector3 GetPosition(int index) => positions[index];

        public float GetScale(int index) => scales[index];

        public bool IsSolved(TrajectoryResult result) =>
            result.Outcome == TrajectoryOutcome.Arrive;

        public bool IsSolved(IReadOnlyList<TrajectoryResult> results) => results.AllArrived();

        public bool IsFailed(IReadOnlyList<TrajectoryResult> results) =>
            IsOverBudget && !results.AllArrived();

        public int Grade() => setup.NoGrade
            ? 0
            : PuzzleGrade.Stars(log.Committed, setup.EntropyBudget);

        public void Reset()
        {
            log.Clear();
            Recompute();
        }

        public void ApplyZone(SpaceZone zone)
        {
            PreviewZone(zone);
            CommitPreview();
        }

        public void PreviewZone(SpaceZone zone)
        {
            log.Preview(zone);
            Recompute();
        }

        public void CommitPreview()
        {
            log.Commit();
            Recompute();
        }

        // The runtime commit: a pinch that changes nothing is refused instead of adding a command.
        // The bake keeps using CommitPreview (ApplyZone) so its verifier and replays are unaffected.
        public bool TryCommitPreview(out ZoneRefusal refusal)
        {
            if (!log.HasPreview)
            {
                refusal = ZoneRefusal.None;
                return true;
            }

            if (log.PreviewHasEffect)
            {
                CommitPreview();
                refusal = ZoneRefusal.None;
                return true;
            }

            log.DiscardPreview();
            Recompute();
            refusal = ZoneRefusal.NoEffect;
            return false;
        }

        public bool Undo()
        {
            if (!log.Undo())
                return false;

            Recompute();
            return true;
        }

        public SpacetimeField BuildField()
        {
            SpacetimeField field = new();
            for (int i = 0; i < positions.Length; i++)
            {
                float radius = scales[i] * 0.5f;
                float mass = radius * radius * radius;
                float strength = mass * setup.Sim.SourceStrengthScale;
                if (setup.Sources[i].Pushes)
                    strength = -strength;

                field.Add(new SpaceSource(positions[i], radius, strength));
            }

            return field;
        }

        // The primary run: the first ship. A single-ship puzzle has exactly this one.
        public TrajectoryResult Simulate() => Simulate(BuildField(), new TrajectoryIntegrator(), new ShipLaunch());

        public TrajectoryResult Simulate(
            SpacetimeField field, TrajectoryIntegrator integrator, ShipLaunch launch) =>
            SimulateShip(field, integrator, launch, ships[0], null);

        // One result per ship, all sharing the budget of the longest run.
        public TrajectoryResult[] SimulateAll() =>
            SimulateAll(BuildField(), new TrajectoryIntegrator(), new ShipLaunch(), null);

        // buffers lets a caller reuse each ship's point list between previews.
        public TrajectoryResult[] SimulateAll(
            SpacetimeField field, TrajectoryIntegrator integrator, ShipLaunch launch,
            List<Vector3>[] buffers)
        {
            TrajectoryResult[] results = new TrajectoryResult[ships.Length];
            for (int i = 0; i < ships.Length; i++)
                results[i] = SimulateShip(field, integrator, launch, ships[i], Buffer(buffers, i));

            return results;
        }

        private static List<Vector3> Buffer(List<Vector3>[] buffers, int index) =>
            buffers != null && index < buffers.Length ? buffers[index] : null;

        private TrajectoryResult SimulateShip(
            SpacetimeField field, TrajectoryIntegrator integrator, ShipLaunch launch,
            ShipSpec ship, List<Vector3> buffer)
        {
            TrajectorySettings settings = new()
            {
                Destination = ship.Destination,
                CaptureRadius = ship.CaptureRadius > 0f ? ship.CaptureRadius : setup.Sim.CaptureRadius,
                ShipClearance = setup.Sim.ShipClearance,
                StepSecs = setup.Sim.StepSecs,
                MaxSteps = StepBudget(),
                Zones = log.Zones
            };

            launch.LaunchSpeed = setup.LaunchSpeed;
            if (buffer == null)
                return launch.Simulate(field, ship.Origin, ship.Destination, settings, integrator);

            return integrator.Integrate(
                field, ship.Origin,
                launch.BuildLaunch(ship.Origin, ship.Destination), settings, buffer);
        }

        private void Recompute()
        {
            RestorePristine();
            log.Rebuild(setup.Sim.ZoneEffectGain);
            ApplyZones();
            SourceConstraints.Apply(positions, scales, specs, setup.Sim.SeparationScale);
        }

        private void RestorePristine()
        {
            for (int i = 0; i < positions.Length; i++)
            {
                positions[i] = setup.Sources[i].Home;
                scales[i] = setup.Sources[i].InitialScale;
                specs[i] = setup.Sources[i];
            }
        }

        private void ApplyZones()
        {
            IReadOnlyList<SpaceZone> zones = log.Zones;
            for (int i = 0; i < zones.Count; i++)
                zones[i].ApplyTo(positions, scales, specs);
        }

        private int StepBudget() =>
            PuzzleStepBudget.Scaled(setup.MaxSteps, PuzzleStepBudget.ZoneFactor(log.Zones));
    }
}
