using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // What the reactor shows at a given time to impact. Danger climbs evenly from 0 at the tension time to 1 at
    // impact; the pulse quickens and the glow brightens with it, and the red edges come in later, with its square.
    // Within the label time the label counts the whole seconds left, rounded up, and the alarm's beeps come closer
    // as impact nears.
    public readonly struct ReactorTension
    {
        private ReactorTension(float danger, float pulseRate, float glowAlpha, float edgeAlpha, bool showsLabel, int labelSeconds, float beepInterval)
        {
            Danger = danger;
            PulseRate = pulseRate;
            GlowAlpha = glowAlpha;
            EdgeAlpha = edgeAlpha;
            ShowsLabel = showsLabel;
            LabelSeconds = labelSeconds;
            BeepInterval = beepInterval;
        }

        public float Danger { get; }

        // Reactor pulses a second.
        public float PulseRate { get; }

        public float GlowAlpha { get; }

        public float EdgeAlpha { get; }

        public bool ShowsLabel { get; }

        public int LabelSeconds { get; }

        public float BeepInterval { get; }

        public static ReactorTension At(float secondsToImpact, ReactorFxConfig config)
        {
            float seconds = Mathf.Max(0f, secondsToImpact);
            float danger = Mathf.Clamp01(1f - (seconds / config.TensionTime));
            bool showsLabel = seconds <= config.LabelTime;
            return new ReactorTension(
                danger,
                Mathf.Lerp(config.CalmPulseRate, config.DangerPulseRate, danger),
                config.GlowAlpha * danger,
                config.EdgeAlpha * danger * danger,
                showsLabel,
                showsLabel ? Mathf.CeilToInt(seconds) : 0,
                Mathf.Lerp(config.BeepIntervalLast, config.BeepInterval, showsLabel ? seconds / config.LabelTime : 1f));
        }
    }
}
