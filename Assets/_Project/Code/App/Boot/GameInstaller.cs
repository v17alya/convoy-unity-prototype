using ConvoyPrototype.Game.Audio;
using ConvoyPrototype.Game.Controls;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Feel;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Haptics;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Game.Turret;
using ConvoyPrototype.Shared.Randomness;
using ConvoyPrototype.Shared.Ticking;
using ConvoyPrototype.UI.Screens;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using UnityEngine.UIElements;
using Resolution = Reflex.Enums.Resolution;

namespace ConvoyPrototype.App.Boot
{
    // The game scene's composition root: configs and scene views in, plain classes built by the container.
    [DisallowMultipleComponent]
    [AddComponentMenu(AppMenus.Root + "Game Installer")]
    public sealed class GameInstaller : MonoBehaviour, IInstaller
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // The browser's animation frames drive the game: a cap of its own would skip some of them.
        private const int TargetFrameRate = -1;
#else
        // Phones cap a game at 30 fps unless it asks for more.
        private const int TargetFrameRate = 60;
#endif

        [SerializeField]
        private SessionConfig _sessionConfig = null!;

        [SerializeField]
        private PaletteConfig _paletteConfig = null!;

        [SerializeField]
        private AudioConfig _audioConfig = null!;

        [SerializeField]
        private AudioView _audioView = null!;

        [SerializeField]
        private HapticsConfig _hapticsConfig = null!;

        [SerializeField]
        private UIDocument _screens = null!;

        [SerializeField]
        private Camera _camera = null!;

        [SerializeField]
        private FieldConfig _fieldConfig = null!;

        [SerializeField]
        private RouteView _route = null!;

        [SerializeField]
        private LevelConfig _levelConfig = null!;

        [SerializeField]
        private BlastConfig _blastConfig = null!;

        [SerializeField]
        private ConvoyView _convoyView = null!;

        [SerializeField]
        private TurretConfig _turretConfig = null!;

        [SerializeField]
        private AimConfig _aimConfig = null!;

        [SerializeField]
        private TurretView _turretView = null!;

        [SerializeField]
        private AimLineView _aimLineView = null!;

        [SerializeField]
        private BulletsView _bulletsView = null!;

        [SerializeField]
        private ScreensConfig _screensConfig = null!;

        [SerializeField]
        private EndBackdrop _endBackdrop = null!;

        [SerializeField]
        private TuningConfig _tuningConfig = null!;

        [SerializeField]
        private LeadMarkConfig _leadMarkConfig = null!;

        [SerializeField]
        private LeadMarkView _leadMarkView = null!;

        [SerializeField]
        private TargetMarkView _targetMarkView = null!;

        [SerializeField]
        private FeelConfig _feelConfig = null!;

        [SerializeField]
        private FxCanvas _fxCanvas = null!;

        [SerializeField]
        private ShotFxConfig _shotFxConfig = null!;

        [SerializeField]
        private BlastFxConfig _blastFxConfig = null!;

        [SerializeField]
        private ReactorFxConfig _reactorFxConfig = null!;

        [SerializeField]
        private Transform _reactor = null!;

        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            Application.targetFrameRate = TargetFrameRate;

