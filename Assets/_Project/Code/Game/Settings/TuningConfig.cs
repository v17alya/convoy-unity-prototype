using System;
using UnityEngine;

namespace ConvoyPrototype.Game.Settings
{
    // What the settings screen lets the player tune: each row's range, step and default. The game reads the applied
    // values at every restart; the defaults are the balance (robots, explosives, chain speed, blast, fire rate) and
    // leave the HP at 1×, as the robots' configs hold it, which the content guard checks.
    [CreateAssetMenu(menuName = GameMenus.Root + "Tuning Config", fileName = nameof(TuningConfig))]
    public sealed class TuningConfig : ScriptableObject, ITuningDefaults
    {
        [SerializeField]
        [Tooltip("Robots in the convoy: the range the run picks from. The default is the range's low end.")]
        private Row _robots = new Row(4f, 12f, 1f, 6f);

        [SerializeField]
        [Tooltip("The default high end of the robots' range.")]
        private float _robotsDefaultMax = 8f;

        [SerializeField]
        [Tooltip("Explosive modules in the convoy.")]
        private Row _explosives = new Row(0f, 4f, 1f, 1f);

        [SerializeField]
        [Tooltip("A multiplier of the convoy's speed.")]
        private Row _chainSpeed = new Row(0.5f, 1.6f, 0.1f, 0.7f);

        [SerializeField]
        [Tooltip("A multiplier of every robot's hit points.")]
        private Row _robotHp = new Row(0.5f, 1.5f, 0.1f, 1f);

        [SerializeField]
        [Tooltip("Damage of a blast to each module it reaches.")]
        private Row _blastDamage = new Row(0f, 8f, 1f, 5f);

        [SerializeField]
        [Tooltip("Modules on each side of the explosive a blast reaches.")]
        private Row _blastReach = new Row(0f, 3f, 1f, 1f);

        [SerializeField]
        [Tooltip("Shots a second.")]
        private Row _fireRate = new Row(3f, 12f, 1f, 6f);

        public Row RobotsRow => _robots;

        public Row ExplosivesRow => _explosives;

        public Row ChainSpeedRow => _chainSpeed;

        public Row RobotHpRow => _robotHp;

        public Row BlastDamageRow => _blastDamage;

        public Row BlastReachRow => _blastReach;

        public Row FireRateRow => _fireRate;

        public int RobotsMin => Mathf.RoundToInt(_robots.Default);

        public int RobotsMax => Mathf.RoundToInt(_robotsDefaultMax);

        public int Explosives => Mathf.RoundToInt(_explosives.Default);

        public float ChainSpeed => _chainSpeed.Default;

        public float RobotHp => _robotHp.Default;

        public int BlastDamage => Mathf.RoundToInt(_blastDamage.Default);

        public int BlastReach => Mathf.RoundToInt(_blastReach.Default);

        public float FireRate => _fireRate.Default;

        private void OnValidate()
        {
            _robots = _robots.Validated(isWhole: true);
            _robotsDefaultMax = _robots.Snapped(Mathf.Max(_robotsDefaultMax, _robots.Default));
            _explosives = _explosives.Validated(isWhole: true);
            _chainSpeed = _chainSpeed.Validated(isWhole: false);
            _robotHp = _robotHp.Validated(isWhole: false);
            _blastDamage = _blastDamage.Validated(isWhole: true);
            _blastReach = _blastReach.Validated(isWhole: true);
            _fireRate = _fireRate.Validated(isWhole: false);
        }

        // One tuned value: from min to max in steps, starting at its default.
        [Serializable]
        public struct Row
        {
            // The smallest step the screen shows: one decimal.
            private const float MinStep = 0.1f;

            // Snapped values are rounded to this many decimals, so 0.5 + 5 × 0.1 reads 1, not 1.0000001.
            private const int Decimals = 4;

            [SerializeField]
            private float _min;

            [SerializeField]
            private float _max;

            [SerializeField]
            [Min(MinStep)]
            private float _step;

            [SerializeField]
            private float _default;

            public Row(float min, float max, float step, float defaultValue)
            {
                _min = min;
                _max = max;
                _step = step;
                _default = defaultValue;
            }

            public float Min => _min;

            public float Max => _max;

            public float Step => _step;

            public float Default => _default;

            // Step at least the smallest shown, max above min, the default on a step inside the range. A row of whole
            // numbers keeps its min, max and step whole.
            public Row Validated(bool isWhole)
            {
                float min = isWhole ? Mathf.Round(_min) : _min;
                float step = isWhole ? Mathf.Max(1f, Mathf.Round(_step)) : Mathf.Max(MinStep, _step);
                float max = Mathf.Max(isWhole ? Mathf.Round(_max) : _max, min + step);
                var row = new Row(min, max, step, _default);
                row._default = row.Snapped(_default);
                return row;
            }

            // The step of the range nearest to the value: min + k·step, never past max.
            public float Snapped(float value)
            {
                // Float steps such as 0.1 don't divide a range exactly; the slack keeps the last step.
                const float StepSlack = 1e-4f;
                int lastStep = Mathf.FloorToInt(((_max - _min) / _step) + StepSlack);
                int k = Mathf.Clamp(Mathf.RoundToInt((value - _min) / _step), 0, lastStep);
                return (float)Math.Round(_min + (k * _step), Decimals);
            }
        }
    }
}
