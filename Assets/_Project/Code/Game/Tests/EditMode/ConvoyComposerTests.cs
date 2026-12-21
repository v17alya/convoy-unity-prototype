using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ConvoyComposerTests
    {
        private LevelConfig _level = null!;
        private RobotConfig _light = null!;
        private RobotConfig _armored = null!;
        private RobotConfig _explosive = null!;
        private FakeRandom _random = null!;
        private ConvoyComposer _composer = null!;
        private List<RobotConfig> _robots = null!;

        public enum Roll
        {
            Lowest = 0,
            Highest = 1,
        }

        [SetUp]
        public void SetUp()
        {
            _light = ScriptableObject.CreateInstance<RobotConfig>();
            _armored = ScriptableObject.CreateInstance<RobotConfig>();
            _explosive = ScriptableObject.CreateInstance<RobotConfig>();
            _level = ScriptableObject.CreateInstance<LevelConfig>();
            var level = new SerializedObject(_level);
            level.FindProperty("_light").objectReferenceValue = _light;
            level.FindProperty("_armored").objectReferenceValue = _armored;
            level.ApplyModifiedPropertiesWithoutUndo();
            _random = new FakeRandom();
            _composer = new ConvoyComposer(_random, _level);
            _robots = new List<RobotConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_level);
            Object.DestroyImmediate(_light);
            Object.DestroyImmediate(_armored);
            Object.DestroyImmediate(_explosive);
        }

        [TestCase(Roll.Lowest, Description = "The lowest roll gives the fewest robots.")]
        [TestCase(Roll.Highest, Description = "The highest roll gives the most robots: the maximum is included.")]
        public void TheCountFollowsTheRollWithinTheLevelsRange(Roll roll)
        {
            _random.IsRangeHigh = roll == Roll.Highest;

            _composer.Compose(_robots);

            int expected = roll == Roll.Highest ? _level.MaxRobots : _level.MinRobots;
            Assert.That(_robots.Count, Is.EqualTo(expected));
        }

        [TestCase(-0.01f, true, Description = "A roll below the armored share gives an armored robot.")]
        [TestCase(0.01f, false, Description = "A roll above the armored share gives a light robot.")]
        public void ARollAgainstTheArmoredSharePicksTheKind(float offsetFromShare, bool isArmored)
        {
            _random.NextValue = _level.ArmoredShare + offsetFromShare;

            _composer.Compose(_robots);

            RobotConfig expected = isArmored ? _armored : _light;
            Assert.That(_robots, Is.Not.Empty);
            Assert.That(_robots, Has.All.EqualTo(expected));
        }

        [TestCase(Roll.Lowest)]
        [TestCase(Roll.Highest)]
        public void TheLevelsCountOfDistinctPlacesTurnExplosiveNeverTheHead(Roll roll)
        {
            SetExplosives(2);
            _random.IsRangeHigh = roll == Roll.Highest;

            _composer.Compose(_robots);

            Assert.That(_robots.Count, Is.GreaterThan(3));
            Assert.That(_robots.FindAll(robot => robot == _explosive), Has.Count.EqualTo(2), "two distinct places");
            Assert.That(_robots[0], Is.Not.EqualTo(_explosive), "the head");
        }

        [Test]
        public void AConvoyTooShortForTheExplosivesGetsOneFewerThanItsRobots()
        {
            var level = new SerializedObject(_level);
            level.FindProperty("_minRobots").intValue = 3;
            level.FindProperty("_maxRobots").intValue = 3;
            level.ApplyModifiedPropertiesWithoutUndo();
            SetExplosives(5);

            _composer.Compose(_robots);

            Assert.That(_robots, Has.Count.EqualTo(3));
            Assert.That(_robots[0], Is.Not.EqualTo(_explosive), "the head");
            Assert.That(_robots.FindAll(robot => robot == _explosive), Has.Count.EqualTo(2));
        }

        private void SetExplosives(int count)
        {
            var level = new SerializedObject(_level);
            level.FindProperty("_explosive").objectReferenceValue = _explosive;
            level.FindProperty("_explosiveCount").intValue = count;
            level.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
