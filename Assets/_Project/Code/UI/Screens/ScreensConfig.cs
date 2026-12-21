using UnityEngine;

namespace ConvoyPrototype.UI.Screens
{
    // How the screens are timed where code, not USS, runs the motion.
    [CreateAssetMenu(menuName = UiMenus.Root + "Screens Config", fileName = nameof(ScreensConfig))]
    public sealed class ScreensConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds the end-screen backdrop takes to blend in on a win or a loss, on real time; 0 shows it at once.")]
        private float _endBackdropBlend = 0.3f;

        public float EndBackdropBlend => _endBackdropBlend;
    }
}
