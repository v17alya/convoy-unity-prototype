namespace ConvoyPrototype.Game.Controls
{
    // Lets the mouse stand in for a finger only while no finger touches the screen, and for a short quiet time after
    // the last touch: a mobile browser follows a tap with emulated mouse events, in the same frame or a few frames
    // later, which would press a second time.
    public sealed class MouseGate
    {
        private readonly float _quietTime;
        private float _sinceTouch = float.MaxValue;

        public MouseGate(float quietTime)
        {
            _quietTime = quietTime;
        }

        // Called once per frame with the frame's real time; true when the mouse may be read this frame.
        public bool Allows(bool isTouched, float unscaledDeltaTime)
        {
            if (isTouched)
            {
                _sinceTouch = 0f;
                return false;
            }

            if (_sinceTouch < float.MaxValue)
            {
                _sinceTouch += unscaledDeltaTime;
            }

            return _sinceTouch > _quietTime;
        }
    }
}
