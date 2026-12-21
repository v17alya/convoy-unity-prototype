using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // How hits and destructions feel: the hit-stop, the camera shakes and how often a hit may vibrate. Times are real
    // seconds, amplitudes world units.
    [CreateAssetMenu(menuName = GameMenus.Root + "Feel Config", fileName = nameof(FeelConfig))]
    public sealed class FeelConfig : ScriptableObject
    {
        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("How long game time freezes when a module is destroyed, seconds.")]
        private float _hitStop = 0.04f;

        [SerializeField]
        [Range(0f, 0.5f)]
        [Tooltip("Camera shake for a destroyed module: the largest offset at its start, world units.")]
        private float _destroyShake = 0.05f;

        [SerializeField]
        [Range(0f, 2f)]
        [Tooltip("How long the shake for a destroyed module takes to die out, seconds.")]
        private float _destroyShakeTime = 0.2f;

        [SerializeField]
        [Range(0f, 0.5f)]
        [Tooltip("Camera shake for an explosive's blast: the largest offset at its start, world units.")]
        private float _blastShake = 0.12f;

        [SerializeField]
        [Range(0f, 2f)]
        [Tooltip("How long the shake for a blast takes to die out, seconds.")]
        private float _blastShakeTime = 0.35f;

        [SerializeField]
        [Range(1f, 60f)]
        [Tooltip("How fast the shake wobbles, cycles per second.")]
        private float _shakeFrequency = 22f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Shortest time between two hit vibrations; hits in between don't vibrate, seconds.")]
        private float _hitHapticInterval = 0.1f;

        public float HitStop => _hitStop;

        public float DestroyShake => _destroyShake;

        public float DestroyShakeTime => _destroyShakeTime;

        public float BlastShake => _blastShake;

        public float BlastShakeTime => _blastShakeTime;

        public float ShakeFrequency => _shakeFrequency;

        public float HitHapticInterval => _hitHapticInterval;
    }
}
