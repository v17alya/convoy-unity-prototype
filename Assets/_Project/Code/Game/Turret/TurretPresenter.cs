using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Shared.Ticking;

namespace ConvoyPrototype.Game.Turret
{
    // Puts the turret on screen every frame: the turret at its place with the barrel at its angle, and while aiming
    // the aim line along the aim ray; it starts where the tip is once the barrel has caught up.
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
            _view.Place(_config.Position, _turret.Angle);
            if (_turret.IsAiming
                && AimRay.TryCast(_config.Position, _turret.AimTarget, _config.BarrelLength, _field.VisibleRect, out AimRay ray))
            {
                _aimLine.Show(ray.From, ray.To);
            }
            else
            {
                _aimLine.Hide();
            }
        }
    }
}
