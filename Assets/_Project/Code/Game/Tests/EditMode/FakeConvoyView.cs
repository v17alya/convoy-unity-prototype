using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Palette;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    // Records the last HP bar and flash state of every robot.
    public sealed class FakeConvoyView : IConvoyView
    {
        public List<float?> HpFractions { get; } = new List<float?>();

        public List<PaletteRole> FillRoles { get; } = new List<PaletteRole>();

        public List<bool> Flashes { get; } = new List<bool>();

        public void Show(IReadOnlyList<ConvoyModule> modules)
        {
            HpFractions.Clear();
            FillRoles.Clear();
            Flashes.Clear();
            for (int i = 0; i < modules.Count; i++)
            {
                HpFractions.Add(null);
                FillRoles.Add(PaletteRole.Background);
                Flashes.Add(false);
            }
        }

        public void Place(int index, Vector2 position, float angle, float bodyScale)
        {
        }

        public void ScaleCore(int index, float scale)
        {
        }

        public void Hide(int index)
        {
        }

        public void ShowHp(int index, float fraction, PaletteRole fillRole)
        {
            HpFractions[index] = fraction;
            FillRoles[index] = fillRole;
        }

        public void SetFlash(int index, bool isOn)
        {
            Flashes[index] = isOn;
        }

        public void ShowBlastRadius(int index, float radius)
        {
        }
    }
}
