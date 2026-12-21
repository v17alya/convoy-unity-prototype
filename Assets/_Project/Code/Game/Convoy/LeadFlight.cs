using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The lead mark's flight from a destroyed lead to the new one: an arc that bows upward, eased in and out.
    public static class LeadFlight
    {
        // t: the share of the flight done, 0..1. The arc's top is height above the straight line's middle at
        // t = 0.5, reached halfway through the flight.
        public static Vector2 At(Vector2 from, Vector2 to, float t, float height)
        {
            float eased = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
            Vector2 control = ((from + to) * 0.5f) + new Vector2(0f, 2f * height);
            float rest = 1f - eased;
            return (rest * rest * from) + (2f * rest * eased * control) + (eased * eased * to);
        }
    }
}
