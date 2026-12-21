namespace ConvoyPrototype.Game.Haptics
{
    // A short vibration, named by what it reports.
    public enum HapticPattern
    {
        // A light tap, for a press that starts something.
        Tap = 0,

        // Two soft pulses, for a win.
        Success = 1,

        // Two hard pulses, for a loss.
        Failure = 2,

        // A short knock, for a module that is hit.
        Hit = 3,
    }
}
