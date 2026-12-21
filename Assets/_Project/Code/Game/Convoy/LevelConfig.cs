using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The convoy of a run: which kinds of robots, how far apart, how fast, how far along the route the head starts,
    // how long a hit robot flashes. How many robots and explosives a convoy has is the run's tuning (`TuningConfig`).
    [CreateAssetMenu(menuName = GameMenus.Root + "Level Config", fileName = nameof(LevelConfig))]
    public sealed class LevelConfig : ScriptableObject
    {
        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Chance that a robot is armored rather than light.")]
        private float _armoredShare = 0.4f;

        [SerializeField]
        private RobotConfig _light = null!;

        [SerializeField]
        private RobotConfig _armored = null!;

        [SerializeField]
        private RobotConfig _explosive = null!;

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

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Seconds a hit robot flashes white.")]
        private float _hitFlashTime = 0.08f;

#if UNITY_EDITOR
        // Raised when the asset is edited, so the chain waiting for the first press is rolled again with the new values.
        public event System.Action? Changed;
#endif

        public float ArmoredShare => _armoredShare;

        public RobotConfig Light => _light;

        public RobotConfig Armored => _armored;

        public RobotConfig Explosive => _explosive;

        public float Spacing => _spacing;

        public float Speed => _speed;

        public float HeadStart => _headStart;

        public float HitFlashTime => _hitFlashTime;

#if UNITY_EDITOR
        private void OnValidate()
        {
            Changed?.Invoke();
        }
#endif
    }
}
