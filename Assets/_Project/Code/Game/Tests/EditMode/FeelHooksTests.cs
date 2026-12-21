using System;
using System.Collections.Generic;
using System.Linq;
using ConvoyPrototype.Game.Audio;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Feel;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Haptics;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Turret;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class FeelHooksTests
    {
        private float _scaleBefore;
        private ConvoyFixture _fixture = null;
        private AudioConfig _audio = null;
        private HapticsConfig _hapticsConfig = null;
        private FeelConfig _config = null;
        private FakeShots _shots = null;
        private RecordingCues _cues = null;
        private RecordingHaptics _haptics = null;
        private RecordingShake _shake = null;
        private TimeScaler _time = null;
        private ConvoyBlast _blast = null;
        private FeelHooks _hooks = null;

        [SetUp]
        public void SetUp()
        {
            _scaleBefore = Time.timeScale;
            _fixture = new ConvoyFixture(explosives: 1);
            _audio = ScriptableObject.CreateInstance<AudioConfig>();
            _hapticsConfig = ScriptableObject.CreateInstance<HapticsConfig>();
            _config = ScriptableObject.CreateInstance<FeelConfig>();
            _shots = new FakeShots();
            _cues = new RecordingCues();
            _haptics = new RecordingHaptics();
            _shake = new RecordingShake();
            _time = new TimeScaler();
            _blast = new ConvoyBlast(_fixture.Convoy, _fixture.Damage, _fixture.Blast, _fixture.Tuning);
            _hooks = new FeelHooks(_shots, _fixture.Damage, _blast, _cues, _audio, _fixture.Random, _haptics, _hapticsConfig, _time, _shake, _config);
            _fixture.Input.Press();
        }

        [TearDown]
        public void TearDown()
        {
            _hooks.Dispose();
            _blast.Dispose();
            _fixture.Dispose();
            Object.DestroyImmediate(_audio);
            Object.DestroyImmediate(_hapticsConfig);
            Object.DestroyImmediate(_config);
            Time.timeScale = _scaleBefore;
        }

        [TestCase(0f)]
        [TestCase(0.5f)]
        [TestCase(0.999f)]
        public void AShotPlaysItsSoundAtARandomPitchWithinTheRange(float roll)
        {
            _fixture.Random.NextValue = roll;

            _shots.Fire();

            Assert.That(_cues.Played.Select(p => p.Cue), Is.EqualTo(new[] { AudioCue.Shot }));
            float pitch = _cues.Played[0].Pitch;
            Assert.That(pitch, Is.InRange(_audio.ShotPitchMin, _audio.ShotPitchMax));
            Assert.That(pitch, Is.EqualTo(Mathf.Lerp(_audio.ShotPitchMin, _audio.ShotPitchMax, roll)).Within(1e-5f));
        }

        [Test]
        public void AHitThatLeavesTheModuleAlivePlaysTheHitSoundAndNothingElse()
        {
            ConvoyModule head = _fixture.Convoy.Modules[0];

            _fixture.Damage.Hit(head, 1);

            Assert.That(_cues.Played.Select(p => p.Cue), Is.EqualTo(new[] { AudioCue.Hit }));
            Assert.That(_shake.Shakes, Is.Empty);
            Assert.That(_time.Scale, Is.EqualTo(1f));
        }

        [Test]
        public void ADestroyedModulePlaysItsSoundStopsTimeAndShakesTheCamera()
        {
            ConvoyModule head = _fixture.Convoy.Modules[0];
            Assume.That(head.Robot.IsExplosive, Is.False);

            _fixture.Damage.Hit(head, head.Hp);

            Assert.That(_cues.Played.Select(p => p.Cue), Is.EqualTo(new[] { AudioCue.ModuleDestroy }));
            Assert.That(_time.Scale, Is.Zero, "no hit-stop");
            Assert.That(_shake.Shakes, Is.EqualTo(new[] { (_config.DestroyShake, _config.DestroyShakeTime) }));
        }

        [Test]
        public void ADestroyedExplosivePlaysTheBlastSoundAndShakesHarder()
        {
            ConvoyModule explosive = _fixture.Convoy.Modules.First(m => m.Robot.IsExplosive);

            // The blast lands at once: its neighbours go first, so only the explosive's own feedback is left.
            foreach (ConvoyModule module in _fixture.Convoy.Modules)
            {
                if (module != explosive && System.Math.Abs(module.Index - explosive.Index) <= _fixture.Tuning.BlastReach)
                {
                    _fixture.Damage.Hit(module, module.Hp);
                }
            }

            _cues.Played.Clear();
            _shake.Shakes.Clear();
            _time.Restart();
            _fixture.Damage.Hit(explosive, explosive.Hp);

            Assert.That(_cues.Played.Select(p => p.Cue), Is.EqualTo(new[] { AudioCue.CoreBlast }));
            Assert.That(_time.Scale, Is.Zero, "no hit-stop");
            Assert.That(_shake.Shakes, Is.EqualTo(new[] { (_config.BlastShake, _config.BlastShakeTime) }));
        }

        [Test]
        public void AnExplosiveThatDoesntExplodeSoundsLikeAnyDestroyedModule()
        {
            var blast = new SerializedObject(_fixture.Blast);
            blast.FindProperty("_chain").boolValue = false;
            blast.ApplyModifiedPropertiesWithoutUndo();
            ConvoyModule explosive = _fixture.Convoy.Modules.First(m => m.Robot.IsExplosive);

            _fixture.Damage.Hit(explosive, explosive.Hp, DamageCause.Blast);

            Assert.That(_cues.Played.Select(p => p.Cue), Is.EqualTo(new[] { AudioCue.ModuleDestroy }));
            Assert.That(_shake.Shakes, Is.EqualTo(new[] { (_config.DestroyShake, _config.DestroyShakeTime) }));
        }

        [Test]
        public void HitsVibrateNoMoreOftenThanTheHitInterval()
        {
            ConvoyModule head = _fixture.Convoy.Modules[0];
            ConvoyModule second = _fixture.Convoy.Modules[1];
            Assume.That(_hapticsConfig.For(HapticPattern.Hit).IsOn, Is.True);

            _fixture.Damage.Hit(head, 1);
            _hooks.UnscaledTick(_config.HitHapticInterval * 0.5f);
            _fixture.Damage.Hit(second, 1);
            int withinInterval = _haptics.Played.Count;
            _hooks.UnscaledTick(_config.HitHapticInterval * 0.6f);
            _fixture.Damage.Hit(head, 1);

            Assert.That(withinInterval, Is.EqualTo(1), "a hit within the interval vibrated");
            Assert.That(_haptics.Played, Is.EqualTo(new[] { HapticPattern.Hit, HapticPattern.Hit }));
        }

        private sealed class FakeShots : IShotEvents
        {
            public event Action<Vector2, Vector2> Fired;

            public void Fire()
            {
                Fired?.Invoke(Vector2.zero, Vector2.up);
            }
        }

        private sealed class RecordingCues : IAudioCues
        {
            public List<(AudioCue Cue, float Pitch)> Played { get; } = new List<(AudioCue Cue, float Pitch)>();

            public void Play(AudioCue cue, float pitch = 1f)
            {
                Played.Add((cue, pitch));
            }
        }

        private sealed class RecordingHaptics : IHaptics
        {
            public List<HapticPattern> Played { get; } = new List<HapticPattern>();

            public void Play(HapticPattern pattern)
            {
                Played.Add(pattern);
            }
        }

        private sealed class RecordingShake : ICameraShake
        {
            public List<(float Amplitude, float Duration)> Shakes { get; } = new List<(float Amplitude, float Duration)>();

            public void Shake(float amplitude, float duration)
            {
                Shakes.Add((amplitude, duration));
            }
        }
    }
}
