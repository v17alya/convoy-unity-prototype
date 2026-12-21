using UnityEngine;

namespace ConvoyPrototype.Game.Session
{
    // How the run's flow is timed.
    [CreateAssetMenu(menuName = GameMenus.Root + "Session Config", fileName = nameof(SessionConfig))]
    public sealed class SessionConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds after a win or a loss during which a press doesn't restart: the finger still firing isn't a request for the next run.")]
        private float _restartGuard = 0.35f;

        public float RestartGuard => _restartGuard;
    }
}
