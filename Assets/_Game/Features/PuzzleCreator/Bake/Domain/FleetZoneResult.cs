using System.Collections.Generic;

namespace DigitalLove.Game.SpaceShaping.Creator
{
    // What the off-thread probe found: the zone, the runs it rescues, and the scan the main thread
    // re-uses to confirm them. A body pass carries the chosen ships and any placement failure back.
    public readonly struct FleetZoneResult
    {
        public readonly bool Found;
        public readonly PuzzleZone Zone;
        public readonly List<PuzzleShipRescue> Rescued;
        public readonly PuzzleShipScan Scan;
        public readonly PuzzleShip[] Ships;
        public readonly PuzzleBakeStatus Status;

        public FleetZoneResult(
            bool found, PuzzleZone zone, List<PuzzleShipRescue> rescued, PuzzleShipScan scan,
            PuzzleShip[] ships = null, PuzzleBakeStatus status = PuzzleBakeStatus.Baked)
        {
            Found = found;
            Zone = zone;
            Rescued = rescued;
            Scan = scan;
            Ships = ships;
            Status = status;
        }
    }
}
