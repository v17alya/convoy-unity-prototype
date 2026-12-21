using System;
using ConvoyPrototype.Game.Controls;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class DragTrackerTests
    {
        [Test]
        public void TheFirstFingerStartsADragWithoutMovement()
        {
            var tracker = new DragTracker();

            bool isStarted = Frame(tracker, (1, new Vector2(100f, 100f)));

            Assert.That(isStarted, Is.True);
            Assert.That(tracker.IsHeld, Is.True);
            Assert.That(tracker.Delta, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void AMovingFingerGivesItsDelta()
        {
            var tracker = new DragTracker();
            Frame(tracker, (1, new Vector2(100f, 100f)));

            Frame(tracker, (1, new Vector2(130f, 90f)));

            Assert.That(tracker.Delta, Is.EqualTo(new Vector2(30f, -10f)));
        }

        [Test]
        public void ASecondFingerIsIgnoredWhileTheFirstIsDown()
        {
            var tracker = new DragTracker();
            Frame(tracker, (1, new Vector2(100f, 100f)));

            bool isStarted = Frame(tracker, (1, new Vector2(110f, 100f)), (2, new Vector2(500f, 500f)));

            Assert.That(isStarted, Is.False);
            Assert.That(tracker.Delta, Is.EqualTo(new Vector2(10f, 0f)));
        }

        [Test]
        public void TheSecondFingerTakesOverWithoutAJumpOrANewPress()
        {
            var tracker = new DragTracker();
            Frame(tracker, (1, new Vector2(100f, 100f)));
            Frame(tracker, (1, new Vector2(100f, 100f)), (2, new Vector2(500f, 500f)));

            bool isTakeoverStarted = Frame(tracker, (2, new Vector2(505f, 500f)));
            Assert.That(isTakeoverStarted, Is.False);
            Assert.That(tracker.IsHeld, Is.True);
            Assert.That(tracker.Delta, Is.EqualTo(Vector2.zero));

            Frame(tracker, (2, new Vector2(515f, 495f)));
            Assert.That(tracker.Delta, Is.EqualTo(new Vector2(10f, -5f)));
        }

        [Test]
        public void LiftingTheLastFingerEndsTheDrag()
        {
            var tracker = new DragTracker();
            Frame(tracker, (1, new Vector2(100f, 100f)));

            Frame(tracker);

            Assert.That(tracker.IsHeld, Is.False);
            Assert.That(tracker.Delta, Is.EqualTo(Vector2.zero));
        }

        [Test]
        public void ThePositionFollowsTheHeldFingerAndStaysAfterTheLift()
        {
            var tracker = new DragTracker();
            Frame(tracker, (1, new Vector2(100f, 100f)));
            Assert.That(tracker.Position, Is.EqualTo(new Vector2(100f, 100f)));

            Frame(tracker, (1, new Vector2(130f, 90f)), (2, new Vector2(500f, 500f)));
            Assert.That(tracker.Position, Is.EqualTo(new Vector2(130f, 90f)));

            Frame(tracker);
            Assert.That(tracker.Position, Is.EqualTo(new Vector2(130f, 90f)));
        }

        [Test]
        public void AnIgnoredPressIsNeitherHeldNorMovedUntilItLifts()
        {
            var tracker = new DragTracker();
            Predicate<Vector2> ignoresLeftSide = position => position.x < 200f;

            bool isStarted = Frame(tracker, ignoresLeftSide, (1, new Vector2(100f, 100f)));
            Assert.That(tracker.IsHeld, Is.False);
            Assert.That(isStarted, Is.False);

            // Dragged out of the ignored area, the press still isn't the game's.
            isStarted = Frame(tracker, ignoresLeftSide, (1, new Vector2(300f, 100f)));
            Assert.That(tracker.Delta, Is.EqualTo(Vector2.zero));
            Assert.That(tracker.IsHeld, Is.False);
            Assert.That(isStarted, Is.False);

            Frame(tracker, ignoresLeftSide);
            isStarted = Frame(tracker, ignoresLeftSide, (1, new Vector2(300f, 100f)));
            Assert.That(isStarted, Is.True, "A press after the ignored one lifted isn't the game's.");
        }

        [Test]
        public void AFingerBesideAnIgnoredOneStartsADrag()
        {
            var tracker = new DragTracker();
            Predicate<Vector2> ignoresLeftSide = position => position.x < 200f;
            Frame(tracker, ignoresLeftSide, (1, new Vector2(100f, 100f)));

            bool isStarted = Frame(tracker, ignoresLeftSide, (1, new Vector2(100f, 100f)), (2, new Vector2(300f, 100f)));
            Assert.That(isStarted, Is.True);
            Assert.That(tracker.IsHeld, Is.True);
            Assert.That(tracker.Delta, Is.EqualTo(Vector2.zero));

            Frame(tracker, ignoresLeftSide, (1, new Vector2(100f, 100f)), (2, new Vector2(320f, 90f)));
            Assert.That(tracker.Delta, Is.EqualTo(new Vector2(20f, -10f)));
        }

        private static bool Frame(DragTracker tracker, params (int Id, Vector2 Position)[] fingers)
        {
            return Frame(tracker, null, fingers);
        }

        private static bool Frame(DragTracker tracker, Predicate<Vector2> ignoresPress, params (int Id, Vector2 Position)[] fingers)
        {
            tracker.BeginFrame();
            bool isStarted = false;
            foreach ((int id, Vector2 position) in fingers)
            {
                isStarted |= tracker.Sample(id, position, ignoresPress);
            }

            tracker.EndFrame();
            return isStarted;
        }
    }
}
