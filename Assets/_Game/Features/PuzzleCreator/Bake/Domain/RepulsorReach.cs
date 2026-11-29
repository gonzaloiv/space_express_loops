using DigitalLove.Game.Spatial;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class RepulsorReach
    {
        public const float PushReachFactor = 2.5f;

        public static float Radius(SourceSpec source) =>
            PushReachFactor * source.InitialScale * 0.5f;

        public static float Radius(PuzzleSource source) =>
            PushReachFactor * source.scale * 0.5f;
    }
}
