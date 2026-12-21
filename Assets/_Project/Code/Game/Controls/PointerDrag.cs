using System;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ConvoyPrototype.Game.Controls
{
    // The one place that reads touch and mouse devices. Touches come through EnhancedTouch, which keeps finger ids
    // stable; the mouse stands in for a finger in the Editor and on desktop, and gives way to any touch. It ticks on
    // real time, so a pause doesn't freeze the mouse's quiet time.
    public sealed class PointerDrag : IDragInput, IUnscaledTickable, IDisposable
    {
        private const int MouseFingerId = int.MaxValue;

        // Browsers send the emulated mouse events of a tap within a few frames of its touch end.
        private const float MouseQuietTime = 0.5f;

        private readonly DragTracker _tracker = new DragTracker();
        private readonly MouseGate _mouseGate = new MouseGate(MouseQuietTime);
        private readonly PressFilters _filters;

        public PointerDrag(PressFilters filters)
        {
            _filters = filters;
            EnhancedTouchSupport.Enable();
        }

        public event Action? Pressed;

        public bool IsHeld => _tracker.IsHeld;

        public Vector2 Delta => _tracker.Delta / Mathf.Max(1, Screen.height);

        public Vector2 Position => _tracker.Position;

        public void UnscaledTick(float unscaledDeltaTime)
        {
            _tracker.BeginFrame();
            bool isPressed = false;
            bool isTouched = false;
            foreach (UnityEngine.InputSystem.EnhancedTouch.Touch touch in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
            {
                isTouched = true;
                if (touch.phase is TouchPhase.Ended or TouchPhase.Canceled)
                {
                    continue;
                }

                isPressed |= _tracker.Sample(touch.finger.index, touch.screenPosition) && !_filters.Ignores(touch.screenPosition);
            }

            Mouse? mouse = Mouse.current;
            if (_mouseGate.Allows(isTouched, unscaledDeltaTime) && mouse != null && mouse.leftButton.isPressed)
            {
                Vector2 position = mouse.position.ReadValue();
                isPressed |= _tracker.Sample(MouseFingerId, position) && !_filters.Ignores(position);
            }

            _tracker.EndFrame();
            if (isPressed)
            {
                Pressed?.Invoke();
            }
        }

        public void Dispose()
        {
            EnhancedTouchSupport.Disable();
        }
    }
}
