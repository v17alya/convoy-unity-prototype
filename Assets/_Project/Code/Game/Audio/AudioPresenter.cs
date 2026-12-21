using System;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Audio
{
    // Plays the session's sounds: a cue when the run starts, a jingle on a win or a loss. The music loops from the
    // first frame, fades out at the end of a run and comes back with the next start hint.
    public sealed class AudioPresenter : ITickable, IDisposable
    {
        private readonly AudioConfig _config;
        private readonly IAudioOutput _output;
        private readonly GameSession _session;
        private float _music;
        private bool _isStarted;

        public AudioPresenter(AudioConfig config, IAudioOutput output, GameSession session)
        {
            _config = config;
            _output = output;
            _session = session;
            _session.StateChanged += OnSessionStateChanged;
        }

        public void Tick(float deltaTime)
        {
            if (!_isStarted)
            {
                _isStarted = true;
                if (_config.Music != null)
                {
                    _output.Loop(AudioChannel.Music, _config.Music);
                }
            }

            float music = _session.State is SessionState.Won or SessionState.Lost ? 0f : _config.MusicVolume;
            _music = Mathf.MoveTowards(_music, music, deltaTime / _config.FadeTime * _config.MusicVolume);
            _output.SetVolume(AudioChannel.Music, _music);
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            switch (state)
            {
                case SessionState.Playing:
                    PlayOnce(_config.StartCue);
                    break;
                case SessionState.Won:
                    PlayOnce(_config.Win);
                    break;
                case SessionState.Lost:
                    PlayOnce(_config.Lose);
                    break;
            }
        }

        private void PlayOnce(AudioClip? clip)
        {
            if (clip != null)
            {
                _output.PlayOnce(clip, _config.SfxVolume, 1f);
            }
        }
    }
}
