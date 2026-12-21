using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // How the reactor shows the convoy closing in, and how a run's end looks in the world. Danger runs from 0 at the
    // tension time before impact to 1 at impact; the reactor's pulse, glow, the red screen edges and the alarm's beat
    // follow it. Times are seconds, sizes world units.
    [CreateAssetMenu(menuName = GameMenus.Root + "Reactor Fx Config", fileName = nameof(ReactorFxConfig))]
    public sealed class ReactorFxConfig : ScriptableObject
    {
        [Header("Tension")]
        [SerializeField]
        [Range(1f, 40f)]
        [Tooltip("Seconds before impact the tension starts.")]
        private float _tensionTime = 12f;

        [SerializeField]
        [Range(0.1f, 5f)]
        [Tooltip("Reactor pulses a second with no danger.")]
        private float _calmPulseRate = 0.6f;

        [SerializeField]
        [Range(0.1f, 10f)]
        [Tooltip("Reactor pulses a second at impact.")]
        private float _dangerPulseRate = 4f;

        [SerializeField]
        [Range(0f, 3f)]
        [Tooltip("Radius of the reactor's red glow.")]
        private float _glowRadius = 1.1f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Alpha of the reactor's glow at impact.")]
        private float _glowAlpha = 0.3f;

        [SerializeField]
        [Range(0f, 2f)]
        [Tooltip("Radius a pulse ring starts from: the reactor's outline.")]
        private float _pulseRadius = 0.4f;

        [SerializeField]
        [Range(0f, 2f)]
        [Tooltip("How far past its start a pulse ring grows.")]
        private float _pulseGrowth = 0.5f;

        [SerializeField]
        [Range(0f, 0.2f)]
        [Tooltip("Width of a pulse ring.")]
        private float _pulseWidth = 0.035f;

        [SerializeField]
        [Range(0f, 2f)]
        [Tooltip("Width of the red band at the screen's edges.")]
        private float _edgeWidth = 0.45f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Alpha of the red band's outer edge at impact.")]
        private float _edgeAlpha = 0.35f;

        [Header("Label and alarm")]
        [SerializeField]
        [Range(1f, 30f)]
        [Tooltip("Seconds before impact the IMPACT label shows and the alarm starts.")]
        private float _labelTime = 6f;

        [SerializeField]
        [Tooltip("Where the label's centre sits from the reactor's centre.")]
        private Vector2 _labelOffset = new Vector2(0.95f, 0f);

        [SerializeField]
        [Range(0.02f, 0.5f)]
        [Tooltip("Height of the label's letters.")]
        private float _labelHeight = 0.13f;

        [SerializeField]
        [Range(0f, 0.1f)]
        [Tooltip("Stroke width of the label's letters.")]
        private float _labelStroke = 0.022f;

        [SerializeField]
        [Range(0.1f, 3f)]
        [Tooltip("Seconds between alarm beeps when the label shows.")]
        private float _beepInterval = 1f;

        [SerializeField]
        [Range(0.05f, 3f)]
        [Tooltip("Seconds between alarm beeps at impact.")]
        private float _beepIntervalLast = 0.25f;

        [Header("Win")]
        [SerializeField]
        [Range(0.05f, 1f)]
        [Tooltip("Game speed of the slow motion after the last robot is destroyed.")]
        private float _winSlowScale = 0.3f;

        [SerializeField]
        [Range(0f, 3f)]
        [Tooltip("Real seconds the win's slow motion lasts.")]
        private float _winSlowTime = 0.6f;

        [SerializeField]
        [Range(0f, 5f)]
        [Tooltip("Size of the last destruction's burst, times a robot's.")]
        private float _winBurst = 2.2f;

        [Header("Loss")]
        [SerializeField]
        [Range(0f, 6f)]
        [Tooltip("Size of the reactor's explosion, times a robot's burst.")]
        private float _lossBurst = 3.5f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Camera shake of the reactor's explosion at its start.")]
        private float _lossShake = 0.25f;

        [SerializeField]
        [Range(0f, 3f)]
        [Tooltip("Real seconds the loss shake takes to die out.")]
        private float _lossShakeTime = 0.7f;

        [Header("Flash")]
        [SerializeField]
        [Range(0f, 4f)]
        [Tooltip("Radius of the glow that flashes at a win's last destruction or at the reactor's explosion.")]
        private float _flashRadius = 0.7f;

        [SerializeField]
        [Range(0.05f, 2f)]
        [Tooltip("Seconds of game time the flash takes to fade.")]
        private float _flashTime = 0.25f;

        public float TensionTime => _tensionTime;

        public float CalmPulseRate => _calmPulseRate;

        public float DangerPulseRate => _dangerPulseRate;

        public float GlowRadius => _glowRadius;

        public float GlowAlpha => _glowAlpha;

        public float PulseRadius => _pulseRadius;

        public float PulseGrowth => _pulseGrowth;

        public float PulseWidth => _pulseWidth;

        public float EdgeWidth => _edgeWidth;

        public float EdgeAlpha => _edgeAlpha;

        public float LabelTime => _labelTime;

        public Vector2 LabelOffset => _labelOffset;

        public float LabelHeight => _labelHeight;

        public float LabelStroke => _labelStroke;

        public float BeepInterval => _beepInterval;

        public float BeepIntervalLast => _beepIntervalLast;

        public float WinSlowScale => _winSlowScale;

        public float WinSlowTime => _winSlowTime;

        public float WinBurst => _winBurst;

        public float LossBurst => _lossBurst;

        public float LossShake => _lossShake;

        public float LossShakeTime => _lossShakeTime;

        public float FlashRadius => _flashRadius;

        public float FlashTime => _flashTime;
    }
}
