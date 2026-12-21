using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.UI.Screens
{
    // The world's look behind the end screen: one global Volume per kind of end, blended in by its weight.
    [DisallowMultipleComponent]
    [AddComponentMenu(UiMenus.Root + "End Backdrop")]
    public sealed class EndBackdrop : MonoBehaviour
    {
        [SerializeField]
        private Volume _win = null!;

        [SerializeField]
        private Volume _loss = null!;

        public float Weight(EndKind kind)
        {
            return VolumeOf(kind).weight;
        }

        public void SetWeight(EndKind kind, float weight)
        {
            VolumeOf(kind).weight = weight;
        }

        private Volume VolumeOf(EndKind kind)
        {
            return kind == EndKind.Win ? _win : _loss;
        }
    }
}
