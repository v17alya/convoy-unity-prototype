using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Session;

namespace ConvoyPrototype.Game.Convoy
{
    // Takes HP from the convoy's modules. A module at 0 HP or below is destroyed and keeps its place in the chain as a
    // gap; hits on a destroyed module are ignored. Destroying the last living module wins the run; the session
    // ignores a win once the run has ended. A restart needs nothing here: the chain rolls new modules at full HP.
    // Hits made while a destruction is being handled (a blast) nest inside it; the win is checked once, when the
    // outermost hit has resolved.
    public sealed class ConvoyDamage
    {
        private readonly GameSession _session;
        private readonly ConvoyChain _convoy;
        private int _depth;

        public ConvoyDamage(GameSession session, ConvoyChain convoy)
        {
            _session = session;
            _convoy = convoy;
        }

        // Raised for every hit that counts, the destroying one too.
        public event Action<ConvoyModule>? Damaged;

        // Raised once per module, after its Damaged, with what destroyed it.
        public event Action<ConvoyModule, DamageCause>? Destroyed;

        public void Hit(ConvoyModule module, int amount, DamageCause cause = DamageCause.Shot)
        {
            if (!module.IsAlive)
            {
                return;
            }

            module.Hp -= amount;
            Damaged?.Invoke(module);
            if (module.Hp > 0)
            {
                return;
            }

            module.IsAlive = false;
            _depth++;
            try
            {
                Destroyed?.Invoke(module, cause);
            }
            finally
            {
                _depth--;
            }

            if (_depth == 0 && !HasLivingModule())
            {
                _session.Win();
            }
        }

        private bool HasLivingModule()
        {
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i].IsAlive)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
