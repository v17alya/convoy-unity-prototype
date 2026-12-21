using ConvoyPrototype.Game.Palette;
using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Convoy
{
    // The root of a robot prefab. The root only moves; its Body child turns, and a hex corner of the body's shapes
    // points along +X, the way the robot faces. The HP bar and an explosive's blast radius stay level. The Sorting
    // Group keeps the shapes together, so two robots never interleave. The hit flash is shapes under the body whose
    // renderers are switched on and off, so their meshes are never rebuilt.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SortingGroup))]
    [AddComponentMenu(GameMenus.Root + "Robot View")]
    public sealed class RobotView : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("The child that turns with the robot.")]
        private Transform _body = null!;

        [SerializeField]
        private HpBarView _hpBar = null!;

        [SerializeField]
        [Tooltip("Renderers of the hit flash, off until a hit.")]
        private Renderer[] _flash = System.Array.Empty<Renderer>();

        [SerializeField]
        [Tooltip("The blast radius of an explosive robot; empty for the others.")]
        private BlastRadiusView? _blastRadius;

        [SerializeField]
        [Tooltip("The hot core of an explosive robot, which pulses; empty for the others.")]
        private Transform? _core;

        // The HP bar's box relative to the robot's centre; the bar stays level, so this holds at any heading.
        public Rect HpBarBounds
        {
            get
            {
                Vector2 size = _hpBar.Size;
                Vector2 centre = _hpBar.transform.localPosition;
                return new Rect(centre - size * 0.5f, size);
            }
        }

        public void Place(Vector2 position, float angle, float bodyScale)
        {
            transform.position = new Vector3(position.x, position.y, 0f);
            _body.localRotation = Quaternion.Euler(0f, 0f, angle);
            _body.localScale = new Vector3(bodyScale, bodyScale, 1f);
        }

        public void ScaleCore(float scale)
        {
            if (_core != null)
            {
                _core.localScale = new Vector3(scale, scale, 1f);
            }
        }

        public void ShowHp(float fraction, PaletteRole fillRole)
        {
            _hpBar.Show(fraction, fillRole);
        }

        public void SetFlash(bool isOn)
        {
            for (int i = 0; i < _flash.Length; i++)
            {
                _flash[i].enabled = isOn;
            }
        }

        // radius: world units. Robots without a blast radius ignore it.
        public void ShowBlastRadius(float radius)
        {
            if (_blastRadius != null)
            {
                _blastRadius.Show(radius);
            }
        }

        // Back to an unhit robot, for a view reused by a new convoy.
        public void ClearHits()
        {
            _hpBar.Hide();
            SetFlash(false);
        }
    }
}
