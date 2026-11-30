using System.Collections.Generic;
using DigitalLove.Global;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    public class NodeBody : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int RimIntensityId = Shader.PropertyToID("_RimIntensity");

        [SerializeField] private Transform body;
        [SerializeField] private List<Renderer> renderers;
        [Tooltip("How much the arrival pulse swells the body's radius.")]
        [SerializeField] private float pulseSwell = 0.12f;
        [Tooltip("Rim glow added at the peak of the arrival pulse.")]
        [SerializeField] private float pulseRim = 1.6f;
        [Tooltip("Marks drawn with the body, such as an endpoint's ring. The route colour (in a job) " +
                 "and tints paint both the body and the marks.")]
        [SerializeField] private List<Renderer> marks = new();
        [Tooltip("Base colour of the marks when no route colour is applied.")]
        [SerializeField] private ColorValue markColor;
        [Tooltip("Anchored bodies' clamps. They wear the active body's material and colour.")]
        [SerializeField] private List<Renderer> anchorMarks = new();
        [Tooltip("Repulsor bodies' mark, drawn apart from the anchor ring.")]
        [SerializeField] private List<Renderer> pushMarks = new();
        [Tooltip("Colour of the push mark when the body is neither tinted nor faded.")]
        [SerializeField] private ColorValue pushColor;

        private Renderer activeRenderer;
        private MaterialPropertyBlock tintBlock;
        private bool visible = true;
        private bool marksShown = true;
        private NodeBodyMarks bodyMarks;
        private float radius = 0.1f;
        private Color baseColor = Color.white;
        private Color routeColor = Color.white;
        private Color tintColor = Color.white;
        private bool hasRouteColor;
        private bool hasTint;

        private NodeBodyMarks BodyMarks => bodyMarks ??=
            new NodeBodyMarks(anchorMarks, pushMarks, pushColor);

        public bool IsAnchored => BodyMarks.Look.Anchored;

        public bool IsAnchorMarkShown => BodyMarks.IsAnchorShown;

        public Material AnchorMarkMaterial => BodyMarks.AnchorMaterial;

        public Material BodyMaterial => activeRenderer != null ? activeRenderer.sharedMaterial : null;

        public bool IsPushed => BodyMarks.Look.Pushed;

        public void Init(float radius, int variantSeed)
        {
            SetRadius(radius);
            SetActiveRendererBySeed(variantSeed);
        }

        public void SetRadius(float value)
        {
            radius = value;
            body.localScale = new Vector3(radius, radius, radius);
        }

        public void SetPulse(float amount)
        {
            float pulse = Mathf.Clamp01(amount);
            body.localScale = new Vector3(radius, radius, radius) * (1f + pulse * pulseSwell);
            if (activeRenderer == null)
                return;

            activeRenderer.GetPropertyBlock(TintBlock);
            TintBlock.SetFloat(RimIntensityId, pulse * pulseRim);
            activeRenderer.SetPropertyBlock(TintBlock);
        }

        public void SetVisible(bool value)
        {
            visible = value;
            if (activeRenderer != null)
                activeRenderer.enabled = value;
            ApplyMarksEnabled();
        }

        // Hides the marks (an endpoint's ring) while the body stays, as on a map preview.
        public void SetMarksShown(bool shown)
        {
            marksShown = shown;
            ApplyMarksEnabled();
        }

        public void SetLook(FieldPlanetLook look)
        {
            BodyMarks.SetLook(look);
            ApplyMarksEnabled();
            ApplyBaseColor();
        }

        private void ApplyMarksEnabled()
        {
            for (int i = 0; i < marks.Count; i++)
                marks[i].enabled = visible && marksShown;

            BodyMarks.SetEnabled(visible, marksShown);
        }

        private void SetActiveRendererBySeed(int seed)
        {
            if (renderers == null || renderers.Count == 0)
                return;

            int startIndex = (int)((uint)seed % (uint)renderers.Count);
            for (int i = 0; i < renderers.Count; i++)
            {
                int index = (startIndex + i) % renderers.Count;
                if (renderers[index] == null)
                    continue;

                SetActiveRenderer(index);
                return;
            }
        }

        private void SetActiveRenderer(int index)
        {
            for (int i = 0; i < renderers.Count; i++)
            {
                if (renderers[i] != null)
                    renderers[i].gameObject.SetActive(i == index);
            }
            activeRenderer = renderers[index];
            baseColor = BaseColorOf(activeRenderer);
            BodyMarks.UseBodyMaterial(activeRenderer.sharedMaterial);
            activeRenderer.enabled = visible;
            ApplyBaseColor();
        }

        private void EnsureReadyForRouteColor()
        {
            if (activeRenderer != null || renderers == null || renderers.Count == 0)
                return;

            for (int i = 0; i < renderers.Count; i++)
            {
                if (renderers[i] == null)
                    continue;

                SetActiveRenderer(i);
                return;
            }
        }

        public void SetRouteColor(Color color)
        {
            EnsureReadyForRouteColor();
            routeColor = color;
            hasRouteColor = true;
            ApplyBaseColor();
        }

        public void ClearRouteColor()
        {
            hasRouteColor = false;
            ApplyBaseColor();
        }

        public void SetTint(Color color)
        {
            tintColor = color;
            hasTint = true;
            ApplyBaseColor();
        }

        public void ClearTint()
        {
            hasTint = false;
            ApplyBaseColor();
        }

        private void ApplyBaseColor()
        {
            if (activeRenderer != null)
                Paint(activeRenderer, ColorFor(baseColor));

            for (int i = 0; i < marks.Count; i++)
                Paint(marks[i], ColorFor(markColor.value));

            BodyMarks.Paint(ColorFor(baseColor), hasTint, tintColor, TintBlock);
        }

        private Color ColorFor(Color own)
        {
            if (hasTint)
                return tintColor;

            return hasRouteColor ? routeColor : own;
        }

        private MaterialPropertyBlock TintBlock => tintBlock ??= new MaterialPropertyBlock();

        private void Paint(Renderer target, Color color) => RendererColor.Paint(target, color, TintBlock);

        private static Color BaseColorOf(Renderer renderer)
        {
            Material material = renderer.sharedMaterial;
            if (material == null)
                return Color.white;

            if (material.HasProperty(BaseColorId))
                return material.GetColor(BaseColorId);

            // Custom shaders (the sun's corona) may carry neither colour property.
            return material.HasProperty(ColorId) ? material.GetColor(ColorId) : Color.white;
        }
    }
}
