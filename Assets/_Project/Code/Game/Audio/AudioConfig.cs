using UnityEngine;

namespace ConvoyPrototype.Game.Audio
{
    // The game's clips and how loud they play.
    [CreateAssetMenu(menuName = GameMenus.Root + "Audio Config", fileName = nameof(AudioConfig))]
    public sealed class AudioConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("Plays when a press starts the run.")]
        private AudioClip? _start;

        [SerializeField]
        [Tooltip("Plays when the convoy is stopped.")]
        private AudioClip? _win;

        [SerializeField]
        [Tooltip("Plays when a module reaches the reactor.")]
        private AudioClip? _lose;

        [SerializeField]
        [Tooltip("Loops behind the game; fades out at the end of a run.")]
        private AudioClip? _music;

        [SerializeField]
        [Tooltip("Plays when the turret fires; its pitch varies per shot within the shot pitch range.")]
        private AudioClip? _shot;

        [SerializeField]
        [Tooltip("Plays when a bullet hits a module.")]
        private AudioClip? _hit;

        [SerializeField]
        [Tooltip("Plays when a module is destroyed.")]
        private AudioClip? _moduleDestroy;

        [SerializeField]
        [Tooltip("Plays when an explosive core blows up.")]
        private AudioClip? _coreBlast;

        [SerializeField]
        [Tooltip("Beeps while a module nears the reactor.")]
        private AudioClip? _alarm;

        [SerializeField]
        [Tooltip("Plays when a button is pressed.")]
        private AudioClip? _uiClick;

        [SerializeField]
        [Range(0.5f, 1f)]
        [Tooltip("Lowest pitch a shot plays at.")]
        private float _shotPitchMin = 0.92f;

        [SerializeField]
        [Range(1f, 2f)]
        [Tooltip("Highest pitch a shot plays at.")]
        private float _shotPitchMax = 1.08f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Music volume while the run is on or about to start.")]
        private float _musicVolume = 0.45f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Volume of every one-shot sound.")]
        private float _sfxVolume = 0.8f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Seconds the music takes to fade to a new volume.")]
        private float _fadeTime = 0.3f;

        public AudioClip? StartCue => _start;

        public AudioClip? Win => _win;

        public AudioClip? Lose => _lose;

        public AudioClip? Music => _music;

        public float MusicVolume => _musicVolume;

        public float SfxVolume => _sfxVolume;

        public float FadeTime => _fadeTime;

        public float ShotPitchMin => _shotPitchMin;

        public float ShotPitchMax => _shotPitchMax;

        public AudioClip? Clip(AudioCue cue)
        {
            return cue switch
            {
                AudioCue.Shot => _shot,
                AudioCue.Hit => _hit,
                AudioCue.ModuleDestroy => _moduleDestroy,
                AudioCue.CoreBlast => _coreBlast,
                AudioCue.Alarm => _alarm,
                AudioCue.UiClick => _uiClick,
                _ => null,
            };
        }
    }
}
