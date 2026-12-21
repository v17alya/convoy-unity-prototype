using System;
using System.Globalization;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Controls
{
    // Reads a length custom property such as "8px". A property set from a variable reads as its text, so the value is
    // read as a string and parsed.
    public static class UssLength
    {
        private const string Pixels = "px";

        public static bool TryRead(ICustomStyle style, CustomStyleProperty<string> property, out float length)
        {
            length = 0f;
            return style.TryGetValue(property, out string value)
                && float.TryParse(value.Replace(Pixels, string.Empty, StringComparison.Ordinal), NumberStyles.Float, CultureInfo.InvariantCulture, out length);
        }
    }
}
