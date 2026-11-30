using System.Collections.Generic;
using DigitalLove.Game.SpaceShaping;

namespace DigitalLove.Game.PuzzleSelection
{
    public readonly struct MapRun
    {
        public MapRun(IReadOnlyList<PuzzleData> levels, RunProgress progress, int focusIndex)
        {
            Levels = levels ?? System.Array.Empty<PuzzleData>();
            Progress = progress;
            FocusIndex = focusIndex;
        }

        public IReadOnlyList<PuzzleData> Levels { get; }

        public RunProgress Progress { get; }

        public int FocusIndex { get; }
    }
}
