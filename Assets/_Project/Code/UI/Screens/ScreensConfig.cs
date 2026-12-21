using UnityEngine;

namespace ConvoyPrototype.UI.Screens
{
    // How the screens are timed where code, not USS, runs the motion.
    [CreateAssetMenu(menuName = UiMenus.Root + "Screens Config", fileName = nameof(ScreensConfig))]
    public sealed class ScreensConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds the end-screen backdrop takes to blend in on a win or a loss, on real time; 0 shows it at once.")]
        private float _endBackdropBlend = 0.3f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds the end card's numbers take to count from 0 to their value, on real time; 0 shows them at once.")]
        private float _statsCountUp = 0.6f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds after the end screen shows before the numbers start to count: the stats card's delay plus its slide in the end screen's style sheet.")]
        private float _statsCountDelay = 0.45f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds to impact at or below which the HUD timer turns red and beats; 0 turns the warning off.")]
        private float _timerWarnSeconds = 6f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds between the timer's beats at the warning threshold; 0 turns the beat off.")]
        private float _pulseSlow = 0.8f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds between the timer's beats at the moment of impact; 0 turns the beat off.")]
        private float _pulseFast = 0.3f;

        public float EndBackdropBlend => _endBackdropBlend;

        public float StatsCountUp => _statsCountUp;

        public float StatsCountDelay => _statsCountDelay;

        public float TimerWarnSeconds => _timerWarnSeconds;

        public float PulseSlow => _pulseSlow;

        public float PulseFast => _pulseFast;
    }
}
