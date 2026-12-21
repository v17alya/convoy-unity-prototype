namespace ConvoyPrototype.Game.Settings
{
    // One set of the values the player tunes for a run.
    public sealed class TuningValues
    {
        public ControlMode Mode { get; set; }

        public int RobotsMin { get; set; }

        public int RobotsMax { get; set; }

        public int Explosives { get; set; }

        public float ChainSpeed { get; set; }

        public float RobotHp { get; set; }

        public int BlastDamage { get; set; }

        public int BlastReach { get; set; }

        public float FireRate { get; set; }

        public void CopyFrom(TuningValues other)
        {
            Mode = other.Mode;
            RobotsMin = other.RobotsMin;
            RobotsMax = other.RobotsMax;
            Explosives = other.Explosives;
            ChainSpeed = other.ChainSpeed;
            RobotHp = other.RobotHp;
            BlastDamage = other.BlastDamage;
            BlastReach = other.BlastReach;
            FireRate = other.FireRate;
        }

        public void CopyFrom(ITuningDefaults defaults)
        {
            Mode = ControlMode.Point;
            RobotsMin = defaults.RobotsMin;
            RobotsMax = defaults.RobotsMax;
            Explosives = defaults.Explosives;
            ChainSpeed = defaults.ChainSpeed;
            RobotHp = defaults.RobotHp;
            BlastDamage = defaults.BlastDamage;
            BlastReach = defaults.BlastReach;
            FireRate = defaults.FireRate;
        }
    }
}
