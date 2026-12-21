using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Settings;

namespace ConvoyPrototype.Game.Convoy
{
    // Explodes destroyed explosive modules. A blast hits every living module within the reach on each side of its
    // place; the reach counts places, so a destroyed module's gap uses up reach like any other. With the chain on, an
    // explosive the blast destroys explodes in turn. Blasts are queued and run one after another, never nested, and a
    // module explodes at most once because it is destroyed once. The damage lands at once. The damage and the reach
    // come from the run's tuning, read when the chain is rolled.
    public sealed class ConvoyBlast : IDisposable
    {
        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly BlastConfig _config;
        private readonly RunTuning _tuning;
        private readonly Queue<ConvoyModule> _pending = new Queue<ConvoyModule>();
        private bool _isExploding;
        private int _reach;
        private int _blastDamage;

        public ConvoyBlast(ConvoyChain convoy, ConvoyDamage damage, BlastConfig config, RunTuning tuning)
        {
            _convoy = convoy;
            _damage = damage;
            _config = config;
            _tuning = tuning;
            ReadTuning();
            _damage.Destroyed += OnModuleDestroyed;
            _convoy.Rebuilt += ReadTuning;
        }

        // Whether a module destroyed this way explodes: an explosive does, unless a blast destroyed it with the chain off.
        public bool Explodes(ConvoyModule module, DamageCause cause)
        {
            return module.Robot.IsExplosive && (cause != DamageCause.Blast || _config.Chain);
        }

        public void Dispose()
        {
            _damage.Destroyed -= OnModuleDestroyed;
            _convoy.Rebuilt -= ReadTuning;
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

            _pending.Enqueue(module);
            if (_isExploding)
            {
                return;
            }

            _isExploding = true;
            try
            {
                while (_pending.Count > 0)
                {
                    Explode(_pending.Dequeue());
                }
            }
            finally
            {
                _pending.Clear();
                _isExploding = false;
            }
        }

        private void Explode(ConvoyModule source)
        {
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            int first = Math.Max(0, source.Index - _reach);
            int last = Math.Min(modules.Count - 1, source.Index + _reach);
            for (int i = first; i <= last; i++)
            {
                if (i != source.Index)
                {
                    _damage.Hit(modules[i], _blastDamage, DamageCause.Blast);
                }
            }
        }
    }
}
