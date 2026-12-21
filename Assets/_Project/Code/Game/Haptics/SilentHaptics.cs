namespace ConvoyPrototype.Game.Haptics
{
    // The haptics of a player with no vibrator to drive: the Editor and every platform but Android and the web.
    public sealed class SilentHaptics : IHaptics
    {
        public void Play(HapticPattern pattern)
        {
        }
    }
}
