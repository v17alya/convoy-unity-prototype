using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Shapes
{
    // Reused vertex lists that ShapeMesh appends to, written into a Mesh in one go. Kept by its owner, so a rebuild
    // allocates nothing once the lists have grown.
    // uv0: x runs -1..1 across a stroke (0 on fills), y is the distance along it in world units,
    // z and w are the dash period and the dash length (0 for a solid stroke).
    public sealed class ShapeBuffer
    {
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Color> _colors = new List<Color>();
        private readonly List<Vector4> _uvs = new List<Vector4>();
        private readonly List<int> _indices = new List<int>();

        public int VertexCount => _vertices.Count;

        // Added to every vertex appended from now on: where the shapes built next are centred. Clear resets it.
        public Vector2 Origin { get; set; }

        public void Clear()
        {
            Origin = Vector2.zero;
            _vertices.Clear();
            _colors.Clear();
            _uvs.Clear();
            _indices.Clear();
        }

        public void ApplyTo(Mesh mesh)
        {
            mesh.Clear();
            mesh.indexFormat = _vertices.Count > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(_vertices);
            mesh.SetColors(_colors);
            mesh.SetUVs(0, _uvs);
            mesh.SetTriangles(_indices, 0);
        }

        internal int AddVertex(Vector2 position, Color color, Vector4 uv)
        {
            _vertices.Add(position + Origin);
            _colors.Add(color);
            _uvs.Add(uv);
            return _vertices.Count - 1;
        }

        internal void AddTriangle(int a, int b, int c)
        {
            _indices.Add(a);
            _indices.Add(b);
            _indices.Add(c);
        }

        // Two triangles over a strip step: a0, b0 at one end, a1, b1 at the other.
        internal void AddQuad(int a0, int b0, int a1, int b1)
        {
            AddTriangle(a0, b0, a1);
            AddTriangle(a1, b0, b1);
        }
    }
}
