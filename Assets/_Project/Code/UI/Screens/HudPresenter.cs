using System;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Shared.Ticking;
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
        private HudView _view;
        private int _shownSecond = -1;

        public HudPresenter(UIDocument document, IRunClock clock, IModuleRoster roster)
        {
            _document = document;
            _clock = clock;
            _roster = roster;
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

            int second = HudText.ShownSecond(_clock.Elapsed);
            if (second != _shownSecond)
            {
                _shownSecond = second;
                _view.SetTimer(second);
            }
        }

        public void Dispose()
        {
            _roster.Changed -= OnRosterChanged;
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
            view.SetModuleCount(total);
            for (int i = 0; i < total; i++)
            {
                bool isDestroyed = _roster.IsDestroyed(i);
                if (isDestroyed)
                {
                    destroyed++;
                }

                view.SetModule(i, _roster.IsExplosive(i), isDestroyed);
            }

            view.SetCounter(total - destroyed, total);
        }
    }
}
