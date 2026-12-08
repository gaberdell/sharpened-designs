using UnityEngine;

namespace Sharp
{
    /// <summary>
    /// Entrypoint class for the sharp debugger which ensures that the debugger prefab is
    /// loaded, without requiring the user to place the prefab in their scenes.
    /// </summary>
    internal static class SharpEntryPoint
    {
        /// <summary>
        /// The function to spawn the debugger prefab.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void EntryPoint()
        {
            var prefab = Resources.Load<GameObject>("[[Sharp Debugger]]");
            var instance = GameObject.Instantiate(prefab);
            GameObject.DontDestroyOnLoad(instance);

            instance.name = prefab.name;
        }
    }
}
