using System.Collections.Generic;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Keeps the bullets' dots under this object. A dot is made from the prefab only when more fly at once than ever
    // before; the rest are reused. A dot not needed stays active with its renderer off: a neon shape builds its mesh
    // on enable, which bullets coming and going many times a second shouldn't pay for.
    [DisallowMultipleComponent]
    [AddComponentMenu(GameMenus.Root + "Bullets View")]
    public sealed class BulletsView : MonoBehaviour, IBulletsView
    {
        [SerializeField]
        [Tooltip("One bullet's dot: a renderer at the prefab's root.")]
        private Renderer _dotPrefab = null!;

        private readonly List<Renderer> _dots = new List<Renderer>();
        private int _shown;

        public void Show(int count)
        {
            while (_dots.Count < count)
            {
                Renderer dot = Instantiate(_dotPrefab, transform);
                dot.enabled = false;
                _dots.Add(dot);
            }

            int end = Mathf.Max(count, _shown);
            for (int i = 0; i < end; i++)
            {
                _dots[i].enabled = i < count;
            }

            _shown = count;
        }

        public void Place(int index, Vector2 position)
        {
            _dots[index].transform.position = new Vector3(position.x, position.y, 0f);
        }
    }
}
