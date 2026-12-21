using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // How the aiming modes feel. The aim reads it every frame, so an edit in Play applies at once.
    [CreateAssetMenu(menuName = GameMenus.Root + "Aim Config", fileName = nameof(AimConfig))]
    public sealed class AimConfig : ScriptableObject
    {
        [SerializeField]
        [Min(1f)]
        [Tooltip("Dial mode: degrees the barrel turns for a horizontal drag one screen height long; a drag right turns it clockwise.")]
        private float _degreesPerScreenHeight = 400f;

        public float DegreesPerScreenHeight => _degreesPerScreenHeight;
    }
}
