using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Shapes;
using UnityEngine;

namespace ConvoyPrototype.Game.Field
{
    // The background grid as one mesh of thin lines. A vertical and a horizontal line pass through the design
    // frame's top-left corner, as in the mockup, and the lines cover the grid extent around the origin. The mesh is
    // built in the Editor too and never saved.
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [AddComponentMenu(GameMenus.Root + "Grid View")]
    public sealed class GridView : MonoBehaviour
    {
        [SerializeField]
        private FieldConfig _field = null!;

        [SerializeField]
        private PaletteConfig _palette = null!;

        [SerializeField]
        private Material _material = null!;

        private readonly ShapeBuffer _buffer = new ShapeBuffer();
        private readonly List<Vector2> _line = new List<Vector2> { Vector2.zero, Vector2.zero };
        private Mesh? _mesh;
#if UNITY_EDITOR
        private PaletteConfig? _watchedPalette;
        private FieldConfig? _watchedField;
        private bool _isDirty;
#endif

        private void OnEnable()
        {
            _mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            WatchPalette(_palette);
            WatchField(_field);
            Rebuild();
        }

        private void OnDisable()
        {
            WatchPalette(null);
            WatchField(null);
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
            WatchField(_field);
            Rebuild();
        }

        // An asset edit doesn't change the scene, so Edit mode is asked for the update that rebuilds.
        private void MarkDirty()
        {
            _isDirty = true;
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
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

        // Follows edits of the field asset in the Editor: the grid's step, width and extent are baked into the mesh.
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

        private void Rebuild()
        {
            if (_mesh == null || _field == null || _field.GridStep <= 0f)
            {
                return;
            }

            Color color = _palette != null ? _palette.GetVertexColor(PaletteRole.Grid) : Color.white;
            float step = _field.GridStep;
            float width = _field.GridLineWidth;
            Vector2 half = _field.GridExtent * 0.5f;
            float left = -_field.DesignSize.x * 0.5f;
            float top = _field.DesignSize.y * 0.5f;

            _buffer.Clear();
            int firstColumn = Mathf.CeilToInt((-half.x - left) / step);
            int lastColumn = Mathf.FloorToInt((half.x - left) / step);
            for (int i = firstColumn; i <= lastColumn; i++)
            {
                float x = left + i * step;
                AddLine(new Vector2(x, -half.y), new Vector2(x, half.y), width, color);
            }

            int firstRow = Mathf.CeilToInt((top - half.y) / step);
            int lastRow = Mathf.FloorToInt((top + half.y) / step);
            for (int i = firstRow; i <= lastRow; i++)
            {
                float y = top - i * step;
                AddLine(new Vector2(-half.x, y), new Vector2(half.x, y), width, color);
            }

            _buffer.ApplyTo(_mesh);
            GetComponent<MeshFilter>().sharedMesh = _mesh;
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.sortingOrder = SortingBands.Grid;
            if (_material != null)
            {
                meshRenderer.sharedMaterial = _material;
            }
        }

        private void AddLine(Vector2 from, Vector2 to, float width, Color color)
        {
            _line[0] = from;
            _line[1] = to;
            ShapeMesh.PolylineStrip(_buffer, _line, width, false, color);
        }
    }
}
