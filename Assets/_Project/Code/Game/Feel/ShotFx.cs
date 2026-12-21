using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Turret;
using ConvoyPrototype.Shared.Randomness;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // Draws what a shot and a hit leave on the field, in game time: a flash at the barrel's tip for every shot, a
    // fading tracer behind every bullet, a white pop, glowing sparks thrown back toward the turret and a rising damage
    // number at every hit, and the HP bar's white trail, which holds the HP just lost for a moment and then shrinks to
    // the fill. A new chain drops them all.
    public sealed class ShotFx : ILateTickable, IDisposable
    {
        private const int NumberCapacity = 24;
        private const int PopCapacity = 16;

        private readonly IShotEvents _shots;
        private readonly Bullets _bullets;
        private readonly ConvoyChain _convoy;
        private readonly ConvoyPresenter _placement;
        private readonly ConvoyDamage _damage;
        private readonly TurretConfig _turret;
        private readonly PaletteConfig _palette;
        private readonly ShotFxConfig _config;
        private readonly IFxCanvas _canvas;
        private readonly FxParticles _sparks;
        private readonly List<int> _lastHp = new List<int>();
        private readonly List<float> _trail = new List<float>();
        private readonly List<float> _trailHold = new List<float>();
        private readonly DamageNumber[] _numbers = new DamageNumber[NumberCapacity];
        private readonly Pop[] _pops = new Pop[PopCapacity];
        private int _numberCount;
        private int _popCount;
        private float _muzzleLeft;
        private Vector2 _muzzleAt;
        private Vector2 _muzzleDirection;

        public ShotFx(IShotEvents shots, Bullets bullets, ConvoyChain convoy, ConvoyPresenter placement, ConvoyDamage damage, TurretConfig turret, PaletteConfig palette, ShotFxConfig config, IRandom random, IFxCanvas canvas)
        {
            _shots = shots;
            _bullets = bullets;
            _convoy = convoy;
            _placement = placement;
            _damage = damage;
            _turret = turret;
            _palette = palette;
            _config = config;
            _canvas = canvas;
            _sparks = new FxParticles(config.SparkCapacity, random);
            _shots.Fired += OnFired;
            _damage.Damaged += OnDamaged;
            _convoy.Rebuilt += OnConvoyRebuilt;
            OnConvoyRebuilt();
        }

        public void LateTick(float deltaTime)
        {
            DrawMuzzle(deltaTime);
            DrawTracers();
            _sparks.Tick(deltaTime, _config.SparkDrag);
            _sparks.Draw(_canvas, _config.SparkStreak, _config.SparkWidth);
            DrawPops(deltaTime);
            DrawTrails(deltaTime);
            DrawNumbers(deltaTime);
        }

        public void Dispose()
        {
            _shots.Fired -= OnFired;
            _damage.Damaged -= OnDamaged;
            _convoy.Rebuilt -= OnConvoyRebuilt;
        }

        private static Color Brighter(Color color, float factor)
        {
            return new Color(color.r * factor, color.g * factor, color.b * factor, color.a);
        }

        private void OnFired(Vector2 origin, Vector2 direction)
        {
            _muzzleLeft = _config.MuzzleTime;
            _muzzleAt = origin;
            _muzzleDirection = direction;
        }

        private void OnConvoyRebuilt()
        {
            _lastHp.Clear();
            _trail.Clear();
            _trailHold.Clear();
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                _lastHp.Add(modules[i].MaxHp);
                _trail.Add(1f);
                _trailHold.Add(0f);
            }

            _sparks.Clear();
            _numberCount = 0;
            _popCount = 0;
        }

        private void OnDamaged(ConvoyModule module)
        {
            int index = module.Index;
            int lost = _lastHp[index] - module.Hp;
            float before = (float)_lastHp[index] / module.MaxHp;
            _lastHp[index] = module.Hp;
            _trail[index] = Mathf.Max(_trail[index], before);
            _trailHold[index] = _config.TrailDelay;

            Vector2 toTurret = _turret.Position - module.Position;
            float heading = Mathf.Atan2(toTurret.y, toTurret.x) * Mathf.Rad2Deg;
            Vector2 surface = module.Position + toTurret.normalized * module.Robot.Radius;
            _sparks.Burst(FxParticles.Kind.Spark, surface, _config.SparkCount, heading, _config.SparkSpread, _config.SparkSpeed, _config.SparkLife, 0f, Brighter(_palette.GetVertexColor(PaletteRole.Bullet), _config.SparkGlow));
            if (_popCount < PopCapacity)
            {
                _pops[_popCount++] = new Pop { At = surface };
            }

            if (lost > 0 && _numberCount < NumberCapacity)
            {
                Rect bar = module.Robot.ViewPrefab.HpBarBounds;
                _numbers[_numberCount++] = new DamageNumber { At = module.Position + new Vector2(0f, bar.yMax + _config.NumberHeight * 0.5f), Value = -lost };
            }
        }

        // A white disc that shrinks and a ring that grows from it, both fading over the pop's time.
        private void DrawPops(float deltaTime)
        {
            Color white = Brighter(_palette.GetVertexColor(PaletteRole.HitFlash), _config.PopGlow);
            for (int i = _popCount - 1; i >= 0; i--)
            {
                ref Pop pop = ref _pops[i];
                pop.Age += deltaTime;
                float t = pop.Age / _config.PopTime;
                if (t >= 1f)
                {
                    _pops[i] = _pops[--_popCount];
                    continue;
                }

                Color color = white;
                color.a *= 1f - t;
                float radius = _config.PopRadius;
                _canvas.Glow(pop.At, radius * 0.5f * (1f - t), color);
                _canvas.Ring(pop.At, radius * (0.4f + 0.6f * t), _config.PopWidth * (1f - t), color);
            }
        }

        private void DrawMuzzle(float deltaTime)
        {
            if (_muzzleLeft <= 0f)
            {
                return;
            }

            float left = _muzzleLeft / _config.MuzzleTime;
            _muzzleLeft -= deltaTime;
            Color color = _palette.GetVertexColor(PaletteRole.Bullet);
            color.a *= left;
            float radius = _config.MuzzleRadius * (0.6f + 0.4f * left);
            _canvas.Glow(_muzzleAt, radius, color);
            Color tip = color;
            tip.a = 0f;
            _canvas.Line(_muzzleAt, _muzzleAt + (radius * 1.6f * _muzzleDirection), radius * 0.5f, color, tip);
        }

        private void DrawTracers()
        {
            Color head = _palette.GetVertexColor(PaletteRole.Bullet);
            Color tail = head;
            tail.a = 0f;
            for (int i = 0; i < _bullets.Count; i++)
            {
                Vector2 position = _bullets.PositionAt(i);

                // A bullet just out of the barrel trails only back to the tip.
                float flown = Vector2.Distance(position, _turret.Position) - _turret.BarrelLength;
                float length = Mathf.Min(_config.TracerLength, flown);
                if (length > 0f)
                {
                    _canvas.Line(position - _bullets.DirectionAt(i) * length, position, _config.TracerWidth, tail, head);
                }
            }
        }

        private void DrawTrails(float deltaTime)
        {
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            Color color = _palette.GetVertexColor(PaletteRole.HitFlash);
            for (int i = 0; i < modules.Count; i++)
            {
                ConvoyModule module = modules[i];
                float fill = module.HpFraction;
                if (_trailHold[i] > 0f)
                {
                    _trailHold[i] -= deltaTime;
                }
                else
                {
                    _trail[i] = Mathf.MoveTowards(_trail[i], fill, _config.TrailSpeed * deltaTime);
                }

                if (!module.IsAlive || _trail[i] <= fill)
                {
                    continue;
                }

                // The bar's box beside the robot where its view stands: the fill runs between the centres of its round
                // ends.
                Rect bar = module.Robot.ViewPrefab.HpBarBounds;
                Vector2 placed = _placement.PlacedAt(i);
                float thickness = bar.height;
                float start = bar.xMin + thickness * 0.5f;
                float span = bar.width - thickness;
                var from = new Vector2(placed.x + start + span * fill + thickness * 0.5f, placed.y + bar.center.y);
                var to = new Vector2(placed.x + start + span * _trail[i] + thickness * 0.5f, from.y);
                if (to.x > from.x)
                {
                    _canvas.Line(from, to, thickness, color, color);
                }
            }
        }

        private void DrawNumbers(float deltaTime)
        {
            Color white = _palette.GetVertexColor(PaletteRole.HitFlash);
            float height = _config.NumberHeight;
            for (int i = _numberCount - 1; i >= 0; i--)
            {
                ref DamageNumber number = ref _numbers[i];
                number.Age += deltaTime;
                float t = number.Age / _config.NumberLife;
                if (t >= 1f)
                {
                    _numbers[i] = _numbers[--_numberCount];
                    continue;
                }

                // Rises fast, then eases; fades over the second half.
                float rise = 1f - (1f - t) * (1f - t);
                Color color = white;
                color.a *= Mathf.Clamp01(2f - 2f * t);
                float width = StrokeFont.Width(1 + StrokeFont.DigitCount(number.Value), height);
                var origin = new Vector2(number.At.x - width * 0.5f, number.At.y + _config.NumberRise * rise);
                StrokeFont.Number(_canvas, number.Value, origin, height, _config.NumberStroke, color);
            }
        }

        private struct Pop
        {
            public Vector2 At;
            public float Age;
        }

        private struct DamageNumber
        {
            public Vector2 At;
            public int Value;
            public float Age;
        }
    }
}
