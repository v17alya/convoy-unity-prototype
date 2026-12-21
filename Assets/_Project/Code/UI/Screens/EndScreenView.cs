using PrimeTween;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // The end screen's two layers: the veil over the whole screen, under the HUD, and the column inside the safe area
    // with the title, the stats card and the button. A win or a loss is a modifier on both, which picks the accent
    // colour, the veil's tint and the title's size; the texts of each are set here. The parts come in one after the
    // other once the layer has faded in: a class added a frame after the show starts their transitions, and the numbers
    // count up when the card has landed. The button is only a picture: a tap anywhere restarts, so nothing on these
    // layers takes a press; the button only looks pressed when the restart came.
    public sealed class EndScreenView
    {
        public const string VeilLayerName = "end-veil";
        public const string LayerName = "end";
        public const string TitleName = "end-title";
        public const string TitleGlowName = "end-title-glow";
        public const string SubtitleName = "end-subtitle";
        public const string TimeName = "end-time";
        public const string AccuracyName = "end-accuracy";
        public const string DestroyedName = "end-destroyed";
        public const string ByExplosionName = "end-by-explosion";
        public const string ButtonBlockName = "end-button-block";
        public const string ButtonTextName = "end-button-text";
        public const string WinClass = "end-screen--win";
        public const string LossClass = "end-screen--loss";
        public const string VeilLossClass = "end-veil--loss";
        public const string InClass = "end-screen--in";
        public const string PressedClass = "end-screen__button-block--pressed";

        private const string WinTitle = "CONVOY STOPPED";
        private const string WinSubtitle = "ALL MODULES DESTROYED";
        private const string WinButton = "PLAY AGAIN";
        private const string LossTitle = "REACTOR DESTROYED";
        private const string LossSubtitle = "A MODULE REACHED THE REACTOR";
        private const string LossButton = "TRY AGAIN";

        private readonly ScreensConfig _config;
        private readonly VisualElement _veil;
        private readonly VisualElement _layer;
        private readonly Label _title;
        private readonly Label _titleGlow;
        private readonly Label _subtitle;
        private readonly Label _time;
        private readonly Label _accuracy;
        private readonly Label _destroyed;
        private readonly Label _byExplosion;
        private readonly VisualElement _buttonBlock;
        private readonly Label _buttonText;
        private EndStats _stats;
        private Tween _count;
        private bool _isShown;

        public EndScreenView(VisualElement root, ScreensConfig config)
        {
            _config = config;
            _veil = root.Q(VeilLayerName);
            _layer = root.Q(LayerName);
            _title = _layer.Q<Label>(TitleName);
            _titleGlow = _layer.Q<Label>(TitleGlowName);
            _subtitle = _layer.Q<Label>(SubtitleName);
            _time = _layer.Q<Label>(TimeName);
            _accuracy = _layer.Q<Label>(AccuracyName);
            _destroyed = _layer.Q<Label>(DestroyedName);
            _byExplosion = _layer.Q<Label>(ByExplosionName);
            _buttonBlock = _layer.Q(ButtonBlockName);
            _buttonText = _layer.Q<Label>(ButtonTextName);
            _layer.RegisterCallback<TransitionEndEvent>(OnLayerTransitionEnd);
        }

        public void Show(EndKind kind, EndStats stats)
        {
            bool isWin = kind == EndKind.Win;
            _layer.EnableInClassList(WinClass, isWin);
            _layer.EnableInClassList(LossClass, !isWin);
            _veil.EnableInClassList(VeilLossClass, !isWin);

            string title = isWin ? WinTitle : LossTitle;
            _title.text = title;
            _titleGlow.text = title;
            _subtitle.text = isWin ? WinSubtitle : LossSubtitle;
            _buttonText.text = isWin ? WinButton : LossButton;

            // The parts go back to where they come in from, then the class a frame later moves them to their places:
            // an entrance of a layer still fading out from the last run starts over too.
            _isShown = true;
            _layer.RemoveFromClassList(InClass);
            _buttonBlock.RemoveFromClassList(PressedClass);
            _layer.schedule.Execute(EnterIfShown).StartingIn(1);

            _stats = stats;
            StartCount();
        }

        // The layer fades out with its parts as they are: no walk back. Pressed is the restart's own press.
        public void Hide(bool isPressed)
        {
            _isShown = false;
            _count.Stop();
            _buttonBlock.EnableInClassList(PressedClass, isPressed);
        }

        // Once the layer has faded out the parts go back to where they come in from, while the layer is still in the
        // layout to have it seen: after the router has taken the layer out, no style pass sees the change. The parts'
        // own transitions end here too, so only the layer's opacity counts.
        private void OnLayerTransitionEnd(TransitionEndEvent ended)
        {
            if (!_isShown && ended.target == _layer && ended.stylePropertyNames.Contains("opacity"))
            {
                _layer.RemoveFromClassList(InClass);
            }
        }

        private void EnterIfShown()
        {
            if (_isShown)
            {
                _layer.AddToClassList(InClass);
            }
        }

        // The numbers sit at 0 until the card has landed, then count up on real time; with no count-up they read their
        // final values at once.
        private void StartCount()
        {
            _count.Stop();
            float duration = _config.StatsCountUp;
            if (duration <= 0f)
            {
                ShowStats(1f);
                return;
            }

            ShowStats(0f);
            _count = Tween.Custom(this, 0f, 1f, duration, static (view, progress) => view.ShowStats(progress), Ease.OutCubic, startDelay: _config.StatsCountDelay, useUnscaledTime: true);
        }

        private void ShowStats(float progress)
        {
            _time.text = EndStatsText.Time(_stats.Seconds, progress);
            _accuracy.text = EndStatsText.Accuracy(_stats.Hits, _stats.Fired, progress);
            _destroyed.text = EndStatsText.Destroyed(_stats.Destroyed, _stats.Total, progress);
            _byExplosion.text = EndStatsText.Count(_stats.DestroyedByExplosion, progress);
        }
    }
}
