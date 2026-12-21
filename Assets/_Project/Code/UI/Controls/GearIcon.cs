using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Controls
{
    // A gear drawn at the element's centre: a ring with ticks around it. Colour, stroke width, the ring's radius and
    // the ticks' inner and outer radii are custom properties the style sheet sets.
    [UxmlElement]
    public partial class GearIcon : VisualElement
    {
        private const string BaseClass = "gear-icon";
        private const int Ticks = 8;

        private static readonly CustomStyleProperty<Color> s_color = new CustomStyleProperty<Color>("--gear-icon-color");
        private static readonly CustomStyleProperty<string> s_strokeWidth = new CustomStyleProperty<string>("--gear-icon-stroke-width");
        private static readonly CustomStyleProperty<string> s_ringRadius = new CustomStyleProperty<string>("--gear-icon-ring-radius");
        private static readonly CustomStyleProperty<string> s_tickFrom = new CustomStyleProperty<string>("--gear-icon-tick-from");
        private static readonly CustomStyleProperty<string> s_tickTo = new CustomStyleProperty<string>("--gear-icon-tick-to");

        private Color _color = Color.clear;
        private float _strokeWidth;
        private float _ringRadius;
        private float _tickFrom;
        private float _tickTo;

        public GearIcon()
        {
            AddToClassList(BaseClass);
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            if (_strokeWidth <= 0f || _ringRadius <= 0f)
            {
                return;
            }

            Vector2 centre = contentRect.center;
            Painter2D painter = context.painter2D;
            painter.lineWidth = _strokeWidth;
            painter.strokeColor = _color;
            painter.lineCap = LineCap.Round;

            painter.BeginPath();
            painter.Arc(centre, _ringRadius, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.ClosePath();
            painter.Stroke();

            painter.BeginPath();
            for (int i = 0; i < Ticks; i++)
            {
                float angle = i * 2f * Mathf.PI / Ticks;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                painter.MoveTo(centre + (direction * _tickFrom));
                painter.LineTo(centre + (direction * _tickTo));
            }

            painter.Stroke();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent resolved)
        {
            ICustomStyle style = resolved.customStyle;
            _color = style.TryGetValue(s_color, out Color color) ? color : Color.clear;
            _strokeWidth = UssLength.TryRead(style, s_strokeWidth, out float strokeWidth) ? strokeWidth : 0f;
            _ringRadius = UssLength.TryRead(style, s_ringRadius, out float ringRadius) ? ringRadius : 0f;
            _tickFrom = UssLength.TryRead(style, s_tickFrom, out float tickFrom) ? tickFrom : 0f;
            _tickTo = UssLength.TryRead(style, s_tickTo, out float tickTo) ? tickTo : 0f;
            MarkDirtyRepaint();
        }
    }
}
