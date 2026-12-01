using System.Collections.Generic;
using DigitalLove.Game.SpaceShaping;

namespace DigitalLove.Game.PuzzleSelection
{
    public readonly struct MapRun
    {
        public MapRun(
            IReadOnlyList<PuzzleData> levels, RunProgress progress, int focusIndex,
            int futureSize = 0)
        {
            Levels = levels ?? System.Array.Empty<PuzzleData>();
            Progress = progress;
            FocusIndex = focusIndex;
            FutureSize = futureSize;
        }

        public IReadOnlyList<PuzzleData> Levels { get; }

        public RunProgress Progress { get; }

        public int FocusIndex { get; }

        // The unmapped system's share of the arc, reserved from the ending on; 0 is none.
        public int FutureSize { get; }
    }
}
