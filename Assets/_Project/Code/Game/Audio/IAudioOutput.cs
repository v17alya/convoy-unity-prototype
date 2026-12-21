using UnityEngine;

namespace ConvoyPrototype.Game.Audio
{
    // Where the game's sounds play: one-shots and the looping channels.
    public interface IAudioOutput
    {
        void PlayOnce(AudioClip clip, float volume, float pitch);

        // Starts the clip looping on the given channel if it is not already playing there.
        void Loop(AudioChannel channel, AudioClip clip);

        void SetVolume(AudioChannel channel, float volume);
    }
}
