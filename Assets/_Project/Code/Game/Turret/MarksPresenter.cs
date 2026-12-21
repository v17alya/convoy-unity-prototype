using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Puts the marks on the convoy every frame while a run is on: the lead mark on the robot closest to the reactor,
    // and while aiming the target mark on the first robot the aim ray crosses. Before the first press and after the
    // end both are hidden. The lead mark's badge glides along the upper arc of its ring to stay off the other robots.
    public sealed class MarksPresenter : ILateTickable
    {
        private readonly GameSession _session;
        private readonly ConvoyChain _convoy;
        private readonly TurretGun _turret;
        private readonly TurretConfig _turretConfig;
        private readonly IFieldSpace _field;
        private readonly LeadMarkConfig _leadConfig;
        private readonly ILeadMarkView _lead;
        private readonly ITargetMarkView _target;
        private ConvoyModule? _badgeLead;
        private float _badgeTarget;
        private float _badgeAngle;
        private float _badgeVelocity;
        private float _preferredClearTime;

        public MarksPresenter(GameSession session, ConvoyChain convoy, TurretGun turret, TurretConfig turretConfig, IFieldSpace field, LeadMarkConfig leadConfig, ILeadMarkView lead, ITargetMarkView target)
        {
            _session = session;
            _convoy = convoy;
            _turret = turret;
            _turretConfig = turretConfig;
            _field = field;
            _leadConfig = leadConfig;
            _lead = lead;
            _target = target;
        }

        // The modules the marks go on now; null for a mark that is hidden.
        public static void Choose(SessionState state, ConvoyChain convoy, bool isAiming, Vector2 aimTarget, TurretConfig turretConfig, Rect visible, out ConvoyModule? lead, out ConvoyModule? target)
        {
            lead = null;
            target = null;
            if (state != SessionState.Playing)
            {
                return;
            }

            lead = convoy.Lead;
            if (isAiming && AimRay.TryCast(turretConfig.Position, aimTarget, turretConfig.BarrelLength, visible, out AimRay ray))
            {
                target = TargetFinder.Find(ray, convoy.Modules);
            }
        }

        public void LateTick(float deltaTime)
        {
            Choose(_session.State, _convoy, _turret.IsAiming, _turret.AimTarget, _turretConfig, _field.VisibleRect, out ConvoyModule? lead, out ConvoyModule? target);
            Show(_lead, lead);
            Show(_target, target);
            PlaceBadge(lead, deltaTime);
        }

        private static void Show(IMarkView view, ConvoyModule? module)
        {
            if (module != null)
            {
                view.Show(module.Position);
            }
            else
            {
                view.Hide();
            }
        }

        // The badge glides along its arc; a new lead, a new run's lead included, starts at its target since the whole
        // mark jumps then anyway.
        private void PlaceBadge(ConvoyModule? lead, float deltaTime)
        {
            bool isNew = lead != _badgeLead;
            _badgeLead = lead;
            if (lead == null)
            {
                return;
            }

            if (isNew)
            {
                _preferredClearTime = 0f;
                _badgeVelocity = 0f;
            }

            Rect leadBar = lead.Robot.ViewPrefab.HpBarBounds;
            _badgeTarget = LeadBadge.TargetAngle(lead, _convoy.Modules, leadBar, _leadConfig, _badgeTarget, !isNew, ref _preferredClearTime, deltaTime);
            _badgeAngle = isNew ? _badgeTarget : LeadBadge.Step(_badgeAngle, _badgeTarget, ref _badgeVelocity, _leadConfig, deltaTime);
            _lead.PlaceBadge(LeadBadge.Offset(_badgeAngle, _leadConfig.BadgeOffset));
        }
    }
}
