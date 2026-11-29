using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public struct PuzzleBrief
    {
        private const int DefaultMinRoutes = 2;

        public float EndpointClearance;
        public float SunRadius;
        public bool SunScalable;
        public PuzzleSunPlacement SunPlacement;
        public PuzzleSunRule SunRule;
        public bool SunOnChord;
        public bool Translatable;
        public PuzzleStartRule StartRule;
        public int Zones;
        public PuzzleMechanism Mechanism;
        public int MinRoutes;
        public bool Resizable;
        public int Ships;
        public PuzzleShipRelation Relation;
        public int Anchors;
        public int Pushes;
        public bool NoFail;
        public bool NoGrade;
        public bool NoIntro;
        public bool GrowOnly;

        public bool SupportsZones =>
            Zones <= 3;

        public bool IsMulti =>
            Ships > 1;

        // The fleet bake searches role-agnostically and classifies the confirmed answer, so it can ask
        // for Clear (the shrinking lesson), Curve (growing a well), or settle for Any; the single-ship
        // selection owns the rest.
        public bool SupportsFleetRole =>
            Mechanism == PuzzleMechanism.Any || Mechanism == PuzzleMechanism.Clear
            || Mechanism == PuzzleMechanism.Curve;

        public bool RequiresPushes =>
            Pushes > 0 && Mechanism != PuzzleMechanism.Any;

        public static PuzzleBrief From(PuzzleSeed seed, SpaceShapingSettings settings) => new()
        {
            EndpointClearance = settings.endpointClearance,
            SunRadius = seed.EffectiveSunRadius(settings),
            SunScalable = true,
            SunPlacement = seed.sunPlacement,
            SunRule = seed.sunRule,
            SunOnChord = seed.sunOnChord,
            Translatable = seed.translatable,
            StartRule = seed.startRule,
            Zones = Mathf.Max(1, seed.zones),
            Mechanism = seed.mechanism,
            MinRoutes = ResolveMinRoutes(seed),
            Resizable = seed.resizable,
            Ships = Mathf.Max(1, seed.ships),
            Relation = seed.relation,
            Anchors = Mathf.Max(0, seed.anchors),
            Pushes = Mathf.Max(0, seed.pushes),
            NoFail = seed.noFail,
            NoGrade = seed.noGrade,
            NoIntro = seed.noIntro,
            GrowOnly = seed.growOnly
        };

        // The scales the search may use: a grow-only job never shrinks below 1x.
        public PuzzleSimSettings Reach(PuzzleSimSettings settings)
        {
            if (GrowOnly)
                settings.MinScaleFactor = Mathf.Max(settings.MinScaleFactor, 1f);
            return settings;
        }

        private static int ResolveMinRoutes(PuzzleSeed seed)
        {
            if (seed.minRoutes > 0)
                return seed.minRoutes;

            return seed.translatable && Mathf.Max(1, seed.zones) == 1
                ? DefaultMinRoutes
                : 1;
        }
    }
}
