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
    // robot's place, turned to face along the route, swaying a little across it and about its heading. A hit robot
    // shows its HP bar from then on, flashes white for the level's flash time and its body swells and settles; a new
    // hit restarts both. An explosive's core pulses, faster as its HP runs out. A destroyed robot's view is hidden;
    // its gap stays. An explosive robot shows how far its blast reaches: the reach plus the margin, in places of the
    // chain's spacing. In the Editor an edit of the blast config resizes the radii on the next frame.
    public sealed class ConvoyPresenter : ILateTickable, IDisposable
    {
        // Neighbours sway out of step: radians of phase between one place and the next.
        private const float SwayPhaseStep = 1.7f;

        // The body's rock trails its sideways sway by this many radians.
        private const float RockLag = 0.8f;

        private readonly ConvoyChain _convoy;
        private readonly ConvoyDamage _damage;
        private readonly LevelConfig _level;
        private readonly BlastConfig _blast;
        private readonly IConvoyView _view;
        private readonly RunTuning _tuning;
        private readonly List<float> _flashLeft = new List<float>();
        private readonly List<float> _bumpLeft = new List<float>();
        private readonly List<float> _corePhase = new List<float>();
        private readonly List<Vector2> _placed = new List<Vector2>();
        private float _time;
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
            _time += deltaTime;
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                ConvoyModule module = modules[i];

                // Each robot sways on its own phase: a little across the route and a little about its heading.
                float sway = Mathf.Sin((_time * _level.SwayFrequency * 2f * Mathf.PI) + (i * SwayPhaseStep));
                float rock = Mathf.Sin((_time * _level.SwayFrequency * 2f * Mathf.PI) + (i * SwayPhaseStep) + RockLag);
                var across = new Vector2(-module.Direction.y, module.Direction.x);
                float angle = (Mathf.Atan2(module.Direction.y, module.Direction.x) * Mathf.Rad2Deg) + (rock * _level.SwayAngle);
                _bumpLeft[i] = Mathf.Max(0f, _bumpLeft[i] - deltaTime);
                float bump = _bumpLeft[i] / _level.HitBumpTime;
                _placed[i] = module.Position + (across * (sway * _level.SwayOffset));
                _view.Place(i, _placed[i], angle, 1f + (_level.HitBump * bump * bump));
                if (module.Robot.IsExplosive)
                {
                    PulseCore(module, deltaTime);
                }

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

        // Where the robot's view stands this frame, its sway included; its place on the route until the first frame.
        public Vector2 PlacedAt(int index)
        {
            return _placed[index];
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
            _bumpLeft[module.Index] = _level.HitBumpTime;
        }

        // The core beats faster as the explosive's HP runs out.
        private void PulseCore(ConvoyModule module, float deltaTime)
        {
            float rate = Mathf.Lerp(_level.CorePulseRateLow, _level.CorePulseRate, module.HpFraction);
            float phase = Mathf.Repeat(_corePhase[module.Index] + (rate * deltaTime), 1f);
            _corePhase[module.Index] = phase;
            float beat = 0.5f - (0.5f * Mathf.Cos(phase * 2f * Mathf.PI));
            _view.ScaleCore(module.Index, 1f + (_level.CorePulse * beat));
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
            _bumpLeft.Clear();
            _corePhase.Clear();
            _placed.Clear();
            for (int i = 0; i < _convoy.Modules.Count; i++)
            {
                _flashLeft.Add(0f);
                _bumpLeft.Add(0f);
                _corePhase.Add(0f);
                _placed.Add(_convoy.Modules[i].Position);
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
