using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The blast of a destroyed explosive module: what it does to its neighbours, how far it reaches along the chain,
    // whether it sets off the explosives it destroys, and how far its drawn radius reaches.
    [CreateAssetMenu(menuName = GameMenus.Root + "Blast Config", fileName = nameof(BlastConfig))]
    public sealed class BlastConfig : ScriptableObject
    {
        [SerializeField]
        [Min(1)]
        [Tooltip("HP a blast takes from every module it reaches.")]
        private int _damage = 3;

        [SerializeField]
        [Min(1)]
        [Tooltip("Places along the chain the blast reaches on each side; destroyed modules' places count.")]
        private int _reach = 1;

        [SerializeField]
        [Tooltip("Whether an explosive module destroyed by a blast explodes too.")]
        private bool _chain = true;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How far past the last reached place the drawn radius goes, in places.")]
        private float _radiusMargin = 0.3f;

#if UNITY_EDITOR
        // Raised when the asset is edited, so the drawn radii follow.
        public event System.Action? Changed;
#endif

        public int Damage => _damage;

        public int Reach => _reach;

        public bool Chain => _chain;

        public float RadiusMargin => _radiusMargin;

#if UNITY_EDITOR
        private void OnValidate()
        {
            Changed?.Invoke();
        }
#endif
    }
}
