using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Shapes;
using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Convoy
{
    // How far an explosive module's blast reaches: a faint disc and a dashed ring in the explosive colour, centred
    // on this object. The meshes are rebuilt only when the radius changes; they are made on enable and never saved.
    // The Sorting Group sorts at the root, in the BlastRadius band, so the radius draws under every robot.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SortingGroup))]
    [AddComponentMenu(GameMenus.Root + "Blast Radius View")]
    public sealed class BlastRadiusView : MonoBehaviour
    {
        // Orders inside the radius's Sorting Group.
        private const int FillOrder = 0;
        private const int RingOrder = 1;

        [SerializeField]
        private PaletteConfig _palette = null!;

        [SerializeField]
        private Material _material = null!;

        [SerializeField]
        [Tooltip("Child mesh of the disc.")]
        private MeshFilter _fill = null!;

        [SerializeField]
        [Tooltip("Child mesh of the dashed ring.")]
        private MeshFilter _ring = null!;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Alpha of the disc, drawn as the mockup's sRGB blend over the background.")]
        private float _fillAlpha = 0.06f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Alpha of the ring.")]
        private float _ringAlpha = 0.7f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Stroke width of the ring, world units.")]
        private float _ringWidth = 0.0178f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of one dash and its gap along the ring, world units.")]
        private float _dashPeriod = 0.1185f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Length of the dash within its period, world units.")]
        private float _dashOn = 0.0592f;

        private readonly ShapeBuffer _buffer = new ShapeBuffer();
        private Mesh? _fillMesh;
        private Mesh? _ringMesh;
        private float _radius;

        public void Show(float radius)
        {
            if (!Mathf.Approximately(radius, _radius))
            {
                _radius = radius;
                Rebuild();
            }

            SetShown(true);
        }

        private void OnEnable()
        {
            _fillMesh = Attach(_fill, name + " Fill", FillOrder);
            _ringMesh = Attach(_ring, name + " Ring", RingOrder);
            Rebuild();
        }

        private void OnDisable()
        {
            Release(_fill, _fillMesh);
            Release(_ring, _ringMesh);
            _fillMesh = null;
            _ringMesh = null;
        }

        private void Rebuild()
        {
            if (_fillMesh == null || _ringMesh == null || _radius <= 0f)
            {
                return;
            }

            _buffer.Clear();
            Color fill = _palette != null ? _palette.GetBlendedVertexColor(PaletteRole.Explosive, _fillAlpha) : Color.white;
            ShapeMesh.PolygonFill(_buffer, ShapeMesh.CircleSegments(_radius), _radius, 0f, fill);
            _buffer.ApplyTo(_fillMesh);

            _buffer.Clear();
            Color ring = _palette != null ? _palette.GetVertexColor(PaletteRole.Explosive) : Color.white;
            ring.a *= _ringAlpha;
            ShapeMesh.CircleOutline(_buffer, _radius, _ringWidth, ring, _dashPeriod, _dashOn);
            _buffer.ApplyTo(_ringMesh);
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

        private void SetShown(bool isShown)
        {
            SetShown(_fill, isShown);
            SetShown(_ring, isShown);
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
