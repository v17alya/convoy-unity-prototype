using System;
using ConvoyPrototype.Game.Session;
using PrimeTween;

namespace ConvoyPrototype.UI.Screens
{
    // Blends the end backdrop of a win or a loss in when the run ends, on real time so a slow-down at the end
    // doesn't stretch it, and drops both at once when the session is ready again: a restart is instant.
    public sealed class EndBackdropPresenter : IDisposable
    {
        private readonly GameSession _session;
        private readonly EndBackdrop _backdrop;
        private readonly ScreensConfig _config;
        private Tween _blend;
        private EndKind _blending;

        public EndBackdropPresenter(GameSession session, EndBackdrop backdrop, ScreensConfig config)
        {
            _session = session;
            _backdrop = backdrop;
            _config = config;
            _session.StateChanged += OnSessionStateChanged;
            Clear();
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
            _blend.Stop();
        }

        private void OnSessionStateChanged(SessionState state)
        {
            switch (state)
            {
                case SessionState.Won:
                    BlendIn(EndKind.Win);
                    break;
                case SessionState.Lost:
                    BlendIn(EndKind.Loss);
                    break;
                case SessionState.Ready:
                    Clear();
                    break;
            }
        }

        private void BlendIn(EndKind kind)
        {
            Clear();
            float duration = _config.EndBackdropBlend;
            if (duration <= 0f)
            {
                _backdrop.SetWeight(kind, 1f);
                return;
            }

            _blending = kind;
            _blend = Tween.Custom(this, 0f, 1f, duration, static (presenter, weight) => presenter._backdrop.SetWeight(presenter._blending, weight), useUnscaledTime: true);
        }

        private void Clear()
        {
            _blend.Stop();
            _backdrop.SetWeight(EndKind.Win, 0f);
            _backdrop.SetWeight(EndKind.Loss, 0f);
        }
    }
}
