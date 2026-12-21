using System;
using System.Diagnostics;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Field
{
    // Sizes the orthographic camera so the whole design frame is visible on any aspect: a narrower screen than the
    // frame shows more above and below, a wider one more at the sides. Fits again when the screen size changes, and
    // in the Editor when the field config is edited.
    public sealed class CameraFit : ILateTickable, IDisposable
    {
        private readonly Camera _camera;
        private readonly FieldConfig _config;
        private int _screenWidth;
        private int _screenHeight;

        public CameraFit(Camera camera, FieldConfig config)
        {
            _camera = camera;
            _config = config;
            WatchField();
            Apply();
        }

        public void LateTick(float deltaTime)
        {
            if (Screen.width != _screenWidth || Screen.height != _screenHeight)
            {
                Apply();
            }
        }

        // The config asset outlives the scene's container, so the subscription ends with it.
        public void Dispose()
        {
            UnwatchField();
        }

        [Conditional("UNITY_EDITOR")]
        private void WatchField()
        {
#if UNITY_EDITOR
            _config.Changed += OnFieldChanged;
#endif
        }

        [Conditional("UNITY_EDITOR")]
        private void UnwatchField()
        {
#if UNITY_EDITOR
            _config.Changed -= OnFieldChanged;
#endif
        }

#if UNITY_EDITOR
        private void OnFieldChanged()
        {
            if (_camera != null)
            {
                Apply();
            }
        }
#endif

        private void Apply()
        {
            _screenWidth = Screen.width;
            _screenHeight = Screen.height;
            Vector2 design = _config.DesignSize;
            float aspect = Mathf.Max(_camera.aspect, 0.01f);
            _camera.orthographicSize = Mathf.Max(design.y * 0.5f, design.x * 0.5f / aspect);
        }
    }
}
