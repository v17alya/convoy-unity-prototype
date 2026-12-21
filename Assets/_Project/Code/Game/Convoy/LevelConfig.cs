using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The convoy of a run: which kinds of robots, how far apart, how fast, how far along the route the head starts,
    // how long a hit robot flashes, and how the robots move on the spot: the swell of a hit, the sway and the explosive
    // core's pulse. How many robots and explosives a convoy has is the run's tuning (`TuningConfig`).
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

        [Header("Motion")]
        [SerializeField]
        [Range(0f, 0.5f)]
        [Tooltip("How much a hit swells a robot's body at once, a share of its size.")]
        private float _hitBump = 0.14f;

        [SerializeField]
        [Range(0.01f, 0.5f)]
        [Tooltip("Seconds a hit robot's body takes to settle.")]
        private float _hitBumpTime = 0.12f;

        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("How far a robot sways across the route either side, world units.")]
        private float _swayOffset = 0.012f;

        [SerializeField]
        [Range(0f, 15f)]
        [Tooltip("How far a robot's body rocks either side of its heading, degrees.")]
        private float _swayAngle = 4f;

        [SerializeField]
        [Range(0f, 5f)]
        [Tooltip("Sways a second.")]
        private float _swayFrequency = 1.1f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("How much an explosive's hot core swells at the top of a pulse, a share of its size.")]
        private float _corePulse = 0.3f;

        [SerializeField]
        [Range(0.1f, 10f)]
        [Tooltip("Pulses a second of an explosive's core at full HP.")]
        private float _corePulseRate = 1.2f;

        [SerializeField]
        [Range(0.1f, 20f)]
        [Tooltip("Pulses a second of an explosive's core at its last HP.")]
        private float _corePulseRateLow = 6f;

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

        public float HitBump => _hitBump;

        public float HitBumpTime => _hitBumpTime;

        public float SwayOffset => _swayOffset;

        public float SwayAngle => _swayAngle;

        public float SwayFrequency => _swayFrequency;

        public float CorePulse => _corePulse;

        public float CorePulseRate => _corePulseRate;

        public float CorePulseRateLow => _corePulseRateLow;

#if UNITY_EDITOR
        private void OnValidate()
        {
            Changed?.Invoke();
        }
#endif
    }
}
