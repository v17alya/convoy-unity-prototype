using System;
using ConvoyPrototype.Game.Audio;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // The HUD's gear opens the settings and pauses the game; while they are open the router gives the game no press.
    // The panel edits the tuning's pending copy: closing drops it and resumes, OK applies it, resumes and restarts
    // the run, so the new values take effect from the start hint. The view is made in the first late tick that finds
    // the document's tree, as the start hint's is.
    public sealed class SettingsPresenter : ILateTickable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly ScreenRouter _router;
        private readonly GameSession _session;
        private readonly GamePause _pause;
        private readonly RunTuning _tuning;
        private readonly TuningConfig _config;
        private readonly IAudioCues _cues;
        private SettingsView _view;
        private bool _isOpen;

        public SettingsPresenter(UIDocument document, ScreenRouter router, GameSession session, GamePause pause, RunTuning tuning, TuningConfig config, IAudioCues cues)
        {
            _document = document;
            _router = router;
            _session = session;
            _pause = pause;
            _tuning = tuning;
            _config = config;
            _cues = cues;
        }

        public void LateTick(float deltaTime)
        {
            if (_view != null || _document.rootVisualElement == null)
            {
                return;
            }

            _view = new SettingsView(_document.rootVisualElement);
            _view.SetRanges(_config);
            _view.GearClicked += Open;
            _view.CloseClicked += Close;
            _view.OkClicked += ApplyAndRestart;
            _view.ResetClicked += ResetToDefaults;
            _view.ModeClicked += PickMode;
            _view.SlidersChanged += ReadSliders;
        }

        public void Dispose()
        {
            if (_view != null)
            {
                _view.GearClicked -= Open;
                _view.CloseClicked -= Close;
                _view.OkClicked -= ApplyAndRestart;
                _view.ResetClicked -= ResetToDefaults;
                _view.ModeClicked -= PickMode;
                _view.SlidersChanged -= ReadSliders;
            }
        }

        private void Open()
        {
            if (_isOpen)
            {
                return;
            }

            _isOpen = true;
            _cues.Play(AudioCue.UiClick);
            _tuning.Discard();
            _view.Show(_tuning.Pending);
            _pause.Pause();
            _router.SetShown(SettingsView.LayerName, true);
        }

        private void Close()
        {
            if (!_isOpen)
            {
                return;
            }

            _cues.Play(AudioCue.UiClick);
            _tuning.Discard();
            Hide();
        }

        private void ApplyAndRestart()
        {
            if (!_isOpen)
            {
                return;
            }

            // From the end screen its presenter clicks for the restart, so the press doesn't click twice.
            if (_session.State is not (SessionState.Won or SessionState.Lost))
            {
                _cues.Play(AudioCue.UiClick);
            }

            _tuning.Apply();
            Hide();
            _session.Restart();
        }

        private void Hide()
        {
            _isOpen = false;
            _view.CancelDrags();
            _router.SetShown(SettingsView.LayerName, false);
            _pause.Resume();
        }

        private void ResetToDefaults()
        {
            _cues.Play(AudioCue.UiClick);
            _tuning.ResetPendingToDefaults();
            _view.Show(_tuning.Pending);
        }

        private void PickMode(ControlMode mode)
        {
            _cues.Play(AudioCue.UiClick);
            _tuning.Pending.Mode = mode;
            _view.Show(_tuning.Pending);
        }

        private void ReadSliders()
        {
            _view.ReadInto(_tuning.Pending);
            _view.Show(_tuning.Pending);
        }
    }
}
