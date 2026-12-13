// This file is part of the Infohazard.Core package.
// Copyright (c) 2026-present Val Miller (Infohazard Games).

using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Infohazard.Core {
    public class SingletonBase : MonoBehaviour {
        public virtual void Initialize() { }
    }

    /// <summary>
    /// Base class that makes it easier to write scripts that always have exactly one instance.
    /// </summary>
    /// <remarks>
    /// You can inherit from this script in managers or other scripts.
    /// You must still place the script on a GameObject in the scene.
    /// A static <see cref="Instance"/> accessor is automatically provided,
    /// which will do a lazy search for the correct instance the first time it is used,
    /// or if the previous instance was destroyed.
    /// After that it will just return a cached instance.
    /// </remarks>
    /// <typeparam name="T">Pass the name of the inheriting class here to set the type of <see cref="Instance"/>.</typeparam>
    [NoAutoStaticsCleanup]
    public class Singleton<T> : SingletonBase where T : SingletonBase {
        private static T _instance;

        /// <summary>
        /// Reset all static state of this singleton type to its initial values.
        /// </summary>
        /// <remarks>
        /// This exists for unit tests and editor tooling (such as entering play mode without a domain reload).
        /// It typically should not be called from game code.
        /// </remarks>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetStaticState() {
            _instance = null;
        }

        /// <summary>
        /// Get the singleton instance of the script.
        /// </summary>
        /// <remarks>
        /// If it hasn't been found yet (or the old instance was destroyed),
        /// will do a search using <c>Object.Find{T}</c>.
        /// Otherwise, it returns the cached instance.
        /// However, it will not create a new instance for you.
        /// </remarks>
        public static T Instance {
            get {
                if (TryFindInstance()) return _instance;

                // Return destroyed instance, which can be used to unsubscribe from events.
                if (!ReferenceEquals(_instance, null)) {
                    return _instance;
                }

                Debug.LogError($"{typeof(T)} instance not found!");
                return null;
            }
        }

        /// <summary>
        /// Get the singleton instance if one exists, without logging an error if it doesn't.
        /// </summary>
        /// <remarks>
        /// Use this for optional singletons. It searches and caches the same way as <see cref="Instance"/>,
        /// but returns false (and null) when there is no live instance, instead of logging an error or returning a
        /// destroyed instance.
        /// </remarks>
        /// <param name="instance">The live instance, or null.</param>
        /// <returns>Whether a live instance exists.</returns>
        public static bool TryGetInstance(out T instance) {
            instance = TryFindInstance() ? _instance : null;
            return instance != null;
        }

        private static bool TryFindInstance() {
            if (_instance != null) return true;

            T newInstance = FindAnyObjectByType<T>();
            if (newInstance == null) return false;

            _instance = newInstance;
            _instance.Initialize();
            return true;
        }
    }
}
