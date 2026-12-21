using System;
using UnityEngine;

namespace ConvoyPrototype.Game.Session
{
    // Freezes game time while a screen over the game is open. On resume time runs at the scale the time scaler asks
    // for, so a slow-down that was running goes on after it, and one that ended meanwhile doesn't come back. The time
    // scaler leaves the time scale alone while the game is paused.
    public sealed class GamePause : IDisposable
    {
        private readonly TimeScaler _scaler;

        public GamePause(TimeScaler scaler)
        {
            _scaler = scaler;
        }

        public bool IsPaused { get; private set; }

        public void Pause()
        {
            if (IsPaused)
            {
                return;
            }

            _scaler.IsPaused = true;
            Time.timeScale = 0f;
            IsPaused = true;
        }

        public void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            _scaler.IsPaused = false;
            Time.timeScale = _scaler.Scale;
            IsPaused = false;
        }

        // A scene unloaded mid-pause doesn't leave the next one frozen.
        public void Dispose()
        {
            Resume();
        }
    }
}
