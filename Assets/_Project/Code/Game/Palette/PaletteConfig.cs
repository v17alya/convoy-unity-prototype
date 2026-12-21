using System;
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

#if UNITY_EDITOR
        // Raised when the asset is edited, so shapes that baked its colours into their meshes rebuild them.
        public event Action? Changed;
#endif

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

        // The role's colour as authored, for what Unity converts to the colour space itself: material colours, the
        // camera background, UI.
        public Color Get(PaletteRole role)
        {
            return role switch
            {
                PaletteRole.Background => _background,
                PaletteRole.Grid => _grid,
                PaletteRole.Player => _player,
                PaletteRole.Robot => _robot,
                PaletteRole.Explosive => _explosive,
                PaletteRole.Danger => _danger,
                PaletteRole.HitFlash => _hitFlash,
                PaletteRole.AimDot => _aimDot,
                PaletteRole.CoreHot => _coreHot,
                PaletteRole.HpTrack => _hpTrack,
                PaletteRole.Dim => _dim,
                PaletteRole.RobotBody => _robotBody,
                PaletteRole.ReactorBody => _reactorBody,
                PaletteRole.TurretBody => _turretBody,
                _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
            };
        }

        // The role's colour for mesh vertex colours, which Unity passes to the shader unconverted: in Linear colour
        // space they need the gamma-to-linear step a material colour gets. An HDR colour converts its normalised hue
        // and keeps the authored intensity, as the HDR colour picker does, so ×2 stays ×2. Alpha stays as authored.
        public Color GetVertexColor(PaletteRole role)
        {
            Color color = Get(role);
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? ToLinear(color) : color;
        }

        private static Color ToLinear(Color color)
        {
            float intensity = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
            if (intensity <= 1f)
            {
                return color.linear;
            }

            Color linear = (color / intensity).linear * intensity;
            linear.a = color.a;
            return linear;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            Changed?.Invoke();
        }
#endif
    }
}
