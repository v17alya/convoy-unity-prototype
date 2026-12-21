using System;
using System.Collections.Generic;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Puts the convoy on screen: a view per robot whenever the chain is rolled, and every frame each view at its
    // robot's place, turned to face along the route. A destroyed robot's view is hidden; its gap stays.
    public sealed class ConvoyPresenter : ILateTickable, IDisposable
    {
        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly IConvoyView _view;

        public ConvoyPresenter(ConvoyChain convoy, ConvoyDamage damage, IConvoyView view)
        {
            _convoy = convoy;
            _damage = damage;
            _view = view;
            _convoy.Rebuilt += OnConvoyRebuilt;
            _damage.Destroyed += OnModuleDestroyed;
            Show();
        }

        public void LateTick(float deltaTime)
        {
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                ConvoyModule module = modules[i];
                float angle = Mathf.Atan2(module.Direction.y, module.Direction.x) * Mathf.Rad2Deg;
                _view.Place(i, module.Position, angle);
            }
        }

        public void Dispose()
        {
            _convoy.Rebuilt -= OnConvoyRebuilt;
            _damage.Destroyed -= OnModuleDestroyed;
        }

        private void OnConvoyRebuilt()
        {
            Show();
        }

        private void OnModuleDestroyed(ConvoyModule module)
        {
            _view.Hide(module.Index);
        }

        private void Show()
        {
            _view.Show(_convoy.Modules);
            LateTick(0f);
        }
    }
}
