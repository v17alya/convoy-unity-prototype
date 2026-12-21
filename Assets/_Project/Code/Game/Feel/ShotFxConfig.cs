using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // How a shot and a hit look: the muzzle flash, the barrel's recoil, the bullets' tracers, the sparks and the
    // damage number at a hit and the HP bar's white trail. Times are seconds of game time, sizes world units.
    [CreateAssetMenu(menuName = GameMenus.Root + "Shot Fx Config", fileName = nameof(ShotFxConfig))]
    public sealed class ShotFxConfig : ScriptableObject
    {
        [Header("Muzzle and recoil")]
        [SerializeField]
        [Range(0.01f, 0.3f)]
        [Tooltip("How long the flash at the barrel's tip lasts.")]
        private float _muzzleTime = 0.06f;

        [SerializeField]
        [Range(0f, 0.5f)]
        [Tooltip("Radius of the muzzle flash's glow.")]
        private float _muzzleRadius = 0.14f;

        [SerializeField]
        [Range(0f, 0.2f)]
        [Tooltip("How far a shot kicks the barrel back along itself.")]
        private float _recoil = 0.035f;

        [SerializeField]
        [Range(0.01f, 0.5f)]
        [Tooltip("How long the barrel takes to come back from a kick.")]
        private float _recoilTime = 0.1f;

        [Header("Tracers")]
        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Length of the fading streak behind a bullet.")]
        private float _tracerLength = 0.3f;

        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("Width of a tracer at the bullet.")]
        private float _tracerWidth = 0.03f;

        [Header("Sparks")]
        [SerializeField]
        [Range(0, 16)]
        [Tooltip("Sparks a hit throws.")]
        private int _sparkCount = 11;

        [SerializeField]
        [Range(0f, 10f)]
        [Tooltip("Top speed of a spark, units a second.")]
        private float _sparkSpeed = 4.5f;

        [SerializeField]
        [Range(0f, 180f)]
        [Tooltip("How far a spark's direction strays either side of straight back at the turret, degrees.")]
        private float _sparkSpread = 60f;

        [SerializeField]
        [Range(0.01f, 1f)]
        [Tooltip("Longest life of a spark.")]
        private float _sparkLife = 0.35f;

        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("Seconds of flight a spark's streak covers.")]
        private float _sparkStreak = 0.035f;

        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("Width of a spark's streak at its start.")]
        private float _sparkWidth = 0.05f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Share of a spark's speed lost per second.")]
        private float _sparkDrag = 0.9f;

        [SerializeField]
        [Range(1f, 4f)]
        [Tooltip("Times the bullet colour's intensity a spark has, so Bloom catches it.")]
        private float _sparkGlow = 2.5f;

        [SerializeField]
        [Range(8, 256)]
        [Tooltip("Most sparks in flight at once.")]
        private int _sparkCapacity = 128;

        [Header("Impact pop")]
        [SerializeField]
        [Range(0.02f, 0.5f)]
        [Tooltip("How long the flash at the hit point lasts.")]
        private float _popTime = 0.1f;

        [SerializeField]
        [Range(0f, 0.5f)]
        [Tooltip("Radius the pop's ring grows to; its disc starts at half of it.")]
        private float _popRadius = 0.2f;

        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("Width of the pop's ring.")]
        private float _popWidth = 0.03f;

        [SerializeField]
        [Range(1f, 4f)]
        [Tooltip("Times the white's intensity the pop has, so Bloom catches it.")]
        private float _popGlow = 2f;

        [Header("Damage number")]
        [SerializeField]
        [Range(0.02f, 0.5f)]
        [Tooltip("Height of the damage number's digits.")]
        private float _numberHeight = 0.12f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("How far the number rises over its life.")]
        private float _numberRise = 0.3f;

        [SerializeField]
        [Range(0.05f, 2f)]
        [Tooltip("How long the number shows; it fades over the second half.")]
        private float _numberLife = 0.55f;

        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("Stroke width of the number's digits.")]
        private float _numberStroke = 0.02f;

        [Header("HP bar trail")]
        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("How long the HP bar's white trail holds the lost HP before it shrinks.")]
        private float _trailDelay = 0.25f;

        [SerializeField]
        [Range(0.1f, 10f)]
        [Tooltip("How fast the trail shrinks, bar lengths a second.")]
        private float _trailSpeed = 1.6f;

        public float MuzzleTime => _muzzleTime;

        public float MuzzleRadius => _muzzleRadius;

        public float Recoil => _recoil;

        public float RecoilTime => _recoilTime;

        public float TracerLength => _tracerLength;

        public float TracerWidth => _tracerWidth;

        public int SparkCount => _sparkCount;

        public float SparkSpeed => _sparkSpeed;

        public float SparkSpread => _sparkSpread;

        public float SparkLife => _sparkLife;

        public float SparkStreak => _sparkStreak;

        public float SparkWidth => _sparkWidth;

        public float SparkDrag => _sparkDrag;

        public float SparkGlow => _sparkGlow;

        public int SparkCapacity => _sparkCapacity;

        public float PopTime => _popTime;

        public float PopRadius => _popRadius;

        public float PopWidth => _popWidth;

        public float PopGlow => _popGlow;

        public float NumberHeight => _numberHeight;

        public float NumberRise => _numberRise;

        public float NumberLife => _numberLife;

        public float NumberStroke => _numberStroke;

        public float TrailDelay => _trailDelay;

        public float TrailSpeed => _trailSpeed;
    }
}
