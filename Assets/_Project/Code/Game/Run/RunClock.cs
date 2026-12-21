using System;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;

namespace ConvoyPrototype.Game.Run
{
    // Counts scaled time while the run is played, so a paused game (time scale 0) stops it too. It holds its value
    // once the run is won or lost, and starts from 0 when the session is ready again. It resets on the session's
    // Ready state rather than as a restartable: the session builds its restartables, and this reads the session.
    public sealed class RunClock : IRunClock, ITickable, IDisposable
    {
        private readonly GameSession _session;

        public RunClock(GameSession session)
        {
            _session = session;
            _session.StateChanged += OnSessionStateChanged;
        }

        public float Elapsed { get; private set; }

        public void Tick(float deltaTime)
        {
            if (_session.State == SessionState.Playing)
            {
                Elapsed += deltaTime;
            }
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            if (state == SessionState.Ready)
            {
                Elapsed = 0f;
            }
        }
    }
}
