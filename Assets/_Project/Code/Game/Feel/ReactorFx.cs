using System;
using System.Diagnostics.CodeAnalysis;
using ConvoyPrototype.Game.Audio;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Palette;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Shared.Ticking;
using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // The reactor's tension and the run's end in the world. While the run is on, the reactor pulses in red rings and
    // glows as the convoy closes in, the screen's edges turn red, and within the label time an IMPACT label counts
    // the seconds down while the alarm beeps ever closer; its first beep comes with the label. A win slows game time
    // for a moment and bursts white where the last robot died; a loss blows the reactor up with a hard shake.
    public sealed class ReactorFx : ILateTickable, IDisposable
    {
        private const string Label = "IMPACT";
        private const string Seconds = "S";

        // How far past the visible edge the red band starts, so a shaking camera never shows its outer side.
        private const float EdgeOverscan = 0.3f;

        private readonly GameSession _session;
        private readonly IReactorDanger _danger;
        private readonly ReactorPlace _reactor;
        private readonly IFieldSpace _field;
        private readonly ConvoyDamage _damage;
        private readonly PaletteConfig _palette;
        private readonly ReactorFxConfig _config;
        private readonly IAudioCues _cues;
        private readonly TimeScaler _time;
        private readonly ICameraShake _shake;
        private readonly BlastFx _blastFx;
        private readonly IFxCanvas _canvas;
        private float _pulsePhase;
        private bool _isAlarmOn;
        private float _untilBeep;
        private Vector2 _lastDestroyed;
        private Vector2 _flashAt;
        private float _flashLeft;
        private PaletteRole _flashRole;

        public ReactorFx(GameSession session, IReactorDanger danger, ReactorPlace reactor, IFieldSpace field, ConvoyDamage damage, PaletteConfig palette, ReactorFxConfig config, IAudioCues cues, TimeScaler time, ICameraShake shake, BlastFx blastFx, IFxCanvas canvas)
        {
            _session = session;
            _danger = danger;
            _reactor = reactor;
            _field = field;
            _damage = damage;
            _palette = palette;
            _config = config;
            _cues = cues;
            _time = time;
            _shake = shake;
            _blastFx = blastFx;
            _canvas = canvas;
            _session.StateChanged += OnSessionStateChanged;
            _damage.Destroyed += OnDestroyed;
        }

        private Vector2 Reactor => _reactor.Position;

        public void LateTick(float deltaTime)
        {
            if (_session.State == SessionState.Playing)
            {
                var tension = ReactorTension.At(_danger.SecondsToImpact, _config);
                DrawReactor(tension, deltaTime);
                DrawEdges(tension);
                if (tension.ShowsLabel)
                {
                    DrawLabel(tension.LabelSeconds);
                }

                Beep(tension, deltaTime);
            }

            DrawFlash(deltaTime);
        }

        public void Dispose()
        {
            _session.StateChanged -= OnSessionStateChanged;
            _damage.Destroyed -= OnDestroyed;
        }

        [SuppressMessage("Style", "IDE0060", Justification = "The signature of ConvoyDamage.Destroyed.")]
        private void OnDestroyed(ConvoyModule module, DamageCause cause)
        {
            _lastDestroyed = module.Position;
        }

        private void OnSessionStateChanged(SessionState state)
        {
            _isAlarmOn = false;
            if (state == SessionState.Won)
            {
                _time.SlowMotion(_config.WinSlowScale, _config.WinSlowTime);
                _blastFx.Burst(_lastDestroyed, PaletteRole.HitFlash, _config.WinBurst);
                Flash(_lastDestroyed, PaletteRole.HitFlash);
            }
            else if (state == SessionState.Lost)
            {
                Vector2 reactor = Reactor;
                _blastFx.Burst(reactor, PaletteRole.Danger, _config.LossBurst);
                _shake.Shake(_config.LossShake, _config.LossShakeTime);
                Flash(reactor, PaletteRole.Danger);
            }
            else if (state == SessionState.Ready)
            {
                _flashLeft = 0f;
                _pulsePhase = 0f;
            }
        }

        private void Flash(Vector2 at, PaletteRole role)
        {
            _flashAt = at;
            _flashRole = role;
            _flashLeft = _config.FlashTime;
        }

        // A glow that beats with the pulse, and a ring that leaves the reactor's outline every beat and fades as it
        // grows.
        private void DrawReactor(ReactorTension tension, float deltaTime)
        {
            _pulsePhase = Mathf.Repeat(_pulsePhase + (tension.PulseRate * deltaTime), 1f);
            if (tension.Danger <= 0f)
            {
                return;
            }

            Vector2 reactor = Reactor;
            Color danger = _palette.GetVertexColor(PaletteRole.Danger);
            float beat = 0.5f + (0.5f * Mathf.Cos(_pulsePhase * 2f * Mathf.PI));
            Color glow = danger;
            glow.a *= tension.GlowAlpha * (0.6f + (0.4f * beat));
            _canvas.Glow(reactor, _config.GlowRadius * (0.9f + (0.1f * beat)), glow);

            Color ring = danger;
            ring.a *= tension.Danger * (1f - _pulsePhase);
            _canvas.Ring(reactor, _config.PulseRadius + (_config.PulseGrowth * _pulsePhase), _config.PulseWidth, ring);
        }

        private void DrawEdges(ReactorTension tension)
        {
            if (tension.EdgeAlpha <= 0f)
            {
                return;
            }

            Rect visible = _field.VisibleRect;
            float xMin = visible.xMin - EdgeOverscan;
            float xMax = visible.xMax + EdgeOverscan;
            float yMin = visible.yMin - EdgeOverscan;
            float yMax = visible.yMax + EdgeOverscan;
            float width = _config.EdgeWidth + EdgeOverscan;
            Color edge = _palette.GetVertexColor(PaletteRole.Danger);
            edge.a *= tension.EdgeAlpha;
            Color inner = edge;
            inner.a = 0f;

            // Clockwise, so each band lies inside the screen.
            _canvas.Band(new Vector2(xMin, yMax), new Vector2(xMax, yMax), width, edge, inner);
            _canvas.Band(new Vector2(xMax, yMax), new Vector2(xMax, yMin), width, edge, inner);
            _canvas.Band(new Vector2(xMax, yMin), new Vector2(xMin, yMin), width, edge, inner);
            _canvas.Band(new Vector2(xMin, yMin), new Vector2(xMin, yMax), width, edge, inner);
        }

        // "IMPACT 5S" centred on the label's place.
        private void DrawLabel(int seconds)
        {
            float height = _config.LabelHeight;
            int glyphs = Label.Length + 1 + StrokeFont.DigitCount(seconds) + Seconds.Length;
            float width = StrokeFont.Width(glyphs, height);
            Vector2 centre = Reactor + _config.LabelOffset;
            var origin = new Vector2(centre.x - (width * 0.5f), centre.y - (height * 0.5f));
            Color color = _palette.GetVertexColor(PaletteRole.Danger);
            origin = StrokeFont.Text(_canvas, Label, origin, height, _config.LabelStroke, color);
            origin.x += StrokeFont.Advance * height * 0.5f;
            origin = StrokeFont.Number(_canvas, seconds, origin, height, _config.LabelStroke, color);
            StrokeFont.Text(_canvas, Seconds, origin, height, _config.LabelStroke, color);
        }

        private void Beep(ReactorTension tension, float deltaTime)
        {
            if (!tension.ShowsLabel)
            {
                _isAlarmOn = false;
                return;
            }

            if (!_isAlarmOn)
            {
                _isAlarmOn = true;
                _untilBeep = 0f;
            }

            _untilBeep -= deltaTime;
            if (_untilBeep <= 0f)
            {
                _cues.Play(AudioCue.Alarm);
                _untilBeep += tension.BeepInterval;
                _untilBeep = Mathf.Max(_untilBeep, 0f);
            }
        }

        private void DrawFlash(float deltaTime)
        {
            if (_flashLeft <= 0f)
            {
                return;
            }

            float left = _flashLeft / _config.FlashTime;
            _flashLeft -= deltaTime;
            Color color = _palette.GetVertexColor(_flashRole);
            color.a *= left;
            _canvas.Glow(_flashAt, _config.FlashRadius * (1.2f - (0.2f * left)), color);
        }
    }
}
