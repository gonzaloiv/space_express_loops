using UnityEngine;

namespace DigitalLove.Game.SpaceShaping
{
    // Paints a renderer's colour through a property block, for both the lit and the unlit shaders.
    public static class RendererColor
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        public static void Paint(Renderer target, Color color, MaterialPropertyBlock block)
        {
            target.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            block.SetColor(ColorId, color);
            target.SetPropertyBlock(block);
        }
    }
}
