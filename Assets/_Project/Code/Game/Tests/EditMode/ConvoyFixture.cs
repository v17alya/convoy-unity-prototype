using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ConvoyPrototype.Game.Tests
{
    // A session and a chain of the fewest light robots on a straight route along +X from the origin, with the damage
    // that hits them. The head starts at x = HeadStart and the rest trail toward the origin, all at y = 0. Asked for
    // explosives, the chain has them at places 1, 2, ... (the fake random rolls lowest), with the given HP. The blast
    // config is there for the tests that make a blast.
    public sealed class ConvoyFixture : IDisposable
    {
        // tuning: the run's tuning the chain reads; without one, the fixture's own with the tuning config's defaults.
        // Either way its explosives are set to the count asked for.
        public ConvoyFixture(int explosives = 0, int explosiveHp = 3, RunTuning tuning = null)
        {
            TuningDefaults = ScriptableObject.CreateInstance<TuningConfig>();
            Tuning = tuning ?? new RunTuning(TuningDefaults);
            Tuning.Pending.Explosives = explosives;
            Tuning.Apply();
            SessionConfig = ScriptableObject.CreateInstance<SessionConfig>();
            Light = ScriptableObject.CreateInstance<RobotConfig>();
            Armored = ScriptableObject.CreateInstance<RobotConfig>();
            Explosive = ScriptableObject.CreateInstance<RobotConfig>();
            var explosive = new SerializedObject(Explosive);
            explosive.FindProperty("_isExplosive").boolValue = true;
            explosive.FindProperty("_hp").intValue = explosiveHp;
            explosive.ApplyModifiedPropertiesWithoutUndo();
            Level = ScriptableObject.CreateInstance<LevelConfig>();
            var level = new SerializedObject(Level);
            level.FindProperty("_light").objectReferenceValue = Light;
            level.FindProperty("_armored").objectReferenceValue = Armored;
            level.FindProperty("_explosive").objectReferenceValue = explosives > 0 ? Explosive : null;
            level.ApplyModifiedPropertiesWithoutUndo();
            Blast = ScriptableObject.CreateInstance<BlastConfig>();

            Input = new FakeDragInput();
            Random = new FakeRandom { NextValue = 0.99f };
            Session = new GameSession(Input, SessionConfig, Array.Empty<IRestartable>());
            var route = new PolylineRoute(new List<Vector2> { Vector2.zero, new Vector2(100f, 0f) });
            Convoy = new ConvoyChain(Session, route, Level, new ConvoyComposer(Random, Level, Tuning), Tuning);
            Damage = new ConvoyDamage(Session, Convoy);
        }

        public TuningConfig TuningDefaults { get; }

        public RunTuning Tuning { get; }

        public SessionConfig SessionConfig { get; }

        public RobotConfig Light { get; }

        public RobotConfig Armored { get; }

        public RobotConfig Explosive { get; }

        public BlastConfig Blast { get; }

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
            Object.DestroyImmediate(Explosive);
            Object.DestroyImmediate(Blast);
            Object.DestroyImmediate(SessionConfig);
            Object.DestroyImmediate(TuningDefaults);
        }
    }
}
