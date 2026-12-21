using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Puts the turret on screen every frame: the turret at its place with the barrel at its angle, and while aiming
    // the aim line. The line runs from the barrel's length out from the centre, toward the finger, through it and on
    // to the edge of what the camera shows; it starts where the tip is once the barrel has caught up.
    public sealed class TurretPresenter : ILateTickable
    {
        private readonly TurretGun _turret;
        private readonly TurretConfig _config;
        private readonly IFieldSpace _field;
        private readonly ITurretView _view;
        private readonly IAimLineView _aimLine;

        public TurretPresenter(TurretGun turret, TurretConfig config, IFieldSpace field, ITurretView view, IAimLineView aimLine)
        {
            _turret = turret;
            _config = config;
            _field = field;
            _view = view;
            _aimLine = aimLine;
            LateTick(0f);
        }

        public void LateTick(float deltaTime)
        {
            Vector2 position = _config.Position;
            _view.Place(position, _turret.Angle);
            if (!_turret.IsAiming)
            {
                _aimLine.Hide();
                return;
            }

            Vector2 toTarget = _turret.AimTarget - position;
            if (toTarget.sqrMagnitude < 1e-8f)
            {
                _aimLine.Hide();
                return;
            }

            // A finger nearer than the tip starts the line at the finger, so the line still passes through it.
            float distance = toTarget.magnitude;
            Vector2 direction = toTarget / distance;
            Vector2 from = position + direction * Mathf.Min(_config.BarrelLength, distance);
            float exit = Exit(_field.VisibleRect, from, direction);
            if (exit <= 0f)
            {
                _aimLine.Hide();
                return;
            }

            _aimLine.Show(from, from + direction * exit);
        }

        // How far a ray from a point inside the rect runs before it leaves it.
        private static float Exit(Rect rect, Vector2 from, Vector2 direction)
        {
            float exit = float.MaxValue;
            if (direction.x > 0f)
            {
                exit = Mathf.Min(exit, (rect.xMax - from.x) / direction.x);
            }
            else if (direction.x < 0f)
            {
                exit = Mathf.Min(exit, (rect.xMin - from.x) / direction.x);
            }

            if (direction.y > 0f)
            {
                exit = Mathf.Min(exit, (rect.yMax - from.y) / direction.y);
            }
            else if (direction.y < 0f)
            {
                exit = Mathf.Min(exit, (rect.yMin - from.y) / direction.y);
            }

            return exit;
        }
    }
}
