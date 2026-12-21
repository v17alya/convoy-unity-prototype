using System;

namespace ConvoyPrototype.Game.Convoy
{
    // Takes HP from the convoy's modules. A module at 0 HP or below is destroyed and keeps its place in the chain as a
    // gap; hits on a destroyed module are ignored. A restart needs nothing here: the chain rolls new modules at full HP.
    public sealed class ConvoyDamage
    {
        // Raised for every hit that counts, the destroying one too.
        public event Action<ConvoyModule>? Damaged;

        // Raised once per module, after its Damaged.
        public event Action<ConvoyModule>? Destroyed;

        public void Hit(ConvoyModule module, int amount)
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
            Destroyed?.Invoke(module);
        }
    }
}
