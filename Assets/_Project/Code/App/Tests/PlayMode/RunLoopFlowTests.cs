using System;
using System.Collections;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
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
            + "a capture checks it, as it needs a real-time wait.")]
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
            Set(_mouse.position, new Vector2(Screen.width * 0.5f, Screen.height * 0.5f));
            Press(_mouse.leftButton);
            yield return null;
            Release(_mouse.leftButton);

            // The input sees the lift in the next frame; until then a new press would continue this one.
            yield return null;
        }
    }
}
