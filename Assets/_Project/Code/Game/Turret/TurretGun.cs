using System;
using ConvoyPrototype.Game.Controls;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // The player's turret. While the run is on and a finger is held, the barrel turns toward the finger at the turn
    // speed, the shortest way, and fires along itself at the fire rate. The first shot of a hold goes at once, from the
    // tip; the cooldown runs on while the finger is up, so tapping fires no faster than holding. Later shots are
    // counted against time, so a long frame fires every shot it covers, each with its age. A restart points the barrel up again.
    public sealed class TurretGun : ITickable, IDisposable
    {
        private const float StartAngle = 90f;

        private readonly GameSession _session;
        private readonly IDragInput _input;
        private readonly IFieldSpace _field;
        private readonly TurretConfig _config;
        private readonly IBulletSink _bullets;
        private float _untilShot;

        public TurretGun(GameSession session, IDragInput input, IFieldSpace field, TurretConfig config, IBulletSink bullets)
        {
            _session = session;
            _input = input;
            _field = field;
            _config = config;
            _bullets = bullets;
            _session.StateChanged += OnSessionStateChanged;
        }

        // The barrel's direction: degrees from +X, counter-clockwise.
        public float Angle { get; private set; } = StartAngle;

        // The finger's world point while aiming; the last one after.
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

            Vector2 position = _config.Position;
            AimTarget = _field.ScreenToWorld(_input.Position);
            Vector2 toTarget = AimTarget - position;
            if (toTarget.sqrMagnitude > 1e-8f)
            {
                float target = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
                Angle = Mathf.DeltaAngle(0f, Mathf.MoveTowardsAngle(Angle, target, _config.TurnSpeed * deltaTime));
            }

            // A turret that was ready before this frame fires now, from the tip; only a cooldown that ran out during
            // the frame leaves shots that were due earlier in it.
            _untilShot = _untilShot <= 0f ? 0f : _untilShot - deltaTime;
            if (_untilShot > 0f)
            {
                return;
            }

            float radians = Angle * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            Vector2 tip = position + direction * _config.BarrelLength;
            float interval = 1f / _config.FireRate;
            while (_untilShot <= 0f)
            {
                // The overshoot is how long ago the shot was due within this frame.
                _bullets.Spawn(tip, direction, -_untilShot);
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
        }
    }
}
