using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Shapes;
using UnityEngine;
using UnityEngine.Splines;

namespace ConvoyPrototype.Game.Route
{
    // The convoy's route: the spline on this object, baked into a polyline in world space on first use, and drawn as
    // a wide faint glow, a thin line and a dashed line over it. The glow and the lines are two child meshes at the
    // object's origin, one per sorting band; the dashes follow the line in the same mesh, so they draw on top.
    // The meshes are built in the Editor too and never saved.
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SplineContainer))]
    [AddComponentMenu(GameMenus.Root + "Route View")]
    public sealed class RouteView : MonoBehaviour, IRoute
    {
        // Used only while the field config is missing, so the route still bakes in the Editor.
        private const int DefaultSamples = 256;

        [SerializeField]
        private FieldConfig _field = null!;

        [SerializeField]
        private PaletteConfig _palette = null!;

        [SerializeField]
        private Material _material = null!;

        [SerializeField]
        [Tooltip("Child mesh of the glow band, at this object's origin.")]
        private MeshFilter _glow = null!;

        [SerializeField]
        [Tooltip("Child mesh of the line and the dashes, at this object's origin.")]
        private MeshFilter _line = null!;

        [Header("Glow")]
        [SerializeField]
        [Min(0f)]
        private float _glowWidth = 0.403f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _glowAlpha = 0.08f;

        [Header("Line")]
        [SerializeField]
        [Min(0f)]
        private float _lineWidth = 0.0178f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _lineAlpha = 0.35f;

        [Header("Dashes")]
        [SerializeField]
        [Min(0f)]
        private float _dashWidth = 0.0237f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of one dash and its gap, world units.")]
        private float _dashPeriod = 0.19f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of the dash within its period, world units.")]
        private float _dashOn = 0.083f;

        [SerializeField]
        [Range(0f, 1f)]
        private float _dashAlpha = 0.8f;

        private readonly ShapeBuffer _buffer = new ShapeBuffer();
        private readonly List<Vector2> _worldPoints = new List<Vector2>();
        private readonly List<Vector2> _localPoints = new List<Vector2>();
        private PolylineRoute? _route;
        private Mesh? _glowMesh;
        private Mesh? _lineMesh;
#if UNITY_EDITOR
        private PaletteConfig? _watchedPalette;
        private FieldConfig? _watchedField;
        private bool _isWatchingSplines;
        private bool _isDirty;
        private Matrix4x4 _bakedMatrix;
#endif

        public float Length => Baked().Length;

        public RouteSample Sample(float distance)
        {
            return Baked().Sample(distance);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a *= alpha;
            return color;
        }

        private static void Release(MeshFilter? filter, Mesh? mesh)
        {
            if (mesh == null)
            {
                return;
            }

            if (filter != null)
            {
                filter.sharedMesh = null;
            }

            if (Application.isPlaying)
            {
                Destroy(mesh);
            }
            else
            {
                DestroyImmediate(mesh);
            }
        }

        private void OnEnable()
        {
            _glowMesh = new Mesh { name = name + " Glow", hideFlags = HideFlags.DontSave };
            _lineMesh = new Mesh { name = name + " Line", hideFlags = HideFlags.DontSave };
            WatchPalette(_palette);
            WatchField(_field);
            WatchSplines(true);
            Rebuild();
        }

        private void OnDisable()
        {
            WatchPalette(null);
            WatchField(null);
            WatchSplines(false);
            Release(_glow, _glowMesh);
            Release(_line, _lineMesh);
            _glowMesh = null;
            _lineMesh = null;
        }

#if UNITY_EDITOR
        // OnValidate may not touch other components, so the rebuild waits for the next update. Players bake and draw
        // once on enable and never enter the update loop.
        private void OnValidate()
        {
            _isDirty = true;
        }

        // The world points move with the object. Transform.hasChanged can't tell: the Splines tool clears it.
        private void Update()
        {
            if (transform.localToWorldMatrix != _bakedMatrix)
            {
                _isDirty = true;
            }

            if (!_isDirty)
            {
                return;
            }

            _isDirty = false;
            WatchPalette(_palette);
            WatchField(_field);
            Rebuild();
        }

        // An asset or spline edit doesn't always change the scene, so Edit mode is asked for the update that rebuilds.
        private void MarkDirty()
        {
            _isDirty = true;
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
        }

        [SuppressMessage("Style", "IDE0060", Justification = "The signature of Spline.Changed.")]
        private void OnSplineChanged(Spline spline, int knot, SplineModification modification)
        {
            if (TryGetComponent(out SplineContainer container) && container.Spline == spline)
            {
                MarkDirty();
            }
        }
#endif

        // Follows edits of the palette asset in the Editor: its colour is baked into the meshes.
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

        // Follows edits of the field asset in the Editor: the route's sample count is baked into the polyline.
        [Conditional("UNITY_EDITOR")]
        [SuppressMessage("Style", "IDE0060", Justification = "The body is Editor-only; players compile the calls out.")]
        private void WatchField(FieldConfig? field)
        {
#if UNITY_EDITOR
            if (_watchedField == field)
            {
                return;
            }

            if (_watchedField != null)
            {
                _watchedField.Changed -= MarkDirty;
            }

            _watchedField = field;
            if (field != null)
            {
                field.Changed += MarkDirty;
            }
#endif
        }

        // Follows knot edits in the Scene view.
        [Conditional("UNITY_EDITOR")]
        [SuppressMessage("Style", "IDE0060", Justification = "The body is Editor-only; players compile the calls out.")]
        private void WatchSplines(bool isWatching)
        {
#if UNITY_EDITOR
            if (_isWatchingSplines == isWatching)
            {
                return;
            }

            _isWatchingSplines = isWatching;
            if (isWatching)
            {
                Spline.Changed += OnSplineChanged;
            }
            else
            {
                Spline.Changed -= OnSplineChanged;
            }
#endif
        }

        private PolylineRoute Baked()
        {
            if (_route == null)
            {
                Bake();
            }

            return _route ?? throw new System.InvalidOperationException($"{name} has no spline with two knots to bake a route from.");
        }

        // A missing spline or one with fewer than two knots keeps the last baked route, so the logic keeps working
        // while the spline is edited, and leaves nothing to draw.
        private bool Bake()
        {
#if UNITY_EDITOR
            _bakedMatrix = transform.localToWorldMatrix;
#endif
            if (!TryGetComponent(out SplineContainer container) || container.Spline == null || container.Spline.Count < 2)
            {
                return false;
            }

            int samples = _field != null ? Mathf.Max(2, _field.RouteSamples) : DefaultSamples;
            _worldPoints.Clear();
            _localPoints.Clear();
            for (int i = 0; i < samples; i++)
            {
                Vector3 world = container.EvaluatePosition(i / (float)(samples - 1));
                _worldPoints.Add(world);
                _localPoints.Add(transform.InverseTransformPoint(world));
            }

            _route = new PolylineRoute(_worldPoints);
            return true;
        }

        private void Rebuild()
        {
            if (_glowMesh == null || _lineMesh == null)
            {
                return;
            }

            _buffer.Clear();
            if (!Bake())
            {
                Draw(_glow, _glowMesh, SortingBands.RouteGlow);
                Draw(_line, _lineMesh, SortingBands.Route);
                return;
            }

            // The faint strokes take the mockup's look through a solved alpha; the dashes keep the HDR colour that
            // feeds Bloom.
            Color glow = BlendedColor(_glowAlpha);
            Color line = BlendedColor(_lineAlpha);
            Color dash = _palette != null ? WithAlpha(_palette.GetVertexColor(PaletteRole.Player), _dashAlpha) : WithAlpha(Color.white, _dashAlpha);

            ShapeMesh.PolylineStrip(_buffer, _localPoints, _glowWidth, false, glow, roundCaps: true);
            Draw(_glow, _glowMesh, SortingBands.RouteGlow);

            _buffer.Clear();
            ShapeMesh.PolylineStrip(_buffer, _localPoints, _lineWidth, false, line, roundCaps: true);
            ShapeMesh.PolylineStrip(_buffer, _localPoints, _dashWidth, false, dash, _dashPeriod, _dashOn);
            Draw(_line, _lineMesh, SortingBands.Route);
        }

        private Color BlendedColor(float designAlpha)
        {
            return _palette != null ? _palette.GetBlendedVertexColor(PaletteRole.Player, designAlpha) : WithAlpha(Color.white, designAlpha);
        }

        private void Draw(MeshFilter? filter, Mesh mesh, int sortingOrder)
        {
            _buffer.ApplyTo(mesh);
            if (filter == null)
            {
                return;
            }

            filter.sharedMesh = mesh;
            if (!filter.TryGetComponent(out MeshRenderer meshRenderer))
            {
                return;
            }

            meshRenderer.sortingOrder = sortingOrder;
            if (_material != null)
            {
                meshRenderer.sharedMaterial = _material;
            }
        }
    }
}
