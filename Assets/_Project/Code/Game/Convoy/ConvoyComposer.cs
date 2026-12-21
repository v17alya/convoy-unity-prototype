using System.Collections.Generic;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Shared.Randomness;

namespace ConvoyPrototype.Game.Convoy
{
    // Rolls a convoy: its length within the range, each robot armored with the level's share, then the count of
    // explosives at distinct random places behind the head. A convoy too short for them all gets one fewer than its
    // robots. The range and the count come from the run's tuning, read at every roll.
    public sealed class ConvoyComposer
    {
        private readonly IRandom _random;
        private readonly LevelConfig _config;
        private readonly RunTuning _tuning;
        private readonly List<int> _places = new List<int>();

        public ConvoyComposer(IRandom random, LevelConfig config, RunTuning tuning)
        {
            _random = random;
            _config = config;
            _tuning = tuning;
        }

        // Fills robots, head first.
        public void Compose(List<RobotConfig> robots)
        {
            robots.Clear();
            int min = _tuning.RobotsMin;
            int max = System.Math.Max(min, _tuning.RobotsMax);
            int count = _random.Range(min, max + 1);
            for (int i = 0; i < count; i++)
            {
                robots.Add(_random.Value() < _config.ArmoredShare ? _config.Armored : _config.Light);
            }

            PlaceExplosives(robots);
        }

        // Picks places by a partial shuffle of the places behind the head, so no place is picked twice.
        private void PlaceExplosives(List<RobotConfig> robots)
        {
            if (_config.Explosive == null)
            {
                return;
            }

            _places.Clear();
            for (int i = 1; i < robots.Count; i++)
            {
                _places.Add(i);
            }

            int explosives = System.Math.Min(_tuning.Explosives, _places.Count);
            for (int i = 0; i < explosives; i++)
            {
                int pick = _random.Range(i, _places.Count);
                (_places[i], _places[pick]) = (_places[pick], _places[i]);
                robots[_places[i]] = _config.Explosive;
            }
        }
    }
}
