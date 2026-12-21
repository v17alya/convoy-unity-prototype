using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The blast of a destroyed explosive module: whether it sets off the explosives it destroys, how far its drawn
    // radius reaches past its reach and how fast its ring grows. Its damage and reach are the run's tuning
    // (`TuningConfig`).
    [CreateAssetMenu(menuName = GameMenus.Root + "Blast Config", fileName = nameof(BlastConfig))]
    public sealed class BlastConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("Whether an explosive module destroyed by a blast explodes too.")]
        private bool _chain = true;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How far past the last reached place the drawn radius goes, in places.")]
        private float _radiusMargin = 0.3f;

        [SerializeField]
        [Range(0.05f, 1f)]
        [Tooltip("Seconds of game time the blast's ring takes to grow to the drawn radius; a module takes its damage "
            + "when the ring reaches it.")]
        private float _ringTime = 0.3f;

#if UNITY_EDITOR
        // Raised when the asset is edited, so the drawn radii follow.
        public event System.Action? Changed;
#endif

        public bool Chain => _chain;

        public float RadiusMargin => _radiusMargin;

        public float RingTime => _ringTime;

        // World radius of a blast drawn for the reach: the reach plus the margin, in places of the chain's spacing.
        public float RadiusFor(int reach, float spacing)
        {
            return (reach + _radiusMargin) * spacing;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            Changed?.Invoke();
        }
#endif
    }
}
