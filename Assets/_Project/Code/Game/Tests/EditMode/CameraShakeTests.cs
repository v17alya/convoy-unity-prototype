using ConvoyPrototype.Game.Feel;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class CameraShakeTests
    {
        private const float Frame = 1f / 60f;
        private const float Amplitude = 0.1f;
        private const float Duration = 0.3f;

        private static readonly Vector3 s_rest = new Vector3(0.5f, -0.25f, -10f);

        private GameObject _cameraObject = null;
        private Camera _camera = null;
        private FeelConfig _config = null;
        private GamePause _pause = null;
        private CameraShake _shake = null;
        private float _scaleBefore;

        [SetUp]
        public void SetUp()
        {
            _scaleBefore = Time.timeScale;
            _cameraObject = new GameObject("Shake Test Camera");
            _cameraObject.transform.position = s_rest;
            _camera = _cameraObject.AddComponent<Camera>();
            _config = ScriptableObject.CreateInstance<FeelConfig>();
            _pause = new GamePause(new TimeScaler());
            _shake = new CameraShake(_camera, _config, _pause);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = _scaleBefore;
            Object.DestroyImmediate(_cameraObject);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void APauseHoldsTheShakeWhereItIs()
        {
            _shake.Shake(Amplitude, Duration);
            Step();
            Vector3 before = _camera.transform.position;
            float amplitude = _shake.Amplitude;

            _pause.Pause();
            for (int i = 0; i < 60; i++)
            {
                Step();
            }

            Assert.That(_shake.Amplitude, Is.EqualTo(amplitude), "the shake dies out while paused");
            Assert.That(_camera.transform.position, Is.EqualTo(before), "the camera moves while paused");
        }

        [Test]
        public void AShakeMovesTheCameraWithinItsAmplitudeAndLeavesItExactlyAtRest()
        {
            _shake.Shake(Amplitude, Duration);
            float largest = 0f;
            for (float t = 0f; t < Duration; t += Frame)
            {
                Step();
                Vector3 offset = _camera.transform.position - s_rest;
                Assert.That(offset.z, Is.Zero);
                Assert.That(Mathf.Abs(offset.x), Is.LessThanOrEqualTo(Amplitude + 1e-5f));
                Assert.That(Mathf.Abs(offset.y), Is.LessThanOrEqualTo(Amplitude + 1e-5f));
                largest = Mathf.Max(largest, offset.magnitude);
            }

            Step();

            Assert.That(largest, Is.GreaterThan(0f), "the camera never moved");
            Assert.That(_camera.transform.position, Is.EqualTo(s_rest));
        }

        [Test]
        public void ShakesOneAfterAnotherDontAddUpOrDriftTheCamera()
        {
            for (int i = 0; i < 50; i++)
            {
                _shake.Shake(Amplitude, Duration);
                Step();
                Vector3 offset = _camera.transform.position - s_rest;
                Assert.That(Mathf.Abs(offset.x), Is.LessThanOrEqualTo(Amplitude + 1e-5f), $"shake {i}");
                Assert.That(Mathf.Abs(offset.y), Is.LessThanOrEqualTo(Amplitude + 1e-5f), $"shake {i}");
            }

            for (float t = 0f; t <= Duration + Frame; t += Frame)
            {
                Step();
            }

            Assert.That(_camera.transform.position, Is.EqualTo(s_rest));
        }

        private void Step()
        {
            _shake.UnscaledTick(Frame);
            _shake.LateTick(Frame);
        }
    }
}
