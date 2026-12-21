using UnityEngine;

namespace ConvoyPrototype.Game.Audio
{
    // Plays each cue's clip from the config at the one-shot volume; a cue with no clip stays silent.
    public sealed class AudioCues : IAudioCues
    {
        private readonly AudioConfig _config;
        private readonly IAudioOutput _output;

        public AudioCues(AudioConfig config, IAudioOutput output)
        {
            _config = config;
            _output = output;
        }

        public void Play(AudioCue cue, float pitch = 1f)
        {
            AudioClip? clip = _config.Clip(cue);
            if (clip != null)
            {
                _output.PlayOnce(clip, _config.SfxVolume, pitch);
            }
        }
    }
}
