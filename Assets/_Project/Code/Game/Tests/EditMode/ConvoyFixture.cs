using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Session;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ConvoyPrototype.Game.Tests
{
    // A session and a chain of the fewest light robots on a straight route along +X from the origin, with the damage
    // that hits them. The head starts at x = HeadStart and the rest trail toward the origin, all at y = 0.
    public sealed class ConvoyFixture : IDisposable
    {
        public ConvoyFixture()
        {
            SessionConfig = ScriptableObject.CreateInstance<SessionConfig>();
            Light = ScriptableObject.CreateInstance<RobotConfig>();
            Armored = ScriptableObject.CreateInstance<RobotConfig>();
            Level = ScriptableObject.CreateInstance<LevelConfig>();
            var level = new SerializedObject(Level);
            level.FindProperty("_light").objectReferenceValue = Light;
            level.FindProperty("_armored").objectReferenceValue = Armored;
            level.ApplyModifiedPropertiesWithoutUndo();

            Input = new FakeDragInput();
            Random = new FakeRandom { NextValue = 0.99f };
            Session = new GameSession(Input, SessionConfig, Array.Empty<IRestartable>());
            var route = new PolylineRoute(new List<Vector2> { Vector2.zero, new Vector2(100f, 0f) });
            Convoy = new ConvoyChain(Session, route, Level, new ConvoyComposer(Random, Level));
            Damage = new ConvoyDamage(Session, Convoy);
        }

        public SessionConfig SessionConfig { get; }

        public RobotConfig Light { get; }

        public RobotConfig Armored { get; }

        public LevelConfig Level { get; }

        public FakeDragInput Input { get; }

        public FakeRandom Random { get; }

        public GameSession Session { get; }

        public ConvoyChain Convoy { get; }

        public ConvoyDamage Damage { get; }

        // Ends the run and presses again after the guard: the session goes back to Ready with a new chain.
        public void Restart()
        {
            Session.Lose();
            Session.UnscaledTick(SessionConfig.RestartGuard);
            Input.Press();
        }

        public void Dispose()
        {
            Convoy.Dispose();
            Session.Dispose();
            Object.DestroyImmediate(Level);
            Object.DestroyImmediate(Light);
            Object.DestroyImmediate(Armored);
            Object.DestroyImmediate(SessionConfig);
        }
    }
}
