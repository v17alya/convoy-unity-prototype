using ConvoyPrototype.Game.Shapes;
using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // One mesh of effect shapes in world space, at the world origin, rebuilt every frame from reused lists, so
    // drawing allocates nothing once the lists have grown. Its renderer sorts in the Effects band.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [AddComponentMenu(GameMenus.Root + "Fx Canvas")]
    public sealed class FxCanvas : MonoBehaviour, IFxCanvas
    {
        [SerializeField]
        private Material _material = null!;

        private readonly ShapeBuffer _buffer = new ShapeBuffer();
        private Mesh? _mesh;

        public void Glow(Vector2 centre, float radius, Color color)
        {
            _buffer.Origin = centre;
            ShapeMesh.RadialDisc(_buffer, radius, color);
        }

        public void Ring(Vector2 centre, float radius, float width, Color color)
        {
            _buffer.Origin = centre;
            ShapeMesh.CircleOutline(_buffer, radius, width, color);
        }

        public void Polygon(Vector2 centre, int sides, float radius, float rotation, Color color)
        {
            _buffer.Origin = centre;
            ShapeMesh.PolygonFill(_buffer, sides, radius, rotation, color);
        }

        public void Line(Vector2 from, Vector2 to, float width, Color fromColor, Color toColor)
        {
            Vector2 along = to - from;
            float length = along.magnitude;
            if (length <= 0f)
            {
                return;
            }

            _buffer.Origin = Vector2.zero;
            Vector2 side = new Vector2(-along.y, along.x) / length * (width * 0.5f);
            int a0 = _buffer.AddVertex(from + side, fromColor, new Vector4(1f, 0f, 0f, 0f));
            int b0 = _buffer.AddVertex(from - side, fromColor, new Vector4(-1f, 0f, 0f, 0f));
            int a1 = _buffer.AddVertex(to + side, toColor, new Vector4(1f, length, 0f, 0f));
            int b1 = _buffer.AddVertex(to - side, toColor, new Vector4(-1f, length, 0f, 0f));
            _buffer.AddQuad(a0, b0, a1, b1);
        }

        public void Band(Vector2 from, Vector2 to, float width, Color edgeColor, Color innerColor)
        {
            Vector2 along = to - from;
            float length = along.magnitude;
            if (length <= 0f)
            {
                return;
            }

            _buffer.Origin = Vector2.zero;
            Vector2 inward = new Vector2(along.y, -along.x) / length * width;
            int a0 = _buffer.AddVertex(from, edgeColor, Vector4.zero);
            int b0 = _buffer.AddVertex(from + inward, innerColor, Vector4.zero);
            int a1 = _buffer.AddVertex(to, edgeColor, Vector4.zero);
            int b1 = _buffer.AddVertex(to + inward, innerColor, Vector4.zero);
            _buffer.AddQuad(a0, b0, a1, b1);
        }

        public void Flush()
        {
            if (_mesh != null)
            {
                _buffer.ApplyTo(_mesh);
            }

            _buffer.Clear();
        }

        private void OnEnable()
        {
            _mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            _mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            meshRenderer.sortingOrder = SortingBands.Effects;
            meshRenderer.sharedMaterial = _material;
        }

        private void OnDisable()
        {
            GetComponent<MeshFilter>().sharedMesh = null;
            if (_mesh != null)
            {
                Destroy(_mesh);
            }

            _mesh = null;
        }
    }
}
