using System.Collections.Generic;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Shapes;
using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Convoy
{
    // A robot's HP bar: a rounded track and a rounded fill over it, centred on this object. The fill keeps its left
    // end and shrinks from the right. Hidden bars keep their meshes and turn their renderers off; the fill's mesh is
    // rebuilt only when the bar changes. The meshes are made on enable and never saved. The bar's Sorting Group sorts
    // at the root, in the RobotHud band, so every bar draws over every robot.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SortingGroup))]
    [AddComponentMenu(GameMenus.Root + "HP Bar View")]
    public sealed class HpBarView : MonoBehaviour
    {
        // Orders inside the bar's Sorting Group.
        private const int TrackOrder = 0;
        private const int FillOrder = 1;

        [SerializeField]
        private PaletteConfig _palette = null!;

        [SerializeField]
        private Material _material = null!;

        [SerializeField]
        [Tooltip("Child mesh of the track.")]
        private MeshFilter _track = null!;

        [SerializeField]
        [Tooltip("Child mesh of the fill.")]
        private MeshFilter _fill = null!;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Whole length of the bar, round ends included, world units.")]
        private float _length = 0.4265f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Height of the bar, world units; the ends are round.")]
        private float _thickness = 0.0474f;

        private readonly ShapeBuffer _buffer = new ShapeBuffer();
        private readonly List<Vector2> _points = new List<Vector2> { Vector2.zero, Vector2.zero };
        private Mesh? _trackMesh;
        private Mesh? _fillMesh;

        // The box the bar fills, round ends included, around its own position.
        public Vector2 Size => new Vector2(_length, _thickness);

        public void Show(float fraction, PaletteRole fillRole)
        {
            if (_fillMesh == null)
            {
                return;
            }

            float half = (_length - _thickness) * 0.5f;
            _points[0] = new Vector2(-half, 0f);
            _points[1] = new Vector2(-half + 2f * half * Mathf.Clamp01(fraction), 0f);
            Build(_fillMesh, RoleColor(fillRole));
            SetShown(true);
        }

        public void Hide()
        {
            SetShown(false);
        }

        private void OnEnable()
        {
            _trackMesh = Attach(_track, name + " Track", TrackOrder);
            _fillMesh = Attach(_fill, name + " Fill", FillOrder);
            float half = (_length - _thickness) * 0.5f;
            _points[0] = new Vector2(-half, 0f);
            _points[1] = new Vector2(half, 0f);
            if (_trackMesh != null)
            {
                Build(_trackMesh, RoleColor(PaletteRole.HpTrack));
            }

            SetShown(false);
        }

        private void OnDisable()
        {
            Release(_track, _trackMesh);
            Release(_fill, _fillMesh);
            _trackMesh = null;
            _fillMesh = null;
        }

        private Mesh? Attach(MeshFilter? filter, string meshName, int sortingOrder)
        {
            if (filter == null)
            {
                return null;
            }

            var mesh = new Mesh { name = meshName, hideFlags = HideFlags.DontSave };
            filter.sharedMesh = mesh;
            if (filter.TryGetComponent(out MeshRenderer meshRenderer))
            {
                meshRenderer.sortingOrder = sortingOrder;
                if (_material != null)
                {
                    meshRenderer.sharedMaterial = _material;
                }
            }

            return mesh;
        }

        private void Release(MeshFilter? filter, Mesh? mesh)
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

        private void Build(Mesh mesh, Color color)
        {
            _buffer.Clear();
            ShapeMesh.PolylineStrip(_buffer, _points, _thickness, false, color, roundCaps: true);
            _buffer.ApplyTo(mesh);
        }

        private Color RoleColor(PaletteRole role)
        {
            return _palette != null ? _palette.GetVertexColor(role) : Color.white;
        }

        private void SetShown(bool isShown)
        {
            SetShown(_track, isShown);
            SetShown(_fill, isShown);
        }

        private void SetShown(MeshFilter? filter, bool isShown)
        {
            if (filter != null && filter.TryGetComponent(out MeshRenderer meshRenderer))
            {
                meshRenderer.enabled = isShown;
            }
        }
    }
}
