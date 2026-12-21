using UnityEngine;

namespace ConvoyPrototype.Game.Palette
{
    // The world's colours by role (docs/design.md). A colour that glows is HDR: above the Bloom threshold it bleeds,
    // a body colour stays below it.
    [CreateAssetMenu(menuName = GameMenus.Root + "Palette Config", fileName = nameof(PaletteConfig))]
    public sealed class PaletteConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("The camera background behind the grid.")]
        private Color _background = new Color32(0x06, 0x0a, 0x17, 0xff);

        [SerializeField]
        [Tooltip("The grid lines.")]
        private Color _grid = new Color32(0x0e, 0x17, 0x30, 0xff);

        [SerializeField]
        [ColorUsage(false, true)]
        [Tooltip("The player's colour: the turret, the route, the aim line, bullets.")]
        private Color _player = new Color(0.114f * 2f, 0.914f * 2f, 1f * 2f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        [Tooltip("The robots' outline.")]
        private Color _robot = new Color(1f * 2f, 0.239f * 2f, 0.949f * 2f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        [Tooltip("The explosive module's outline and core.")]
        private Color _explosive = new Color(1f * 2f, 0.824f * 2f, 0.247f * 2f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        [Tooltip("Danger: the lead robot's ring, the reactor, the defeat.")]
        private Color _danger = new Color(1f * 2f, 0.302f * 2f, 0.302f * 2f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        [Tooltip("The flash of a module that is hit.")]
        private Color _hitFlash = new Color(2f, 2f, 2f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        [Tooltip("The dots that run along the aim line.")]
        private Color _aimDot = new Color(0.788f * 2f, 0.984f * 2f, 1f * 2f, 1f);

        [SerializeField]
        [ColorUsage(false, true)]
        [Tooltip("The hot centre of the explosive module's core.")]
        private Color _coreHot = new Color(1f * 2f, 0.984f * 2f, 0.878f * 2f, 1f);

        [SerializeField]
        [Tooltip("The empty part of a robot's HP bar.")]
        private Color _hpTrack = new Color32(0x2a, 0x0f, 0x35, 0xff);

        [SerializeField]
        [Tooltip("Destroyed slots and inactive parts.")]
        private Color _dim = new Color32(0x4b, 0x5a, 0x78, 0xff);

        [SerializeField]
        [Tooltip("A robot's dark body inside its outline.")]
        private Color _robotBody = new Color32(0x12, 0x05, 0x1c, 0xff);

        [SerializeField]
        [Tooltip("The reactor's dark body inside its ring.")]
        private Color _reactorBody = new Color32(0x1a, 0x06, 0x10, 0xff);

        [SerializeField]
        [Tooltip("The turret's dark body inside its ring.")]
        private Color _turretBody = new Color32(0x06, 0x1a, 0x24, 0xff);

        public Color Background => _background;

        public Color Grid => _grid;

        public Color Player => _player;

        public Color Robot => _robot;

        public Color Explosive => _explosive;

        public Color Danger => _danger;

        public Color HitFlash => _hitFlash;

        public Color AimDot => _aimDot;

        public Color CoreHot => _coreHot;

        public Color HpTrack => _hpTrack;

        public Color Dim => _dim;

        public Color RobotBody => _robotBody;

        public Color ReactorBody => _reactorBody;

        public Color TurretBody => _turretBody;
    }
}
