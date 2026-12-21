namespace ConvoyPrototype.Game.Haptics
{
    // Plays vibrations on the device. A pattern asked for while another is still on its way replaces it.
    public interface IHaptics
    {
        void Play(HapticPattern pattern);
    }
}
