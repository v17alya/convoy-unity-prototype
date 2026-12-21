using System;
using ConvoyPrototype.Game.Audio;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // Shows the end screen once the run is won or lost, with the run's numbers read at that moment (the run clock
    // holds its time from then on), and hides it when the session is ready again. The restart itself is the
    // session's: a tap anywhere, the button included, reaches the game's input. The view is made in the first late
    // tick that finds the document's tree, as the start hint's is.
    public sealed class EndScreenPresenter : ILateTickable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly ScreenRouter _router;
        private readonly GameSession _session;
        private readonly IRunClock _clock;
        private readonly IModuleRoster _roster;
        private readonly IShotStats _shots;
        private readonly IAudioCues _cues;
        private readonly ScreensConfig _config;
        private EndScreenView _view;
        private bool _isShown;

        public EndScreenPresenter(UIDocument document, ScreenRouter router, GameSession session, IRunClock clock, IModuleRoster roster, IShotStats shots, IAudioCues cues, ScreensConfig config)
        {
            _document = document;
            _config = config;
            _router = router;
            _session = session;
            _clock = clock;
            _roster = roster;
            _shots = shots;
            _cues = cues;
            _session.StateChanged += OnSessionStateChanged;
        }

        public void LateTick(float deltaTime)
        {
            if (_view != null || _document.rootVisualElement == null)
            {
                return;
            }

            _view = new EndScreenView(_document.rootVisualElement, _config);
            Show(_view, _session.State);
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
            _view?.Hide(false);
        }

        private void OnSessionStateChanged(SessionState state)
        {
            if (_view == null)
            {
                return;
            }

            // Leaving the end screen is the PLAY AGAIN / TRY AGAIN press, wherever it landed.
            if (state == SessionState.Ready && _isShown)
            {
                _cues.Play(AudioCue.UiClick);
            }

            Show(_view, state);
        }

        private void Show(EndScreenView view, SessionState state)
        {
            bool isShown = state is SessionState.Won or SessionState.Lost;
            bool isRestarted = _isShown && state == SessionState.Ready;
            _isShown = isShown;
            if (isShown)
            {
                view.Show(state == SessionState.Won ? EndKind.Win : EndKind.Loss, ReadStats());
            }
            else
            {
                // A restart is the press, so the button looks pressed only when one came (the guard has passed): a tap, or
                // OK · RESTART from Settings, which restarts the same way.
                view.Hide(isRestarted);
            }

            _router.SetShown(EndScreenView.VeilLayerName, isShown);
            _router.SetShown(EndScreenView.LayerName, isShown);
        }

        private EndStats ReadStats()
        {
            int total = _roster.Total;
            int destroyed = 0;
            for (int i = 0; i < total; i++)
            {
                if (_roster.IsDestroyed(i))
                {
                    destroyed++;
                }
            }

            return new EndStats(_clock.Elapsed, _shots.Fired, _shots.Hits, destroyed, total, _roster.DestroyedByExplosion);
        }
    }
}
