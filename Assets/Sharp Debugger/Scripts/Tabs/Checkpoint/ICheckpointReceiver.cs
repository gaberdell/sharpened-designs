using UnityEngine;

namespace Sharp.Tabs.Checkpoint
{
    /// <summary>
    /// Callback endpoint for when a checkpoint is selected.
    /// If a component on the 'player' object implements this interface,
    /// its <see cref="OnCheckpointStart(GameObject)"/> will be executed
    /// when a checkpoint is clicked from the checkpoints tab. The provided
    /// game object refers to the game object which has the <see cref="Checkpoint"/>
    /// component that declares the checkpoint that was clicked.
    /// </summary>
    public interface ICheckpointReceiver
    {
        /// <summary>
        /// Invoked when a checkpoint is selected.
        /// </summary>
        void OnCheckpointStart(GameObject checkpoint);
    }
}
