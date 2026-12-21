using System;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Run;

namespace ConvoyPrototype.Game.Convoy
{
    // The convoy's modules as the screens read them. Changes on every destroyed module and on every new chain.
    public sealed class ConvoyRoster : IModuleRoster, IDisposable
    {
        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;

        public ConvoyRoster(ConvoyChain convoy, ConvoyDamage damage)
        {
            _convoy = convoy;
            _damage = damage;
            _convoy.Rebuilt += OnConvoyRebuilt;
            _damage.Destroyed += OnModuleDestroyed;
        }

        public event Action? Changed;

        public int Total => _convoy.Modules.Count;

        // No module explodes yet.
        public int DestroyedByExplosion => 0;

        public bool IsExplosive(int index)
        {
            return _convoy.Modules[index].Robot.IsExplosive;
        }

        public bool IsDestroyed(int index)
        {
            return !_convoy.Modules[index].IsAlive;
        }

        public void Dispose()
        {
            _convoy.Rebuilt -= OnConvoyRebuilt;
            _damage.Destroyed -= OnModuleDestroyed;
        }

        private void OnConvoyRebuilt()
        {
            Changed?.Invoke();
        }

        [SuppressMessage("Style", "IDE0060", Justification = "The signature of ConvoyDamage.Destroyed.")]
        private void OnModuleDestroyed(ConvoyModule module)
        {
            Changed?.Invoke();
        }
    }
}
