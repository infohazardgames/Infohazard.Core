// This file is part of the Infohazard.Core package.
// Copyright (c) 2026-present Val Miller (Infohazard Games).

using NUnit.Framework;
using UnityEngine;

namespace Infohazard.Core.Tests.Editor {
    public class UnitTest_SingletonAsset {
        // Never loaded from Resources: every test supplies its instance, so Instance never creates an asset.
        private class TestSingletonAsset : SingletonAsset<TestSingletonAsset> {
            public override string ResourceFolderPath => "Infohazard.Core.Tests/Resources";
            public override string ResourcePath => "TestSingletonAsset.asset";
        }

        private TestSingletonAsset _first;
        private TestSingletonAsset _second;

        [SetUp]
        public void SetUp() {
            _first = ScriptableObject.CreateInstance<TestSingletonAsset>();
            _second = ScriptableObject.CreateInstance<TestSingletonAsset>();
        }

        [TearDown]
        public void TearDown() {
            TestSingletonAsset.ResetStaticState();
            Object.DestroyImmediate(_first);
            Object.DestroyImmediate(_second);
        }

        [Test]
        public void SetInstance_InstanceReturnsIt() {
            TestSingletonAsset.SetInstance(_first);
            Assert.AreSame(_first, TestSingletonAsset.Instance);
        }

        [Test]
        public void SetInstance_ReplacesPreviousInstance() {
            TestSingletonAsset.SetInstance(_first);
            TestSingletonAsset.SetInstance(_second);
            Assert.AreSame(_second, TestSingletonAsset.Instance);
        }
    }
}
