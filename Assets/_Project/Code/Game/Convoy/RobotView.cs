using UnityEngine;
using UnityEngine.Rendering;

namespace ConvoyPrototype.Game.Convoy
{
    // The root of a robot prefab. Its shapes are children; the Sorting Group keeps them together, so two robots
    // never interleave. A hex corner of the shapes points along +X, the way the robot faces.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SortingGroup))]
    [AddComponentMenu(GameMenus.Root + "Robot View")]
    public sealed class RobotView : MonoBehaviour
    {
        public void Place(Vector2 position, float angle)
        {
            transform.SetPositionAndRotation(new Vector3(position.x, position.y, 0f), Quaternion.Euler(0f, 0f, angle));
        }
    }
}
