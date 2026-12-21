using System.Collections.Generic;
using UnityEngine;

namespace ConvoyPrototype.Game.Controls
{
    // The parts of the screen whose presses don't count as a tap anywhere. Screens add themselves here, so the input
    // doesn't depend on them.
    public sealed class PressFilters
    {
        private readonly List<IPressFilter> _filters = new List<IPressFilter>();

        public void Add(IPressFilter filter)
        {
            _filters.Add(filter);
        }

        public bool Ignores(Vector2 screenPosition)
        {
            foreach (IPressFilter filter in _filters)
            {
                if (filter.Ignores(screenPosition))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
