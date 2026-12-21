using UnityEngine;

namespace ConvoyPrototype.Game.Field
{
    // The field space of the orthographic game camera, read live, so it follows the camera fit.
    public sealed class FieldSpace : IFieldSpace
    {
        private readonly Camera _camera;

        public FieldSpace(Camera camera)
        {
            _camera = camera;
        }

        public Rect VisibleRect
        {
            get
            {
                float halfHeight = _camera.orthographicSize;
                float halfWidth = halfHeight * _camera.aspect;
                Vector3 centre = _camera.transform.position;
                return new Rect(centre.x - halfWidth, centre.y - halfHeight, halfWidth * 2f, halfHeight * 2f);
            }
        }

        public Vector2 ScreenToWorld(Vector2 screen)
        {
            return _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 0f));
        }
    }
}
