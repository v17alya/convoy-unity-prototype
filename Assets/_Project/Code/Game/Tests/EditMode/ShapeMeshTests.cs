using System.Collections.Generic;
using ConvoyPrototype.Game.Shapes;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ShapeMeshTests
    {
        private ShapeBuffer _buffer = null!;
        private Mesh _mesh = null!;

        [SetUp]
        public void SetUp()
        {
            _buffer = new ShapeBuffer();
            _mesh = new Mesh();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_mesh);
        }

        [TestCase(false, 10f, Description = "An open strip ends at the length of its segments.")]
        [TestCase(true, 14f, Description = "A closed strip runs on to the first point, so dashes continue over the seam.")]
        public void AStripEndsAtItsLengthAlongTheCorners(bool closed, float expectedLength)
        {
            var points = new List<Vector2> { new Vector2(0f, 0f), new Vector2(3f, 0f), new Vector2(3f, 4f), new Vector2(0f, 4f) };

            ShapeMesh.PolylineStrip(_buffer, points, 0.1f, closed, Color.white);
            _buffer.ApplyTo(_mesh);

            var uvs = new List<Vector4>();
            _mesh.GetUVs(0, uvs);
            Assert.That(uvs[uvs.Count - 1].y, Is.EqualTo(expectedLength).Within(1e-4f));
            Assert.That(uvs[uvs.Count - 2].y, Is.EqualTo(expectedLength).Within(1e-4f));
        }

        [Test]
        public void APolygonOutlineClosesOnItsFirstCorner()
        {
            const int Sides = 6;

            ShapeMesh.PolygonOutline(_buffer, Sides, 1f, 0.1f, 30f, Color.white);
            _buffer.ApplyTo(_mesh);

            Vector3[] vertices = _mesh.vertices;
            Assert.That(vertices.Length, Is.EqualTo((Sides + 1) * 2));
            Assert.That(_mesh.triangles.Length, Is.EqualTo(Sides * 6));
            Assert.That(Vector3.Distance(vertices[vertices.Length - 2], vertices[0]), Is.LessThan(1e-4f));
            Assert.That(Vector3.Distance(vertices[vertices.Length - 1], vertices[1]), Is.LessThan(1e-4f));
        }

        [Test]
        public void ADashedCircleFitsAWholeNumberOfPeriods()
        {
            const float Period = 0.19f;
            const float On = 0.1f;

            ShapeMesh.CircleOutline(_buffer, 0.6f, 0.03f, Color.white, Period, On);
            _buffer.ApplyTo(_mesh);

            var uvs = new List<Vector4>();
            _mesh.GetUVs(0, uvs);
            Vector4 last = uvs[uvs.Count - 1];
            float periods = last.y / last.z;
            Assert.That(periods, Is.EqualTo(Mathf.Round(periods)).Within(1e-3f));
            Assert.That(last.w / last.z, Is.EqualTo(On / Period).Within(1e-4f));
        }

        [TestCase(0.2f, Description = "A dash as long as its period leaves no gap.")]
        [TestCase(0f, Description = "A dash with no length is drawn solid, not left invisible.")]
        public void ADashThatCannotAlternateIsWrittenSolid(float on)
        {
            ShapeMesh.PolygonOutline(_buffer, 6, 1f, 0.1f, 0f, Color.white, 0.2f, on);
            _buffer.ApplyTo(_mesh);

            var uvs = new List<Vector4>();
            _mesh.GetUVs(0, uvs);
            Assert.That(uvs[0].z, Is.Zero);
        }
    }
}
