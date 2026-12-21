using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // A mark that sits level on one robot: its shapes are children, kept together by the object's Sorting Group.
    // The prefab's renderers start off. Hidden marks keep their meshes and turn their renderers off, so showing one
    // again rebuilds nothing.
    public abstract class MarkView : MonoBehaviour, IMarkView
    {
        private Renderer[] _renderers = System.Array.Empty<Renderer>();
        private bool _isShown;

        public void Show(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, 0f);
            SetShown(true);
        }

        public void Hide()
        {
            SetShown(false);
        }

        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
        }

        private void SetShown(bool isShown)
        {
            if (_isShown == isShown)
            {
                return;
            }

            _isShown = isShown;
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].enabled = isShown;
            }
        }
    }
}
