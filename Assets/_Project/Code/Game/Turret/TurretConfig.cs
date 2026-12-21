using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // The player's turret: where it stands, how fast it turns and fires, and its bullets. The turret reads these
    // every frame, so an edit in Play applies at once.
    [CreateAssetMenu(menuName = GameMenus.Root + "Turret Config", fileName = nameof(TurretConfig))]
    public sealed class TurretConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("The turret's centre, world units.")]
        private Vector2 _position = new Vector2(0f, -2.5f);

        [SerializeField]
        [Min(1f)]
        [Tooltip("Degrees per second the barrel turns toward the finger.")]
        private float _turnSpeed = 720f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Distance from the centre to the barrel's tip, where bullets start, world units.")]
        private float _barrelLength = 0.4265f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Shots per second while the finger is held.")]
        private float _fireRate = 6f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Bullet speed, world units per second.")]
        private float _bulletSpeed = 16f;

        [SerializeField]
        [Min(0.001f)]
        [Tooltip("Hit radius of a bullet, world units; the dot's look is on the Bullet prefab.")]
        private float _bulletRadius = 0.0355f;

        [SerializeField]
        [Min(1)]
        [Tooltip("HP a bullet takes from the module it hits.")]
        private int _damage = 1;

        public Vector2 Position => _position;

        public float TurnSpeed => _turnSpeed;

        public float BarrelLength => _barrelLength;

        public float FireRate => _fireRate;

        public float BulletSpeed => _bulletSpeed;

        public float BulletRadius => _bulletRadius;

        public int Damage => _damage;
    }
}
