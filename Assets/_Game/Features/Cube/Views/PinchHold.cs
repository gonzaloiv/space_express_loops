namespace DigitalLove.Game.SpaceShaping.Cube
{
    public enum PinchHold
    {
        // The fingers are seen apart: the player let go.
        Open,
        // The hand is not tracked: nobody knows, so it is not a release.
        Lost,
        Pinching
    }

    public static class PinchHoldExtensions
    {
        // Two hands as one: either one letting go is a release, and either one lost pauses the scale.
        public static PinchHold With(this PinchHold first, PinchHold second)
        {
            if (first == PinchHold.Open || second == PinchHold.Open)
                return PinchHold.Open;

            return first == PinchHold.Lost || second == PinchHold.Lost ? PinchHold.Lost : PinchHold.Pinching;
        }
    }
}
