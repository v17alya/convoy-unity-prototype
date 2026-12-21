using System;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // Shows the start hint while the session waits for its first press, on the first run and after every restart,
    // in the variant of the applied control mode (settings apply a new one just before they restart).
    // The document's tree may come after the container builds this, so the view is made in the first late tick that
    // finds it; the router, registered before this, has found its layers by then.
    public sealed class StartHintPresenter : ILateTickable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly ScreenRouter _router;
        private readonly GameSession _session;
        private readonly RunTuning _tuning;
        private StartHintView _view;

        public StartHintPresenter(UIDocument document, ScreenRouter router, GameSession session, RunTuning tuning)
        {
            _document = document;
            _router = router;
            _session = session;
            _tuning = tuning;
            _session.StateChanged += OnSessionStateChanged;
        }

        public void LateTick(float deltaTime)
        {
            if (_view != null || _document.rootVisualElement == null)
            {
                return;
            }

            _view = new StartHintView(_document.rootVisualElement);
            Show(_view, _session.State);
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            if (_view != null)
            {
                Show(_view, state);
            }
        }

        private void Show(StartHintView view, SessionState state)
        {
            bool isShown = state == SessionState.Ready;
            _router.SetShown(StartHintView.LayerName, isShown);
            if (isShown)
            {
                view.SetMode(_tuning.Mode);
                view.StartPulse();
            }
            else
            {
                view.StopPulse();
            }
        }
    }
}
