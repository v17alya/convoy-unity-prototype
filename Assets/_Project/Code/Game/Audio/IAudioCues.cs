namespace ConvoyPrototype.Game.Audio
{
    // Plays a one-shot sound by its cue.
    public interface IAudioCues
    {
        void Play(AudioCue cue, float pitch = 1f);
    }
}
