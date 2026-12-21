using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Puts the convoy on screen: a view per robot whenever the chain is rolled, and every frame each view at its
    // robot's place, turned to face along the route. A hit robot shows its HP bar from then on and flashes white for
    // the level's flash time; a new hit restarts the flash. A destroyed robot's view is hidden; its gap stays. An
    // explosive robot shows how far its blast reaches: the reach plus the margin, in places of the chain's spacing.
    // In the Editor an edit of the blast config resizes the radii on the next frame.
    public sealed class ConvoyPresenter : ILateTickable, IDisposable
    {
        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly LevelConfig _level;
        private readonly BlastConfig _blast;
        private readonly IConvoyView _view;
        private readonly RunTuning _tuning;
        private readonly List<float> _flashLeft = new List<float>();
#if UNITY_EDITOR
        private bool _blastDirty;
#endif

        // The run's tuning gives the blast's reach, read when the chain is rolled.
        public ConvoyPresenter(ConvoyChain convoy, ConvoyDamage damage, LevelConfig level, BlastConfig blast, IConvoyView view, RunTuning tuning)
        {
            _convoy = convoy;
            _damage = damage;
            _level = level;
            _blast = blast;
            _view = view;
            _tuning = tuning;
            _convoy.Rebuilt += OnConvoyRebuilt;
            _damage.Damaged += OnModuleDamaged;
            _damage.Destroyed += OnModuleDestroyed;
            WatchBlast();
            Show();
        }

        public void LateTick(float deltaTime)
        {
            ApplyBlastEdit();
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
            UnwatchBlast();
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

        [SuppressMessage("Style", "IDE0060", Justification = "The signature of ConvoyDamage.Destroyed.")]
        private void OnModuleDestroyed(ConvoyModule module, DamageCause cause)
        {
            _flashLeft[module.Index] = 0f;
            _view.Hide(module.Index);
        }

        [Conditional("UNITY_EDITOR")]
        private void WatchBlast()
        {
#if UNITY_EDITOR
            _blast.Changed += OnBlastChanged;
#endif
        }

        [Conditional("UNITY_EDITOR")]
        private void UnwatchBlast()
        {
#if UNITY_EDITOR
            _blast.Changed -= OnBlastChanged;
#endif
        }

#if UNITY_EDITOR
        // The edit arrives inside the config's OnValidate, where views may not build meshes.
        private void OnBlastChanged()
        {
            _blastDirty = true;
        }
#endif

        [Conditional("UNITY_EDITOR")]
        private void ApplyBlastEdit()
        {
#if UNITY_EDITOR
            if (_blastDirty)
            {
                _blastDirty = false;
                ShowBlastRadii();
            }
#endif
        }

        private void Show()
        {
            _flashLeft.Clear();
            for (int i = 0; i < _convoy.Modules.Count; i++)
            {
                _flashLeft.Add(0f);
            }

            _view.Show(_convoy.Modules);
            ShowBlastRadii();
            LateTick(0f);
        }

        private void ShowBlastRadii()
        {
            float radius = _blast.RadiusFor(_tuning.BlastReach, _level.Spacing);
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i].Robot.IsExplosive)
                {
                    _view.ShowBlastRadius(i, radius);
                }
            }
        }
    }
}
