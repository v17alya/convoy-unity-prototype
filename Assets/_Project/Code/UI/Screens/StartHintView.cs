using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // The start hint's layer: a pill with the prompt and a pulsing finger. The pulse is the finger's scale transition;
    // each time it ends the view flips the scale's target, so the style sheet's duration alone sets the rhythm.
    public sealed class StartHintView
    {
        public const string LayerName = "hint";
        public const string FingerName = "hint-finger";

        private const string GrownClass = "start-hint__finger--grown";

        private readonly VisualElement _finger;
        private bool _isPulsing;
        private bool _isMoving;
        private bool _isRestartQueued;

        public StartHintView(VisualElement root)
        {
            VisualElement layer = root.Q(LayerName);
            _finger = layer.Q(FingerName);
            _finger.RegisterCallback<TransitionRunEvent>(OnFingerTransitionRun);
            _finger.RegisterCallback<TransitionEndEvent>(OnFingerTransitionEnded);
            _finger.RegisterCallback<TransitionCancelEvent>(OnFingerTransitionCancelled);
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
                FlipScale();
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
                FlipScale();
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
                FlipScale();
            }
        }

        private void FlipScale()
        {
            _finger.EnableInClassList(GrownClass, !_finger.ClassListContains(GrownClass));
        }
    }
}
