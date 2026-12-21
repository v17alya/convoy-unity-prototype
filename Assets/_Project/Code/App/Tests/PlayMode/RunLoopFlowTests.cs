using System;
using System.Collections;
using ConvoyPrototype.Game.Session;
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

        private Mouse _mouse;
        private GameSession _session;
        private VisualElement _hint;
        private VisualElement _finger;

        [UnityTest]
        [Description("Ready -> press -> Playing -> loss -> press after the restart guard -> Ready. In Ready the start "
            + "hint is shown and its finger's scale moves; in Playing it is hidden. The hint shown in Ready also pins "
            + "the screens' registration order: a presenter ticked before the router finds no layer, and the router "
            + "then hides every layer. Whether the pulse starts again after a leg the hiding cut short is not checked "
            + "here (the second check can pass on the leg already running): a capture checks it, as it needs a "
            + "real-time wait.")]
        public IEnumerator TheRunLoopGoesFromTheStartHintToTheEndAndBack()
        {
            yield return Boot();

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            yield return ExpectHintShownAndPulsing();

            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_hint.ClassListContains(HiddenClass), Is.True, "The hint stays shown after the first press.");

            _session.Lose();
            Assert.That(_session.State, Is.EqualTo(SessionState.Lost));

            // The guard counts real time, which a test can't speed up: the session is ticked past it by hand.
            _session.UnscaledTick(RestartGuard());
            yield return PressAndRelease();
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            yield return ExpectHintShownAndPulsing();
        }

        [UnityTearDown]
        public IEnumerator End()
        {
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
            _hint = document.rootVisualElement.Q(StartHintView.LayerName);
            _finger = _hint.Q(StartHintView.FingerName);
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
