using UnityEngine;

namespace ConvoyPrototype.UI.Screens
{
    // How far the safe rect's edges sit inside the root's, in panel space (top-left origin). An edge of the safe rect
    // outside the root insets nothing.
    public readonly struct SafeInsets
    {
        public SafeInsets(float left, float top, float right, float bottom)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }

        public float Left { get; }
        public float Top { get; }
        public float Right { get; }
        public float Bottom { get; }

        public static SafeInsets Of(Vector2 safeTopLeft, Vector2 safeBottomRight, Rect root)
        {
            return new SafeInsets(
                Mathf.Max(0f, safeTopLeft.x - root.xMin),
                Mathf.Max(0f, safeTopLeft.y - root.yMin),
                Mathf.Max(0f, root.xMax - safeBottomRight.x),
                Mathf.Max(0f, root.yMax - safeBottomRight.y));
        }
    }
}
