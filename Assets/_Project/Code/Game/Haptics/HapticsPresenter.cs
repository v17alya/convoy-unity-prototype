using System;
using ConvoyPrototype.Game.Session;

namespace ConvoyPrototype.Game.Haptics
{
    // Vibrates on the press that starts a run, on a win and on a loss.
    public sealed class HapticsPresenter : IDisposable
    {
        private readonly GameSession _session;
        private readonly IHaptics _haptics;
        private readonly HapticsConfig _config;

        public HapticsPresenter(GameSession session, IHaptics haptics, HapticsConfig config)
        {
            _session = session;
            _haptics = haptics;
            _config = config;
            _session.StateChanged += OnSessionStateChanged;
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            switch (state)
            {
                case SessionState.Playing:
                    Play(HapticPattern.Tap);
                    break;
                case SessionState.Won:
                    Play(HapticPattern.Success);
                    break;
                case SessionState.Lost:
                    Play(HapticPattern.Failure);
                    break;
            }
        }

        private void Play(HapticPattern pattern)
        {
            if (_config.For(pattern).IsOn)
            {
                _haptics.Play(pattern);
            }
        }
    }
}
