using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Turret
{
    // The root of the turret prefab. Its shapes are children; the barrel is a child pivot at the centre that turns,
    // with its shape pointing along +X. The Sorting Group keeps the shapes together in the turret's band.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SortingGroup))]
    [AddComponentMenu(GameMenus.Root + "Turret View")]
    public sealed class TurretView : MonoBehaviour, ITurretView
    {
        [SerializeField]
        [Tooltip("The pivot the barrel's shape hangs on.")]
        private Transform _barrel = null!;

        public void Place(Vector2 position, float angle, float recoil)
        {
            transform.position = new Vector3(position.x, position.y, 0f);
            _barrel.localRotation = Quaternion.Euler(0f, 0f, angle);
            float radians = angle * Mathf.Deg2Rad;
            _barrel.localPosition = new Vector3(-Mathf.Cos(radians) * recoil, -Mathf.Sin(radians) * recoil, 0f);
        }
    }
}
