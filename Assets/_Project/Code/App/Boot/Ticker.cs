using System;
using System.Collections.Generic;
using System.Linq;
using ConvoyPrototype.Shared.Ticking;
using Reflex.Attributes;
using UnityEngine;

namespace ConvoyPrototype.App.Boot
{
    // The one Update in the game: plain classes tick here in registration order, so their order is explicit. Real-time
    // ticks run first in the frame, then the scaled ones.
    [DisallowMultipleComponent]
    [AddComponentMenu(AppMenus.Root + "Ticker")]
    public sealed class Ticker : MonoBehaviour
    {
        private IUnscaledTickable[] _unscaledTickables = Array.Empty<IUnscaledTickable>();
        private ITickable[] _tickables = Array.Empty<ITickable>();
        private ILateTickable[] _lateTickables = Array.Empty<ILateTickable>();
        private IFixedTickable[] _fixedTickables = Array.Empty<IFixedTickable>();

        [Inject]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051", Justification = "Reflex calls it through [Inject].")]
        private void Construct(IEnumerable<IUnscaledTickable> unscaledTickables, IEnumerable<ITickable> tickables, IEnumerable<ILateTickable> lateTickables, IEnumerable<IFixedTickable> fixedTickables)
        {
            _unscaledTickables = unscaledTickables.ToArray();
            _tickables = tickables.ToArray();
            _lateTickables = lateTickables.ToArray();
            _fixedTickables = fixedTickables.ToArray();
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;
            for (int i = 0; i < _fixedTickables.Length; i++)
            {
                _fixedTickables[i].FixedTick(deltaTime);
            }
        }

        private void Update()
        {
            float unscaledDeltaTime = Time.unscaledDeltaTime;
            for (int i = 0; i < _unscaledTickables.Length; i++)
            {
                _unscaledTickables[i].UnscaledTick(unscaledDeltaTime);
            }

            float deltaTime = Time.deltaTime;
            for (int i = 0; i < _tickables.Length; i++)
            {
                _tickables[i].Tick(deltaTime);
            }
        }

        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;
            for (int i = 0; i < _lateTickables.Length; i++)
            {
                _lateTickables[i].LateTick(deltaTime);
            }
        }
    }
}
