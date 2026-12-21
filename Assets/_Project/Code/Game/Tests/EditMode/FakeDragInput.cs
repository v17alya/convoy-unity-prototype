using System;
using ConvoyPrototype.Game.Controls;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class FakeDragInput : IDragInput
    {
        public event Action Pressed;

        public bool IsHeld { get; set; }

        public Vector2 Delta => Vector2.zero;

        public Vector2 Position { get; set; }

        public void Press()
        {
            Pressed?.Invoke();
        }
    }
}
