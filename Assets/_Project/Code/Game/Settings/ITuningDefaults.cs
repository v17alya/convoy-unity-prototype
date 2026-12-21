namespace ConvoyPrototype.Game.Settings
{
    // The values a run starts with before the player tunes anything, and after a reset to defaults.
    public interface ITuningDefaults
    {
        int RobotsMin { get; }

        int RobotsMax { get; }

        int Explosives { get; }

        // A multiplier of the convoy's speed.
        float ChainSpeed { get; }

        // A multiplier of every robot's hit points.
        float RobotHp { get; }

        int BlastDamage { get; }

        // How many modules on each side of the explosive a blast reaches.
        int BlastReach { get; }

        // Shots a second.
        float FireRate { get; }
    }
}
