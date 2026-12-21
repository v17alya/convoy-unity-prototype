using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Where the lead mark's "!" badge sits on the upper arc around the lead, and how it glides along that arc to
    // stay off the other robots, and how the mark flies to a new lead. Angles are world degrees from +X,
    // counter-clockwise.
    [CreateAssetMenu(menuName = GameMenus.Root + "Lead Mark Config", fileName = nameof(LeadMarkConfig))]
    public sealed class LeadMarkConfig : ScriptableObject
    {
        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Distance from the lead's centre to the badge's centre, world units.")]
        private float _badgeOffset = 0.386f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("The badge disc's radius, world units; it must match the badge shape in the LeadMark prefab.")]
        private float _badgeRadius = 0.1185f;

        [SerializeField]
        [Range(0f, 180f)]
        [Tooltip("Angle the badge takes when nothing is in the way, degrees.")]
        private float _preferredAngle = 30f;

        [SerializeField]
        [Range(0f, 180f)]
        [Tooltip("Lowest angle of the arc the badge may use, degrees.")]
        private float _minAngle = 15f;

        [SerializeField]
        [Range(0f, 180f)]
        [Tooltip("Highest angle of the arc the badge may use, degrees.")]
        private float _maxAngle = 165f;

        [SerializeField]
        [Min(2)]
        [Tooltip("How many angles across the arc are tried for a clear spot.")]
        private int _candidateCount = 61;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Gap the badge keeps from the edge of any other robot, world units.")]
        private float _clearanceMargin = 0.03f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("How long the preferred spot must stay clear before a displaced badge heads back to it, seconds.")]
        private float _returnDwell = 0.25f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Rough time the badge takes to reach a new spot, easing in and out, seconds.")]
        private float _smoothTime = 0.35f;

        [SerializeField]
        [Min(1f)]
        [Tooltip("Fastest the badge moves along the arc, degrees per second.")]
        private float _maxAngularSpeed = 200f;

        [SerializeField]
        [Range(0.05f, 1f)]
        [Tooltip("Seconds the mark takes to fly to a new lead when the old one is destroyed.")]
        private float _flyTime = 0.25f;

        [SerializeField]
        [Range(0f, 2f)]
        [Tooltip("How high the flight's arc bows above the straight line between the leads, world units.")]
        private float _flyHeight = 0.35f;

        public float BadgeOffset => _badgeOffset;

        public float BadgeRadius => _badgeRadius;

        public float PreferredAngle => _preferredAngle;

        public float MinAngle => _minAngle;

        public float MaxAngle => _maxAngle;

        public int CandidateCount => _candidateCount;

        public float ClearanceMargin => _clearanceMargin;

        public float ReturnDwell => _returnDwell;

        public float SmoothTime => _smoothTime;

        public float MaxAngularSpeed => _maxAngularSpeed;

        public float FlyTime => _flyTime;

        public float FlyHeight => _flyHeight;
    }
}
