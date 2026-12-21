using System.Collections.Generic;
using ConvoyPrototype.Game.Palette;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Keeps the robots' views under this object. Views are made per robot prefab when a convoy needs more than ever
    // before, and reused on every restart, cleared of the last run's hits; the ones a shorter convoy doesn't need
    // are hidden.
    [DisallowMultipleComponent]
    [AddComponentMenu(GameMenus.Root + "Convoy View")]
    public sealed class ConvoyView : MonoBehaviour, IConvoyView
    {
        private readonly Dictionary<RobotView, List<RobotView>> _pools = new Dictionary<RobotView, List<RobotView>>();
        private readonly Dictionary<RobotView, int> _taken = new Dictionary<RobotView, int>();
        private readonly List<RobotView> _shown = new List<RobotView>();

        public void Show(IReadOnlyList<ConvoyModule> modules)
        {
            _shown.Clear();
            _taken.Clear();
            for (int i = 0; i < modules.Count; i++)
            {
                RobotView prefab = modules[i].Robot.ViewPrefab;
                if (!_pools.TryGetValue(prefab, out List<RobotView> pool))
                {
                    pool = new List<RobotView>();
                    _pools.Add(prefab, pool);
                }

                _taken.TryGetValue(prefab, out int taken);
                if (taken == pool.Count)
                {
                    pool.Add(Instantiate(prefab, transform));
                }

                RobotView view = pool[taken];
                view.gameObject.SetActive(true);
                view.ClearHits();
                _shown.Add(view);
                _taken[prefab] = taken + 1;
            }

            foreach (KeyValuePair<RobotView, List<RobotView>> entry in _pools)
            {
                _taken.TryGetValue(entry.Key, out int taken);
                for (int i = taken; i < entry.Value.Count; i++)
                {
                    entry.Value[i].gameObject.SetActive(false);
                }
            }
        }

        public void Place(int index, Vector2 position, float angle, float bodyScale)
        {
            _shown[index].Place(position, angle, bodyScale);
        }

        public void ScaleCore(int index, float scale)
        {
            _shown[index].ScaleCore(scale);
        }

        public void Hide(int index)
        {
            _shown[index].gameObject.SetActive(false);
        }

        public void ShowHp(int index, float fraction, PaletteRole fillRole)
        {
            _shown[index].ShowHp(fraction, fillRole);
        }

        public void ShowBlastRadius(int index, float radius)
        {
            _shown[index].ShowBlastRadius(radius);
        }

        public void SetFlash(int index, bool isOn)
        {
            _shown[index].SetFlash(isOn);
        }
    }
}
