namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleFreelanceContracts
    {
        public static readonly PuzzleJobContract[] Jobs =
        {
            new PuzzleJobContract
            {
                Id = "90_01", Pending = false, Seed = 121, Attempts = 1, PlanetCount = 8,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.Centre, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.15f, MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "90_02", Pending = false, Seed = 268, Attempts = 1, PlanetCount = 10,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.Centre, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 2,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.15f, MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "90_03", Pending = false, Seed = 86, Attempts = 1, PlanetCount = 8,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.Centre, SunOnChord = false,
                SunRule = PuzzleSunRule.OutOfZone, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "90_04", Pending = false, Seed = 66, Attempts = 1, PlanetCount = 10,
                FieldShape = PuzzleFieldShape.Spiral,
                HasSun = true, SunPlacement = PuzzleSunPlacement.Centre, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "90_05", Pending = false, Seed = 104, Attempts = 1, PlanetCount = 10,
                FieldShape = PuzzleFieldShape.Spiral,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.OutOfZone, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 2, MinRoutes = 1,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f, MinScaleDelta = 0.15f,
            },
            new PuzzleJobContract
            {
                Id = "90_06", Pending = false, Seed = 167, Attempts = 1, PlanetCount = 10,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "90_07", Pending = false, Seed = 171, Attempts = 1, PlanetCount = 10,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "90_08", Pending = false, Seed = 82, Attempts = 1, PlanetCount = 11,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.FanOut,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "90_09", Pending = false, Seed = 66, Attempts = 1, PlanetCount = 12,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.FanOut,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f,
            },
            // Seed 0 is a real scanned pass for 90_10, not the unpinned placeholder.
            new PuzzleJobContract
            {
                Id = "90_10", Pending = false, Seed = 0, Attempts = 1, PlanetCount = 12,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Converge,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MaxScaleDelta = 0.5f,
            },

            // A repulsor as a Clear, like 03_03: edge sun (a centred sun with Clear cannot meet
            // NoSunAnswer fairly), one zone (pushes bake only at one), one route. No scale-delta floor
            // on the first scan; put 0.35 back only if seeds still pass widely.
            new PuzzleJobContract
            {
                Id = "90_11", Pending = true, Seed = 200, Attempts = 1, PlanetCount = 12,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1, Pushes = 1,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinStartDistance = 0.15f,
            },
            // An anchor as a Curve. Baked 2026-12-02 at one zone, a centred sun and a Cluster field, with a
            // 0.15 scale floor (planned at two zones; it shipped at one, like every chapter-3 anchor).
            new PuzzleJobContract
            {
                Id = "90_12", Pending = true, Seed = 86, Attempts = 1, PlanetCount = 12,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.Centre, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 2, Anchors = 1,
                Translatable = true, StartRule = PuzzleStartRule.FieldCentre,
                NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.15f, MinStartDistance = 0.15f,
            },
            // Dark (the sold star): one planet more than its lit brief; placement and chord go unchecked.
            new PuzzleJobContract
            {
                Id = "90_13", Pending = true, Seed = 98, Attempts = 1, PlanetCount = 13,
                FieldShape = PuzzleFieldShape.Spiral,
                HasSun = false, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.Any, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
            new PuzzleJobContract
            {
                Id = "90_14", Pending = true, Seed = 65, Attempts = 1, PlanetCount = 12,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.15f, MinStartDistance = 0.15f,
            },
            // Seed 0 is a real scanned pass for 90_15, not the unpinned placeholder.
            new PuzzleJobContract
            {
                Id = "90_15", Pending = true, Seed = 0, Attempts = 1, PlanetCount = 14,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.FanOut,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
            new PuzzleJobContract
            {
                Id = "90_16", Pending = true, Seed = 96, Attempts = 1, PlanetCount = 14,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
            // Dark (the sold star): one planet more than its lit brief; placement and chord go unchecked.
            new PuzzleJobContract
            {
                Id = "90_17", Pending = true, Seed = 145, Attempts = 1, PlanetCount = 15,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = false, SunPlacement = PuzzleSunPlacement.Centre, SunOnChord = false,
                SunRule = PuzzleSunRule.Any, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 2,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.15f, MinStartDistance = 0.15f,
            },
            new PuzzleJobContract
            {
                Id = "90_18", Pending = true, Seed = 197, Attempts = 1, PlanetCount = 14,
                FieldShape = PuzzleFieldShape.Spiral,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
            // Retuned 2026-12-02: as a three-ship Converge Clear on a Cluster with a blocker, 200 seeds
            // gave no pass (196 NoSolution). Keep the three converging ships; any mechanism, no blocker
            // floor, a Spiral field (90_18 passes three ships there). Drop MinScaleDelta next if needed.
            new PuzzleJobContract
            {
                Id = "90_19", Pending = true, Seed = 17, Attempts = 1, PlanetCount = 14,
                FieldShape = PuzzleFieldShape.Spiral,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Any, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.Converge,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
            new PuzzleJobContract
            {
                Id = "90_20", Pending = true, Seed = 47, Attempts = 1, PlanetCount = 16,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.FanOut,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = true,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
        };
    }
}
