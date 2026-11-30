using System.Collections.Generic;
using DigitalLove.Global;
using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // A body's broken-body look state and the repulsor's mark. The mark follows the body's
    // visibility; a tint (fade, state dim) wins over the push colour. Endpoint bodies author no push
    // colour, so it is read only for a body that wears the mark. Anchors carry no mark: the body itself
    // turns to stone (NodeBody).
    public sealed class NodeBodyMarks
    {
        private readonly List<Renderer> pushMarks;
        private readonly ColorValue pushColor;
        private FieldPlanetLook look;

        public NodeBodyMarks(List<Renderer> pushMarks, ColorValue pushColor)
        {
            this.pushMarks = pushMarks;
            this.pushColor = pushColor;
        }

        public FieldPlanetLook Look => look;

        public void SetLook(FieldPlanetLook value) => look = value;

        public void SetEnabled(bool visible, bool marksShown)
        {
            for (int i = 0; i < pushMarks.Count; i++)
                pushMarks[i].enabled = visible && marksShown && look.Pushed;
        }

        public void Paint(bool hasTint, Color tint, MaterialPropertyBlock block)
        {
            if (!look.Pushed)
                return;

            Color color = hasTint ? tint : pushColor.value;
            for (int i = 0; i < pushMarks.Count; i++)
                RendererColor.Paint(pushMarks[i], color, block);
        }
    }
}
