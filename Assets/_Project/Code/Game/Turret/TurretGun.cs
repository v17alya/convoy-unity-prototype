using System;
using ConvoyPrototype.Game.Controls;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // The player's turret. While the run is on and a finger is held, the barrel aims as the applied control mode says
    // and fires along itself at the fire rate. The first shot of a hold goes at once, from the tip; the cooldown runs
    // on while the finger is up, so tapping fires no faster than holding. Later shots are counted against time, so a
    // long frame fires every shot it covers, each with its age. A restart points the barrel up again and reads the
    // fire rate from the run's tuning.
    public sealed class TurretGun : ITickable, IShotEvents, IDisposable
    {
        private const float StartAngle = 90f;

        private readonly GameSession _session;
        private readonly IDragInput _input;
        private readonly TurretConfig _config;
        private readonly RunTuning _tuning;
        private readonly IAimInput _pointAim;
        private readonly IAimInput _dialAim;
        private readonly IBulletSink _bullets;
        private float _untilShot;
        private float _fireRate;

        public TurretGun(GameSession session, IDragInput input, IFieldSpace field, TurretConfig config, AimConfig aim, RunTuning tuning, IBulletSink bullets)
        {
            _session = session;
            _input = input;
            _config = config;
            _tuning = tuning;
            _pointAim = new PointAim(input, field, config);
            _dialAim = new DialAim(input, field, config, aim);
            _bullets = bullets;
            _fireRate = tuning.FireRate;
            _session.StateChanged += OnSessionStateChanged;
        }

        public event Action<Vector2, Vector2>? Fired;

        // The barrel's direction: degrees from +X, counter-clockwise.
        public float Angle { get; private set; } = StartAngle;

        // The world point the aim runs toward while aiming (the finger in Point mode, a point along the barrel in
        // Dial mode); the last one after.
        public Vector2 AimTarget { get; private set; }

        public bool IsAiming { get; private set; }

        public void Tick(float deltaTime)
        {
            IsAiming = _session.State == SessionState.Playing && _input.IsHeld;
            if (!IsAiming)
            {
                _untilShot = Mathf.Max(0f, _untilShot - deltaTime);
                return;
            }

            // The mode changes only with a restart, so reading it each frame needs no subscription.
            IAimInput aim = _tuning.Mode == ControlMode.Dial ? _dialAim : _pointAim;
            Angle = aim.Aim(Angle, deltaTime, out Vector2 target);
            AimTarget = target;

            // A turret that was ready before this frame fires now, from the tip; only a cooldown that ran out during
            // the frame leaves shots that were due earlier in it.
            _untilShot = _untilShot <= 0f ? 0f : _untilShot - deltaTime;
            if (_untilShot > 0f)
            {
                return;
            }

            float radians = Angle * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            Vector2 tip = _config.Position + direction * _config.BarrelLength;
            float interval = 1f / _fireRate;
            // A shot that ends the run is the last one of a long frame.
            while (_untilShot <= 0f && _session.State == SessionState.Playing)
            {
                // The overshoot is how long ago the shot was due within this frame.
                _bullets.Spawn(tip, direction, -_untilShot);
                Fired?.Invoke(tip, direction);
                _untilShot += interval;
            }
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        // A run goes back to Ready only through a restart. The session's restart list can't hold the turret: the
        // turret needs the session, and the session would need the turret to be built.
        private void OnSessionStateChanged(SessionState state)
        {
            if (state != SessionState.Ready)
            {
                return;
            }

            Angle = StartAngle;
            IsAiming = false;
            _untilShot = 0f;
            _fireRate = _tuning.FireRate;
        }
    }
}
