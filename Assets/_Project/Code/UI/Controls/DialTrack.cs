using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Controls
{
    // The dial hint's track, drawn across the element's centre: a dashed line, and an arrow beyond each of its ends
    // pointing outwards. Distances count from the centre; colours, strokes and distances are custom properties the
    // style sheet sets.
    [UxmlElement]
    public partial class DialTrack : VisualElement
    {
        private const string BaseClass = "dial-track";

        private static readonly CustomStyleProperty<Color> s_trackColor = new CustomStyleProperty<Color>("--dial-track-color");
        private static readonly CustomStyleProperty<Color> s_arrowColor = new CustomStyleProperty<Color>("--dial-track-arrow-color");
        private static readonly CustomStyleProperty<Color> s_arrowHeadColor = new CustomStyleProperty<Color>("--dial-track-arrow-head-color");
        private static readonly CustomStyleProperty<string> s_strokeWidth = new CustomStyleProperty<string>("--dial-track-stroke-width");
        private static readonly CustomStyleProperty<string> s_halfLength = new CustomStyleProperty<string>("--dial-track-half-length");
        private static readonly CustomStyleProperty<string> s_dash = new CustomStyleProperty<string>("--dial-track-dash");
        private static readonly CustomStyleProperty<string> s_dashGap = new CustomStyleProperty<string>("--dial-track-dash-gap");
        private static readonly CustomStyleProperty<string> s_arrowFrom = new CustomStyleProperty<string>("--dial-track-arrow-from");
        private static readonly CustomStyleProperty<string> s_arrowTip = new CustomStyleProperty<string>("--dial-track-arrow-tip");
        private static readonly CustomStyleProperty<string> s_headLength = new CustomStyleProperty<string>("--dial-track-arrow-head-length");
        private static readonly CustomStyleProperty<string> s_headHalfHeight = new CustomStyleProperty<string>("--dial-track-arrow-head-half-height");

        private Color _trackColor = Color.clear;
        private Color _arrowColor = Color.clear;
        private Color _arrowHeadColor = Color.clear;
        private float _strokeWidth;
        private float _halfLength;
        private float _dash;
        private float _dashGap;
        private float _arrowFrom;
        private float _arrowTip;
        private float _headLength;
        private float _headHalfHeight;

        public DialTrack()
        {
            AddToClassList(BaseClass);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            if (_strokeWidth <= 0f || _dash <= 0f)
            {
                return;
            }

            Vector2 centre = contentRect.center;
            Painter2D painter = context.painter2D;
            painter.lineWidth = _strokeWidth;

            painter.lineCap = LineCap.Butt;
            painter.strokeColor = _trackColor;
            painter.BeginPath();
            for (float x = -_halfLength; x < _halfLength; x += _dash + _dashGap)
            {
                painter.MoveTo(centre + new Vector2(x, 0f));
                painter.LineTo(centre + new Vector2(Mathf.Min(x + _dash, _halfLength), 0f));
            }

            painter.Stroke();

            DrawArrow(painter, centre, -1f);
            DrawArrow(painter, centre, 1f);
        }

        private void DrawArrow(Painter2D painter, Vector2 centre, float side)
        {
            painter.lineCap = LineCap.Round;
            painter.strokeColor = _arrowColor;
            painter.BeginPath();
            painter.MoveTo(centre + new Vector2(side * _arrowFrom, 0f));
            painter.LineTo(centre + new Vector2(side * _arrowTip, 0f));
            painter.Stroke();

            float baseX = side * (_arrowTip - _headLength);
            painter.fillColor = _arrowHeadColor;
            painter.BeginPath();
            painter.MoveTo(centre + new Vector2(side * _arrowTip, 0f));
            painter.LineTo(centre + new Vector2(baseX, -_headHalfHeight));
            painter.LineTo(centre + new Vector2(baseX, _headHalfHeight));
            painter.ClosePath();
            painter.Fill();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent resolved)
        {
            ICustomStyle style = resolved.customStyle;
            _trackColor = style.TryGetValue(s_trackColor, out Color trackColor) ? trackColor : Color.clear;
            _arrowColor = style.TryGetValue(s_arrowColor, out Color arrowColor) ? arrowColor : Color.clear;
            _arrowHeadColor = style.TryGetValue(s_arrowHeadColor, out Color arrowHeadColor) ? arrowHeadColor : Color.clear;
            _strokeWidth = UssLength.TryRead(style, s_strokeWidth, out float strokeWidth) ? strokeWidth : 0f;
            _halfLength = UssLength.TryRead(style, s_halfLength, out float halfLength) ? halfLength : 0f;
            _dash = UssLength.TryRead(style, s_dash, out float dash) ? dash : 0f;
            _dashGap = UssLength.TryRead(style, s_dashGap, out float dashGap) ? dashGap : 0f;
            _arrowFrom = UssLength.TryRead(style, s_arrowFrom, out float arrowFrom) ? arrowFrom : 0f;
            _arrowTip = UssLength.TryRead(style, s_arrowTip, out float arrowTip) ? arrowTip : 0f;
            _headLength = UssLength.TryRead(style, s_headLength, out float headLength) ? headLength : 0f;
            _headHalfHeight = UssLength.TryRead(style, s_headHalfHeight, out float headHalfHeight) ? headHalfHeight : 0f;
            MarkDirtyRepaint();
        }
    }
}
