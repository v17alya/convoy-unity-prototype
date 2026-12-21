using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Palette;
using UnityEngine;

namespace ConvoyPrototype.Game.Shapes
{
    // One flat neon shape drawn by its own mesh, built in the Editor too so prefabs show it. The mesh is never
    // saved: it is made on enable and destroyed on disable, a domain reload included.
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [AddComponentMenu(GameMenus.Root + "Neon Shape")]
    public sealed class NeonShape : MonoBehaviour
    {
        [SerializeField]
        private ShapeKind _kind = ShapeKind.PolygonOutline;

        [SerializeField]
        [Min(3)]
        [Tooltip("Corners of a polygon.")]
        private int _sides = 6;

        [SerializeField]
        [Min(0f)]
        [Tooltip("World units to the corners, or to the centre line of an outline.")]
        private float _radius = 0.166f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Stroke width of an outline, world units.")]
        private float _width = 0.03f;

        [SerializeField]
        [Tooltip("Rotation of a polygon's first corner from +X, degrees.")]
        private float _rotation = 90f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of one dash and its gap along an outline, world units; 0 draws a solid line.")]
        private float _dashPeriod;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of the dash within its period, world units.")]
        private float _dashOn;

        [SerializeField]
        private PaletteRole _role = PaletteRole.Player;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Multiplies the role colour's alpha.")]
        private float _alpha = 1f;

        [SerializeField]
        [Tooltip("Draws the colour at the alpha as the mockup's sRGB blend over the background, without HDR intensity: for faint fills and strokes that don't glow.")]
        private bool _designBlend;

        [SerializeField]
        [Tooltip("Order in Layer; the bands are in SortingBands.")]
        private int _sortingOrder = SortingBands.Robots;

        [SerializeField]
        private PaletteConfig _palette = null!;

        [SerializeField]
        private Material _material = null!;

        private readonly ShapeBuffer _buffer = new ShapeBuffer();
        private Mesh? _mesh;
#if UNITY_EDITOR
        private PaletteConfig? _watchedPalette;
        private bool _isDirty;
#endif

        private void OnEnable()
        {
            _mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            WatchPalette(_palette);
            Rebuild();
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
        // OnValidate may not touch other components, so the rebuild waits for the next update. Players build the
        // mesh once on enable and never enter the update loop.
        private void OnValidate()
        {
            _isDirty = true;
        }

        private void Update()
        {
            if (!_isDirty)
            {
                return;
            }

            _isDirty = false;
            WatchPalette(_palette);
            Rebuild();
        }

        // An asset edit doesn't change the scene, so Edit mode is asked for the update that rebuilds.
        private void MarkDirty()
        {
            _isDirty = true;
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
        }
#endif

        // Follows edits of the palette asset in the Editor: its colours are baked into the mesh.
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

        private void Rebuild()
        {
            if (_mesh == null)
            {
                return;
            }

            Color color = ShapeColor();
            _buffer.Clear();
            switch (_kind)
            {
                case ShapeKind.PolygonOutline:
                    ShapeMesh.PolygonOutline(_buffer, _sides, _radius, _width, _rotation, color, _dashPeriod, _dashOn);
                    break;
                case ShapeKind.PolygonFill:
                    ShapeMesh.PolygonFill(_buffer, _sides, _radius, _rotation, color);
                    break;
                case ShapeKind.CircleOutline:
                    ShapeMesh.CircleOutline(_buffer, _radius, _width, color, _dashPeriod, _dashOn);
                    break;
                case ShapeKind.RadialDisc:
                    ShapeMesh.RadialDisc(_buffer, _radius, color);
                    break;
            }

            _buffer.ApplyTo(_mesh);
            GetComponent<MeshFilter>().sharedMesh = _mesh;
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.sortingOrder = _sortingOrder;
            if (_material != null)
            {
                meshRenderer.sharedMaterial = _material;
            }
        }

        private Color ShapeColor()
        {
            if (_palette != null && _designBlend)
            {
                return _palette.GetBlendedVertexColor(_role, _alpha);
            }

            Color color = _palette != null ? _palette.GetVertexColor(_role) : Color.white;
            color.a *= _alpha;
            return color;
        }
    }
}
