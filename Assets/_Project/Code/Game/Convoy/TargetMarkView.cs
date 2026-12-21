using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Convoy
{
    // The root of the target mark prefab.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SortingGroup))]
    [AddComponentMenu(GameMenus.Root + "Target Mark View")]
    public sealed class TargetMarkView : MarkView, ITargetMarkView
    {
    }
}
