using ConvoyPrototype.Game.Settings;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // The start hint's layer: a pill with the prompt and a moving finger, one variant per control mode. In Point mode
    // the finger pulses where a press aims; in Dial mode it slides along a track. Either motion is a transition on the
    // shown finger; each time it ends the view flips the transition's target, so the style sheet's duration alone
    // sets the rhythm.
    public sealed class StartHintView
    {
        public const string LayerName = "hint";
        public const string FingerName = "hint-finger";
        public const string DialFingerName = "hint-dial-finger";
        public const string TextName = "hint-text";
        public const string DialClass = "start-hint--dial";

        private const string GrownClass = "start-hint__finger--grown";
        private const string SlidClass = "start-hint__dial-finger--slid";
        private const string PointText = "TOUCH & HOLD TO FIRE";
        private const string DialText = "HOLD & SLIDE TO AIM";

        private readonly VisualElement _layer;
        private readonly VisualElement _pointFinger;
        private readonly VisualElement _dialFinger;
        private readonly Label _text;
        private VisualElement _finger;
        private string _motionClass;
        private ControlMode _mode = ControlMode.Point;
        private bool _isPulsing;
        private bool _isMoving;
        private bool _isRestartQueued;

        public StartHintView(VisualElement root)
        {
            _layer = root.Q(LayerName);
            _pointFinger = _layer.Q(FingerName);
            _dialFinger = _layer.Q(DialFingerName);
            _text = _layer.Q<Label>(TextName);
            _finger = _pointFinger;
            _motionClass = GrownClass;
            foreach (VisualElement finger in new[] { _pointFinger, _dialFinger })
            {
                finger.RegisterCallback<TransitionRunEvent>(OnFingerTransitionRun);
                finger.RegisterCallback<TransitionEndEvent>(OnFingerTransitionEnded);
                finger.RegisterCallback<TransitionCancelEvent>(OnFingerTransitionCancelled);
            }
        }

        // The other finger stops where it is and the shown one starts moving, if the hint was moving.
        public void SetMode(ControlMode mode)
        {
            if (mode == _mode)
            {
                return;
            }

            bool wasPulsing = _isPulsing;
            StopPulse();
            _mode = mode;
            bool isDial = mode == ControlMode.Dial;
            _layer.EnableInClassList(DialClass, isDial);
            _text.text = isDial ? DialText : PointText;
            _finger = isDial ? _dialFinger : _pointFinger;
            _motionClass = isDial ? SlidClass : GrownClass;
            if (wasPulsing)
            {
                StartPulse();
            }
        }

        // A finger mid-transition keeps going and its end flips the target; flipping it here too would turn it back
        // halfway, and each turn would cancel the last.
        public void StartPulse()
        {
            if (_isPulsing)
            {
                return;
            }

            _isPulsing = true;
            if (!_isMoving)
            {
                FlipMotion();
            }
        }

        // A layer hidden mid-way may send the finger neither an end nor a cancel, so the motion flag is dropped here:
        // the next start then always flips. If the transition does still run, that flip only turns it back once.
        public void StopPulse()
        {
            _isPulsing = false;
            _isMoving = false;
        }

        private void OnFingerTransitionRun(TransitionRunEvent run)
        {
            if (run.target == _finger)
            {
                _isMoving = true;
            }
        }

        private void OnFingerTransitionEnded(TransitionEndEvent ended)
        {
            if (ended.target != _finger)
            {
                return;
            }

            _isMoving = false;
            if (_isPulsing)
            {
                FlipMotion();
            }
        }

        // A hidden layer cancels the transition, and so does a new target set mid-way, whose run event follows the
        // cancel. So the restart waits for the next scheduler tick and happens only if nothing runs by then.
        private void OnFingerTransitionCancelled(TransitionCancelEvent cancelled)
        {
            if (cancelled.target != _finger)
            {
                return;
            }

            _isMoving = false;
            if (_isPulsing && !_isRestartQueued)
            {
                _isRestartQueued = true;
                _finger.schedule.Execute(RestartIfIdle);
            }
        }

        private void RestartIfIdle()
        {
            _isRestartQueued = false;
            if (_isPulsing && !_isMoving)
            {
                FlipMotion();
            }
        }

        private void FlipMotion()
        {
            _finger.EnableInClassList(_motionClass, !_finger.ClassListContains(_motionClass));
        }
    }
}
