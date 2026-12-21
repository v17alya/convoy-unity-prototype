using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // A small line font for world labels drawn on an effects canvas: digits as seven segments, a minus, a space and
    // the letters the labels need. A glyph is 1 wide and 2 high in glyph units, its origin at the bottom left.
    public static class StrokeFont
    {
        // Glyph width plus the gap to the next one, in glyph units.
        public const float Advance = 1.6f;

        // Segments as x0, y0, x1, y1 in glyph units.
        private static readonly float[] s_a = { 0f, 2f, 1f, 2f };
        private static readonly float[] s_b = { 1f, 2f, 1f, 1f };
        private static readonly float[] s_c = { 1f, 1f, 1f, 0f };
        private static readonly float[] s_d = { 0f, 0f, 1f, 0f };
        private static readonly float[] s_e = { 0f, 0f, 0f, 1f };
        private static readonly float[] s_f = { 0f, 1f, 0f, 2f };
        private static readonly float[] s_g = { 0f, 1f, 1f, 1f };

        private static readonly float[][] s_digits =
        {
            Join(s_a, s_b, s_c, s_d, s_e, s_f),
            Join(s_b, s_c),
            Join(s_a, s_b, s_g, s_e, s_d),
            Join(s_a, s_b, s_g, s_c, s_d),
            Join(s_f, s_g, s_b, s_c),
            Join(s_a, s_f, s_g, s_c, s_d),
            Join(s_a, s_f, s_g, s_e, s_d, s_c),
            Join(s_a, s_b, s_c),
            Join(s_a, s_b, s_c, s_d, s_e, s_f, s_g),
            Join(s_a, s_b, s_c, s_d, s_f, s_g),
        };

        private static readonly float[] s_minus = s_g;
        private static readonly float[] s_letterI = { 0.5f, 0f, 0.5f, 2f };
        private static readonly float[] s_letterM = { 0f, 0f, 0f, 2f, 0f, 2f, 0.5f, 1f, 0.5f, 1f, 1f, 2f, 1f, 2f, 1f, 0f };
        private static readonly float[] s_letterP = Join(s_e, s_f, s_a, s_b, s_g);
        private static readonly float[] s_letterA = Join(s_e, s_f, s_a, s_b, s_c, s_g);
        private static readonly float[] s_letterC = Join(s_a, s_f, s_e, s_d);
        private static readonly float[] s_letterT = { 0f, 2f, 1f, 2f, 0.5f, 2f, 0.5f, 0f };
        private static readonly float[] s_letterS = s_digits[5];
        private static readonly float[] s_none = System.Array.Empty<float>();

        // Width of the text in world units at the glyph height.
        public static float Width(int glyphs, float height)
        {
            return glyphs <= 0 ? 0f : ((glyphs - 1) * Advance + 1f) * height * 0.5f;
        }

        // Digits in a whole number, a minus not included.
        public static int DigitCount(int value)
        {
            value = Mathf.Abs(value);
            int count = 1;
            while (value >= 10)
            {
                value /= 10;
                count++;
            }

            return count;
        }

        // Draws the text from its bottom left; returns where the next glyph would start.
        public static Vector2 Text(IFxCanvas canvas, string text, Vector2 origin, float height, float stroke, Color color)
        {
            for (int i = 0; i < text.Length; i++)
            {
                origin = Glyph(canvas, Strokes(text[i]), origin, height, stroke, color);
            }

            return origin;
        }

        // Draws a whole number from its bottom left, a minus first when below 0; returns where the next glyph would
        // start.
        public static Vector2 Number(IFxCanvas canvas, int value, Vector2 origin, float height, float stroke, Color color)
        {
            if (value < 0)
            {
                origin = Glyph(canvas, s_minus, origin, height, stroke, color);
                value = -value;
            }

            int digits = DigitCount(value);
            int divisor = 1;
            for (int i = 1; i < digits; i++)
            {
                divisor *= 10;
            }

            for (; divisor > 0; divisor /= 10)
            {
                origin = Glyph(canvas, s_digits[value / divisor % 10], origin, height, stroke, color);
            }

            return origin;
        }

        private static Vector2 Glyph(IFxCanvas canvas, float[] strokes, Vector2 origin, float height, float stroke, Color color)
        {
            float unit = height * 0.5f;
            for (int i = 0; i + 3 < strokes.Length; i += 4)
            {
                var from = new Vector2(origin.x + strokes[i] * unit, origin.y + strokes[i + 1] * unit);
                var to = new Vector2(origin.x + strokes[i + 2] * unit, origin.y + strokes[i + 3] * unit);

                // Each stroke runs on by half its width, so the segments meet at the corners.
                Vector2 overhang = (to - from).normalized * (stroke * 0.5f);
                canvas.Line(from - overhang, to + overhang, stroke, color, color);
            }

            return new Vector2(origin.x + Advance * unit, origin.y);
        }

        private static float[] Strokes(char c)
        {
            return c switch
            {
                >= '0' and <= '9' => s_digits[c - '0'],
                '-' => s_minus,
                'I' => s_letterI,
                'M' => s_letterM,
                'P' => s_letterP,
                'A' => s_letterA,
                'C' => s_letterC,
                'T' => s_letterT,
                'S' => s_letterS,
                _ => s_none,
            };
        }

        private static float[] Join(params float[][] parts)
        {
            int length = 0;
            foreach (float[] part in parts)
            {
                length += part.Length;
            }

            float[] joined = new float[length];
            int at = 0;
            foreach (float[] part in parts)
            {
                part.CopyTo(joined, at);
                at += part.Length;
            }

            return joined;
        }
    }
}
