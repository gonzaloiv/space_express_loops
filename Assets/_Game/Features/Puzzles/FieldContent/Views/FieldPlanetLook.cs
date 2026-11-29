namespace DigitalLove.Game.SpaceShaping
{
    public readonly struct FieldPlanetLook
    {
        public readonly bool Anchored;
        public readonly bool Pushed;

        public FieldPlanetLook(bool anchored) : this(anchored, false)
        {
        }

        public FieldPlanetLook(bool anchored, bool pushed)
        {
            Anchored = anchored;
            Pushed = pushed;
        }
    }
}
