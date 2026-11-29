using DigitalLove.Game.Spatial;
using DigitalLove.Game.SpaceShaping;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public sealed class PuzzleSolutionContext
    {
        private const float PushScaleEpsilon = 0.0001f;

        public readonly PuzzleData Puzzle;
        public readonly PuzzleSimSettings Settings;
        public readonly SpaceShapingSetup Setup;
        public readonly bool[] Obstacles;
        public readonly PuzzleMechanism Requested;
        public readonly bool RequiresPushes;

        private PuzzleSolutionContext(
            PuzzleData puzzle, PuzzleSimSettings settings, SpaceShapingSetup setup,
            bool[] obstacles, PuzzleMechanism requested, bool requiresPushes)
        {
            Puzzle = puzzle;
            Settings = settings;
            Setup = setup;
            Obstacles = obstacles;
            Requested = requested;
            RequiresPushes = requiresPushes;
        }

        public static PuzzleSolutionContext Create(
            PuzzleData puzzle, PuzzleSimSettings settings, PuzzleMechanism requested,
            bool requiresPushes)
        {
            SpaceShapingSetup setup = SpaceShapingSetup.Build(puzzle, settings);
            SpaceShapingSession start = new(setup);
            TrajectoryResult[] startResults = start.SimulateAll();
            bool[] obstacles = PuzzleSolutionClassifier.Obstacles(setup, startResults);
            return new PuzzleSolutionContext(
                puzzle, settings, setup, obstacles, requested, requiresPushes);
        }

        public bool AcceptsPushes(PuzzleZone[] zones) =>
            !RequiresPushes || ChangesPushes(zones);

        public bool ChangesPushes(PuzzleZone[] zones)
        {
            if (zones == null || zones.Length == 0)
                return false;

            for (int i = 0; i < Setup.Sources.Length; i++)
            {
                SourceSpec source = Setup.Sources[i];
                if (!source.Pushes || source.FixedMass || source.CentreOnly)
                    continue;

                for (int z = 0; z < zones.Length; z++)
                {
                    float factor = zones[z].ToSpaceZone().FactorAt(source.Home);
                    if (Mathf.Abs(factor - 1f) > PushScaleEpsilon)
                        return true;
                }
            }

            return false;
        }

        public PuzzleSolutionKind Classify(
            SpaceShapingSession solved, TrajectoryResult solvedResult) =>
            PuzzleSolutionClassifier.Classify(
                solved, Setup, Obstacles, new[] { solvedResult });

        public bool Matches(PuzzleSolutionKind kind) =>
            PuzzleSolutionClassifier.Matches(Requested, kind);
    }
}
