using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // The turret's bullets in flight. Each moves in a straight line at the bullet speed, tested along the whole path
    // it covers in a frame against every living module's circle, so no frame time lets it pass through one; the
    // nearest module on the path takes the hit and the bullet is gone. A bullet that leaves what the camera shows is
    // gone too. Bullets fly only while the run is on and leave the field when it ends; a new run starts with the shot
    // counts at 0.
    // It ticks before the turret: a new shot moves only for its age within the frame it was fired in.
    public sealed class Bullets : IBulletSink, IShotStats, ITickable, IDisposable
    {
        // Far more than the fire rate and the screen's height let fly at once; a shot beyond it is dropped.
        private const int Capacity = 64;

        private readonly GameSession _session;
        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly TurretConfig _config;
        private readonly IFieldSpace _field;
        private readonly Bullet[] _bullets = new Bullet[Capacity];

        public Bullets(GameSession session, ConvoyChain convoy, ConvoyDamage damage, TurretConfig config, IFieldSpace field)
        {
            _session = session;
            _convoy = convoy;
            _damage = damage;
            _config = config;
            _field = field;
            _session.StateChanged += OnSessionStateChanged;
        }

        public int Count { get; private set; }

        public int Fired { get; private set; }

        public int Hits { get; private set; }

        public Vector2 PositionAt(int index)
        {
            return _bullets[index].Position;
        }

        // Unit direction the bullet flies.
        public Vector2 DirectionAt(int index)
        {
            return _bullets[index].Direction;
        }

        public void Spawn(Vector2 origin, Vector2 direction, float age)
        {
            if (Count == Capacity || _session.State != SessionState.Playing)
            {
                return;
            }

            Fired++;
            _bullets[Count] = new Bullet { Position = origin, Direction = direction };
            Count++;
            if (!Advance(Count - 1, _config.BulletSpeed * Mathf.Max(0f, age)) && _session.State == SessionState.Playing)
            {
                Remove(Count - 1);
            }
        }

        public void Tick(float deltaTime)
        {
            if (_session.State != SessionState.Playing)
            {
                return;
            }

            float step = _config.BulletSpeed * deltaTime;
            for (int i = Count - 1; i >= 0; i--)
            {
                if (Advance(i, step))
                {
                    continue;
                }

                // A hit that ends the run has already taken every bullet off.
                if (_session.State != SessionState.Playing)
                {
                    return;
                }

                Remove(i);
            }
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
        }

        // The end of a run takes the bullets in flight off the field and keeps the counts for the end screen. A run
        // goes back to Ready only through a restart. The session's restart list can't hold the bullets: they need the
        // session, and the session would need them to be built.
        private void OnSessionStateChanged(SessionState state)
        {
            if (state is SessionState.Won or SessionState.Lost)
            {
                Count = 0;
                return;
            }

            if (state != SessionState.Ready)
            {
                return;
            }

            Count = 0;
            Fired = 0;
            Hits = 0;
        }

        // Moves the bullet the distance along its line; false when it hit a module or left the view.
        private bool Advance(int index, float distance)
        {
            Bullet bullet = _bullets[index];
            Vector2 end = bullet.Position + bullet.Direction * distance;
            float radius = _config.BulletRadius;
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            ConvoyModule? target = null;
            float nearest = float.MaxValue;
            for (int i = 0; i < modules.Count; i++)
            {
                ConvoyModule module = modules[i];
                if (module.IsAlive
                    && SegmentCircle.FirstHit(bullet.Position, end, module.Position, radius + module.Robot.Radius, out float at)
                    && at < nearest)
                {
                    nearest = at;
                    target = module;
                }
            }

            if (target != null)
            {
                Hits++;
                _damage.Hit(target, _config.Damage, DamageCause.Shot);
                return false;
            }

            _bullets[index].Position = end;
            Rect view = _field.VisibleRect;
            return end.x >= view.xMin - radius && end.x <= view.xMax + radius && end.y >= view.yMin - radius && end.y <= view.yMax + radius;
        }

        private void Remove(int index)
        {
            Count--;
            _bullets[index] = _bullets[Count];
        }

        private struct Bullet
        {
            public Vector2 Position;
            public Vector2 Direction;
        }
    }
}
