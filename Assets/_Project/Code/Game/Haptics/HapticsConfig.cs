using System;
using UnityEngine;

namespace ConvoyPrototype.Game.Haptics
{
    // Which game events vibrate and the waveform each one plays.
    [CreateAssetMenu(menuName = GameMenus.Root + "Haptics Config", fileName = nameof(HapticsConfig))]
    public sealed class HapticsConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("On a press that starts the run.")]
        private HapticWaveform _tap = new HapticWaveform(new HapticPulse(25, 120));

        [SerializeField]
        [Tooltip("When the convoy is stopped.")]
        private HapticWaveform _success = new HapticWaveform(new HapticPulse(80, 140), new HapticPulse(120, 200, 60));

        [SerializeField]
        [Tooltip("When a module reaches the reactor.")]
        private HapticWaveform _failure = new HapticWaveform(new HapticPulse(60, 255), new HapticPulse(90, 255, 50));

        [SerializeField]
        [Tooltip("When a module is hit.")]
        private HapticWaveform _hit = new HapticWaveform(new HapticPulse(12, 60));

        public HapticWaveform For(HapticPattern pattern)
        {
            return pattern switch
            {
                HapticPattern.Tap => _tap,
                HapticPattern.Success => _success,
                HapticPattern.Failure => _failure,
                HapticPattern.Hit => _hit,
                _ => throw new ArgumentOutOfRangeException(nameof(pattern), pattern, null),
            };
        }
    }
}
