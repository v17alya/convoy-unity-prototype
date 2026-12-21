using System;
using System.Collections.Generic;
using UnityEngine;

namespace ConvoyPrototype.Game.Controls
{
    // Follows one finger at a time. A second finger is ignored while the first is down; when the followed finger
    // lifts and another one stays, that finger takes over from where it is, so the aim doesn't jump. A finger whose
    // press lands where the game takes no press (a button, an open modal screen) is left out until it lifts.
    public sealed class DragTracker
    {
        private const int NoFinger = -1;

        private readonly HashSet<int> _ignoredFingers = new HashSet<int>();
        private HashSet<int> _downFingers = new HashSet<int>();
        private HashSet<int> _wasDownFingers = new HashSet<int>();
        private int _fingerId = NoFinger;
        private Vector2 _lastPosition;
        private bool _isFingerSeen;
        private int _candidateId = NoFinger;
        private Vector2 _candidatePosition;

        public bool IsHeld => _fingerId != NoFinger;

        public Vector2 Delta { get; private set; }

        // The followed finger's last place; kept after it lifts.
        public Vector2 Position => _lastPosition;

        public void BeginFrame()
        {
            Delta = Vector2.zero;
            _isFingerSeen = false;
            _candidateId = NoFinger;
        }

        // Reports a finger that is down this frame, between BeginFrame and EndFrame. True when this finger starts a
        // new drag. The filter is asked only on the frame the finger goes down.
        public bool Sample(int fingerId, Vector2 position, Predicate<Vector2>? ignoresPress = null)
        {
            _downFingers.Add(fingerId);
            if (!_wasDownFingers.Contains(fingerId) && ignoresPress != null && ignoresPress(position))
            {
                _ignoredFingers.Add(fingerId);
            }

            if (_ignoredFingers.Contains(fingerId))
            {
                return false;
            }

            if (_fingerId == NoFinger)
            {
                _fingerId = fingerId;
                _lastPosition = position;
                _isFingerSeen = true;
                return true;
            }

            if (fingerId == _fingerId)
            {
                Delta = position - _lastPosition;
                _lastPosition = position;
                _isFingerSeen = true;
            }
            else if (_candidateId == NoFinger)
            {
                _candidateId = fingerId;
                _candidatePosition = position;
            }

            return false;
        }

        public void EndFrame()
        {
            _ignoredFingers.IntersectWith(_downFingers);
            (_wasDownFingers, _downFingers) = (_downFingers, _wasDownFingers);
            _downFingers.Clear();
            if (_isFingerSeen)
            {
                return;
            }

            _fingerId = _candidateId;
            if (_candidateId != NoFinger)
            {
                _lastPosition = _candidatePosition;
            }
        }
    }
}
