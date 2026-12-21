using ConvoyPrototype.Game.Feel;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Field
{
    // Shakes the camera around the place it starts at: the offset is smooth noise that dies out over the shake's
    // duration, on real time, so a hit-stop doesn't freeze it; the pause holds it where it is. Every frame the camera
    // is put at its rest place plus the offset, so shakes never add up or drift it. A shake weaker than the one
    // running is ignored.
    public sealed class CameraShake : ICameraShake, IUnscaledTickable, ILateTickable
    {
        private const float SecondAxisSeed = 17.3f;

        private readonly Camera _camera;
        private readonly FeelConfig _config;
        private readonly GamePause _pause;
        private readonly Vector3 _rest;
        private float _amplitude;
        private float _duration;
        private float _left;
        private float _time;

        public CameraShake(Camera camera, FeelConfig config, GamePause pause)
        {
            _camera = camera;
            _config = config;
            _pause = pause;
            _rest = camera.transform.position;
        }

        // The largest offset the shake can give now, world units.
        public float Amplitude => _left > 0f ? _amplitude * Squared(_left / _duration) : 0f;

        public void Shake(float amplitude, float duration)
        {
            if (amplitude <= 0f || duration <= 0f || amplitude < Amplitude)
            {
                return;
            }

            _amplitude = amplitude;
            _duration = duration;
            _left = duration;
        }

        public void UnscaledTick(float unscaledDeltaTime)
        {
            if (_left <= 0f || _pause.IsPaused)
            {
                return;
            }

            _left = Mathf.Max(0f, _left - unscaledDeltaTime);
            _time += unscaledDeltaTime;
        }

        public void LateTick(float deltaTime)
        {
            float amplitude = Amplitude;
            Vector3 position = _rest;
            if (amplitude > 0f)
            {
                float phase = _time * _config.ShakeFrequency;
                position.x += Noise(0f, phase) * amplitude;
                position.y += Noise(SecondAxisSeed, phase) * amplitude;
            }

            _camera.transform.position = position;
        }

        private static float Noise(float seed, float phase)
        {
            return Mathf.Clamp((Mathf.PerlinNoise(seed, phase) * 2f) - 1f, -1f, 1f);
        }

        private static float Squared(float value)
        {
            return value * value;
        }
    }
}
