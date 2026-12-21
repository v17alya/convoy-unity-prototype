using System;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Session
{
    // The game's time scale apart from the pause: a hit-stop freezes game time for a moment, a slow-motion slows it
    // for a while, both counted on real time. A hit-stop wins over a slow-motion; a longer one of either kind replaces
    // a shorter one. While the game is paused nothing is written and the timers wait; the pause resumes to the scale
    // asked for here. A restart puts time back to normal.
    public sealed class TimeScaler : IUnscaledTickable, IRestartable, IDisposable
    {
        private float _stopLeft;
        private float _slowLeft;
        private float _slowScale = 1f;

        // The scale game time should run at now, whether or not the pause holds it at 0.
        public float Scale { get; private set; } = 1f;

        // Set by the pause; nothing here writes the time scale while it is on.
        internal bool IsPaused { get; set; }

        public void HitStop(float seconds)
        {
            _stopLeft = Mathf.Max(_stopLeft, seconds);
            Apply();
        }

        public void SlowMotion(float scale, float seconds)
        {
            if (seconds < _slowLeft)
            {
                return;
            }

            _slowScale = Mathf.Clamp01(scale);
            _slowLeft = seconds;
            Apply();
        }

        public void UnscaledTick(float unscaledDeltaTime)
        {
            if (IsPaused || (_stopLeft <= 0f && _slowLeft <= 0f))
            {
                return;
            }

            _stopLeft = Mathf.Max(0f, _stopLeft - unscaledDeltaTime);
            _slowLeft = Mathf.Max(0f, _slowLeft - unscaledDeltaTime);
            Apply();
        }

        public void Restart()
        {
            _stopLeft = 0f;
            _slowLeft = 0f;
            Apply();
        }

        // A scene unloaded mid-stop doesn't leave the next one slowed.
        public void Dispose()
        {
            Time.timeScale = 1f;
        }

        private void Apply()
        {
            Scale = _stopLeft > 0f ? 0f : _slowLeft > 0f ? _slowScale : 1f;
            if (!IsPaused)
            {
                Time.timeScale = Scale;
            }
        }
    }
}
