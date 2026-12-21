using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // How a destruction and a blast look: the shards a destroyed robot throws, its shock ring, and the blast's ring
    // and glow. Times are seconds of game time, sizes world units.
    [CreateAssetMenu(menuName = GameMenus.Root + "Blast Fx Config", fileName = nameof(BlastFxConfig))]
    public sealed class BlastFxConfig : ScriptableObject
    {
        [Header("Shards")]
        [SerializeField]
        [Range(0, 24)]
        [Tooltip("Shards a destroyed robot throws.")]
        private int _shardCount = 14;

        [SerializeField]
        [Range(0f, 10f)]
        [Tooltip("Top speed of a shard, units a second.")]
        private float _shardSpeed = 2.4f;

        [SerializeField]
        [Range(0.05f, 2f)]
        [Tooltip("Longest life of a shard.")]
        private float _shardLife = 0.5f;

        [SerializeField]
        [Range(0.01f, 0.3f)]
        [Tooltip("Size of a shard, corner to centre.")]
        private float _shardSize = 0.055f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Share of a shard's speed lost per second.")]
        private float _shardDrag = 0.9f;

        [SerializeField]
        [Range(1f, 4f)]
        [Tooltip("How many times more shards, and how much faster, an explosive throws.")]
        private float _explosiveShards = 1.6f;

        [SerializeField]
        [Range(8, 512)]
        [Tooltip("Most shards in flight at once.")]
        private int _shardCapacity = 160;

        [Header("Shock ring")]
        [SerializeField]
        [Range(0.05f, 1f)]
        [Tooltip("How long a destroyed robot's ring grows and fades.")]
        private float _shockTime = 0.3f;

        [SerializeField]
        [Range(0f, 2f)]
        [Tooltip("Radius the shock ring grows to.")]
        private float _shockRadius = 0.45f;

        [SerializeField]
        [Range(0f, 0.2f)]
        [Tooltip("Width of the shock ring at its start.")]
        private float _shockWidth = 0.04f;

        [Header("Blast")]
        [SerializeField]
        [Range(0f, 0.3f)]
        [Tooltip("Width of the blast's ring.")]
        private float _blastRingWidth = 0.07f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Alpha of the glow inside the blast's ring at its start.")]
        private float _blastGlow = 0.6f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Seconds the full ring takes to fade once it has reached its radius.")]
        private float _blastFade = 0.2f;

        public int ShardCount => _shardCount;

        public float ShardSpeed => _shardSpeed;

        public float ShardLife => _shardLife;

        public float ShardSize => _shardSize;

        public float ShardDrag => _shardDrag;

        public float ExplosiveShards => _explosiveShards;

        public int ShardCapacity => _shardCapacity;

        public float ShockTime => _shockTime;

        public float ShockRadius => _shockRadius;

        public float ShockWidth => _shockWidth;

        public float BlastRingWidth => _blastRingWidth;

        public float BlastGlow => _blastGlow;

        public float BlastFade => _blastFade;
    }
}
