using UnityEngine;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    public static class PuzzleHalfTurn
    {
        public static void Apply(PuzzleData puzzle, PuzzleZone[] zones)
        {
            puzzle.origin = Turn(puzzle.origin);
            puzzle.destination = Turn(puzzle.destination);
            puzzle.zoneCentre = Turn(puzzle.zoneCentre);
            TurnFrames(puzzle.frames);
            TurnSources(puzzle.sources);
            TurnShips(puzzle.ships);
            TurnZones(zones);
        }

        private static Vector3 Turn(Vector3 point) => new(-point.x, point.y, -point.z);

        private static void TurnFrames(PuzzleFrame[] frames)
        {
            if (frames == null)
                return;

            for (int i = 0; i < frames.Length; i++)
                frames[i].centre = Turn(frames[i].centre);
        }

        private static void TurnSources(PuzzleSource[] sources)
        {
            if (sources == null)
                return;

            for (int i = 0; i < sources.Length; i++)
                sources[i].home = Turn(sources[i].home);
        }

        private static void TurnShips(PuzzleShip[] ships)
        {
            if (ships == null)
                return;

            for (int i = 0; i < ships.Length; i++)
            {
                ships[i].origin = Turn(ships[i].origin);
                ships[i].destination = Turn(ships[i].destination);
            }
        }

        private static void TurnZones(PuzzleZone[] zones)
        {
            if (zones == null)
                return;

            for (int i = 0; i < zones.Length; i++)
                zones[i].centre = Turn(zones[i].centre);
        }
    }
}
