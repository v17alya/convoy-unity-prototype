using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Controls
{
    // One module of the convoy: a filled rounded square with an outline while it lives, a dashed outline once it is
    // destroyed. The outline is centred on the element's edge, as an SVG stroke is. Colours, stroke width, corner
    // radius and the dash pattern are custom properties the style sheet sets per state.
    [UxmlElement]
    public partial class ModuleIcon : VisualElement
    {
        private const string BaseClass = "module-icon";
        private const string RobotClass = "module-icon--robot";
        private const string ExplosiveClass = "module-icon--explosive";
        private const string DestroyedClass = "module-icon--destroyed";
        private const string PopClass = "module-icon--pop";

        // Painter2D has no dashes: each dash is a polyline along the outline, with a point every this many units.
        private const float DashPointSpacing = 2f;

        private const float QuarterTurn = 90f;

        private static readonly CustomStyleProperty<Color> s_fill = new CustomStyleProperty<Color>("--module-icon-fill");
        private static readonly CustomStyleProperty<Color> s_stroke = new CustomStyleProperty<Color>("--module-icon-stroke");
        private static readonly CustomStyleProperty<string> s_strokeWidth = new CustomStyleProperty<string>("--module-icon-stroke-width");
        private static readonly CustomStyleProperty<string> s_radius = new CustomStyleProperty<string>("--module-icon-radius");
        private static readonly CustomStyleProperty<string> s_dash = new CustomStyleProperty<string>("--module-icon-dash");
        private static readonly CustomStyleProperty<string> s_dashGap = new CustomStyleProperty<string>("--module-icon-dash-gap");

        private Color _fill = Color.clear;
        private Color _stroke = Color.clear;
        private float _strokeWidth;
        private float _radius;
        private float _dash;
        private float _dashGap;
        private bool _isDestroyed;

        public ModuleIcon()
        {
            AddToClassList(BaseClass);
            AddToClassList(RobotClass);
            pickingMode = PickingMode.Ignore;
            usageHints = UsageHints.DynamicTransform;
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
        }

        // True when the module has just been destroyed: it was alive when last shown. A new chain shown on the same icon
        // (a restart) is no such change.
        public bool Show(bool isExplosive, bool isDestroyed)
        {
            EnableInClassList(RobotClass, !isExplosive);
            EnableInClassList(ExplosiveClass, isExplosive);
            EnableInClassList(DestroyedClass, isDestroyed);
            if (_isDestroyed == isDestroyed)
            {
                return false;
            }

            _isDestroyed = isDestroyed;
            MarkDirtyRepaint();
            return isDestroyed;
        }

        // Pops the icon to its larger scale at once; EndPop lets the style sheet's transition bring it back.
        public void Pop()
        {
            AddToClassList(PopClass);
        }

        public void EndPop()
        {
            RemoveFromClassList(PopClass);
        }

        private static Vector2 OnArc(float centreX, float centreY, float radius, float startDegrees, float fraction)
        {
            float angle = (startDegrees + (QuarterTurn * fraction)) * Mathf.Deg2Rad;
            return new Vector2(centreX + (radius * Mathf.Cos(angle)), centreY + (radius * Mathf.Sin(angle)));
        }

        // The point at a distance along the outline, clockwise from where the top edge's straight part starts.
        private static Vector2 PointAt(Rect box, float radius, float distance)
        {
            float lineX = box.width - (2f * radius);
            float lineY = box.height - (2f * radius);
            float arc = 0.5f * Mathf.PI * radius;
            float d = distance;

            if (d <= lineX)
            {
                return new Vector2(box.xMin + radius + d, box.yMin);
            }

            d -= lineX;
            if (d <= arc)
            {
                return OnArc(box.xMax - radius, box.yMin + radius, radius, -QuarterTurn, Fraction(d, arc));
            }

            d -= arc;
            if (d <= lineY)
            {
                return new Vector2(box.xMax, box.yMin + radius + d);
            }

            d -= lineY;
            if (d <= arc)
            {
                return OnArc(box.xMax - radius, box.yMax - radius, radius, 0f, Fraction(d, arc));
            }

            d -= arc;
            if (d <= lineX)
            {
                return new Vector2(box.xMax - radius - d, box.yMax);
            }

            d -= lineX;
            if (d <= arc)
            {
                return OnArc(box.xMin + radius, box.yMax - radius, radius, QuarterTurn, Fraction(d, arc));
            }

            d -= arc;
            if (d <= lineY)
            {
                return new Vector2(box.xMin, box.yMax - radius - d);
            }

            d -= lineY;
            return OnArc(box.xMin + radius, box.yMin + radius, radius, 2f * QuarterTurn, Fraction(d, arc));
        }

        private static float Fraction(float part, float whole)
        {
            return whole > 0f ? Mathf.Clamp01(part / whole) : 0f;
        }

        private static void TraceRoundedRect(Painter2D painter, Rect box, float radius)
        {
            painter.BeginPath();
            painter.MoveTo(new Vector2(box.xMin + radius, box.yMin));
            painter.ArcTo(new Vector2(box.xMax, box.yMin), new Vector2(box.xMax, box.yMax), radius);
            painter.ArcTo(new Vector2(box.xMax, box.yMax), new Vector2(box.xMin, box.yMax), radius);
            painter.ArcTo(new Vector2(box.xMin, box.yMax), new Vector2(box.xMin, box.yMin), radius);
            painter.ArcTo(new Vector2(box.xMin, box.yMin), new Vector2(box.xMax, box.yMin), radius);
            painter.ClosePath();
        }

        private void TraceDashes(Painter2D painter, Rect box, float radius)
        {
            // A whole number of periods fits the outline, so the last gap closes it before the first dash; the dash
            // keeps its share of the stretched or squeezed period.
            float perimeter = (2f * (box.width + box.height - (4f * radius))) + (2f * Mathf.PI * radius);
            float pattern = _dash + _dashGap;
            int periods = Mathf.Max(1, Mathf.RoundToInt(perimeter / pattern));
            float period = perimeter / periods;
            float dash = period * (_dash / pattern);
            painter.BeginPath();
            for (int i = 0; i < periods; i++)
            {
                float start = i * period;
                float end = start + dash;
                painter.MoveTo(PointAt(box, radius, start));
                for (float along = start + DashPointSpacing; along < end; along += DashPointSpacing)
                {
                    painter.LineTo(PointAt(box, radius, along));
                }

                painter.LineTo(PointAt(box, radius, end));
            }
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            Rect box = contentRect;
            if (box.width <= 0f || box.height <= 0f || _strokeWidth <= 0f)
            {
                return;
            }

            float radius = Mathf.Min(_radius, box.width * 0.5f, box.height * 0.5f);
            Painter2D painter = context.painter2D;
            painter.lineWidth = _strokeWidth;
            painter.strokeColor = _stroke;

            if (_isDestroyed)
            {
                if (_dash <= 0f || _dashGap < 0f)
                {
                    return;
                }

                painter.lineCap = LineCap.Butt;
                painter.lineJoin = LineJoin.Round;
                TraceDashes(painter, box, radius);
                painter.Stroke();
                return;
            }

            painter.fillColor = _fill;
            painter.lineJoin = LineJoin.Round;
            TraceRoundedRect(painter, box, radius);
            painter.Fill();
            painter.Stroke();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent resolved)
        {
            ICustomStyle style = resolved.customStyle;
            _fill = style.TryGetValue(s_fill, out Color fill) ? fill : Color.clear;
            _stroke = style.TryGetValue(s_stroke, out Color stroke) ? stroke : Color.clear;
            _strokeWidth = UssLength.TryRead(style, s_strokeWidth, out float strokeWidth) ? strokeWidth : 0f;
            _radius = UssLength.TryRead(style, s_radius, out float radius) ? radius : 0f;
            _dash = UssLength.TryRead(style, s_dash, out float dash) ? dash : 0f;
            _dashGap = UssLength.TryRead(style, s_dashGap, out float dashGap) ? dashGap : 0f;
            MarkDirtyRepaint();
        }
    }
}
