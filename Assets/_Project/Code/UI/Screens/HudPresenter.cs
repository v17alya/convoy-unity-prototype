using System;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // Shows the run's time and the convoy's modules in the HUD, which the router keeps shown in every state. The
    // timer's text changes only when the shown second does; the modules redraw when the roster says they changed.
    // The view is made in the first late tick that finds the document's tree, as the start hint's is.
    public sealed class HudPresenter : ILateTickable, IDisposable
    {
        private readonly UIDocument _document;
        private readonly IRunClock _clock;
        private readonly IModuleRoster _roster;
        private readonly IReactorDanger _danger;
        private readonly ScreensConfig _config;
        private HudView _view;
        private int _shownSecond = -1;
        private bool _isWarning;
        private float _sinceBeat;
        private int _popFrame;

        public HudPresenter(UIDocument document, IRunClock clock, IModuleRoster roster, IReactorDanger danger, ScreensConfig config)
        {
            _document = document;
            _clock = clock;
            _roster = roster;
            _danger = danger;
            _config = config;
            _roster.Changed += OnRosterChanged;
        }

        public void LateTick(float deltaTime)
        {
            if (_view == null)
            {
                if (_document.rootVisualElement == null)
                {
                    return;
                }

                _view = new HudView(_document.rootVisualElement);
                ShowRoster(_view);
            }

            // The pops of an earlier frame end now, a frame after the panel drew them.
            if (_view.IsPopping && Time.frameCount > _popFrame)
            {
                _view.EndPop();
            }

            int second = HudText.ShownSecond(_clock.Elapsed);
            if (second != _shownSecond)
            {
                _shownSecond = second;
                _view.SetTimer(second);
            }

            UpdateWarning(_view, deltaTime);
        }

        public void Dispose()
        {
            _roster.Changed -= OnRosterChanged;
        }

        // The timer warns while the lead is close to the reactor and beats on game time, so a pause stops the beats. No
        // run played, or a new one, is no warning.
        private void UpdateWarning(HudView view, float deltaTime)
        {
            float secondsLeft = _danger.SecondsToImpact;
            bool isWarning = HudPulse.IsWarning(secondsLeft, _config.TimerWarnSeconds);
            if (isWarning != _isWarning)
            {
                _isWarning = isWarning;
                view.SetDanger(isWarning);

                // The first beat comes with the warning.
                _sinceBeat = float.PositiveInfinity;
            }

            if (!isWarning)
            {
                return;
            }

            float period = HudPulse.Period(secondsLeft, _config.TimerWarnSeconds, _config.PulseSlow, _config.PulseFast);
            if (period <= 0f)
            {
                return;
            }

            _sinceBeat += deltaTime;
            if (_sinceBeat >= period)
            {
                _sinceBeat = 0f;
                view.Beat();
            }
        }

        private void OnRosterChanged()
        {
            if (_view != null)
            {
                ShowRoster(_view);
            }
        }

        private void ShowRoster(HudView view)
        {
            int total = _roster.Total;
            int destroyed = 0;
            bool isAnyPopped = false;
            view.SetModuleCount(total);
            for (int i = 0; i < total; i++)
            {
                bool isDestroyed = _roster.IsDestroyed(i);
                if (isDestroyed)
                {
                    destroyed++;
                }

                isAnyPopped |= view.SetModule(i, _roster.IsExplosive(i), isDestroyed);
            }

            view.SetCounter(total - destroyed, total);

            // Modules lost in one frame pop together, and the counter once.
            if (isAnyPopped)
            {
                view.PopCounter();
                _popFrame = Time.frameCount;
            }
        }
    }
}
