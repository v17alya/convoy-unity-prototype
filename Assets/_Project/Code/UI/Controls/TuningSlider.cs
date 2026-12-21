using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Controls
{
    // A slider drawn as a rounded track across the element's middle, a fill and a round knob, or two knobs for a
    // range. The whole element takes the press, so its height is the touch area however thin the track: a press jumps
    // the nearer knob there and a drag moves it, in the slider's steps. Colours and sizes are custom properties the
    // style sheet sets.
    [UxmlElement]
    public partial class TuningSlider : VisualElement
    {
        private const string BaseClass = "tuning-slider";
        private const int NoPointer = -1;

        // Values rounded to this many decimals, so steps of 0.1 add up to 1.0, not 0.9999.
        private const int Decimals = 4;

        private static readonly CustomStyleProperty<Color> s_trackColor = new CustomStyleProperty<Color>("--tuning-slider-track-color");
        private static readonly CustomStyleProperty<Color> s_fillColor = new CustomStyleProperty<Color>("--tuning-slider-fill-color");
        private static readonly CustomStyleProperty<Color> s_knobColor = new CustomStyleProperty<Color>("--tuning-slider-knob-color");
        private static readonly CustomStyleProperty<Color> s_knobBorderColor = new CustomStyleProperty<Color>("--tuning-slider-knob-border-color");
        private static readonly CustomStyleProperty<string> s_trackWidth = new CustomStyleProperty<string>("--tuning-slider-track-width");
        private static readonly CustomStyleProperty<string> s_knobSize = new CustomStyleProperty<string>("--tuning-slider-knob-size");
        private static readonly CustomStyleProperty<string> s_knobBorderWidth = new CustomStyleProperty<string>("--tuning-slider-knob-border-width");

        private Color _trackColor = Color.clear;
        private Color _fillColor = Color.clear;
        private Color _knobColor = Color.clear;
        private Color _knobBorderColor = Color.clear;
        private float _trackWidth;
        private float _knobSize;
        private float _knobBorderWidth;

        private float _min;
        private float _max = 1f;
        private float _step;
        private int _pointerId = NoPointer;
        private bool _isDraggingLow;

        public TuningSlider()
        {
            AddToClassList(BaseClass);
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
            RegisterCallback<PointerDownEvent>(OnPointerDown);
            RegisterCallback<PointerMoveEvent>(OnPointerMove);
            RegisterCallback<PointerUpEvent>(OnPointerUp);
            RegisterCallback<PointerCaptureOutEvent>(_ => _pointerId = NoPointer);
        }

        // Raised when the player moves a knob to another step.
        public event Action Changed;

        // Two knobs: the low and the high end of a range. One knob moves the high value from the minimum.
        [UxmlAttribute]
        public bool IsRange { get; set; }

        public float Low { get; private set; }

        public float High { get; private set; }

        public void SetRange(float min, float max, float step)
        {
            _min = min;
            _max = Mathf.Max(max, min);
            _step = Mathf.Max(0f, step);
            SetValuesWithoutNotify(Low, High);
        }

        public void SetValuesWithoutNotify(float low, float high)
        {
            High = Snap(high);
            Low = IsRange ? Mathf.Min(Snap(low), High) : _min;
            MarkDirtyRepaint();
        }

        // A drag still held when the slider's screen closes (another finger closed it) moves the knob no more, and the
        // next press starts afresh.
        public void CancelDrag()
        {
            if (_pointerId != NoPointer && this.HasPointerCapture(_pointerId))
            {
                this.ReleasePointer(_pointerId);
            }

            _pointerId = NoPointer;
        }

        private static void StrokeLine(Painter2D painter, Vector2 from, Vector2 to)
        {
            painter.BeginPath();
            painter.MoveTo(from);
            painter.LineTo(to);
            painter.Stroke();
        }

        private float Snap(float value)
        {
            float clamped = Mathf.Clamp(value, _min, _max);
            if (_step > 0f)
            {
                clamped = Mathf.Min(_max, _min + (Mathf.Round((clamped - _min) / _step) * _step));
            }

            return (float)Math.Round(clamped, Decimals);
        }

        private float Fraction(float value)
        {
            return _max > _min ? (value - _min) / (_max - _min) : 0f;
        }

        private float ValueAt(float x)
        {
            Rect box = contentRect;
            return Mathf.Lerp(_min, _max, Mathf.InverseLerp(box.xMin, box.xMax, x));
        }

        private float XOf(float value)
        {
            Rect box = contentRect;
            return Mathf.Lerp(box.xMin, box.xMax, Fraction(value));
        }

        private void OnPointerDown(PointerDownEvent pressed)
        {
            if (_pointerId != NoPointer)
            {
                return;
            }

            _pointerId = pressed.pointerId;
            this.CapturePointer(_pointerId);
            float value = ValueAt(this.WorldToLocal(pressed.position).x);

            // The nearer knob moves; between two knobs on one step, the one on the press's side.
            float toLow = Mathf.Abs(value - Low);
            float toHigh = Mathf.Abs(value - High);
            _isDraggingLow = IsRange && (toLow < toHigh || (Mathf.Approximately(toLow, toHigh) && value < Low));
            MoveTo(value);
            pressed.StopPropagation();
        }

        private void OnPointerMove(PointerMoveEvent moved)
        {
            if (moved.pointerId == _pointerId && this.HasPointerCapture(_pointerId))
            {
                MoveTo(ValueAt(this.WorldToLocal(moved.position).x));
            }
        }

        private void OnPointerUp(PointerUpEvent released)
        {
            if (released.pointerId == _pointerId)
            {
                this.ReleasePointer(_pointerId);
                _pointerId = NoPointer;
            }
        }

        private void MoveTo(float value)
        {
            float snapped = Snap(value);
            if (_isDraggingLow)
            {
                snapped = Mathf.Min(snapped, High);
                if (Mathf.Approximately(snapped, Low))
                {
                    return;
                }

                Low = snapped;
            }
            else
            {
                snapped = IsRange ? Mathf.Max(snapped, Low) : snapped;
                if (Mathf.Approximately(snapped, High))
                {
                    return;
                }

                High = snapped;
            }

            MarkDirtyRepaint();
            Changed?.Invoke();
        }

        // The track's round caps end at the element's edges; a knob's centre lies on the edge at either end.
        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            Rect box = contentRect;
            if (box.width <= 0f || _trackWidth <= 0f)
            {
                return;
            }

            float y = box.center.y;
            float cap = _trackWidth * 0.5f;
            Painter2D painter = context.painter2D;
            painter.lineWidth = _trackWidth;
            painter.lineCap = LineCap.Round;

            painter.strokeColor = _trackColor;
            StrokeLine(painter, new Vector2(box.xMin + cap, y), new Vector2(box.xMax - cap, y));

            float fillFrom = IsRange ? XOf(Low) : box.xMin + cap;
            float fillTo = Mathf.Max(fillFrom, XOf(High));
            painter.strokeColor = _fillColor;
            StrokeLine(painter, new Vector2(fillFrom, y), new Vector2(fillTo, y));

            if (IsRange)
            {
                DrawKnob(painter, new Vector2(XOf(Low), y));
            }

            DrawKnob(painter, new Vector2(XOf(High), y));
        }

        // The knob's size is the diameter of its border's middle line.
        private void DrawKnob(Painter2D painter, Vector2 centre)
        {
            if (_knobSize <= 0f)
            {
                return;
            }

            painter.fillColor = _knobColor;
            painter.strokeColor = _knobBorderColor;
            painter.lineWidth = _knobBorderWidth;
            painter.BeginPath();
            painter.Arc(centre, _knobSize * 0.5f, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.ClosePath();
            painter.Fill();
            if (_knobBorderWidth > 0f)
            {
                painter.Stroke();
            }
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent resolved)
        {
            ICustomStyle style = resolved.customStyle;
            _trackColor = style.TryGetValue(s_trackColor, out Color trackColor) ? trackColor : Color.clear;
            _fillColor = style.TryGetValue(s_fillColor, out Color fillColor) ? fillColor : Color.clear;
            _knobColor = style.TryGetValue(s_knobColor, out Color knobColor) ? knobColor : Color.clear;
            _knobBorderColor = style.TryGetValue(s_knobBorderColor, out Color knobBorderColor) ? knobBorderColor : Color.clear;
            _trackWidth = UssLength.TryRead(style, s_trackWidth, out float trackWidth) ? trackWidth : 0f;
            _knobSize = UssLength.TryRead(style, s_knobSize, out float knobSize) ? knobSize : 0f;
            _knobBorderWidth = UssLength.TryRead(style, s_knobBorderWidth, out float knobBorderWidth) ? knobBorderWidth : 0f;
            MarkDirtyRepaint();
        }
    }
}
