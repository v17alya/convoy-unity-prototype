using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // The end screen's two layers: the veil over the whole screen, under the HUD, and the column inside the safe area
    // with the title, the stats card and the button. A win or a loss is a modifier on both, which picks the accent
    // colour, the veil's tint and the title's size; the texts of each are set here. The button is only a picture: a
    // tap anywhere restarts, so nothing on these layers takes a press.
    public sealed class EndScreenView
    {
        public const string VeilLayerName = "end-veil";
        public const string LayerName = "end";
        public const string TitleName = "end-title";
        public const string SubtitleName = "end-subtitle";
        public const string TimeName = "end-time";
        public const string AccuracyName = "end-accuracy";
        public const string DestroyedName = "end-destroyed";
        public const string ByExplosionName = "end-by-explosion";
        public const string ButtonTextName = "end-button-text";
        public const string WinClass = "end-screen--win";
        public const string LossClass = "end-screen--loss";
        public const string VeilLossClass = "end-veil--loss";

        private const string WinTitle = "CONVOY STOPPED";
        private const string WinSubtitle = "ALL MODULES DESTROYED";
        private const string WinButton = "PLAY AGAIN";
        private const string LossTitle = "REACTOR DESTROYED";
        private const string LossSubtitle = "A MODULE REACHED THE REACTOR";
        private const string LossButton = "TRY AGAIN";

        private readonly VisualElement _veil;
        private readonly VisualElement _layer;
        private readonly Label _title;
        private readonly Label _subtitle;
        private readonly Label _time;
        private readonly Label _accuracy;
        private readonly Label _destroyed;
        private readonly Label _byExplosion;
        private readonly Label _buttonText;

        public EndScreenView(VisualElement root)
        {
            _veil = root.Q(VeilLayerName);
            _layer = root.Q(LayerName);
            _title = _layer.Q<Label>(TitleName);
            _subtitle = _layer.Q<Label>(SubtitleName);
            _time = _layer.Q<Label>(TimeName);
            _accuracy = _layer.Q<Label>(AccuracyName);
            _destroyed = _layer.Q<Label>(DestroyedName);
            _byExplosion = _layer.Q<Label>(ByExplosionName);
            _buttonText = _layer.Q<Label>(ButtonTextName);
        }

        public void Show(EndKind kind, EndStats stats)
        {
            bool isWin = kind == EndKind.Win;
            _layer.EnableInClassList(WinClass, isWin);
            _layer.EnableInClassList(LossClass, !isWin);
            _veil.EnableInClassList(VeilLossClass, !isWin);

            _title.text = isWin ? WinTitle : LossTitle;
            _subtitle.text = isWin ? WinSubtitle : LossSubtitle;
            _buttonText.text = isWin ? WinButton : LossButton;

            _time.text = EndStatsText.Time(stats.Seconds);
            _accuracy.text = EndStatsText.Accuracy(stats.Hits, stats.Fired);
            _destroyed.text = EndStatsText.Destroyed(stats.Destroyed, stats.Total);
            _byExplosion.text = EndStatsText.Count(stats.DestroyedByExplosion);
        }
    }
}
