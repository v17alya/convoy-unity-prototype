using System;

namespace ConvoyPrototype.Game.Settings
{
    // The tuning the game plays with, for this session only: nothing is saved. The settings screen edits a pending
    // copy; only applying it changes what the game reads, and a discard drops the edits.
    public sealed class RunTuning
    {
        private readonly ITuningDefaults _defaults;
        private readonly TuningValues _applied = new TuningValues();

        public RunTuning(ITuningDefaults defaults)
        {
            _defaults = defaults;
            _applied.CopyFrom(defaults);
            Pending.CopyFrom(_applied);
        }

        // Raised when applied values change.
        public event Action? Changed;

        // The edits not applied yet.
        public TuningValues Pending { get; } = new TuningValues();

        public ControlMode Mode => _applied.Mode;

        public int RobotsMin => _applied.RobotsMin;

        public int RobotsMax => _applied.RobotsMax;

        public int Explosives => _applied.Explosives;

        public float ChainSpeed => _applied.ChainSpeed;

        public float RobotHp => _applied.RobotHp;

        public int BlastDamage => _applied.BlastDamage;

        public int BlastReach => _applied.BlastReach;

        public float FireRate => _applied.FireRate;

        public void Apply()
        {
            _applied.CopyFrom(Pending);
            Changed?.Invoke();
        }

        public void Discard()
        {
            Pending.CopyFrom(_applied);
        }

        // Applied only by the next Apply.
        public void ResetPendingToDefaults()
        {
            Pending.CopyFrom(_defaults);
        }
    }
}
