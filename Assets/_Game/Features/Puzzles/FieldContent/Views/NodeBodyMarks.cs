using System.Collections.Generic;
using DigitalLove.Global;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // A body's broken-body marks: the anchor's clamps and the repulsor's mark. They follow the body's
    // visibility. The clamps wear the body's own material and colour; a tint (fade, state dim) wins
    // over the push mark's colour. Endpoint bodies author no push colour, so it is read only for a
    // body that wears the mark.
    public sealed class NodeBodyMarks
    {
        private readonly List<Renderer> anchorMarks;
        private readonly List<Renderer> pushMarks;
        private readonly ColorValue pushColor;
        private FieldPlanetLook look;

        public NodeBodyMarks(List<Renderer> anchorMarks, List<Renderer> pushMarks, ColorValue pushColor)
        {
            this.anchorMarks = anchorMarks;
            this.pushMarks = pushMarks;
            this.pushColor = pushColor;
        }

        public FieldPlanetLook Look => look;

        public bool IsAnchorShown => look.Anchored && anchorMarks.Count > 0 && anchorMarks[0].enabled;

        public Material AnchorMaterial => anchorMarks.Count > 0 ? anchorMarks[0].sharedMaterial : null;

        public void SetLook(FieldPlanetLook value) => look = value;

        // The clamps take the active body variant's material, so they read as part of the body.
        public void UseBodyMaterial(Material material)
        {
            for (int i = 0; i < anchorMarks.Count; i++)
                anchorMarks[i].sharedMaterial = material;
        }

        public void SetEnabled(bool visible, bool marksShown)
        {
            for (int i = 0; i < anchorMarks.Count; i++)
                anchorMarks[i].enabled = visible && look.Anchored;

            for (int i = 0; i < pushMarks.Count; i++)
                pushMarks[i].enabled = visible && marksShown && look.Pushed;
        }

        public void Paint(Color bodyColor, bool hasTint, Color tint, MaterialPropertyBlock block)
        {
            if (look.Anchored)
                PaintAll(anchorMarks, bodyColor, block);

            if (look.Pushed)
                PaintAll(pushMarks, hasTint ? tint : pushColor.value, block);
        }

        private static void PaintAll(List<Renderer> targets, Color color, MaterialPropertyBlock block)
        {
            for (int i = 0; i < targets.Count; i++)
                RendererColor.Paint(targets[i], color, block);
        }
    }
}
