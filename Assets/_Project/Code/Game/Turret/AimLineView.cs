using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Shapes;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // The dashed aim line, one stroke between two world points drawn by this object's mesh. The mesh is rebuilt only when the line moves;
    // a hidden line keeps its mesh and turns its renderer off. The mesh is made on enable and never saved.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [AddComponentMenu(GameMenus.Root + "Aim Line View")]
    public sealed class AimLineView : MonoBehaviour, IAimLineView
    {
        [SerializeField]
        private PaletteConfig _palette = null!;

        [SerializeField]
        private Material _material = null!;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Stroke width, world units.")]
        private float _width = 0.0178f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of one dash and its gap, world units.")]
        private float _dashPeriod = 0.154f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of the dash within its period, world units.")]
        private float _dashOn = 0.0711f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("The Player colour's alpha, drawn as the mockup's blend over the background.")]
        private float _alpha = 0.55f;

        private readonly ShapeBuffer _buffer = new ShapeBuffer();
        private readonly List<Vector2> _points = new List<Vector2> { Vector2.zero, Vector2.zero };
        private readonly List<Vector2> _localPoints = new List<Vector2> { Vector2.zero, Vector2.zero };
        private Mesh? _mesh;
        private MeshRenderer? _renderer;
        private bool _isDirty = true;
#if UNITY_EDITOR
        private PaletteConfig? _watchedPalette;
#endif

        public void Show(Vector2 from, Vector2 to)
        {
            if (_mesh == null || _renderer == null)
            {
                return;
            }

            if (_isDirty || from != _points[0] || to != _points[1])
            {
                _isDirty = false;
                _points[0] = from;
                _points[1] = to;
                Rebuild(_mesh);
            }

            _renderer.enabled = true;
        }

        public void Hide()
        {
            if (_renderer != null)
            {
                _renderer.enabled = false;
            }
        }

        private void OnEnable()
        {
            _mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            _renderer = GetComponent<MeshRenderer>();
            _renderer.enabled = false;
            _renderer.sortingOrder = SortingBands.AimLine;
            if (_material != null)
            {
                _renderer.sharedMaterial = _material;
            }

            GetComponent<MeshFilter>().sharedMesh = _mesh;
            _isDirty = true;
            WatchPalette(_palette);
        }

        private void OnDisable()
        {
            WatchPalette(null);
            if (_mesh == null)
            {
                return;
            }

            GetComponent<MeshFilter>().sharedMesh = null;
            if (Application.isPlaying)
            {
                Destroy(_mesh);
            }
            else
            {
                DestroyImmediate(_mesh);
            }

            _mesh = null;
        }

#if UNITY_EDITOR
        // An edit of the look applies at the next Show.
        private void OnValidate()
        {
            _isDirty = true;
        }

        private void MarkDirty()
        {
            _isDirty = true;
        }
#endif

        // Follows edits of the palette asset in the Editor: its colour is baked into the mesh.
        [Conditional("UNITY_EDITOR")]
        [SuppressMessage("Style", "IDE0060", Justification = "The body is Editor-only; players compile the calls out.")]
        private void WatchPalette(PaletteConfig? palette)
        {
#if UNITY_EDITOR
            if (_watchedPalette == palette)
            {
                return;
            }

            if (_watchedPalette != null)
            {
                _watchedPalette.Changed -= MarkDirty;
            }

            _watchedPalette = palette;
            if (palette != null)
            {
                palette.Changed += MarkDirty;
            }
#endif
        }

        private void Rebuild(Mesh mesh)
        {
            Color color = _palette != null ? _palette.GetBlendedVertexColor(PaletteRole.Player, _alpha) : new Color(1f, 1f, 1f, _alpha);
            _localPoints[0] = transform.InverseTransformPoint(_points[0]);
            _localPoints[1] = transform.InverseTransformPoint(_points[1]);
            _buffer.Clear();
            ShapeMesh.PolylineStrip(_buffer, _localPoints, _width, false, color, _dashPeriod, _dashOn);
            _buffer.ApplyTo(mesh);
        }
    }
}
