using System;
using System.Collections.Generic;
using System.Globalization;
using ConvoyPrototype.Game.Controls;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // Shows and hides the screen layers of the game's document by name. A layer fades in and out (the timing is in
    // the style sheet) and leaves the layout once faded out. The layers sit inside the safe area, except full-bleed
    // ones such as a veil, which are found the same way outside it. Every layer lets touches through to the game's
    // input, except on its buttons: a press there is not a tap on the game. A modal layer takes every press while it
    // is in the layout, its fade-out included, so the game gets none.
    public sealed class ScreenRouter : ILateTickable, IPressFilter
    {
        public const string HudLayer = "hud";

        private const string LayerClass = "screen";
        private const string HiddenClass = "screen--hidden";
        private const string ModalClass = "screen--modal";
        private const string ButtonClass = "screen__button";
        private const string PressedClass = "screen__button--pressed";
        private const string SafeAreaClass = "safe-area";

        // Presses this close to a button, in UI units, count as presses on it. A variable of the theme's :root, so it
        // reads as a string such as "24px".
        private static readonly CustomStyleProperty<string> s_pressMargin = new CustomStyleProperty<string>("--press-margin");

        private readonly UIDocument _document;
        private readonly Dictionary<string, VisualElement> _layers = new Dictionary<string, VisualElement>();
        private readonly HashSet<VisualElement> _shownLayers = new HashSet<VisualElement>();
        private readonly List<VisualElement> _modalLayers = new List<VisualElement>();
        private readonly List<VisualElement> _buttons = new List<VisualElement>();
        private readonly List<VisualElement> _safeAreas = new List<VisualElement>();
        private VisualElement _root;
        private float _buttonMargin;

        public ScreenRouter(UIDocument document, PressFilters pressFilters)
        {
            _document = document;
            pressFilters.Add(this);
        }

        public void LateTick(float deltaTime)
        {
            // The document builds its tree when it is enabled, which may come after the container builds this.
            if (_root != null || _document.rootVisualElement == null)
            {
                return;
            }

            _root = _document.rootVisualElement;
            _root.Query(className: LayerClass).ForEach(layer =>
            {
                // Every layer starts out of the layout; the ones the game shows then fade in.
                layer.style.display = DisplayStyle.None;
                layer.AddToClassList(HiddenClass);
                layer.RegisterCallback<TransitionEndEvent>(OnLayerFaded);
                _layers[layer.name] = layer;
                if (layer.ClassListContains(ModalClass))
                {
                    _modalLayers.Add(layer);
                }
            });
            _root.Query(className: ButtonClass).ToList(_buttons);
            foreach (VisualElement button in _buttons)
            {
                button.RegisterCallback<PointerDownEvent>(OnButtonPressed);
                button.RegisterCallback<PointerUpEvent>(OnButtonReleased);
                button.RegisterCallback<PointerCancelEvent>(OnButtonCancelled);
                button.RegisterCallback<PointerLeaveEvent>(OnButtonLeft);
            }

            // A layer over the HUD, such as a modal one with its veil, has a safe area of its own.
            _root.Query(className: SafeAreaClass).ToList(_safeAreas);

            // The root's geometry refits the areas. Setting an area's insets changes only the area, which doesn't
            // fire the root's event, so this doesn't loop.
            _root.RegisterCallback<GeometryChangedEvent>(_ => FitSafeAreas());

            // A first layout before this tick fired no event here, and a fixed screen fires no other.
            if (!float.IsNaN(_root.layout.width))
            {
                FitSafeAreas();
            }

            // The theme's :root rules match the panel's own root, above the document.
            VisualElement themeRoot = _root.panel.visualTree;
            themeRoot.RegisterCallback<CustomStyleResolvedEvent>(_ => ReadPressMargin(themeRoot));
            ReadPressMargin(themeRoot);
            SetShown(HudLayer, true);
        }

        public void SetShown(string layerName, bool isShown)
        {
            if (!_layers.TryGetValue(layerName, out VisualElement layer))
            {
                return;
            }

            if (isShown)
            {
                if (_shownLayers.Add(layer))
                {
                    // The layer enters the layout transparent, and the fade starts on the next frame unless the
                    // layer is hidden again before it.
                    layer.style.display = DisplayStyle.Flex;
                    layer.AddToClassList(HiddenClass);
                    layer.schedule.Execute(() =>
                    {
                        if (_shownLayers.Contains(layer))
                        {
                            layer.RemoveFromClassList(HiddenClass);
                        }
                    });
                }
            }
            else if (_shownLayers.Remove(layer))
            {
                bool isTransparent = layer.ClassListContains(HiddenClass) || layer.resolvedStyle.opacity <= 0f;
                layer.AddToClassList(HiddenClass);

                // No fade, no TransitionEndEvent: a layer with nothing to fade leaves the layout at once.
                if (isTransparent || !HasFade(layer))
                {
                    layer.style.display = DisplayStyle.None;
                }
            }
        }

        public bool Ignores(Vector2 screenPosition)
        {
            // A fading-out layer still looks like it takes the press; it leaves the layout once faded.
            foreach (VisualElement layer in _modalLayers)
            {
                if (layer.style.display != DisplayStyle.None)
                {
                    return true;
                }
            }

            foreach (VisualElement button in _buttons)
            {
                if (IsOnScreen(button) && Hits(button, screenPosition))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsOnScreen(VisualElement element)
        {
            if (element.panel == null)
            {
                return false;
            }

            for (VisualElement current = element; current != null; current = current.parent)
            {
                if (current.resolvedStyle.display == DisplayStyle.None || current.ClassListContains(HiddenClass))
                {
                    return false;
                }
            }

            return true;
        }

        // A plain element has no :active state, so a button's press is a class the style sheet scales by.
        private static void OnButtonPressed(PointerDownEvent pressed)
        {
            (pressed.currentTarget as VisualElement)?.AddToClassList(PressedClass);
        }

        private static void OnButtonReleased(PointerUpEvent released)
        {
            (released.currentTarget as VisualElement)?.RemoveFromClassList(PressedClass);
        }

        private static void OnButtonCancelled(PointerCancelEvent cancelled)
        {
            (cancelled.currentTarget as VisualElement)?.RemoveFromClassList(PressedClass);
        }

        private static void OnButtonLeft(PointerLeaveEvent left)
        {
            (left.currentTarget as VisualElement)?.RemoveFromClassList(PressedClass);
        }

        private static bool HasFade(VisualElement layer)
        {
            foreach (TimeValue duration in layer.resolvedStyle.transitionDuration)
            {
                if (duration.value > 0f)
                {
                    return true;
                }
            }

            return false;
        }

        // Notches and home indicators cut into the screen edges: the area's box shrinks to the safe rect, and the
        // layers, absolute inside it, follow. The safe rect's corners (bottom-left origin) go to panel space and
        // become insets from the root's edges.
        private static void FitSafeArea(VisualElement root, VisualElement area)
        {
            Rect safe = Screen.safeArea;
            IPanel panel = area.panel;
            Vector2 topLeft = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(safe.xMin, Screen.height - safe.yMax));
            Vector2 bottomRight = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(safe.xMax, Screen.height - safe.yMin));
            var insets = SafeInsets.Of(topLeft, bottomRight, root.worldBound);
            area.style.left = insets.Left;
            area.style.top = insets.Top;
            area.style.right = insets.Right;
            area.style.bottom = insets.Bottom;
        }

        private void FitSafeAreas()
        {
            foreach (VisualElement area in _safeAreas)
            {
                FitSafeArea(_root, area);
            }
        }

        private bool Hits(VisualElement element, Vector2 screenPosition)
        {
            Vector2 point = RuntimePanelUtils.ScreenToPanel(element.panel, new Vector2(screenPosition.x, Screen.height - screenPosition.y));
            Rect area = element.worldBound;
            float margin = _buttonMargin;
            return Rect.MinMaxRect(area.xMin - margin, area.yMin - margin, area.xMax + margin, area.yMax + margin).Contains(point);
        }

        private void ReadPressMargin(VisualElement themeRoot)
        {
            if (themeRoot.customStyle.TryGetValue(s_pressMargin, out string value)
                && float.TryParse(value.Replace("px", string.Empty, StringComparison.Ordinal), NumberStyles.Float, CultureInfo.InvariantCulture, out float margin))
            {
                _buttonMargin = margin;
            }
        }

        // A faded-out layer leaves the layout.
        private void OnLayerFaded(TransitionEndEvent faded)
        {
            if (faded.target is VisualElement layer && !_shownLayers.Contains(layer) && layer.ClassListContains(HiddenClass))
            {
                layer.style.display = DisplayStyle.None;
            }
        }
    }
}
