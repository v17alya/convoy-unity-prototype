using System;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Shared.Randomness;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // Draws destructions and blasts, in game time: a destroyed robot throws shards in its colour and sends out a
    // white shock ring; a blast throws more and faster from its centre. A blast's ring grows from the explosive to its radius in
    // the ring time, as the damage does, with a glow inside that fades, and then fades itself. A new chain drops
    // them all. Other effects can ask for a burst of shards and a ring anywhere.
    public sealed class BlastFx : ILateTickable, IDisposable
    {
        private const int RingCapacity = 24;

        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly ConvoyBlast _blast;
        private readonly PaletteConfig _palette;
        private readonly BlastFxConfig _config;
        private readonly IFxCanvas _canvas;
        private readonly FxParticles _shards;
        private readonly Ring[] _rings = new Ring[RingCapacity];
        private int _ringCount;

        public BlastFx(ConvoyChain convoy, ConvoyDamage damage, ConvoyBlast blast, PaletteConfig palette, BlastFxConfig config, IRandom random, IFxCanvas canvas)
        {
            _convoy = convoy;
            _damage = damage;
            _blast = blast;
            _palette = palette;
            _config = config;
            _canvas = canvas;
            _shards = new FxParticles(config.ShardCapacity, random);
            _damage.Destroyed += OnDestroyed;
            _blast.Exploded += OnExploded;
            _convoy.Rebuilt += OnConvoyRebuilt;
        }

        public void LateTick(float deltaTime)
        {
            _shards.Tick(deltaTime, _config.ShardDrag);
            _shards.Draw(_canvas, 0f, 0f);
            for (int i = _ringCount - 1; i >= 0; i--)
            {
                ref Ring ring = ref _rings[i];
                ring.Age += deltaTime;
                if (ring.Age >= ring.GrowTime + ring.FadeTime)
                {
                    _rings[i] = _rings[--_ringCount];
                    continue;
                }

                DrawRing(ring);
            }
        }

        public void Dispose()
        {
            _damage.Destroyed -= OnDestroyed;
            _blast.Exploded -= OnExploded;
            _convoy.Rebuilt -= OnConvoyRebuilt;
        }

        // Shards from the centre in every direction, scale times the usual count and speed, and a ring.
        public void Burst(Vector2 centre, PaletteRole role, float scale)
        {
            Color color = _palette.GetVertexColor(role);
            int count = Mathf.RoundToInt(_config.ShardCount * scale);
            _shards.Burst(FxParticles.Kind.Shard, centre, count, 0f, 180f, _config.ShardSpeed * scale, _config.ShardLife, _config.ShardSize, color);
            AddRing(centre, _config.ShockRadius * scale, _config.ShockWidth * scale, _config.ShockTime, 0f, _palette.GetVertexColor(PaletteRole.HitFlash), 0f);
        }

        private void OnConvoyRebuilt()
        {
            _shards.Clear();
            _ringCount = 0;
        }

        private void OnDestroyed(ConvoyModule module, DamageCause cause)
        {
            // An explosive that explodes bursts with its blast.
            if (!_blast.Explodes(module, cause))
            {
                Burst(module.Position, module.Robot.IsExplosive ? PaletteRole.Explosive : PaletteRole.Robot, 1f);
            }
        }

        private void OnExploded(Vector2 centre, float radius, float growTime)
        {
            Burst(centre, PaletteRole.Explosive, _config.ExplosiveShards);
            AddRing(centre, radius, _config.BlastRingWidth, growTime, _config.BlastFade, _palette.GetVertexColor(PaletteRole.Explosive), _config.BlastGlow);
        }

        private void AddRing(Vector2 centre, float radius, float width, float growTime, float fadeTime, Color color, float glow)
        {
            if (_ringCount == RingCapacity)
            {
                return;
            }

            _rings[_ringCount++] = new Ring
            {
                Centre = centre,
                Radius = radius,
                Width = width,
                GrowTime = growTime,
                FadeTime = fadeTime,
                Color = color,
                Glow = glow,
            };
        }

        // A ring with a fade time grows evenly, as a blast's damage spreads, and fades once full; one without eases out
        // and fades as it grows.
        private void DrawRing(Ring ring)
        {
            float grow = Mathf.Clamp01(ring.Age / ring.GrowTime);
            bool hasFade = ring.FadeTime > 0f;
            float fade = hasFade ? 1f - Mathf.Clamp01((ring.Age - ring.GrowTime) / ring.FadeTime) : 1f - grow;
            float radius = ring.Radius * (hasFade ? grow : 1f - ((1f - grow) * (1f - grow)));
            Color color = ring.Color;
            color.a *= fade;
            _canvas.Ring(ring.Centre, Mathf.Max(0.001f, radius), ring.Width * (0.4f + 0.6f * fade), color);
            if (ring.Glow > 0f)
            {
                Color glow = ring.Color;
                glow.a *= ring.Glow * (1f - grow) * fade;
                _canvas.Glow(ring.Centre, Mathf.Max(0.001f, radius), glow);
            }
        }

        private struct Ring
        {
            public Vector2 Centre;
            public float Radius;
            public float Width;
            public float GrowTime;
            public float FadeTime;
            public float Age;
            public Color Color;
            public float Glow;
        }
    }
}
