using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Controls
{
    // A line of text whose digits all take the same width, so a number that counts doesn't jitter as its digits change.
    // The font's digits are proportional and the text generator has no tabular figures, so each character sits centred
    // in a cell of its own: a digit's cell is as wide as the widest digit's advance, any other character's as its own.
    // Advances are measured at the element's font, size and letter spacing, again whenever one of them changes.
    [UxmlElement]
    public partial class DigitText : VisualElement
    {
        private const string BaseClass = "digit-text";
        private const string CellClass = "digit-text__cell";
        private const string ProbeClass = "digit-text__probe";
        private const string Digits = "0123456789";
        private const int CachedCharacters = 128;

        // One string per ASCII character, and one of it twice, so a cell's text is set and a character measured
        // without building a string.
        private static readonly string[] s_characters = BuildCharacters(1);
        private static readonly string[] s_pairs = BuildCharacters(2);

        private readonly Label _probe;
        private readonly List<Label> _cells = new List<Label>();
        private readonly Dictionary<char, float> _advances = new Dictionary<char, float>();
        private string _text = string.Empty;
        private float _digitWidth;
        private float _measuredSize;
        private float _measuredSpacing;
        private FontDefinition _measuredFont;

        public DigitText()
        {
            AddToClassList(BaseClass);
            pickingMode = PickingMode.Ignore;

            // Measures the advances: it carries the element's letter spacing, which the cells drop.
            _probe = new Label();
            _probe.AddToClassList(ProbeClass);
            _probe.pickingMode = PickingMode.Ignore;
            Add(_probe);

            RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        [UxmlAttribute]
        public string Text
        {
            get => _text;
            set
            {
                string text = value ?? string.Empty;
                if (text == _text)
                {
                    return;
                }

                _text = text;
                ShowText();
            }
        }

        // The width a text takes in cells, at the measured font; 0 until the first measure.
        public float WidthOf(string text)
        {
            if (_digitWidth <= 0f || string.IsNullOrEmpty(text))
            {
                return 0f;
            }

            float width = 0f;
            foreach (char character in text)
            {
                width += CellWidth(character);
            }

            return width;
        }

        private static string[] BuildCharacters(int repeat)
        {
            string[] characters = new string[CachedCharacters];
            for (int i = 0; i < characters.Length; i++)
            {
                characters[i] = new string((char)i, repeat);
            }

            return characters;
        }

        private static string TextOf(char character)
        {
            return character < CachedCharacters ? s_characters[character] : character.ToString();
        }

        private static string PairOf(char character)
        {
            return character < CachedCharacters ? s_pairs[character] : new string(character, 2);
        }

        private static bool IsDigit(char character)
        {
            return character >= '0' && character <= '9';
        }

        private void ShowText()
        {
            while (_cells.Count < _text.Length)
            {
                var cell = new Label();
                cell.AddToClassList(CellClass);
                cell.pickingMode = PickingMode.Ignore;
                _cells.Add(cell);
                Add(cell);
            }

            for (int i = 0; i < _cells.Count; i++)
            {
                Label cell = _cells[i];
                if (i >= _text.Length)
                {
                    cell.style.display = DisplayStyle.None;
                    continue;
                }

                char character = _text[i];
                string text = TextOf(character);
                if (cell.text != text)
                {
                    cell.text = text;
                }

                cell.style.display = DisplayStyle.Flex;
                cell.style.width = _digitWidth > 0f ? new StyleLength(CellWidth(character)) : new StyleLength(StyleKeyword.Auto);
            }
        }

        private float CellWidth(char character)
        {
            return IsDigit(character) ? _digitWidth : Advance(character);
        }

        // A character's advance with the letter spacing after it: two of it measured less one.
        private float Advance(char character)
        {
            if (_advances.TryGetValue(character, out float advance))
            {
                return advance;
            }

            advance = Measure(character);
            _advances[character] = advance;
            return advance;
        }

        private float Measure(char character)
        {
            float one = _probe.MeasureTextSize(TextOf(character), 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
            float two = _probe.MeasureTextSize(PairOf(character), 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
            return Mathf.Max(0f, two - one);
        }

        private void OnGeometryChanged(GeometryChangedEvent changed)
        {
            IResolvedStyle style = _probe.resolvedStyle;
            if (_digitWidth > 0f
                && Mathf.Approximately(style.fontSize, _measuredSize)
                && Mathf.Approximately(style.letterSpacing, _measuredSpacing)
                && style.unityFontDefinition == _measuredFont)
            {
                return;
            }

            // Until the font is ready its text has no width: one digit, measured without building a string, says
            // whether measuring them all is worth it now.
            if (Measure(Digits[0]) <= 0f)
            {
                return;
            }

            _measuredSize = style.fontSize;
            _measuredSpacing = style.letterSpacing;
            _measuredFont = style.unityFontDefinition;
            _advances.Clear();

            float widest = 0f;
            foreach (char digit in Digits)
            {
                widest = Mathf.Max(widest, Advance(digit));
            }

            _digitWidth = widest;
            ShowText();
        }
    }
}
