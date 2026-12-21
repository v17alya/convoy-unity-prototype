using UnityEngine;

namespace ConvoyPrototype.Game.Controls
{
    // Keeps presses on a part of the screen from counting as a tap anywhere, such as a button drawn over the game.
    public interface IPressFilter
    {
        bool Ignores(Vector2 screenPosition);
    }
}
