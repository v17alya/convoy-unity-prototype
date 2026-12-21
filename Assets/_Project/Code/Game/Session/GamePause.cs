using System;
using UnityEngine;

namespace ConvoyPrototype.Game.Session
{
    // Freezes game time while a screen over the game is open. The time scale found at the pause comes back on resume,
    // so a slow-down that was running goes on after it. Anything else that sets the time scale leaves it alone while
    // the game is paused.
    public sealed class GamePause : IDisposable
    {
        private float _resumedScale = 1f;

        public bool IsPaused { get; private set; }

        public void Pause()
        {
            if (IsPaused)
            {
                return;
            }

            _resumedScale = Time.timeScale;
            Time.timeScale = 0f;
            IsPaused = true;
        }

        public void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            Time.timeScale = _resumedScale;
            IsPaused = false;
        }

        // A scene unloaded mid-pause doesn't leave the next one frozen.
        public void Dispose()
        {
            Resume();
        }
    }
}
