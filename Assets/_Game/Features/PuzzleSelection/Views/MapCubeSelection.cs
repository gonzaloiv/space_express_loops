using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection
{
    // The selection cube's snap-and-select pass: a drag previews the nearest node, a new node is
    // selected, and the cube snaps back to the selected field. The release keeps the job the card
    // shows unless another is clearly nearer, so it commits to what the player read.
    internal sealed class MapCubeSelection
    {
        private readonly MapCube cube;
        private readonly MapPose pose;
        private readonly MapFieldRenderer fieldView;
        private readonly MapSelectionReadout readout;
        private readonly float stickiness;

        public MapCubeSelection(
            MapCube cube, MapPose pose, MapFieldRenderer fieldView, MapSelectionReadout readout,
            float stickiness)
        {
            this.stickiness = stickiness;
            this.cube = cube;
            this.pose = pose;
            this.fieldView = fieldView;
            this.readout = readout;
        }

        public bool CubeMoved(PuzzleMap map, Transform mapRoot)
        {
            int held = readout.PreviewIndex >= 0 ? readout.PreviewIndex : map.SelectedIndex;
            int nearest = map.NearestTo(mapRoot.InverseTransformPoint(cube.Position), held, stickiness);
            if (nearest >= 0 && nearest != map.SelectedIndex && map.Select(nearest))
            {
                RenderFields(map);
                return true;
            }

            readout.Show(map.Selected);
            return false;
        }

        public void Snap(Vector3 fieldFocus)
        {
            cube.SnapTo(fieldFocus);
            pose.ApplyFade();
        }

        private void RenderFields(PuzzleMap map)
        {
            fieldView.Render(map);
            pose.PlaceSelected(map.Position(map.SelectedIndex));
            cube.SetEnterable(map.CanEnter);
        }
    }
}
