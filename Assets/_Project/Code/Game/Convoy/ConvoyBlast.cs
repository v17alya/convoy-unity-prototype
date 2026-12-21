using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Explodes destroyed explosive modules. A blast hits every module within the reach on each side of its place; the
    // reach counts places, so a destroyed module's gap uses up reach like any other. The blast is a ring that grows
    // from where the explosive died to the drawn radius in the ring time, in game time; a module takes its damage
    // when the ring reaches it, at the latest when the ring is full. With the chain on, an explosive the ring
    // destroys explodes in turn, so a module explodes at most once because it is destroyed once. Rings grow only
    // while the run is on; a restart drops them. The damage and the reach come from the run's tuning, read when the
    // chain is rolled.
    public sealed class ConvoyBlast : ITickable, IDisposable
    {
        // Rings made up front: as many as the settings allow explosives, so a run makes none.
        private const int SpareRings = 4;

        private readonly GameSession _session;
        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly BlastConfig _config;
        private readonly LevelConfig _level;
        private readonly RunTuning _tuning;
        private readonly List<Ring> _rings = new List<Ring>(SpareRings);
        private readonly Stack<Ring> _spare = new Stack<Ring>(SpareRings);
        private int _reach;
        private int _blastDamage;

        public ConvoyBlast(GameSession session, ConvoyChain convoy, ConvoyDamage damage, BlastConfig config, LevelConfig level, RunTuning tuning)
        {
            _session = session;
            _convoy = convoy;
            _damage = damage;
            _config = config;
            _level = level;
            _tuning = tuning;
            for (int i = 0; i < SpareRings; i++)
            {
                _spare.Push(new Ring());
            }

            ReadTuning();
            _damage.Destroyed += OnModuleDestroyed;
            _convoy.Rebuilt += OnConvoyRebuilt;
        }

        // Raised when an explosive explodes: the ring's centre, its full radius and the seconds it takes to grow.
        public event Action<Vector2, float, float>? Exploded;

        // Places along the chain a blast reaches on each side in this run.
        public int Reach => _reach;

        // World radius of a blast's ring when full.
        public float Radius => _config.RadiusFor(_reach, _level.Spacing);

        // Rings still growing.
        public int Pending => _rings.Count;

        public void Tick(float deltaTime)
        {
            if (_session.State != SessionState.Playing)
            {
                return;
            }

            // A ring that destroys an explosive adds a new one; it starts growing on the next frame.
            int count = _rings.Count;
            for (int i = 0; i < count; i++)
            {
                Grow(_rings[i], deltaTime);
            }

            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                Ring ring = _rings[i];
                if (ring.Targets.Count == 0)
                {
                    _rings.RemoveAt(i);
                    _spare.Push(ring);
                }
            }
        }

        // Whether a module destroyed this way explodes: an explosive does, unless a blast destroyed it with the chain off.
        public bool Explodes(ConvoyModule module, DamageCause cause)
        {
            return module.Robot.IsExplosive && (cause != DamageCause.Blast || _config.Chain);
        }

        public void Dispose()
        {
            _damage.Destroyed -= OnModuleDestroyed;
            _convoy.Rebuilt -= OnConvoyRebuilt;
        }

        private void OnConvoyRebuilt()
        {
            ReadTuning();
            for (int i = 0; i < _rings.Count; i++)
            {
                _spare.Push(_rings[i]);
            }

            _rings.Clear();
        }

        private void ReadTuning()
        {
            _reach = _tuning.BlastReach;
            _blastDamage = _tuning.BlastDamage;
        }

        private void OnModuleDestroyed(ConvoyModule module, DamageCause cause)
        {
            if (!Explodes(module, cause))
            {
                return;
            }

            Ring ring = _spare.Count > 0 ? _spare.Pop() : new Ring();
            ring.Center = module.Position;
            ring.Age = 0f;
            ring.Targets.Clear();
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            int first = Math.Max(0, module.Index - _reach);
            int last = Math.Min(modules.Count - 1, module.Index + _reach);
            for (int i = first; i <= last; i++)
            {
                if (i != module.Index && modules[i].IsAlive)
                {
                    ring.Targets.Add(modules[i]);
                }
            }

            _rings.Add(ring);
            Exploded?.Invoke(ring.Center, Radius, _config.RingTime);
        }

        private void Grow(Ring ring, float deltaTime)
        {
            ring.Age += deltaTime;
            bool isFull = ring.Age >= _config.RingTime;
            float radius = Radius * Mathf.Clamp01(ring.Age / _config.RingTime);
            for (int i = ring.Targets.Count - 1; i >= 0; i--)
            {
                ConvoyModule target = ring.Targets[i];
                if (!isFull && (target.Position - ring.Center).sqrMagnitude > radius * radius)
                {
                    continue;
                }

                ring.Targets.RemoveAt(i);
                _damage.Hit(target, _blastDamage, DamageCause.Blast);
            }
        }

        private sealed class Ring
        {
            public Vector2 Center { get; set; }

            public float Age { get; set; }

            // Room for both sides at the longest reach the settings allow.
            public List<ConvoyModule> Targets { get; } = new List<ConvoyModule>(6);
        }
    }
}
