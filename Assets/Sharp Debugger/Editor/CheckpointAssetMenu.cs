using Sharp.Tabs.Checkpoint;
using UnityEditor;
using UnityEngine;

namespace Sharp.Editor
{
    /// <summary>
    /// Editor hook to provide an easy way to create a new checkpoint in-scene.
    /// </summary>
    internal class CheckpointAssetMenu
    {
        [MenuItem("GameObject/Sharp Debugger/Checkpoint", false, 100_000)]
        public static void CreateCheckpoint(MenuCommand menuCommand)
        {
            var new_game_object = new GameObject("New Checkpoint");
            new_game_object.AddComponent<Checkpoint>();

            GameObjectUtility.SetParentAndAlign(new_game_object, menuCommand.context as GameObject);

            Undo.RegisterCreatedObjectUndo(new_game_object, "Create Sharp Debugger Checkpoint");
            Selection.activeGameObject = new_game_object;
        }
    }
}
