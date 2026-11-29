using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public readonly struct PuzzleRunPick
    {
        public readonly bool Picked;
        public readonly Vector3 Origin;
        public readonly Vector3 Destination;
        public readonly PuzzleRunReport Report;

        public PuzzleRunPick(
            bool picked, Vector3 origin, Vector3 destination, PuzzleRunReport report)
        {
            Picked = picked;
            Origin = origin;
            Destination = destination;
            Report = report;
        }
    }
}
