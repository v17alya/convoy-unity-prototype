using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // One kind of robot in the convoy: how tough it is, how big a target, and how it looks.
    [CreateAssetMenu(menuName = GameMenus.Root + "Robot Config", fileName = nameof(RobotConfig))]
    public sealed class RobotConfig : ScriptableObject
    {
        [SerializeField]
        [Min(1)]
        [Tooltip("Hits the robot takes before it is destroyed.")]
        private int _hp = 3;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Radius of the robot's hit circle, world units.")]
        private float _radius = 0.166f;

        [SerializeField]
        private RobotView _viewPrefab = null!;

        [SerializeField]
        [Tooltip("Whether the robot explodes and damages its neighbours when destroyed.")]
        private bool _isExplosive;

        public int Hp => _hp;

        public float Radius => _radius;

        public RobotView ViewPrefab => _viewPrefab;

        public bool IsExplosive => _isExplosive;
    }
}
