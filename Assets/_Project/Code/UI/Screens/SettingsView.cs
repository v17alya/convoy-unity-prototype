using System;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.UI.Controls;
using UnityEngine;
using UnityEngine.UIElements;

namespace ConvoyPrototype.UI.Screens
{
    // The settings layer: a veil over the whole screen, HUD included, and the panel with a slider row per tuned value,
    // the control mode toggle, a reset link and the close and apply buttons. The HUD's gear that opens it is queried
    // here too. The view reports clicks and slider moves and shows the values it is given; it changes nothing itself.
    public sealed class SettingsView
    {
        public const string LayerName = "settings";
        public const string GearName = "hud-gear";
        public const string CloseName = "settings-close";
        public const string CancelName = "settings-cancel";
        public const string OkName = "settings-ok";
        public const string ResetName = "settings-reset";
        public const string PointName = "settings-mode-point";
        public const string DialName = "settings-mode-dial";
        public const string ControlsName = "settings-controls";
        public const string RobotsName = "settings-robots";
        public const string ExplosivesName = "settings-explosives";
        public const string ChainSpeedName = "settings-chain-speed";
        public const string RobotHpName = "settings-robot-hp";
        public const string BlastDamageName = "settings-blast-damage";
        public const string BlastReachName = "settings-blast-reach";
        public const string FireRateName = "settings-fire-rate";
        public const string DialClass = "settings__controls--dial";

        private const string ValueSuffix = "-value";

        private readonly VisualElement _controls;
        private readonly TuningSlider _robots;
        private readonly TuningSlider _explosives;
        private readonly TuningSlider _chainSpeed;
        private readonly TuningSlider _robotHp;
        private readonly TuningSlider _blastDamage;
        private readonly TuningSlider _blastReach;
        private readonly TuningSlider _fireRate;
        private readonly Label _robotsValue;
        private readonly Label _explosivesValue;
        private readonly Label _chainSpeedValue;
        private readonly Label _robotHpValue;
        private readonly Label _blastDamageValue;
        private readonly Label _blastReachValue;
        private readonly Label _fireRateValue;

        public SettingsView(VisualElement root)
        {
            VisualElement layer = root.Q(LayerName);
            _controls = layer.Q(ControlsName);
            OnClick(root.Q(GearName), () => GearClicked?.Invoke());
            OnClick(layer.Q(CloseName), () => CloseClicked?.Invoke());
            OnClick(layer.Q(CancelName), () => CloseClicked?.Invoke());
            OnClick(layer.Q(OkName), () => OkClicked?.Invoke());
            OnClick(layer.Q(ResetName), () => ResetClicked?.Invoke());
            OnClick(layer.Q(PointName), () => ModeClicked?.Invoke(ControlMode.Point));
            OnClick(layer.Q(DialName), () => ModeClicked?.Invoke(ControlMode.Dial));

            _robots = Slider(layer, RobotsName, out _robotsValue);
            _explosives = Slider(layer, ExplosivesName, out _explosivesValue);
            _chainSpeed = Slider(layer, ChainSpeedName, out _chainSpeedValue);
            _robotHp = Slider(layer, RobotHpName, out _robotHpValue);
            _blastDamage = Slider(layer, BlastDamageName, out _blastDamageValue);
            _blastReach = Slider(layer, BlastReachName, out _blastReachValue);
            _fireRate = Slider(layer, FireRateName, out _fireRateValue);
        }

        public event Action GearClicked;

        // The close cross and the CLOSE button: both drop the edits.
        public event Action CloseClicked;

        public event Action OkClicked;

        public event Action ResetClicked;

        public event Action<ControlMode> ModeClicked;

        // A slider moved to another step; the new values are read with ReadInto.
        public event Action SlidersChanged;

        public void SetRanges(TuningConfig config)
        {
            SetRange(_robots, config.RobotsRow);
            SetRange(_explosives, config.ExplosivesRow);
            SetRange(_chainSpeed, config.ChainSpeedRow);
            SetRange(_robotHp, config.RobotHpRow);
            SetRange(_blastDamage, config.BlastDamageRow);
            SetRange(_blastReach, config.BlastReachRow);
            SetRange(_fireRate, config.FireRateRow);
        }

        public void Show(TuningValues values)
        {
            _robots.SetValuesWithoutNotify(values.RobotsMin, values.RobotsMax);
            _explosives.SetValuesWithoutNotify(0f, values.Explosives);
            _chainSpeed.SetValuesWithoutNotify(0f, values.ChainSpeed);
            _robotHp.SetValuesWithoutNotify(0f, values.RobotHp);
            _blastDamage.SetValuesWithoutNotify(0f, values.BlastDamage);
            _blastReach.SetValuesWithoutNotify(0f, values.BlastReach);
            _fireRate.SetValuesWithoutNotify(0f, values.FireRate);

            _robotsValue.text = SettingsText.Range(values.RobotsMin, values.RobotsMax);
            _explosivesValue.text = SettingsText.Count(values.Explosives);
            _chainSpeedValue.text = SettingsText.Multiplier(values.ChainSpeed);
            _robotHpValue.text = SettingsText.Multiplier(values.RobotHp);
            _blastDamageValue.text = SettingsText.Count(values.BlastDamage);
            _blastReachValue.text = SettingsText.Reach(values.BlastReach);
            _fireRateValue.text = SettingsText.Rate(values.FireRate);

            _controls.EnableInClassList(DialClass, values.Mode == ControlMode.Dial);
        }

        public void ReadInto(TuningValues values)
        {
            values.RobotsMin = Mathf.RoundToInt(_robots.Low);
            values.RobotsMax = Mathf.RoundToInt(_robots.High);
            values.Explosives = Mathf.RoundToInt(_explosives.High);
            values.ChainSpeed = _chainSpeed.High;
            values.RobotHp = _robotHp.High;
            values.BlastDamage = Mathf.RoundToInt(_blastDamage.High);
            values.BlastReach = Mathf.RoundToInt(_blastReach.High);
            values.FireRate = _fireRate.High;
        }

        public void CancelDrags()
        {
            _robots.CancelDrag();
            _explosives.CancelDrag();
            _chainSpeed.CancelDrag();
            _robotHp.CancelDrag();
            _blastDamage.CancelDrag();
            _blastReach.CancelDrag();
            _fireRate.CancelDrag();
        }

        private static void OnClick(VisualElement element, Action clicked)
        {
            element.RegisterCallback<ClickEvent>(_ => clicked());
        }

        private static void SetRange(TuningSlider slider, TuningConfig.Row row)
        {
            slider.SetRange(row.Min, row.Max, row.Step);
        }

        private TuningSlider Slider(VisualElement layer, string name, out Label value)
        {
            TuningSlider slider = layer.Q<TuningSlider>(name);
            slider.Changed += () => SlidersChanged?.Invoke();
            value = layer.Q<Label>(name + ValueSuffix);
            return slider;
        }
    }
}
