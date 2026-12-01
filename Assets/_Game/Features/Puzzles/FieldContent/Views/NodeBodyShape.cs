using System.Collections.Generic;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // The body's silhouette and material: one planet variant, or its rock when the body is anchored.
    // A pooled body may be reused across jobs, so every swap keeps the variant's own material and
    // can be undone.
    public sealed class NodeBodyShape
    {
        private readonly List<Renderer> planets;
        private readonly List<Renderer> rocks;
        private readonly List<Material> ownMaterials;
        private readonly List<Material> greyMaterials;
        private readonly Material paleMaterial;

        // About one plain body in three wears the grey copy of its variant. Evenly spread across the
        // source indices and one of each variant per nine, so a field always has some variety.
        public const int GreyEvery = 3;

        private int index;
        private bool grey;
        private bool anchored;
        private bool pushed;
        private bool visible = true;

        public NodeBodyShape(
            List<Renderer> planets, List<Renderer> rocks, List<Material> greyMaterials,
            Material paleMaterial)
        {
            this.planets = planets;
            this.rocks = rocks;
            this.greyMaterials = greyMaterials;
            this.paleMaterial = paleMaterial;
            int count = planets.Count;
            ownMaterials = new List<Material>(count);
            for (int i = 0; i < count; i++)
                ownMaterials.Add(planets[i] != null ? planets[i].sharedMaterial : null);
        }

        public Renderer Active { get; private set; }

        public void Select(int seed)
        {
            int start = (int)((uint)seed % (uint)planets.Count);
            for (int i = 0; i < planets.Count; i++)
            {
                int candidate = (start + i) % planets.Count;
                if (planets[candidate] == null)
                    continue;

                index = candidate;
                grey = IsGrey(seed) && index < greyMaterials.Count;
                Apply();
                return;
            }
        }

        public void SetLook(bool isAnchored, bool isPushed)
        {
            anchored = isAnchored;
            pushed = isPushed;
            Apply();
        }

        public void SetVisible(bool value)
        {
            visible = value;
            ApplyVisibility();
        }

        private void Apply()
        {
            if (index >= planets.Count || planets[index] == null)
                index = FirstPlanet();
            ApplyVisibility();
            ApplyMaterial();
        }

        private void ApplyVisibility()
        {
            for (int i = 0; i < planets.Count; i++)
            {
                if (planets[i] != null)
                    planets[i].gameObject.SetActive(!anchored && i == index);
            }

            for (int i = 0; i < rocks.Count; i++)
            {
                if (rocks[i] != null)
                    rocks[i].gameObject.SetActive(anchored && i == index);
            }

            Active = anchored ? At(rocks, index) : At(planets, index);
            if (Active != null)
                Active.enabled = visible;
        }

        private void ApplyMaterial()
        {
            if (anchored || Active == null)
                return;

            Material material = pushed
                ? paleMaterial
                : (grey ? greyMaterials[index] : ownMaterials[index]);
            Active.sharedMaterial = material;
        }

        private static bool IsGrey(int seed) =>
            (seed + seed / GreyEvery) % GreyEvery == GreyEvery - 1;

        private int FirstPlanet()
        {
            for (int i = 0; i < planets.Count; i++)
            {
                if (planets[i] != null)
                    return i;
            }

            return 0;
        }

        private static Renderer At(List<Renderer> list, int at) =>
            at < list.Count ? list[at] : null;
    }
}
