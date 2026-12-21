using System.Collections.Generic;
using ConvoyPrototype.Shared.Randomness;

namespace ConvoyPrototype.Game.Convoy
{
    // Rolls a convoy: its length within the level's range, and each robot armored with the level's share.
    public sealed class ConvoyComposer
    {
        private readonly IRandom _random;
        private readonly LevelConfig _config;

        public ConvoyComposer(IRandom random, LevelConfig config)
        {
            _random = random;
            _config = config;
        }

        // Fills robots, head first.
        public void Compose(List<RobotConfig> robots)
        {
            robots.Clear();
            int count = _random.Range(_config.MinRobots, _config.MaxRobots + 1);
            for (int i = 0; i < count; i++)
            {
                robots.Add(_random.Value() < _config.ArmoredShare ? _config.Armored : _config.Light);
            }
        }
    }
}
