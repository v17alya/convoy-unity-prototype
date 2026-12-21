using ConvoyPrototype.Game.Controls;
using ConvoyPrototype.Game.Field;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Point mode: the barrel turns toward the finger at the turn speed, the shortest way, and the aim runs at the finger.
    public sealed class PointAim : IAimInput
    {
        private readonly IDragInput _input;
        private readonly IFieldSpace _field;
        private readonly TurretConfig _config;

        public PointAim(IDragInput input, IFieldSpace field, TurretConfig config)
        {
            _input = input;
            _field = field;
            _config = config;
        }

        public float Aim(float angle, float deltaTime, out Vector2 target)
        {
            target = _field.ScreenToWorld(_input.Position);
            Vector2 toTarget = target - _config.Position;
            if (toTarget.sqrMagnitude <= 1e-8f)
            {
                return angle;
            }

            float wanted = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
            return Mathf.DeltaAngle(0f, Mathf.MoveTowardsAngle(angle, wanted, _config.TurnSpeed * deltaTime));
        }
    }
}
