using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // One layer of world shapes drawn again every frame, all in one mesh. Presenters draw into it during their late
    // tick; the flush after them shows the frame's shapes and starts the next frame empty. Colours are vertex
    // colours, the palette's as is.
    public interface IFxCanvas
    {
        // A filled disc whose alpha falls to 0 at the rim.
        void Glow(Vector2 centre, float radius, Color color);

        void Ring(Vector2 centre, float radius, float width, Color color);

        // rotation: degrees of the first corner from +X.
        void Polygon(Vector2 centre, int sides, float radius, float rotation, Color color);

        // A straight stroke whose colour runs from one end's to the other's.
        void Line(Vector2 from, Vector2 to, float width, Color fromColor, Color toColor);

        // A band to the right of the edge from→to, its colour running from the edge colour there to the inner colour
        // at its far side. Its sides are hard, as for a screen-edge tint.
        void Band(Vector2 from, Vector2 to, float width, Color edgeColor, Color innerColor);

        void Flush();
    }
}
