// This file is part of the Infohazard.Core package.
// Copyright (c) 2026-present Val Miller (Infohazard Games).

using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Infohazard.Core.Tests.Editor {
    public class UnitTest_PlayModeStartup {
        private static readonly List<string> Calls = new();

        private readonly List<GameObject> _objects = new();

        [SetUp]
        public void SetUp() {
            Calls.Clear();
        }

        [TearDown]
        public void TearDown() {
            foreach (GameObject obj in _objects) {
                if (obj) Object.DestroyImmediate(obj);
            }

            _objects.Clear();
        }

        private T Create<T>(string name) where T : MonoBehaviour {
            GameObject obj = new GameObject(name);
            _objects.Add(obj);
            T component = obj.AddComponent<T>();
            component.name = name;
            return component;
        }

        [Test]
        public void Run_EnablesEachComponentRightAfterItsAwake_ThenStartsAll() {
            RecordingComponent a = Create<RecordingComponent>("A");
            RecordingComponent b = Create<RecordingComponent>("B");

            PlayModeStartup.Run(new MonoBehaviour[] { a, b });

            CollectionAssert.AreEqual(new[] {
                "A.Awake", "A.Enable",
                "B.Awake", "B.Enable",
                "A.Start", "B.Start",
            }, Calls);
        }

        [Test]
        public void Run_DisabledComponent_OnlyGetsAwake() {
            RecordingComponent a = Create<RecordingComponent>("A");
            a.enabled = false;

            PlayModeStartup.Run(new MonoBehaviour[] { a });

            CollectionAssert.AreEqual(new[] { "A.Awake" }, Calls);
        }

        [Test]
        public void Run_ComponentDisabledByAnEarlierPass_SkipsLaterPasses() {
            DisablingComponent a = Create<DisablingComponent>("A");
            RecordingComponent b = Create<RecordingComponent>("B");

            PlayModeStartup.Run(new MonoBehaviour[] { a, b });

            // A is disabled while handling its Awake, so it gets neither Enable nor Start.
            CollectionAssert.AreEqual(new[] { "A.Awake", "B.Awake", "B.Enable", "B.Start" }, Calls);
        }

        [Test]
        public void Run_OnlyImplementedMethodsDoAnything() {
            StartOnlyComponent a = Create<StartOnlyComponent>("A");

            Assert.DoesNotThrow(() => PlayModeStartup.Run(new MonoBehaviour[] { a }));

            CollectionAssert.AreEqual(new[] { "A.Start" }, Calls);
        }

        [Test]
        public void Run_SkipsComponentsWithoutTheInterface() {
            PlainComponent plain = Create<PlainComponent>("Plain");
            RecordingComponent a = Create<RecordingComponent>("A");

            PlayModeStartup.Run(new MonoBehaviour[] { plain, a });

            CollectionAssert.AreEqual(new[] { "A.Awake", "A.Enable", "A.Start" }, Calls);
        }

        [Test]
        public void Run_SkipsNullAndDestroyedComponents() {
            RecordingComponent destroyed = Create<RecordingComponent>("Destroyed");
            RecordingComponent a = Create<RecordingComponent>("A");
            Object.DestroyImmediate(destroyed.gameObject);

            Assert.DoesNotThrow(() => PlayModeStartup.Run(new MonoBehaviour[] { null, destroyed, a }));

            CollectionAssert.AreEqual(new[] { "A.Awake", "A.Enable", "A.Start" }, Calls);
        }

        [Test]
        public void Run_ExceptionInOneComponent_DoesNotStopTheOthers() {
            ThrowingComponent thrower = Create<ThrowingComponent>("Thrower");
            RecordingComponent a = Create<RecordingComponent>("A");

            LogAssert.Expect(LogType.Exception, new System.Text.RegularExpressions.Regex("Thrower failed"));
            PlayModeStartup.Run(new MonoBehaviour[] { thrower, a });

            CollectionAssert.AreEqual(new[] { "A.Awake", "A.Enable", "A.Start" }, Calls);
        }

        [Test]
        public void Run_NoComponents_DoesNothing() {
            Assert.DoesNotThrow(() => PlayModeStartup.Run(Array.Empty<MonoBehaviour>()));
            Assert.IsEmpty(Calls);
        }

        [Test]
        public void IsSceneReloadDisabled_MatchesEditorSettings() {
            bool expected = UnityEditor.EditorSettings.enterPlayModeOptionsEnabled &&
                            (UnityEditor.EditorSettings.enterPlayModeOptions &
                             UnityEditor.EnterPlayModeOptions.DisableSceneReload) != 0;

            Assert.AreEqual(expected, PlayModeStartup.IsSceneReloadDisabled);
        }

        private class RecordingComponent : MonoBehaviour, IPlayModeStartup {
            public void PlayModeAwake() => Calls.Add($"{name}.Awake");
            public void PlayModeEnable() => Calls.Add($"{name}.Enable");
            public void PlayModeStart() => Calls.Add($"{name}.Start");
        }

        private class DisablingComponent : MonoBehaviour, IPlayModeStartup {
            public void PlayModeAwake() {
                Calls.Add($"{name}.Awake");
                enabled = false;
            }

            public void PlayModeEnable() => Calls.Add($"{name}.Enable");
            public void PlayModeStart() => Calls.Add($"{name}.Start");
        }

        private class StartOnlyComponent : MonoBehaviour, IPlayModeStartup {
            public void PlayModeStart() => Calls.Add($"{name}.Start");
        }

        private class PlainComponent : MonoBehaviour { }

        private class ThrowingComponent : MonoBehaviour, IPlayModeStartup {
            public void PlayModeAwake() => throw new InvalidOperationException($"{name} failed");
        }
    }
}
