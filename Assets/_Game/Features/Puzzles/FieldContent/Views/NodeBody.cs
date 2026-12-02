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
        [Tooltip("An anchored body's rock, one per entry in Renderers, in the same order.")]
        [SerializeField] private List<Renderer> rocks = new();
        [Tooltip("A plain body's grey material, one per entry in Renderers, in the same order.")]
        [SerializeField] private List<Material> greyMaterials = new();
        [Tooltip("A repulsor body's own model: a spiked body, so it reads apart from the planets. " +
                 "Empty on bodies that never push (endpoints, the sun).")]
        [SerializeField] private Renderer repulsor;
        [Tooltip("How much darker a body may be than its material, picked per body from its seed " +
                 "(0 = none), so a field has more than two shades. Zero on the sun and endpoints.")]
        [SerializeField, Range(0f, 0.5f)] private float shadeNoise;

        private NodeBodyShape shape;
        private FieldPlanetLook look;
        private MaterialPropertyBlock tintBlock;
        private bool visible = true;
        private bool marksShown = true;
        private float radius = 0.1f;
        private float pulse;
        private Color baseColor = Color.white;
        private Color routeColor = Color.white;
        private Color tintColor = Color.white;
        private bool hasRouteColor;
        private bool hasTint;
        private float shade = 1f;

        private NodeBodyShape Shape => shape ??= new NodeBodyShape(renderers, rocks, greyMaterials, repulsor);

        public bool IsAnchored => look.Anchored;

        public Material BodyMaterial => Shape.Active != null ? Shape.Active.sharedMaterial : null;

        public bool IsPushed => look.Pushed;

        public void Init(float radius, int variantSeed)
        {
            SetRadius(radius);
            Shape.Select(variantSeed);
            shade = 1f - shadeNoise * Noise01(variantSeed);
            Repaint();
        }

        // A stable value in [0, 1] per seed, spread so neighbouring seeds land far apart.
        private static float Noise01(int seed)
        {
            uint hash = unchecked((uint)seed * 2654435761u);
            hash ^= hash >> 16;
            return (hash & 0xFFFF) / 65535f;
        }

        public void SetRadius(float value)
        {
            radius = value;
            body.localScale = new Vector3(radius, radius, radius);
        }

        public void SetPulse(float amount)
        {
            pulse = Mathf.Clamp01(amount);
            body.localScale = new Vector3(radius, radius, radius) * (1f + pulse * pulseSwell);
            ApplyRim();
        }

        public void SetVisible(bool value)
        {
            visible = value;
            Shape.SetVisible(value);
            ApplyMarksEnabled();
        }

        // Hides the marks (an endpoint's ring) while the body stays, as on a map preview.
        public void SetMarksShown(bool shown)
        {
            marksShown = shown;
            ApplyMarksEnabled();
        }

        public void SetLook(FieldPlanetLook value)
        {
            look = value;
            Shape.SetLook(look.Anchored, look.Pushed);
            ApplyMarksEnabled();
            Repaint();
        }

        // A variant or grey pick swaps the material; the cached base colour must follow it, or a
        // pooled body paints the previous material's colour onto the new one.
        private void Repaint()
        {
            Color own = BaseColorOf(Shape.Active);
            baseColor = new Color(own.r * shade, own.g * shade, own.b * shade, own.a);
            ApplyBaseColor();
        }

        private void ApplyMarksEnabled()
        {
            for (int i = 0; i < marks.Count; i++)
                marks[i].enabled = visible && marksShown;
        }

        public void SetRouteColor(Color color)
        {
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
            Renderer active = Shape.Active;
            if (active != null)
                Paint(active, ColorFor(baseColor));

            for (int i = 0; i < marks.Count; i++)
                Paint(marks[i], ColorFor(markColor.value));

            ApplyRim();
        }

        // The material's own rim plus the pulse's share: a property block would otherwise hold a
        // stale rim across a material swap (a pale repulsor losing its glow after a reused spawn).
        private void ApplyRim()
        {
            Renderer active = Shape.Active;
            if (active == null)
                return;

            active.GetPropertyBlock(TintBlock);
            TintBlock.SetFloat(RimIntensityId, MaterialRim(active) + pulse * pulseRim);
            active.SetPropertyBlock(TintBlock);
        }

        private static float MaterialRim(Renderer renderer)
        {
            Material material = renderer.sharedMaterial;
            return material != null && material.HasProperty(RimIntensityId)
                ? material.GetFloat(RimIntensityId)
                : 0f;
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
            if (renderer == null)
                return Color.white;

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
