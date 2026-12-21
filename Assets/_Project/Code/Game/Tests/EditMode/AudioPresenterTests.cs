using System.Collections.Generic;
using ConvoyPrototype.Game.Audio;
using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class AudioPresenterTests
    {
        private readonly List<Object> _created = new List<Object>();
        private RecordingOutput _output = null!;
        private FakeDragInput _input = null!;
        private GameSession _session = null!;
        private AudioConfig _config = null!;
        private AudioPresenter _presenter = null!;
        private AudioClip _start = null!;
        private AudioClip _lose = null!;

        [SetUp]
        public void SetUp()
        {
            _input = new FakeDragInput();
            _session = new GameSession(_input, Create<SessionConfig>(), new List<IRestartable>());
            _start = Clip("start");
            _lose = Clip("lose");
            _config = Create<AudioConfig>();
            Assign("_start", _start);
            Assign("_lose", _lose);
            Assign("_win", Clip("win"));
            Assign("_music", Clip("music"));
            _output = new RecordingOutput();
            _presenter = new AudioPresenter(_config, _output, _session);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            _session.Dispose();
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }
        }

        [Test]
        public void TheStartOfARunPlaysTheStartCue()
        {
            _input.Press();

            Assert.That(_output.Clips, Is.EqualTo(new[] { _start }));
        }

        [Test]
        public void TheMusicFadesOutOnALoss()
        {
            _presenter.Tick(1f);
            Assert.That(_output.Volumes[AudioChannel.Music], Is.EqualTo(_config.MusicVolume).Within(1e-4f));

            _input.Press();
            _session.Lose();
            _presenter.Tick(_config.FadeTime);

            Assert.That(_output.Clips, Has.Member(_lose));
            Assert.That(_output.Volumes[AudioChannel.Music], Is.EqualTo(0f));
        }

        private AudioClip Clip(string name)
        {
            var clip = AudioClip.Create(name, 64, 1, 44100, false);
            _created.Add(clip);
            return clip;
        }

        private void Assign(string field, AudioClip clip)
        {
            typeof(AudioConfig).GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(_config, clip);
        }

        private T Create<T>()
            where T : ScriptableObject
        {
            T created = ScriptableObject.CreateInstance<T>();
            _created.Add(created);
            return created;
        }

        private sealed class RecordingOutput : IAudioOutput
        {
            public List<AudioClip> Clips { get; } = new List<AudioClip>();

            public Dictionary<AudioChannel, float> Volumes { get; } = new Dictionary<AudioChannel, float>();

            public void PlayOnce(AudioClip clip, float volume, float pitch)
            {
                Clips.Add(clip);
            }

            public void Loop(AudioChannel channel, AudioClip clip)
            {
            }

            public void SetVolume(AudioChannel channel, float volume)
            {
                Volumes[channel] = volume;
            }
        }
    }
}
