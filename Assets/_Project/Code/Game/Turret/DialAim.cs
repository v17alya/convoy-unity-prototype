using ConvoyPrototype.Game.Controls;
using ConvoyPrototype.Game.Field;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Dial mode: the finger is a knob. Only its horizontal movement counts, wherever it is: a drag right turns the
    // barrel clockwise at once, a still finger holds it. The aim runs along the barrel, past the edge of the field.
    public sealed class DialAim : IAimInput
    {
        private readonly IDragInput _input;
        private readonly IFieldSpace _field;
        private readonly TurretConfig _turret;
        private readonly AimConfig _config;

        public DialAim(IDragInput input, IFieldSpace field, TurretConfig turret, AimConfig config)
        {
            _input = input;
            _field = field;
            _turret = turret;
            _config = config;
        }

        public float Aim(float angle, float deltaTime, out Vector2 target)
        {
            // While the game is paused (Settings open) a finger held from before doesn't turn the barrel.
            float turned = deltaTime > 0f
                ? Mathf.DeltaAngle(0f, angle - (_input.Delta.x * _config.DegreesPerScreenHeight))
                : angle;
            float radians = turned * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            // Beyond the tip and the whole visible field, so a line toward it starts at the tip and leaves the screen.
            float reach = _turret.BarrelLength + _field.VisibleRect.size.magnitude;
            target = _turret.Position + (direction * reach);
            return turned;
        }
    }
}
