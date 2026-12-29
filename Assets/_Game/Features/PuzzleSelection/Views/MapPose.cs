using System;
using DigitalLove.Game.SpaceShaping;
using UnityEngine;

namespace DigitalLove.Game.PuzzleSelection
{
    // The map holds still while the cube travels over it: the map is placed once per visit, centred
    // in front of the player, and the fields fade around wherever the cube is.
    internal class MapPose
    {
        private readonly Transform mapRoot;
        private readonly RunSlotView selectedSlot;
        private readonly Transform cube;
        private readonly ViewPool<RunSlotView> fields;
        private readonly float viewRadius;
        private readonly Action<RunSlotView> applyFieldFade;
        private readonly Vector3 restPosition;
        private Vector3 fadeFocus;
        private float reach = 1f;

        public bool ShowAll { get; set; }

        public float FadeFar => Mathf.Max(viewRadius * mapRoot.lossyScale.x * reach, 0.0001f);

        public float FadeNear => FadeFar * 0.55f;

        public MapPose(
            Transform mapRoot,
            RunSlotView selectedSlot,
            Transform cube,
            ViewPool<RunSlotView> fields,
            float viewRadius)
        {
            this.mapRoot = mapRoot;
            restPosition = mapRoot.localPosition;
            this.selectedSlot = selectedSlot;
            this.cube = cube;
            this.fields = fields;
            this.viewRadius = viewRadius;
            applyFieldFade = ApplyFieldFade;
        }

        // Places the selected job on its node and the whole map centred in front of the player; the
        // layout's span is centred on the map's origin, not every system. It rests where the scene puts
        // it, a little further away than the job's field.
        public void SetPose(Vector3 node)
        {
            PlaceSelected(node);
            mapRoot.localPosition = restPosition;
        }

        // Entering slides the map until the selected field sits where the job's field opens, so the
        // growing diorama lands on the puzzle instead of jumping to it. t is 0 at rest, 1 entered.
        public void SlideToSelected(float t)
        {
            Vector3 selected = -Vector3.Scale(mapRoot.localScale, selectedSlot.FieldMapPosition);
            mapRoot.localPosition = Vector3.Lerp(restPosition, selected, Mathf.SmoothStep(0f, 1f, t));
        }

        public void PlaceSelected(Vector3 node)
        {
            selectedSlot.PlaceAt(node);
            ApplyFade();
        }

        // How much of the map stays lit around the cube: 1 is the full view, 0 hides everything but
        // the selected job. Entering a job closes it, so the map fades out as the diorama grows.
        public void SetReach(float value)
        {
            reach = Mathf.Clamp01(value);
            ApplyFade();
        }

        public void ApplyFade()
        {
            if (ShowAll)
            {
                fields.ForEachFrom(0, field => field.ClearMapFade());
                return;
            }

            fadeFocus = cube.position;
            fields.ForEachFrom(0, applyFieldFade);
        }

        private void ApplyFieldFade(RunSlotView field) =>
            field.SetMapFade(fadeFocus, FadeNear, FadeFar);
    }
}
