using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Convoy
{
    // The root of the lead mark prefab: the ring is centred on the root, the badge's shapes sit under one child that
    // moves beside the course.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SortingGroup))]
    [AddComponentMenu(GameMenus.Root + "Lead Mark View")]
    public sealed class LeadMarkView : MarkView, ILeadMarkView
    {
        [SerializeField]
        [Tooltip("The child holding the badge and its \"!\".")]
        private Transform _badge = null!;

        public void PlaceBadge(Vector2 offset)
        {
            _badge.localPosition = new Vector3(offset.x, offset.y, 0f);
        }
    }
}
