using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Puts the convoy on screen: a view per robot whenever the chain is rolled, and every frame each view at its
    // robot's place, turned to face along the route. A hit robot shows its HP bar from then on and flashes white for
    // the level's flash time; a new hit restarts the flash. A destroyed robot's view is hidden; its gap stays.
    public sealed class ConvoyPresenter : ILateTickable, IDisposable
    {
        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly LevelConfig _level;
        private readonly IConvoyView _view;
        private readonly List<float> _flashLeft = new List<float>();

        public ConvoyPresenter(ConvoyChain convoy, ConvoyDamage damage, LevelConfig level, IConvoyView view)
        {
            _convoy = convoy;
            _damage = damage;
            _level = level;
            _view = view;
            _convoy.Rebuilt += OnConvoyRebuilt;
            _damage.Damaged += OnModuleDamaged;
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
                if (_flashLeft[i] <= 0f)
                {
                    continue;
                }

                _flashLeft[i] -= deltaTime;
                if (_flashLeft[i] <= 0f)
                {
                    _view.SetFlash(i, false);
                }
            }
        }

        public void Dispose()
        {
            _convoy.Rebuilt -= OnConvoyRebuilt;
            _damage.Damaged -= OnModuleDamaged;
            _damage.Destroyed -= OnModuleDestroyed;
        }

        private void OnConvoyRebuilt()
        {
            Show();
        }

        private void OnModuleDamaged(ConvoyModule module)
        {
            _view.ShowHp(module.Index, module.HpFraction, module.Robot.IsExplosive ? PaletteRole.Explosive : PaletteRole.Robot);
            _view.SetFlash(module.Index, true);
            _flashLeft[module.Index] = _level.HitFlashTime;
        }

        private void OnModuleDestroyed(ConvoyModule module)
        {
            _flashLeft[module.Index] = 0f;
            _view.Hide(module.Index);
        }

        private void Show()
        {
            _flashLeft.Clear();
            for (int i = 0; i < _convoy.Modules.Count; i++)
            {
                _flashLeft.Add(0f);
            }

            _view.Show(_convoy.Modules);
            LateTick(0f);
        }
    }
}
