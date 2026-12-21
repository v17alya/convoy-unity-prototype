using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The convoy of a run: how many robots, which kinds, how far apart, how fast, and how far along the route the
    // head starts.
    [CreateAssetMenu(menuName = GameMenus.Root + "Level Config", fileName = nameof(LevelConfig))]
    public sealed class LevelConfig : ScriptableObject
    {
        [SerializeField]
        [Min(1)]
        [Tooltip("Fewest robots in a convoy.")]
        private int _minRobots = 6;

        [SerializeField]
        [Min(1)]
        [Tooltip("Most robots in a convoy.")]
        private int _maxRobots = 8;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Chance that a robot is armored rather than light.")]
        private float _armoredShare = 0.4f;

        [SerializeField]
        private RobotConfig _light = null!;

        [SerializeField]
        private RobotConfig _armored = null!;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Distance along the route between neighbouring robots, world units.")]
        private float _spacing = 0.403f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("World units per second along the route. The default brings the head to the reactor in about 40 s.")]
        private float _speed = 0.365f;

        [SerializeField]
        [Tooltip("Distance along the route where the head starts, world units; the rest of the chain trails behind it.")]
        private float _headStart = 3.55f;

#if UNITY_EDITOR
        // Raised when the asset is edited, so the chain waiting for the first press is rolled again with the new values.
        public event System.Action? Changed;
#endif

        public int MinRobots => _minRobots;

        public int MaxRobots => _maxRobots;

        public float ArmoredShare => _armoredShare;

        public RobotConfig Light => _light;

        public RobotConfig Armored => _armored;

        public float Spacing => _spacing;

        public float Speed => _speed;

        public float HeadStart => _headStart;

        private void OnValidate()
        {
            _minRobots = Mathf.Max(1, _minRobots);
            _maxRobots = Mathf.Max(_minRobots, _maxRobots);
#if UNITY_EDITOR
            Changed?.Invoke();
#endif
        }
    }
}
