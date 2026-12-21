using System;
using ConvoyPrototype.Game.Controls;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class FakeDragInput : IDragInput
    {
        public event Action Pressed;

        public bool IsHeld => false;

        public Vector2 Delta => Vector2.zero;

        public void Press()
        {
            Pressed?.Invoke();
        }
    }
}
