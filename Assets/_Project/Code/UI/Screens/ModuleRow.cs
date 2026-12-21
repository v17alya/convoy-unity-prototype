using UnityEngine;

namespace ConvoyPrototype.UI.Screens
{
    // The geometry of the HUD's module icons: up to a few icons keep the full step, more share the row's width, and
    // every icon is the step less the gap between two.
    public static class ModuleRow
    {
        // The width the steps may take: the room from the row's start to the counter, less the gap kept before the
        // counter, plus the gap the last icon's step holds but doesn't need.
        public static float Width(float room, float counterGap, float gap)
        {
            return Mathf.Max(0f, room - counterGap + gap);
        }

        // The distance from one icon's left edge to the next one's.
        public static float Step(int count, float maxStep, float rowWidth)
        {
            return count <= 0 ? maxStep : Mathf.Min(maxStep, rowWidth / count);
        }

        // An icon's side.
        public static float Size(float step, float gap)
        {
            return Mathf.Max(0f, step - gap);
        }
    }
}
