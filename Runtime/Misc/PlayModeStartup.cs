// This file is part of the Infohazard.Core package.
// Copyright (c) 2026-present Val Miller (Infohazard Games).

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Infohazard.Core {
    /// <summary>
    /// Implemented by components that run in edit mode (<see cref="ExecuteAlways"/> or
    /// <see cref="ExecuteInEditMode"/>) and set themselves up differently when playing.
    /// </summary>
    /// <remarks>
    /// When "Disable Scene Reload" is on for entering play mode, Unity doesn't recreate the objects in the open
    /// scenes. Components that already ran in edit mode don't get Awake, OnEnable or Start again, so anything they
    /// only do while playing (for example after checking <see cref="Application.isPlaying"/>) would never happen.
    /// <see cref="PlayModeStartup"/> calls these methods for such components when play mode starts, after Awake and
    /// OnEnable have run for all other objects and before any Start. As in Unity, each component's
    /// <see cref="PlayModeEnable"/> is called right after its own <see cref="PlayModeAwake"/>, before the next
    /// component's. They are only called in the Editor, for components that were already awake, and only when scene
    /// reload is disabled.
    /// All methods have empty default implementations, so implement only the ones that are needed.
    /// <para>
    /// Keep the real setup in Awake, OnEnable and Start, and have these methods call them, for example
    /// <c>void IPlayModeStartup.PlayModeAwake() => Awake();</c>. Unity only knows about the lifecycle methods, so
    /// they are what runs in a build, when scenes are reloaded, and for objects that are loaded or spawned while
    /// playing. These methods are only for the one case where Unity won't call them again, and calling the real
    /// methods keeps a single copy of the logic. Calling them works even when they check
    /// <see cref="Application.isPlaying"/>, because it is already true when these are called. The methods don't
    /// have to be one-to-one, for example PlayModeEnable can call OnDisable before OnEnable to clear what edit mode
    /// left behind.
    /// </para>
    /// </remarks>
    public interface IPlayModeStartup {
        /// <summary>
        /// Do what Awake does when playing. Called for every component on an active GameObject.
        /// </summary>
        void PlayModeAwake() { }

        /// <summary>
        /// Do what OnEnable does when playing. Called right after <see cref="PlayModeAwake"/> on the same component,
        /// unless the component is disabled (including if it disabled itself in <see cref="PlayModeAwake"/>).
        /// </summary>
        void PlayModeEnable() { }

        /// <summary>
        /// Do what Start does when playing. Called for enabled components, after all components have had
        /// <see cref="PlayModeAwake"/> and <see cref="PlayModeEnable"/>.
        /// </summary>
        void PlayModeStart() { }
    }

    /// <summary>
    /// Runs <see cref="IPlayModeStartup"/> for components in the open scenes when play mode is entered with
    /// scene reload disabled.
    /// </summary>
    public static class PlayModeStartup {
        /// <summary>
        /// Whether the Editor will enter play mode without reloading the scenes. Always false in a build.
        /// </summary>
        public static bool IsSceneReloadDisabled {
            get {
#if UNITY_EDITOR
                return UnityEditor.EditorSettings.enterPlayModeOptionsEnabled &&
                       (UnityEditor.EditorSettings.enterPlayModeOptions &
                        UnityEditor.EnterPlayModeOptions.DisableSceneReload) != 0;
#else
                return false;
#endif
            }
        }

        /// <summary>
        /// Call <see cref="IPlayModeStartup"/> on the given components in the order Unity uses: each component gets
        /// Awake then Enable one after the other, and only once all of them have, each gets Start.
        /// </summary>
        /// <remarks>
        /// This is called automatically when play mode starts, and typically shouldn't be called otherwise.
        /// Components that don't implement the interface, or have been destroyed, are skipped.
        /// An exception in one component is logged and doesn't stop the others.
        /// </remarks>
        /// <param name="components">The components to start up.</param>
        public static void Run(IEnumerable<MonoBehaviour> components) {
            List<(MonoBehaviour component, IPlayModeStartup startup)> targets = new();
            foreach (MonoBehaviour component in components) {
                // Destroyed components, and ones with a missing script, are null.
                if (!component || component is not IPlayModeStartup startup) continue;
                targets.Add((component, startup));
            }

            foreach ((MonoBehaviour component, IPlayModeStartup startup) in targets) {
                Call(component, startup.PlayModeAwake);

                // As with OnEnable, a component that disabled itself (or was destroyed) in Awake isn't enabled.
                if (component && component.enabled) Call(component, startup.PlayModeEnable);
            }

            foreach ((MonoBehaviour component, IPlayModeStartup startup) in targets) {
                if (component && component.enabled) Call(component, startup.PlayModeStart);
            }
        }

        private static void Call(MonoBehaviour component, Action action) {
            if (!component) return;

            try {
                action();
            } catch (Exception e) {
                Debug.LogException(e, component);
            }
        }

#if UNITY_EDITOR
        // After Awake and OnEnable have run for the objects in the open scenes, and before any Start.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void RunWhenPlayModeStarts() {
            if (!IsSceneReloadDisabled) return;

            // Inactive objects haven't had their Awake yet, and will as normal when they are activated.
            Run(UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude));
        }
#endif
    }
}
