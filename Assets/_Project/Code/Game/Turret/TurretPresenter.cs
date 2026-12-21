using System;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Feel;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Puts the turret on screen every frame: the turret at its place with the barrel at its angle, and while aiming
    // the aim line along the aim ray; it starts where the tip is once the barrel has caught up. A shot kicks the
    // barrel back by the recoil, and it eases back over the recoil time.
    public sealed class TurretPresenter : ILateTickable, IDisposable
    {
        private readonly TurretGun _turret;
        private readonly TurretConfig _config;
        private readonly IFieldSpace _field;
        private readonly ITurretView _view;
        private readonly IAimLineView _aimLine;
        private readonly ShotFxConfig _fx;
        private float _recoilLeft;

        public TurretPresenter(TurretGun turret, TurretConfig config, IFieldSpace field, ITurretView view, IAimLineView aimLine, ShotFxConfig fx)
        {
            _turret = turret;
            _config = config;
            _field = field;
            _view = view;
            _aimLine = aimLine;
            _fx = fx;
            _turret.Fired += OnFired;
            LateTick(0f);
        }

        public void LateTick(float deltaTime)
        {
            _recoilLeft = Mathf.Max(0f, _recoilLeft - deltaTime);
            float kick = _recoilLeft / _fx.RecoilTime;
            _view.Place(_config.Position, _turret.Angle, _fx.Recoil * kick * kick);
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

        public void Dispose()
        {
            _turret.Fired -= OnFired;
        }

        [SuppressMessage("Style", "IDE0060", Justification = "The signature of TurretGun.Fired.")]
        private void OnFired(Vector2 origin, Vector2 direction)
        {
            _recoilLeft = _fx.RecoilTime;
        }
    }
}
