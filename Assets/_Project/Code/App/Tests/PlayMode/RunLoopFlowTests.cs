using System;
using System.Collections;
using System.Linq;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Turret;
using ConvoyPrototype.UI.Controls;
using ConvoyPrototype.UI.Screens;
using NUnit.Framework;
using Reflex.Core;
using Reflex.Extensions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace ConvoyPrototype.App.Tests
{
    // The game's run loop on the main scene, driven by a test mouse through the real input path.
    public sealed class RunLoopFlowTests : InputTestFixture
    {
        private const string MainScene = "Main";
        private const string HiddenClass = "screen--hidden";

        // A bound for a state that comes within a few frames; reaching it fails the test.
        private const int MaxFrames = 60;

        // The least change of the finger's scale that counts as motion.
        private const float ScaleTolerance = 1e-4f;

        // The game time a frame takes while the run is played, in seconds.
        private const float PlayedFrameTime = 1f;

        private const string SettingsPanelName = "settings-panel";
        private const string TitleBlockClass = "end-screen__title-block";
        private const string CardClass = "end-screen__card";
        private const string ButtonBlockClass = "end-screen__button-block";

        // A press point near the screen's bottom-left corner, as a fraction of its size: on the settings' veil, off the
        // panel and every button.
        private const float VeilPointFraction = 0.02f;

        // Real seconds a layer's fade-out may take before the test fails: a few times the style sheet's fade.
        private const float FadeBound = 3f;

        // Where the Dial step's press starts and its drag right ends, as fractions of the screen's width: both left of
        // the turret, which stands at the middle.
        private const float DialPressFraction = 0.1f;
        private const float DialDragEndFraction = 0.3f;

        private static readonly string s_startTime = HudText.Timer(0f);

        private Mouse _mouse;
        private GameSession _session;
        private IRunClock _clock;
        private VisualElement _hint;
        private VisualElement _hud;
        private VisualElement _end;
        private VisualElement _veil;
        private VisualElement _finger;
        private DigitText _timer;
        private EndBackdrop _backdrop;
        private VisualElement _gear;
        private VisualElement _settings;
        private VisualElement _panel;
        private VisualElement _cancel;
        private VisualElement _ok;
        private VisualElement _dial;

        [UnityTest]
        [Description("Ready -> press -> Playing -> loss -> press after the restart guard -> Ready. In Ready the start "
            + "hint is shown and its finger's scale moves; in Playing it is hidden and the HUD is shown. The HUD "
            + "timer reads the start time at the press, counts while the run is played (game time stepped a second a "
            + "frame), shows the run clock's time once the run is lost, and reads the start time again after the "
            + "restart. On the loss the end screen and its veil fade in with the loss look while the hint stays "
            + "hidden, and the restart press hides them. The loss backdrop blends in on real time (game time stopped) "
            + "while the win one stays off, and the restart drops it at once; a restart while the win backdrop is "
            + "still blending in drops it too, and it stays off. The hint shown in Ready also pins the screens' registration order: a presenter ticked before "
            + "the router finds no layer, and the router then hides every layer. Whether the pulse starts again after "
            + "a leg the hiding cut short is not checked here (the second check can pass on the leg already running): "
            + "a capture checks it, as it needs a real-time wait. Then, in Ready, the HUD's gear opens the settings and "
            + "stops game time without starting the run, a press on their veil doesn't start it either, and CLOSE "
            + "gives game time back, and a press on the settings while they fade out doesn't start the run; in Playing, "
            + "with the timer counted on, OK · RESTART lands in Ready with game time back, the timer at the start time "
            + "and the hint shown; after a loss, past the restart guard, the gear's press doesn't restart and OK · "
            + "RESTART lands in Ready with the end screen hidden, both backdrops off and the timer at the start time. "
            + "Then a win with every module destroyed: the end screen's numbers start at 0, and once the entrance has "
            + "played its title is in place (opaque, scale 1) and the numbers read their final values; a restart in "
            + "the middle of a later entrance leaves the next end's title out of place one frame after it shows, then whole once it has played. "
            + "Last, with DIAL applied through the settings, a press left of the turret and a drag right that stays left "
            + "of it turn the barrel clockwise, which Point mode wouldn't. "
            + "Every press is the test mouse's, through the game's input; a button's click is also sent to the panel "
            + "as pointer events, so it lands with the Editor in the background.")]
        public IEnumerator TheRunLoopGoesFromTheStartHintToTheEndAndBack()
        {
            yield return Boot();

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            yield return ExpectHintShownAndPulsing();

            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_hint.ClassListContains(HiddenClass), Is.True, "The hint stays shown after the first press.");
            Assert.That(_hud.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex), "The HUD isn't in the layout.");
            Assert.That(_hud.ClassListContains(HiddenClass), Is.False, "The HUD isn't shown while the run is played.");
            Assert.That(_timer.Text, Is.EqualTo(s_startTime), "The timer doesn't start from zero.");

            // Each frame now advances game time by a whole second, so the timer moves within a few frames.
            Time.captureDeltaTime = PlayedFrameTime;
            yield return WaitUntil(() => _timer.Text != s_startTime);
            Time.captureDeltaTime = 0f;
            Assert.That(_timer.Text, Is.Not.EqualTo(s_startTime), "The timer doesn't count while the run is played.");

            _session.Lose();
            Assert.That(_session.State, Is.EqualTo(SessionState.Lost));

            // The test resumes after the clock's tick and before the timer's, which then lags a frame: the loss stops
            // the clock, and one frame later the timer has caught up with it.
            yield return null;
            Assert.That(_clock.Elapsed, Is.GreaterThan(0f));
            Assert.That(_timer.Text, Is.EqualTo(HudText.Timer(_clock.Elapsed)),
                "The timer doesn't show the run's time.");

            yield return WaitUntil(() => !_end.ClassListContains(HiddenClass) && !_veil.ClassListContains(HiddenClass));
            Assert.That(_end.ClassListContains(HiddenClass), Is.False, "The end screen didn't fade in after the loss.");
            Assert.That(_veil.ClassListContains(HiddenClass), Is.False, "The end veil didn't fade in after the loss.");
            Assert.That(_end.ClassListContains(EndScreenView.LossClass), Is.True, "The end screen hasn't the loss look.");
            Assert.That(_end.ClassListContains(EndScreenView.WinClass), Is.False, "The end screen keeps the win look.");
            Assert.That(_veil.ClassListContains(EndScreenView.VeilLossClass), Is.True, "The veil hasn't the loss tint.");
            Assert.That(_hint.ClassListContains(HiddenClass), Is.True, "The hint shows over the end screen.");

            // Game time stands still and each frame is a long real-time step: a blend on game time never ends.
            Time.timeScale = 0f;
            Time.captureDeltaTime = PlayedFrameTime;
            yield return WaitUntil(() => _backdrop.Weight(EndKind.Loss) >= 1f);
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            Assert.That(_backdrop.Weight(EndKind.Loss), Is.EqualTo(1f), "The loss backdrop didn't blend in on real time.");
            Assert.That(_backdrop.Weight(EndKind.Win), Is.Zero, "The win backdrop shows on a loss.");

            // The guard counts real time, which a test can't speed up: the session is ticked past it by hand.
            _session.UnscaledTick(RestartGuard());
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_end.ClassListContains(HiddenClass), Is.True, "The end screen stays after the restart.");
            Assert.That(_veil.ClassListContains(HiddenClass), Is.True, "The end veil stays after the restart.");
            Assert.That(_backdrop.Weight(EndKind.Loss), Is.Zero, "The loss backdrop stays after the restart.");
            Assert.That(_timer.Text, Is.EqualTo(s_startTime), "The timer doesn't start again from zero.");
            yield return ExpectHintShownAndPulsing();

            // A restart while the win backdrop is still blending in drops it, and the blend doesn't go on.
            yield return PressAndRelease();
            _session.Win();
            Assert.That(_session.State, Is.EqualTo(SessionState.Won));
            _session.UnscaledTick(RestartGuard());
            Assert.That(_backdrop.Weight(EndKind.Win), Is.LessThan(1f), "The win blend ended before the restart, so this step proves nothing.");
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Time.captureDeltaTime = PlayedFrameTime * 0.1f;
            yield return null;
            yield return null;
            Time.captureDeltaTime = 0f;
            Assert.That(_backdrop.Weight(EndKind.Win), Is.Zero, "The win backdrop goes on blending in after the restart.");
            Assert.That(_backdrop.Weight(EndKind.Loss), Is.Zero);

            // The gear opens the settings over the start hint and freezes game time; the veil takes a press, and the
            // run doesn't start; CLOSE gives game time back.
            yield return TapOnButton(_gear);
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "The gear's press started the run.");
            yield return WaitUntil(() => !_settings.ClassListContains(HiddenClass));
            Assert.That(_settings.ClassListContains(HiddenClass), Is.False, "The gear didn't open the settings.");
            Assert.That(Time.timeScale, Is.Zero, "The settings don't pause the game.");

            var onVeil = new Vector2(Screen.width * VeilPointFraction, Screen.height * VeilPointFraction);
            Assert.That(_panel.worldBound.Contains(PanelPoint(onVeil)), Is.False, "The veil's press point is on the panel.");
            yield return TapAt(onVeil);
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "A press on the settings' veil started the run.");

            yield return TapOnButton(_cancel);
            Assert.That(Time.timeScale, Is.EqualTo(1f), "CLOSE doesn't give game time back.");
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "CLOSE changed the run's state.");

            // The panel fades out still looking like it takes presses, and it does: the game gets none until it is gone.
            Assert.That(_settings.resolvedStyle.display, Is.Not.EqualTo(DisplayStyle.None), "The settings left the layout before the press, so this step proves nothing.");
            yield return TapAt(ScreenPoint(_cancel));
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "A press on the fading settings started the run.");
            yield return WaitUntilSettingsGone();

            // OK · RESTART while the run is played restarts it from the start hint, with game time back.
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Time.captureDeltaTime = PlayedFrameTime;
            yield return WaitUntil(() => _timer.Text != s_startTime);
            Time.captureDeltaTime = 0f;
            Assert.That(_timer.Text, Is.Not.EqualTo(s_startTime), "The timer didn't count before the restart, so this step proves nothing.");
            yield return TapOnButton(_gear);
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing), "The gear's press changed the run's state.");
            yield return TapOnButton(_ok);
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "OK · RESTART didn't restart the run.");
            Assert.That(Time.timeScale, Is.EqualTo(1f), "OK · RESTART doesn't give game time back.");
            yield return null;
            Assert.That(_timer.Text, Is.EqualTo(s_startTime), "The timer doesn't start again from zero after OK · RESTART.");
            yield return ExpectHintShownAndPulsing();

            // OK · RESTART after a loss, past the restart guard, lands in Ready with the end screen and its look gone.
            yield return WaitUntilSettingsGone();
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            _session.Lose();
            yield return WaitUntil(() => !_end.ClassListContains(HiddenClass));
            _session.UnscaledTick(RestartGuard());
            yield return TapOnButton(_gear);
            Assert.That(_session.State, Is.EqualTo(SessionState.Lost), "The gear's press restarted the lost run.");
            yield return TapOnButton(_ok);
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "OK · RESTART didn't restart the lost run.");
            Assert.That(_end.ClassListContains(HiddenClass), Is.True, "The end screen stays after OK · RESTART.");
            Assert.That(_backdrop.Weight(EndKind.Loss), Is.Zero, "The loss backdrop stays after OK · RESTART.");
            Assert.That(_backdrop.Weight(EndKind.Win), Is.Zero);
            yield return null;
            Assert.That(_timer.Text, Is.EqualTo(s_startTime), "The timer doesn't start again from zero after OK · RESTART.");

            // A win with every module destroyed: the numbers start at 0, and once the entrance has played the title is in
            // its place and the numbers read their final values. A restart in the middle of an entrance leaves nothing
            // half shown: the next end plays its entrance whole.
            yield return WaitUntilSettingsGone();
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing), "The press didn't start the run.");
            Container container = SceneManager.GetActiveScene().GetSceneContainer();
            IModuleRoster roster = container.Resolve<IModuleRoster>();
            VisualElement titleBlock = _end.Q(className: TitleBlockClass);
            Label destroyed = _end.Q<Label>(EndScreenView.DestroyedName);
            DestroyConvoy(container);
            Assert.That(_session.State, Is.EqualTo(SessionState.Won));
            Assert.That(destroyed.text, Is.EqualTo(EndStatsText.Destroyed(0, roster.Total)), "The numbers don't start at 0.");
            yield return WaitUntilRealtime(() => IsInPlace(titleBlock) && destroyed.text == EndStatsText.Destroyed(roster.Total, roster.Total));
            Assert.That(IsInPlace(titleBlock), Is.True, "The title didn't come into place.");
            Assert.That(destroyed.text, Is.EqualTo(EndStatsText.Destroyed(roster.Total, roster.Total)), "The numbers didn't count up to their values.");
            ExpectTransitionsResolved(titleBlock, false);
            ExpectTransitionsResolved(_end.Q(className: CardClass), true);
            ExpectTransitionsResolved(_end.Q(className: ButtonBlockClass), true);
            ExpectTransitionsResolved(_timer, false);

            _session.UnscaledTick(RestartGuard());
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));

            // After a completed entrance and a restart whose fade-out has ended, the next end plays its entrance too.
            yield return WaitUntilRealtime(() => _end.resolvedStyle.display == DisplayStyle.None);
            Assert.That(_end.resolvedStyle.display, Is.EqualTo(DisplayStyle.None), "The end screen didn't leave the layout, so this step proves nothing.");
            yield return PressAndRelease();
            _session.Win();
            yield return null;
            Assert.That(IsInPlace(titleBlock), Is.False, "The title is already in place a frame after the end showed on a layer that had faded out.");
            yield return WaitUntilRealtime(() => IsInPlace(titleBlock));
            Assert.That(IsInPlace(titleBlock), Is.True, "The title didn't come into place after the layer had faded out.");
            _session.UnscaledTick(RestartGuard());
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            yield return PressAndRelease();
            _session.Win();
            _session.UnscaledTick(RestartGuard());
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "The restart in the middle of the entrance didn't land.");
            yield return PressAndRelease();
            _session.Lose();
            yield return null;
            Assert.That(IsInPlace(titleBlock), Is.False, "The next end's title is already in place a frame after it showed, so its entrance doesn't replay.");
            yield return WaitUntilRealtime(() => IsInPlace(titleBlock));
            Assert.That(IsInPlace(titleBlock), Is.True, "The next end's title stays half shown after a restart in the middle of an entrance.");
            _session.UnscaledTick(RestartGuard());
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));

            // With DIAL applied, the finger's place doesn't aim: a press on the left and a short drag right, still left
            // of the turret, turn the barrel clockwise, where Point would turn it toward the finger, counter-clockwise.
            yield return WaitUntilSettingsGone();
            yield return TapOnButton(_gear);
            yield return WaitUntil(() => !_settings.ClassListContains(HiddenClass));
            yield return TapOnButton(_dial);
            yield return TapOnButton(_ok);
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready), "OK · RESTART didn't restart the run.");
            yield return WaitUntilSettingsGone();
            TurretGun turret = SceneManager.GetActiveScene().GetSceneContainer().Resolve<TurretGun>();
            Set(_mouse.position, new Vector2(Screen.width * DialPressFraction, Screen.height * 0.5f));
            Press(_mouse.leftButton);
            yield return null;
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing), "The press didn't start the run.");
            Set(_mouse.position, new Vector2(Screen.width * DialDragEndFraction, Screen.height * 0.5f));
            yield return null;
            Assert.That(turret.Angle, Is.LessThan(90f), "The drag right didn't turn the barrel clockwise in Dial mode.");
            Release(_mouse.leftButton);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator End()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            Scene main = SceneManager.GetSceneByName(MainScene);
            if (!main.isLoaded)
            {
                yield break;
            }

            // The composition root goes first, so nothing it ticks runs into an unloaded scene.
            foreach (GameObject root in main.GetRootGameObjects())
            {
                Object.Destroy(root);
            }

            yield return null;
            SceneManager.SetActiveScene(SceneManager.CreateScene("Empty"));
            yield return SceneManager.UnloadSceneAsync(main);
        }

        private static IEnumerator WaitUntil(Func<bool> isDone)
        {
            for (int i = 0; i < MaxFrames && !isDone(); i++)
            {
                yield return null;
            }
        }

        // A bound on real time, as the settings' fade has: the entrance and the count-up run on it.
        private static IEnumerator WaitUntilRealtime(Func<bool> isDone)
        {
            float end = Time.realtimeSinceStartup + FadeBound;
            while (!isDone() && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }
        }

        // A comma list of var() values in a transition resolves to one real time per property, not to nothing.
        private static void ExpectTransitionsResolved(VisualElement part, bool hasDelay)
        {
            int count = part.resolvedStyle.transitionProperty.Count();
            Assert.That(count, Is.GreaterThan(0), part.name + " has no transition property.");
            Assert.That(part.resolvedStyle.transitionDuration.Count(), Is.EqualTo(count), part.name + " durations don't match its properties.");
            foreach (TimeValue duration in part.resolvedStyle.transitionDuration)
            {
                Assert.That(duration.value, Is.GreaterThan(0f), part.name + " has a zero duration.");
            }

            if (hasDelay)
            {
                foreach (TimeValue delay in part.resolvedStyle.transitionDelay)
                {
                    Assert.That(delay.value, Is.GreaterThan(0f), part.name + " has no delay.");
                }
            }
        }

        private static bool IsInPlace(VisualElement part)
        {
            return part.resolvedStyle.opacity >= 1f - ScaleTolerance && Mathf.Abs(part.resolvedStyle.scale.value.x - 1f) <= ScaleTolerance;
        }

        private static void DestroyConvoy(Container container)
        {
            ConvoyChain chain = container.Resolve<ConvoyChain>();
            ConvoyDamage damage = container.Resolve<ConvoyDamage>();
            foreach (ConvoyModule module in chain.Modules)
            {
                damage.Hit(module, module.Hp);
            }
        }

        private static Vector2 ScreenPoint(VisualElement element)
        {
            Rect root = element.panel.visualTree.worldBound;
            Vector2 centre = element.worldBound.center;
            return new Vector2(
                (centre.x - root.x) / root.width * Screen.width,
                (1f - ((centre.y - root.y) / root.height)) * Screen.height);
        }

        // The panel's own input reads no device while the Editor is in the background, so the click goes to the panel
        // as pointer events. The test mouse presses the same point meanwhile, through the game's input, which must not
        // take it; with the Editor in front the panel may click again on the mouse's lift, which the screens ignore.
        private static void Click(VisualElement element)
        {
            Vector2 point = element.worldBound.center;
            using (var down = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, mousePosition = point }))
            {
                element.panel.visualTree.SendEvent(down);
            }

            using (var up = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, mousePosition = point }))
            {
                element.panel.visualTree.SendEvent(up);
            }
        }

        private IEnumerator Boot()
        {
            _mouse = InputSystem.AddDevice<Mouse>();
            yield return SceneManager.LoadSceneAsync(MainScene, LoadSceneMode.Single);

            Container container = SceneManager.GetActiveScene().GetSceneContainer();
            _session = container.Resolve<GameSession>();
            UIDocument document = container.Resolve<UIDocument>();
            yield return WaitUntil(() => document.rootVisualElement != null);
            _clock = container.Resolve<IRunClock>();
            _hint = document.rootVisualElement.Q(StartHintView.LayerName);
            _hud = document.rootVisualElement.Q(HudView.LayerName);
            _end = document.rootVisualElement.Q(EndScreenView.LayerName);
            _veil = document.rootVisualElement.Q(EndScreenView.VeilLayerName);
            _finger = _hint.Q(StartHintView.FingerName);
            _timer = document.rootVisualElement.Q<DigitText>(HudView.TimerName);
            _backdrop = container.Resolve<EndBackdrop>();
            _gear = document.rootVisualElement.Q(SettingsView.GearName);
            _settings = document.rootVisualElement.Q(SettingsView.LayerName);
            _panel = _settings.Q(SettingsPanelName);
            _cancel = _settings.Q(SettingsView.CancelName);
            _ok = _settings.Q(SettingsView.OkName);
            _dial = _settings.Q(SettingsView.DialName);
        }

        private float RestartGuard()
        {
            return SceneManager.GetActiveScene().GetSceneContainer().Resolve<SessionConfig>().RestartGuard;
        }

        private IEnumerator ExpectHintShownAndPulsing()
        {
            yield return WaitUntil(() => !_hint.ClassListContains(HiddenClass));
            Assert.That(_hint.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex), "The hint isn't in the layout.");
            Assert.That(_hint.ClassListContains(HiddenClass), Is.False, "The hint didn't fade in.");

            float first = _finger.resolvedStyle.scale.value.x;
            yield return WaitUntil(() => Mathf.Abs(_finger.resolvedStyle.scale.value.x - first) > ScaleTolerance);
            Assert.That(_finger.resolvedStyle.scale.value.x, Is.Not.EqualTo(first).Within(ScaleTolerance),
                "The finger doesn't pulse.");
        }

        private IEnumerator PressAndRelease()
        {
            return TapAt(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f));
        }

        // A bound on real time: the fade runs on it, and frames in the Editor come faster than a fade's length.
        private IEnumerator WaitUntilSettingsGone()
        {
            float end = Time.realtimeSinceStartup + FadeBound;
            while (_settings.resolvedStyle.display != DisplayStyle.None && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }

            Assert.That(_settings.resolvedStyle.display, Is.EqualTo(DisplayStyle.None), "The settings didn't leave the layout after their fade.");
        }

        private IEnumerator TapOnButton(VisualElement button)
        {
            Set(_mouse.position, ScreenPoint(button));
            Press(_mouse.leftButton);
            yield return null;
            Click(button);
            Release(_mouse.leftButton);
            yield return null;
        }

        private IEnumerator TapAt(Vector2 screenPosition)
        {
            Set(_mouse.position, screenPosition);
            Press(_mouse.leftButton);
            yield return null;
            Release(_mouse.leftButton);

            // The input sees the lift in the next frame; until then a new press would continue this one.
            yield return null;
        }

        private Vector2 PanelPoint(Vector2 screenPosition)
        {
            return RuntimePanelUtils.ScreenToPanel(_panel.panel, new Vector2(screenPosition.x, Screen.height - screenPosition.y));
        }
    }
}
