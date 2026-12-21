using System.Collections.Generic;
using System.Reflection;
using ConvoyPrototype.Game.Audio;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class AudioCuesTests
    {
        private readonly List<Object> _created = new List<Object>();
        private RecordingOutput _output = null!;
        private AudioConfig _config = null!;
        private AudioCues _cues = null!;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<AudioConfig>();
            _created.Add(_config);
            _output = new RecordingOutput();
            _cues = new AudioCues(_config, _output);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }
        }

        [TestCase(AudioCue.Shot, "_shot")]
        [TestCase(AudioCue.Hit, "_hit")]
        [TestCase(AudioCue.ModuleDestroy, "_moduleDestroy")]
        [TestCase(AudioCue.CoreBlast, "_coreBlast")]
        [TestCase(AudioCue.Alarm, "_alarm")]
        [TestCase(AudioCue.UiClick, "_uiClick")]
        public void ACuePlaysItsClipAtTheSfxVolumeAndTheGivenPitch(AudioCue cue, string field)
        {
            AudioClip clip = Clip(cue.ToString());
            Assign(field, clip);

            _cues.Play(cue, 1.05f);

            Assert.That(_output.Played, Has.Count.EqualTo(1));
            Assert.That(_output.Played[0].Clip, Is.EqualTo(clip));
            Assert.That(_output.Played[0].Volume, Is.EqualTo(_config.SfxVolume));
            Assert.That(_output.Played[0].Pitch, Is.EqualTo(1.05f));
        }

        [Test]
        public void ACueWithNoClipPlaysNothing()
        {
            Assign("_hit", Clip("hit"));

            _cues.Play(AudioCue.Shot);

            Assert.That(_output.Played, Is.Empty);
        }

        private AudioClip Clip(string name)
        {
            var clip = AudioClip.Create(name, 64, 1, 44100, false);
            _created.Add(clip);
            return clip;
        }

        private void Assign(string field, AudioClip clip)
        {
            typeof(AudioConfig).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(_config, clip);
        }

        private sealed class RecordingOutput : IAudioOutput
        {
            public List<(AudioClip Clip, float Volume, float Pitch)> Played { get; } = new List<(AudioClip Clip, float Volume, float Pitch)>();

            public void PlayOnce(AudioClip clip, float volume, float pitch)
            {
                Played.Add((clip, volume, pitch));
            }

            public void Loop(AudioChannel channel, AudioClip clip)
            {
            }

            public void SetVolume(AudioChannel channel, float volume)
            {
            }
        }
    }
}
