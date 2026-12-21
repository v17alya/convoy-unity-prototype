using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Turret;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class DialAimTests
    {
        private const float DegreesPerScreenHeight = 100f;

        // A vertical drag that must not count.
        private const float VerticalDelta = 0.4f;

        private TurretConfig _turret = null!;
        private AimConfig _config = null!;
        private FakeDragInput _input = null!;
        private DialAim _aim = null!;

        [SetUp]
        public void SetUp()
        {
            _turret = ScriptableObject.CreateInstance<TurretConfig>();
            _config = ScriptableObject.CreateInstance<AimConfig>();
            var config = new SerializedObject(_config);
            config.FindProperty("_degreesPerScreenHeight").floatValue = DegreesPerScreenHeight;
            config.ApplyModifiedPropertiesWithoutUndo();

            _input = new FakeDragInput { IsHeld = true };
            _aim = new DialAim(_input, new SquareFieldSpace(), _turret, _config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_turret);
        }

        [TestCase(90f, 0.3f, 60f, Description = "A drag right turns the barrel clockwise by the drag times the sensitivity.")]
        [TestCase(90f, 0f, 90f, Description = "A still finger, or one that moves only up or down, holds the barrel.")]
        [TestCase(170f, -0.2f, -170f, Description = "Counter-clockwise past 180 the angle wraps to the negative side.")]
        [TestCase(-170f, 0.2f, 170f, Description = "Clockwise past -180 the angle wraps to the positive side.")]
        public void AHorizontalDragTurnsTheBarrelBySensitivityWithinPlusMinus180(float angle, float horizontalDelta, float expected)
        {
            _input.Delta = new Vector2(horizontalDelta, VerticalDelta);

            float turned = _aim.Aim(angle, 1f, out _);

            Assert.That(turned, Is.EqualTo(expected).Within(1e-3f));
        }

        [Test]
        public void ADragWhileTheGameIsPausedDoesNotTurnTheBarrel()
        {
            _input.Delta = new Vector2(0.3f, 0f);

            float turned = _aim.Aim(90f, 0f, out _);

            Assert.That(turned, Is.EqualTo(90f));
        }

        private sealed class SquareFieldSpace : IFieldSpace
        {
            public Rect VisibleRect => new Rect(-5f, -5f, 10f, 10f);

            public Vector2 ScreenToWorld(Vector2 screen)
            {
                return screen;
            }
        }
    }
}
