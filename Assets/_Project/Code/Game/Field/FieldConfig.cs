using UnityEngine;

namespace ConvoyPrototype.Game.Field
{
    // The playing field in world units: the design frame the camera always shows whole, and the grid behind it.
    // The frame is the 390 × 844 px mockup at 84.4 px per unit.
    [CreateAssetMenu(menuName = GameMenus.Root + "Field Config", fileName = nameof(FieldConfig))]
    public sealed class FieldConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Width and height of the design frame centred at the origin; every screen shows all of it.")]
        private Vector2 _designSize = new Vector2(4.62f, 10f);

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Distance between grid lines.")]
        private float _gridStep = 0.308f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Width of a grid line.")]
        private float _gridLineWidth = 0.0118f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Width and height the grid covers, centred at the origin; enough for the widest and tallest screen.")]
        private Vector2 _gridExtent = new Vector2(12f, 20f);

        [SerializeField]
        [Min(2)]
        [Tooltip("Points the route's spline is baked into, start and end included: the robots move and the route draws along them.")]
        private int _routeSamples = 256;

#if UNITY_EDITOR
        // Raised when the asset is edited, so the camera fit and the grid apply the new sizes at once.
        public event System.Action? Changed;
#endif

        public Vector2 DesignSize => _designSize;

        public float GridStep => _gridStep;

        public float GridLineWidth => _gridLineWidth;

        public Vector2 GridExtent => _gridExtent;

        public int RouteSamples => _routeSamples;

#if UNITY_EDITOR
        private void OnValidate()
        {
            Changed?.Invoke();
        }
#endif
    }
}
