using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection
{
    // The next chapter's slot before it exists: a preview on the map's arc, not a job.
    public readonly struct FutureSystem
    {
        public readonly Vector3 Centre;
        public readonly float Radius;

        public FutureSystem(Vector3 centre, float radius)
        {
            Centre = centre;
            Radius = radius;
        }

        public bool Has => Radius > 0f;
    }
}
