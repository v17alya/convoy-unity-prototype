using UnityEngine;

namespace ConvoyPrototype.Game.Controls
{
    // Follows one finger at a time. A second finger is ignored while the first is down; when the followed finger
    // lifts and another one stays, that finger takes over from where it is, so the aim doesn't jump.
    public sealed class DragTracker
    {
        private const int NoFinger = -1;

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
        // new drag.
        public bool Sample(int fingerId, Vector2 position)
        {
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
