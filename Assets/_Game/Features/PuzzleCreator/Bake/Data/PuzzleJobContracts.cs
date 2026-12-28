using System.Collections.Generic;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleJobContracts
    {
        // Shipped contracts. Pending entries are authored but not yet shipped.
        public static readonly IReadOnlyList<PuzzleJobContract> All = Join(new[]
        {
            new PuzzleJobContract
            {
                Id = "01_01", Seed = 141, Attempts = 1, PlanetCount = 6, FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunOnChord = false, SunRule = PuzzleSunRule.OutOfZone, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1,
                Translatable = false, NoFail = true, NoGrade = true, NoIntro = true, GrowOnly = true,
                HalfTurn = true, GoalLineKey = "field_goal_reach_planet",
            },
            new PuzzleJobContract
            {
                Id = "01_02", Seed = 20, Attempts = 1, PlanetCount = 6, FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunOnChord = false, SunRule = PuzzleSunRule.CentredGrown, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1,
                Translatable = false, NoFail = false, NoGrade = true,
            },
            new PuzzleJobContract
            {
                Id = "01_03", Seed = 200, Attempts = 1, PlanetCount = 6, FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunOnChord = false, SunRule = PuzzleSunRule.OutOfZone, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 2,
                Translatable = false, NoFail = false, NoGrade = false,
            },
            // Retuned 2026-12-01: seed 158 widens the answer window to 0.166 from 0.080, so the
            // job asks where to put the cube rather than for a fine touch.
            new PuzzleJobContract
            {
                Id = "01_04", Seed = 158, Attempts = 1, PlanetCount = 8, FieldShape = PuzzleFieldShape.Spiral,
                HasSun = true, SunOnChord = false, SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 2,
                Translatable = true, StartRule = PuzzleStartRule.FieldCentre,
                NoFail = false, NoGrade = false,
            },
            new PuzzleJobContract
            {
                Id = "01_05", Seed = 140, Attempts = 1, PlanetCount = 10, FieldShape = PuzzleFieldShape.Spiral,
                HasSun = true, SunOnChord = false, SunRule = PuzzleSunRule.OutOfZone, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 2, MinRoutes = 1,
                Translatable = true, NoFail = false, NoGrade = false,
            },
            new PuzzleJobContract
            {
                Id = "01_06", Seed = 19, Attempts = 1, PlanetCount = 10, FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunOnChord = false, SunRule = PuzzleSunRule.OutOfZone, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 2, MinRoutes = 2,
                Translatable = true, NoFail = false, NoGrade = false,
            },
            new PuzzleJobContract
            {
                Id = "01_07", Seed = 65, Attempts = 1, PlanetCount = 12, FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunOnChord = false, SunRule = PuzzleSunRule.InZone, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Curve, Zones = 2, MinRoutes = 2,
                Translatable = true, StartRule = PuzzleStartRule.FieldCentre,
                NoFail = false, NoGrade = false,
            },
            new PuzzleJobContract
            {
                Id = "02_03", Seed = 23, Attempts = 1, PlanetCount = 10, FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Any, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            },
            // Dark (2026-12-01): the sold star, one extra planet. Seed 113 is the widest dark pass
            // (window 0.533) of 161 over 200.
            new PuzzleJobContract
            {
                Id = "02_05", Seed = 113, Attempts = 1, PlanetCount = 13, FieldShape = PuzzleFieldShape.Spiral,
                HasSun = false, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.Any, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Any, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.FanOut,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            },
            new PuzzleJobContract
            {
                Id = "02_06", Seed = 14, Attempts = 1, PlanetCount = 12, FieldShape = PuzzleFieldShape.Spiral,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 0,
                Mechanism = PuzzleMechanism.Any, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Converge,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            },
            // Fleet capstone: three ships from one origin, the chapter's hardest field. Seed 9 shipped
            // with no solved zone under the current physics, so the 2026-11-27 200-seed scan rebaked it.
            // Seed 183 is the widest of four passing seeds (window 0.246); its answer is a 0.50 scale
            // delta at a start 0.241 away, so the high-scramble bounds stay under both.
            new PuzzleJobContract
            {
                Id = "02_09", Seed = 183, Attempts = 1, PlanetCount = 12,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.FanOut,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
                MinScaleDelta = 0.35f, MinStartDistance = 0.15f,
            },
            // Chapter 2 intro: two fixed-cube jobs, baked 2026-11-25. MaxScaleDelta is the widest
            // baked answer's |scale - 1|; tune it by playing.
            new PuzzleJobContract
            {
                Id = "02_01", Seed = 19, Attempts = 1, PlanetCount = 9,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer,
                Mechanism = PuzzleMechanism.Any, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.FanOut,
                Translatable = false, NoFail = false, NoGrade = false, NoIntro = false,
                MaxScaleDelta = 0.5f,
            },
            new PuzzleJobContract
            {
                Id = "02_02", Seed = 6, Attempts = 1, PlanetCount = 9,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer,
                Mechanism = PuzzleMechanism.Any, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = false, NoFail = false, NoGrade = false, NoIntro = false,
                MaxScaleDelta = 0.5f,
            },
            // 02_07: the three-ship Separate job from the jobs row (14 + sun, edge sun). The 2026-11-27
            // 200-seed scan found a field; seed 86 is the widest answer (window 0.397, scale 0.40,
            // start 0.269).
            new PuzzleJobContract
            {
                Id = "02_07", Pending = false, Seed = 86, Attempts = 1, PlanetCount = 14,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer,
                Mechanism = PuzzleMechanism.Curve, Zones = 1, MinRoutes = 1, Ships = 3,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            },
            // Fleet Clear: movable two-ship jobs whose lesson is one blocker shared by both runs, played
            // after the movable fleets and before the capstone. The two-blocker job did not bake.
            new PuzzleJobContract
            {
                Id = "02_04", Pending = false, Seed = 19, Attempts = 1, PlanetCount = 10,
                FieldShape = PuzzleFieldShape.Ring,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            },
            // Parked 2026-11-27: repeats 02_04 (Clear, one blocker shared by both runs). Keep the asset
            // and its lines for a freelance job; the chapter and the shipped check skip it.
            new PuzzleJobContract
            {
                Id = "02_08", Pending = true, Seed = 65, Attempts = 1, PlanetCount = 12,
                FieldShape = PuzzleFieldShape.Cluster,
                HasSun = true, SunPlacement = PuzzleSunPlacement.OffCorridor, SunOnChord = false,
                SunRule = PuzzleSunRule.NoSunAnswer, MinBlockers = 1,
                Mechanism = PuzzleMechanism.Clear, Zones = 1, MinRoutes = 1, Ships = 2,
                Relation = PuzzleShipRelation.Separate,
                Translatable = true, NoFail = false, NoGrade = false, NoIntro = false,
            },
        }, Join(PuzzleChapterThreeContracts.Jobs, PuzzleFreelanceContracts.Jobs));

        public static readonly IReadOnlyList<PuzzleJobContract> Enabled = EnabledJobs();

        // Levels placed by hand rather than baked from a contract: the chapter list may include them,
        // and the chapter check does not require a contract or an answer for them.
        public static readonly IReadOnlyList<string> AuthoredByHand = System.Array.Empty<string>();

        private static PuzzleJobContract[] Join(PuzzleJobContract[] first, PuzzleJobContract[] second)
        {
            PuzzleJobContract[] all = new PuzzleJobContract[first.Length + second.Length];
            first.CopyTo(all, 0);
            second.CopyTo(all, first.Length);
            return all;
        }

        private static IReadOnlyList<PuzzleJobContract> EnabledJobs()
        {
            List<PuzzleJobContract> enabled = new List<PuzzleJobContract>();
            for (int i = 0; i < All.Count; i++)
            {
                if (!All[i].Pending)
                    enabled.Add(All[i]);
            }

            return enabled;
        }

        public static bool Has(string id)
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i].Id == id)
                    return true;
            }

            return false;
        }

        public static bool IsAuthoredByHand(string id)
        {
            for (int i = 0; i < AuthoredByHand.Count; i++)
            {
                if (AuthoredByHand[i] == id)
                    return true;
            }

            return false;
        }

        public static bool TryGet(string id, out PuzzleJobContract contract)
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i].Id != id)
                    continue;

                contract = All[i];
                return true;
            }

            contract = default;
            return false;
        }

        public static PuzzleJobContract ById(string id) =>
            TryGet(id, out PuzzleJobContract contract)
                ? contract
                : throw new System.ArgumentException($"Unknown job id {id}");

        public static string ChapterOf(string id)
        {
            int index = id != null ? id.IndexOf('_') : -1;
            return index < 0 ? id : id.Substring(0, index);
        }
    }
}
