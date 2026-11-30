using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleCubeRange
    {
        public static void Apply(PuzzleData puzzle, PuzzleBrief brief)
        {
            Range(puzzle.sources, brief, out float min, out float max);
            puzzle.cubeSizeMin = min;
            puzzle.cubeSizeMax = max;
        }

        public static void Range(
            PuzzleSource[] sources, PuzzleBrief brief, out float min, out float max)
        {
            Range(sources, out min, out max);
            if (brief.SunRule != PuzzleSunRule.CentredGrown)
                return;

            float enclosing = PuzzleSunRuleCheck.SunEnclosingSize(brief.SunRadius * 2f);
            max = Mathf.Max(max, enclosing);
            min = Mathf.Max(min, enclosing);
        }

        public static void Range(PuzzleSource[] sources, out float min, out float max)
        {
            float smallest = float.MaxValue;
            float largest = 0f;
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i].fixedMass || sources[i].centreOnly)
                    continue;

                smallest = Mathf.Min(smallest, sources[i].scale);
                largest = Mathf.Max(largest, sources[i].scale);
            }

            if (smallest == float.MaxValue)
            {
                min = 0.02f * PuzzleZoneCandidates.PlanetMargin;
                max = min;
                return;
            }

            min = Mathf.Max(smallest, 0.02f) * PuzzleZoneCandidates.PlanetMargin;
            max = Mathf.Max(largest, 0.02f) * PuzzleZoneCandidates.PlanetMargin;
        }
    }
}
