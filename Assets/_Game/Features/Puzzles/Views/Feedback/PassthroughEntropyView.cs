using DigitalLove.Global;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // The room as the entropy meter: passthrough greys and darkens with the budget, the pinch in flight
    // included, and takes the danger tint below zero. It recovers as the hands come back.
    public class PassthroughEntropyView : MonoBehaviour
    {
        private const float Epsilon = 0.0001f;

        [SerializeField] private FieldFeedbackSource view;
        [SerializeField] private OVRPassthroughLayer passthrough;
        [SerializeField] private ColorValue danger;
        [SerializeField, Range(0f, 1f)] private float maxSaturationDrop = 0.8f;
        [SerializeField, Range(0f, 1f)] private float maxBrightnessDrop = 0.2f;
        [SerializeField, Range(0f, 1f)] private float maxOpacityDrop = 0.25f;
        [Tooltip("How much of the danger colour the room takes below zero.")]
        [SerializeField, Range(0f, 1f)] private float dangerTint = 0.6f;
        [Tooltip("Seconds the room takes to go from untouched to fully drained.")]
        [SerializeField, Min(0f)] private float easeSecs = 0.35f;

        private EntropyStrain target;
        private float drain;
        private float tint;
        private bool dirty;
        private float baselineBrightness;
        private float baselineContrast;
        private float baselineSaturation;
        private float baselineOpacity;
        private bool baselineOverride;
        private Vector4 baselineColorScale;

        // Starts at rest: the view still holds the last run's readout until the new job publishes one.
        private void OnEnable()
        {
            view.ReadoutChanged += OnReadoutChanged;
            baselineBrightness = passthrough.colorMapEditorBrightness;
            baselineContrast = passthrough.colorMapEditorContrast;
            baselineSaturation = passthrough.colorMapEditorSaturation;
            baselineOpacity = passthrough.textureOpacity;
            baselineOverride = passthrough.overridePerLayerColorScaleAndOffset;
            baselineColorScale = passthrough.colorScale;
            target = default;
            drain = 0f;
            tint = 0f;
            dirty = false;
        }

        private void OnDisable()
        {
            view.ReadoutChanged -= OnReadoutChanged;
            if (!passthrough.isActiveAndEnabled)
                return;

            passthrough.SetBrightnessContrastSaturation(
                baselineBrightness, baselineContrast, baselineSaturation);
            passthrough.textureOpacity = baselineOpacity;
            passthrough.overridePerLayerColorScaleAndOffset = baselineOverride;
            passthrough.colorScale = baselineColorScale;
        }

        private void Update()
        {
            drain = Ease(drain, target.Drain);
            tint = Ease(tint, target.Danger);
            if (dirty && passthrough.isActiveAndEnabled)
                Apply();
        }

        private void OnReadoutChanged(PuzzleReadout readout) => target = EntropyStrain.From(readout);

        private float Ease(float value, float to)
        {
            if (Mathf.Abs(value - to) < Epsilon)
                return value;

            dirty = true;
            return Mathf.MoveTowards(value, to, easeSecs > 0f ? Time.deltaTime / easeSecs : 1f);
        }

        private void Apply()
        {
            dirty = false;
            passthrough.SetBrightnessContrastSaturation(
                baselineBrightness - maxBrightnessDrop * drain,
                baselineContrast,
                baselineSaturation - maxSaturationDrop * drain);
            passthrough.textureOpacity = baselineOpacity - maxOpacityDrop * drain;
            passthrough.overridePerLayerColorScaleAndOffset = true;
            Color color = Color.Lerp(Color.white, danger.value, tint * dangerTint);
            passthrough.colorScale = Vector4.Scale(
                baselineColorScale, new Vector4(color.r, color.g, color.b, 1f));
        }
    }
}