            containerBuilder.RegisterValue(_sessionConfig);
            containerBuilder.RegisterValue(_paletteConfig);
            containerBuilder.RegisterValue(_audioConfig);
            containerBuilder.RegisterValue(_audioView, new[] { typeof(IAudioOutput) });
            containerBuilder.RegisterValue(_hapticsConfig);
            containerBuilder.RegisterValue(_screens);
            containerBuilder.RegisterValue(_camera);
            containerBuilder.RegisterValue(_fieldConfig);
            containerBuilder.RegisterValue(_route, new[] { typeof(IRoute) });
            containerBuilder.RegisterValue(_levelConfig);
            containerBuilder.RegisterValue(_blastConfig);
            containerBuilder.RegisterValue(_convoyView, new[] { typeof(IConvoyView) });
            containerBuilder.RegisterValue(_turretConfig);
            containerBuilder.RegisterValue(_aimConfig);
            containerBuilder.RegisterValue(_turretView, new[] { typeof(ITurretView) });
            containerBuilder.RegisterValue(_aimLineView, new[] { typeof(IAimLineView) });
            containerBuilder.RegisterValue(_bulletsView, new[] { typeof(IBulletsView) });
            containerBuilder.RegisterValue(_leadMarkConfig);
            containerBuilder.RegisterValue(_leadMarkView, new[] { typeof(ILeadMarkView) });
            containerBuilder.RegisterValue(_targetMarkView, new[] { typeof(ITargetMarkView) });
            containerBuilder.RegisterValue(_feelConfig);
            containerBuilder.RegisterValue(_fxCanvas, new[] { typeof(IFxCanvas) });
            containerBuilder.RegisterValue(_shotFxConfig);
            containerBuilder.RegisterValue(_blastFxConfig);
            containerBuilder.RegisterValue(_reactorFxConfig);
            containerBuilder.RegisterValue(new ReactorPlace(_reactor.position));
            containerBuilder.RegisterType(typeof(SystemRandom), new[] { typeof(IRandom) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(FieldSpace), new[] { typeof(IFieldSpace) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterValue(_screensConfig);
            containerBuilder.RegisterValue(_endBackdrop);

            containerBuilder.RegisterValue(_tuningConfig, new[] { typeof(TuningConfig), typeof(ITuningDefaults) });

            // The ticker runs in registration order: input first, then the session that reads it.
            containerBuilder.RegisterType(typeof(PressFilters), new[] { typeof(PressFilters) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(PointerDrag), new[] { typeof(IDragInput), typeof(IUnscaledTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(GameSession), new[] { typeof(GameSession), typeof(IUnscaledTickable) }, Lifetime.Singleton, Resolution.Eager);
            containerBuilder.RegisterType(typeof(GamePause), new[] { typeof(GamePause) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(TimeScaler), new[] { typeof(TimeScaler), typeof(IRestartable), typeof(IUnscaledTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(RunTuning), new[] { typeof(RunTuning) }, Lifetime.Singleton, Resolution.Lazy);
#if UNITY_ANDROID && !UNITY_EDITOR
            containerBuilder.RegisterType(typeof(AndroidHaptics), new[] { typeof(IHaptics) }, Lifetime.Singleton, Resolution.Lazy);
#elif UNITY_WEBGL && !UNITY_EDITOR
            containerBuilder.RegisterType(typeof(WebHaptics), new[] { typeof(IHaptics) }, Lifetime.Singleton, Resolution.Lazy);
#else
            containerBuilder.RegisterType(typeof(SilentHaptics), new[] { typeof(IHaptics) }, Lifetime.Singleton, Resolution.Lazy);
#endif
            containerBuilder.RegisterType(typeof(HapticsPresenter), new[] { typeof(HapticsPresenter) }, Lifetime.Singleton, Resolution.Eager);
            containerBuilder.RegisterType(typeof(AudioPresenter), new[] { typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(AudioCues), new[] { typeof(IAudioCues) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(LaunchSplashRelease), new[] { typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            // A run's last frame counts only if this ticks before the tickable that ends the run.
            containerBuilder.RegisterType(typeof(RunClock), new[] { typeof(IRunClock), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ConvoyComposer), new[] { typeof(ConvoyComposer) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ConvoyChain), new[] { typeof(ConvoyChain), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ConvoyDamage), new[] { typeof(ConvoyDamage) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ConvoyRoster), new[] { typeof(IModuleRoster) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ReactorDanger), new[] { typeof(IReactorDanger) }, Lifetime.Singleton, Resolution.Lazy);

            // Nothing asks for the blast; it listens to the damage and grows its rings after the chain moves, so it is
            // made up front.
            containerBuilder.RegisterType(typeof(ConvoyBlast), new[] { typeof(ConvoyBlast), typeof(ITickable) }, Lifetime.Singleton, Resolution.Eager);

            // Bullets in flight move before the turret fires, so a new shot moves only for its age in this frame.
            containerBuilder.RegisterType(typeof(Bullets), new[] { typeof(Bullets), typeof(IBulletSink), typeof(IShotStats), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(TurretGun), new[] { typeof(TurretGun), typeof(IShotEvents), typeof(ITickable) }, Lifetime.Singleton, Resolution.Lazy);

            // Screens read the game after it has ticked.
            containerBuilder.RegisterType(typeof(ScreenRouter), new[] { typeof(ScreenRouter), typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(CameraFit), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);

            // The shake puts the camera at its rest place plus the offset, after the fit.
            containerBuilder.RegisterType(typeof(CameraShake), new[] { typeof(ICameraShake), typeof(IUnscaledTickable), typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ConvoyPresenter), new[] { typeof(ConvoyPresenter), typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(TurretPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(BulletsPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(MarksPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(StartHintPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(HudPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(EndScreenPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(SettingsPresenter), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(EndBackdropPresenter), new[] { typeof(EndBackdropPresenter) }, Lifetime.Singleton, Resolution.Eager);

            // Effects draw into one canvas after the world is placed; the flush after them shows the frame's shapes.
            containerBuilder.RegisterType(typeof(ShotFx), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(BlastFx), new[] { typeof(BlastFx), typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(ReactorFx), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);
            containerBuilder.RegisterType(typeof(FxCanvasFlush), new[] { typeof(ILateTickable) }, Lifetime.Singleton, Resolution.Lazy);

            // Nothing asks for the feel hooks; they only listen, so they are made up front.
            containerBuilder.RegisterType(typeof(FeelHooks), new[] { typeof(FeelHooks), typeof(IUnscaledTickable) }, Lifetime.Singleton, Resolution.Eager);
        }
    }
}
