using System;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Audio;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Haptics;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Turret;
using ConvoyPrototype.Shared.Randomness;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // Turns the game's events into sounds, vibrations, hit-stops and camera shakes. A shot plays its sound at a
    // random pitch within the audio config's range. A hit that leaves the module alive plays the hit sound; every hit
    // vibrates, but no sooner than the hit interval after the last vibration. A destroyed module freezes game time for
    // the hit-stop; one that doesn't explode plays its sound and shakes the camera, and a blast plays the blast sound
    // and shakes harder.
    public sealed class FeelHooks : IUnscaledTickable, IDisposable
    {
        private readonly IShotEvents _shots;
        private readonly ConvoyDamage _damage;
        private readonly ConvoyBlast _blast;
        private readonly IAudioCues _cues;
        private readonly AudioConfig _audio;
        private readonly IRandom _random;
        private readonly IHaptics _haptics;
        private readonly HapticsConfig _hapticsConfig;
        private readonly TimeScaler _time;
        private readonly ICameraShake _shake;
        private readonly FeelConfig _config;
        private float _sinceHaptic = float.PositiveInfinity;

        public FeelHooks(IShotEvents shots, ConvoyDamage damage, ConvoyBlast blast, IAudioCues cues, AudioConfig audio, IRandom random, IHaptics haptics, HapticsConfig hapticsConfig, TimeScaler time, ICameraShake shake, FeelConfig config)
        {
            _shots = shots;
            _damage = damage;
            _blast = blast;
            _cues = cues;
            _audio = audio;
            _random = random;
            _haptics = haptics;
            _hapticsConfig = hapticsConfig;
            _time = time;
            _shake = shake;
            _config = config;
            _shots.Fired += OnFired;
            _damage.Damaged += OnDamaged;
            _damage.Destroyed += OnDestroyed;
            _blast.Exploded += OnExploded;
        }

        public void UnscaledTick(float unscaledDeltaTime)
        {
            _sinceHaptic += unscaledDeltaTime;
        }

        public void Dispose()
        {
            _shots.Fired -= OnFired;
            _damage.Damaged -= OnDamaged;
            _damage.Destroyed -= OnDestroyed;
            _blast.Exploded -= OnExploded;
        }

        private void OnFired(Vector2 origin, Vector2 direction)
        {
            float pitch = Mathf.Lerp(_audio.ShotPitchMin, _audio.ShotPitchMax, _random.Value());
            _cues.Play(AudioCue.Shot, pitch);
        }

        private void OnDamaged(ConvoyModule module)
        {
            if (module.Hp > 0)
            {
                _cues.Play(AudioCue.Hit);
            }

            if (_sinceHaptic >= _config.HitHapticInterval && _hapticsConfig.For(HapticPattern.Hit).IsOn)
            {
                _haptics.Play(HapticPattern.Hit);
                _sinceHaptic = 0f;
            }
        }

        private void OnDestroyed(ConvoyModule module, DamageCause cause)
        {
            _time.HitStop(_config.HitStop);
            if (!_blast.Explodes(module, cause))
            {
                _cues.Play(AudioCue.ModuleDestroy);
                _shake.Shake(_config.DestroyShake, _config.DestroyShakeTime);
            }
        }

        [SuppressMessage("Style", "IDE0060", Justification = "The signature of ConvoyBlast.Exploded.")]
        private void OnExploded(Vector2 centre, float radius, float growTime)
        {
            _cues.Play(AudioCue.CoreBlast);
            _shake.Shake(_config.BlastShake, _config.BlastShakeTime);
        }
    }
}
