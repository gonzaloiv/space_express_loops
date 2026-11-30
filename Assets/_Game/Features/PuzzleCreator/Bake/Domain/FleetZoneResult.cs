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
        public readonly FleetBodyPass Body;

        public FleetZoneResult(
            bool found, PuzzleZone zone, List<PuzzleShipRescue> rescued, PuzzleShipScan scan,
            FleetBodyPass body = default)
        {
            Found = found;
            Zone = zone;
            Rescued = rescued;
            Scan = scan;
            Body = body;
        }

        public PuzzleShip[] Ships => Body.Ships;

        public PuzzleBakeStatus Status => Body.Status;
    }

    // The body pass's own outcome: the chosen ships and why a body pass failed. Grouped so a plain
    // probe's result and a body pass share one constructor. AnchorRank is the eligible anchor the
    // body-aware pass chose, so the confirm re-marks the same one.
    public readonly struct FleetBodyPass
    {
        public readonly PuzzleShip[] Ships;
        public readonly PuzzleBakeStatus Status;
        public readonly int AnchorRank;

        public FleetBodyPass(PuzzleShip[] ships, PuzzleBakeStatus status, int anchorRank = 0)
        {
            Ships = ships;
            Status = status;
            AnchorRank = anchorRank;
        }
    }
}
