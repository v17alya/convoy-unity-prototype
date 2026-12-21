using ConvoyPrototype.UI.Controls;
using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // The HUD's layer: the modules plate with one icon per module and the remaining/total counter, and the run timer.
    // The icons are the modules element's children; its custom properties and the room left of the counter size
    // them, so the row fits any count the settings allow. The counter's right edge is fixed, and the room is measured
    // at its widest text for the count ("12/12"), so the icons keep their size while modules fall.
    public sealed class HudView
    {
        public const string LayerName = ScreenRouter.HudLayer;
        public const string ModulesName = "hud-modules";
        public const string CounterName = "hud-counter";
        public const string TimerName = "hud-timer";

        // The largest step from one icon to the next, the gap between two, and the gap from the last to the counter.
        private static readonly CustomStyleProperty<string> s_moduleStep = new CustomStyleProperty<string>("--hud-module-step");
        private static readonly CustomStyleProperty<string> s_moduleGap = new CustomStyleProperty<string>("--hud-module-gap");
        private static readonly CustomStyleProperty<string> s_counterGap = new CustomStyleProperty<string>("--hud-module-counter-gap");

        private readonly VisualElement _modules;
        private readonly DigitText _counter;
        private readonly DigitText _timer;
        private float _maxStep;
        private float _gap;
        private float _counterGap;

        // What the icons were last laid out for; the counter's geometry changes with its text far more often.
        private int _laidOutCount = -1;
        private float _laidOutCounterLeft = float.NaN;

        public HudView(VisualElement root)
        {
            VisualElement layer = root.Q(LayerName);
            _modules = layer.Q(ModulesName);
            _counter = layer.Q<DigitText>(CounterName);
            _timer = layer.Q<DigitText>(TimerName);
            _modules.RegisterCallback<CustomStyleResolvedEvent>(OnModulesStyleResolved);

            // The counter measures its digits on its own geometry change, registered before this one. Laying out the
            // icons doesn't move the counter, so this doesn't loop.
            _counter.RegisterCallback<GeometryChangedEvent>(_ => LayOutModules());
            ReadRowGeometry(_modules.customStyle);
        }

        public void SetModuleCount(int count)
        {
            // New icons start unsized, so a count laid out before (N -> 0 -> N) is laid out again.
            if (_modules.childCount != count)
            {
                _laidOutCount = -1;
            }

            while (_modules.childCount < count)
            {
                _modules.Add(new ModuleIcon());
            }

            while (_modules.childCount > count && _modules.childCount > 0)
            {
                _modules.RemoveAt(_modules.childCount - 1);
            }

            LayOutModules();
        }

        public void SetModule(int index, bool isExplosive, bool isDestroyed)
        {
            if (index >= 0 && index < _modules.childCount && _modules[index] is ModuleIcon icon)
            {
                icon.Show(isExplosive, isDestroyed);
            }
        }

        public void SetCounter(int remaining, int total)
        {
            _counter.Text = HudText.Counter(remaining, total);
        }

        public void SetTimer(float seconds)
        {
            _timer.Text = HudText.Timer(seconds);
        }

        private void LayOutModules()
        {
            int count = _modules.childCount;
            float counterWidth = _counter.WidthOf(HudText.Counter(count, count));
            if (count == 0 || _maxStep <= 0f || counterWidth <= 0f)
            {
                return;
            }

            // Both rects are in the plate's space; the counter's right edge stays put whatever its text.
            float counterLeft = _counter.layout.xMax - counterWidth;
            if (count == _laidOutCount && Mathf.Approximately(counterLeft, _laidOutCounterLeft))
            {
                return;
            }

            _laidOutCount = count;
            _laidOutCounterLeft = counterLeft;
            float rowWidth = ModuleRow.Width(counterLeft - _modules.layout.xMin, _counterGap, _gap);
            float step = ModuleRow.Step(count, _maxStep, rowWidth);
            float size = ModuleRow.Size(step, _gap);
            for (int i = 0; i < count; i++)
            {
                IStyle style = _modules[i].style;
                style.width = size;
                style.height = size;
                style.marginRight = i < count - 1 ? step - size : 0f;
            }
        }

        private void ReadRowGeometry(ICustomStyle style)
        {
            _maxStep = UssLength.TryRead(style, s_moduleStep, out float step) ? step : 0f;
            _gap = UssLength.TryRead(style, s_moduleGap, out float gap) ? gap : 0f;
            _counterGap = UssLength.TryRead(style, s_counterGap, out float counterGap) ? counterGap : 0f;
        }

        private void OnModulesStyleResolved(CustomStyleResolvedEvent resolved)
        {
            ReadRowGeometry(resolved.customStyle);
            _laidOutCount = -1;
            LayOutModules();
        }
    }
}
