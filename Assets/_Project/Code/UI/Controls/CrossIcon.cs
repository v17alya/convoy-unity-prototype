using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Controls
{
    // A close cross drawn at the element's centre, so the element can be a larger touch area around it. Colour,
    // stroke width and the cross's width are custom properties the style sheet sets.
    [UxmlElement]
    public partial class CrossIcon : VisualElement
    {
        private const string BaseClass = "cross-icon";

        private static readonly CustomStyleProperty<Color> s_color = new CustomStyleProperty<Color>("--cross-icon-color");
        private static readonly CustomStyleProperty<string> s_strokeWidth = new CustomStyleProperty<string>("--cross-icon-stroke-width");
        private static readonly CustomStyleProperty<string> s_size = new CustomStyleProperty<string>("--cross-icon-size");

        private Color _color = Color.clear;
        private float _strokeWidth;
        private float _size;

        public CrossIcon()
        {
            AddToClassList(BaseClass);
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            if (_strokeWidth <= 0f || _size <= 0f)
            {
                return;
            }

            Vector2 centre = contentRect.center;
            float half = _size * 0.5f;
            Painter2D painter = context.painter2D;
            painter.lineWidth = _strokeWidth;
            painter.strokeColor = _color;
            painter.lineCap = LineCap.Round;
            painter.BeginPath();
            painter.MoveTo(centre + new Vector2(-half, -half));
            painter.LineTo(centre + new Vector2(half, half));
            painter.MoveTo(centre + new Vector2(half, -half));
            painter.LineTo(centre + new Vector2(-half, half));
            painter.Stroke();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent resolved)
        {
            ICustomStyle style = resolved.customStyle;
            _color = style.TryGetValue(s_color, out Color color) ? color : Color.clear;
            _strokeWidth = UssLength.TryRead(style, s_strokeWidth, out float strokeWidth) ? strokeWidth : 0f;
            _size = UssLength.TryRead(style, s_size, out float size) ? size : 0f;
            MarkDirtyRepaint();
        }
    }
}
