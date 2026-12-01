namespace DigitalLove.Game.SpaceShaping.Creator
{
    // Chapter 3, broken bodies: the six rows in docs/design/jobs.md. Every job is movable with an edge
    // sun, like chapter 2. 3-5 and 3-6 ship at one zone (decided 2026-11-30). All six are enabled.
    public static class PuzzleChapterThreeContracts
    {
        public static readonly PuzzleJobContract[] Jobs =
        {
            // 3-1: one anchor on the line; growing a neighbour bends around it. Low scramble.
            Job("03_01", 8, PuzzleFieldShape.Ring, PuzzleMechanism.Curve, anchors: 1, pushes: 0,
                seed: 127, maxScaleDelta: 0.5f),
            // 3-2: one anchor among decoys, dark since 2026-12-01 (the sold star, one extra planet).
            // Seed 181 is the widest dark pass (window 0.503) of 29 over 200.
            new PuzzleJobContract
            {
                Id = "03_02", Pending = false, Seed = 181, Attempts = 1, PlanetCount = 11,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = false, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.Any, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Anchors = 1,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            },
            // 3-3: a repulsor to shrink. Cluster 12: Spiral 10/12 found no usable pass; seed 200 is the
            // widest of three (0.15 window, 0.245 scale delta, 0.29 start).
            Job("03_03", 12, PuzzleFieldShape.Cluster, PuzzleMechanism.Clear, anchors: 0, pushes: 1,
                seed: 200),
            // 3-4: a repulsor to grow. Cluster 12: Spiral 12's only pass (17) was too narrow; seed 127
            // moves 0.29 from the answer with a 0.22 scale delta.
            Job("03_04", 12, PuzzleFieldShape.Cluster, PuzzleMechanism.Curve, anchors: 0, pushes: 1,
                seed: 127),
            // 3-5: both bodies, one zone; the answer must edit the repulsor.
            Job("03_05", 12, PuzzleFieldShape.Cluster, PuzzleMechanism.Clear, anchors: 1, pushes: 1,
                seed: 18),
            // 3-6: the capstone, three ships from one origin at one zone. High scramble, like 02_09.
            new PuzzleJobContract
            {
                Id = "03_06", Pending = false, Seed = 9, Attempts = 1, PlanetCount = 14,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer,
                Mechanism = PuzzleMechanism.Any, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.FanOut, Anchors = 1, Pushes = 1,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
        };

        private static PuzzleJobContract Job(
            string id, int planets, PuzzleFieldShape shape, PuzzleMechanism mechanism, int anchors,
            int pushes, int seed = 1, float maxScaleDelta = 0f) => new()
        {
            Id = id, Pending = false, Seed = seed, Attempts = 1, PlanetCount = planets, FieldShape = shape,
            HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
            SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
            Mechanism = mechanism, Zones = 1, MinRoutes = 1, Anchors = anchors, Pushes = pushes,
            Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            MaxScaleDelta = maxScaleDelta,
        };
    }
}
