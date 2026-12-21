using System;
using System.Collections.Generic;
using System.Linq;
using ConvoyPrototype.Game.Controls;
using ConvoyPrototype.Shared.Ticking;

namespace ConvoyPrototype.Game.Session
{
    // The run's flow: the first press on the start hint starts the run; the game's systems end it with a win or a
    // loss. A press on an end screen restarts at once: every part of the run goes back to its start, and the start
    // hint shows again. A press within the restart guard after the end is ignored; the guard runs on real time, so a
    // slow-down at the end doesn't stretch it.
    public sealed class GameSession : IUnscaledTickable, IDisposable
    {
        private readonly IDragInput _input;
        private readonly SessionConfig _config;
        private readonly IRestartable[] _restartables;
        private float _endedFor;

        public GameSession(IDragInput input, SessionConfig config, IEnumerable<IRestartable> restartables)
        {
            _input = input;
            _config = config;
            _restartables = restartables.ToArray();
            _input.Pressed += OnInputPressed;
        }

        public event Action<SessionState>? StateChanged;

        public SessionState State { get; private set; } = SessionState.Ready;

        public void UnscaledTick(float unscaledDeltaTime)
        {
            if (State is SessionState.Won or SessionState.Lost)
            {
                _endedFor += unscaledDeltaTime;
            }
        }

        public void Win()
        {
            End(SessionState.Won);
        }

        public void Lose()
        {
            End(SessionState.Lost);
        }

        // Every part of the run goes back to its start and the start hint shows again, from any state.
        public void Restart()
        {
            for (int i = 0; i < _restartables.Length; i++)
            {
                _restartables[i].Restart();
            }

            SetState(SessionState.Ready);
        }

        public void Dispose()
        {
            _input.Pressed -= OnInputPressed;
        }

        private void OnInputPressed()
        {
            if (State == SessionState.Ready)
            {
                SetState(SessionState.Playing);
            }
            else if (State is SessionState.Won or SessionState.Lost && _endedFor >= _config.RestartGuard)
            {
                Restart();
            }
        }

        private void End(SessionState state)
        {
            if (State != SessionState.Playing)
            {
                return;
            }

            _endedFor = 0f;
            SetState(state);
        }

        private void SetState(SessionState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
