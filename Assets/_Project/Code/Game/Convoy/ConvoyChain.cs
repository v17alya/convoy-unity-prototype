using System;
using System.Collections.Generic;
using System.Diagnostics;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The chain of robots on the route. It is rolled when the game starts, so it shows before the first press, and
    // rolled again on every restart. During a run every living robot moves along the route at the level's speed; a
    // destroyed robot leaves its gap, the chain doesn't close up. In the Editor an edit of the level config rolls the
    // chain again while the game waits for the first press. A robot that reaches the route's end loses the run.
    public sealed class ConvoyChain : ITickable, IDisposable
    {
        private readonly GameSession _session;
        private readonly IRoute _route;
        private readonly LevelConfig _config;
        private readonly ConvoyComposer _composer;
        private readonly RunTuning _tuning;
        private readonly List<RobotConfig> _robots = new List<RobotConfig>();
        private readonly List<ConvoyModule> _modules = new List<ConvoyModule>();
        private float _speedFactor = 1f;
#if UNITY_EDITOR
        private bool _levelDirty;
#endif

        // The run's tuning scales the speed and every robot's HP, read at each roll.
        public ConvoyChain(GameSession session, IRoute route, LevelConfig config, ConvoyComposer composer, RunTuning tuning)
        {
            _session = session;
            _route = route;
            _config = config;
            _composer = composer;
            _tuning = tuning;
            _session.StateChanged += OnSessionStateChanged;
            WatchLevel();
            Build();
        }

        // Raised after the chain is rolled again: views made for the old chain no longer match it.
        public event Action? Rebuilt;

        public IReadOnlyList<ConvoyModule> Modules => _modules;

        // World units per second the living robots move during this run.
        public float Speed => _config.Speed * _speedFactor;

        // The living module furthest along the route, the one closest to the reactor; null when none is alive.
        public ConvoyModule? Lead
        {
            get
            {
                ConvoyModule? lead = null;
                for (int i = 0; i < _modules.Count; i++)
                {
                    ConvoyModule module = _modules[i];
                    if (module.IsAlive && (lead == null || module.Distance > lead.Distance))
                    {
                        lead = module;
                    }
                }

                return lead;
            }
        }

        public void Tick(float deltaTime)
        {
            ApplyLevelEdit();
            if (_session.State != SessionState.Playing)
            {
                return;
            }

            float step = Speed * deltaTime;
            float length = _route.Length;
            bool hasReachedEnd = false;
            for (int i = 0; i < _modules.Count; i++)
            {
                ConvoyModule module = _modules[i];
                if (!module.IsAlive)
                {
                    continue;
                }

                module.Distance += step;
                Place(module);

                // Compared after the move, so a long frame that carries a robot past the end still counts.
                hasReachedEnd |= module.Distance >= length;
            }

            // The route ends at the reactor: a living robot there loses the run, and the chain stops with it.
            if (hasReachedEnd)
            {
                _session.Lose();
            }
        }

        // The level config outlives the scene's container, so the subscription ends with it.
        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
            UnwatchLevel();
        }

        // A run goes back to Ready only through a restart. The session's restart list can't hold the chain: the
        // chain needs the session, and the session would need the chain to be built.
        private void OnSessionStateChanged(SessionState state)
        {
            if (state == SessionState.Ready)
            {
                Rebuild();
            }
        }

        [Conditional("UNITY_EDITOR")]
        private void WatchLevel()
        {
#if UNITY_EDITOR
            _config.Changed += OnLevelChanged;
#endif
        }

        [Conditional("UNITY_EDITOR")]
        private void UnwatchLevel()
        {
#if UNITY_EDITOR
            _config.Changed -= OnLevelChanged;
#endif
        }

#if UNITY_EDITOR
        // The edit arrives inside the config's OnValidate, where views may not build meshes, so the chain waits for
        // the next tick.
        private void OnLevelChanged()
        {
            _levelDirty = true;
        }
#endif

        // A run in progress keeps its chain; the speed applies live anyway.
        [Conditional("UNITY_EDITOR")]
        private void ApplyLevelEdit()
        {
#if UNITY_EDITOR
            if (_levelDirty && _session.State == SessionState.Ready)
            {
                _levelDirty = false;
                Rebuild();
            }
#endif
        }

        private void Rebuild()
        {
            Build();
            Rebuilt?.Invoke();
        }

        private void Build()
        {
            _composer.Compose(_robots);
            _speedFactor = _tuning.ChainSpeed;
            float hpFactor = _tuning.RobotHp;
            _modules.Clear();
            for (int i = 0; i < _robots.Count; i++)
            {
                int hp = Mathf.RoundToInt(_robots[i].Hp * hpFactor);
                var module = new ConvoyModule(i, _robots[i], hp) { Distance = _config.HeadStart - i * _config.Spacing };
                Place(module);
                _modules.Add(module);
            }
        }

        private void Place(ConvoyModule module)
        {
            RouteSample sample = _route.Sample(module.Distance);
            module.Position = sample.Position;
            module.Direction = sample.Direction;
        }
    }
}
