using UnityEngine;

namespace Sharp.Core
{
    /// <summary>
    /// Base class for all behaviours used in this codebase.
    /// Used to make it more obvious that base functions must be
    /// invoked for overridable unity events.
    /// </summary>
    public class BaseSharpBehaviour : MonoBehaviour
    {
        protected virtual void Awake()
        { }

        protected virtual void Start()
        { }

        protected virtual void OnEnable()
        { }

        protected virtual void OnDisable()
        { }

        protected virtual void OnDestroy()
        { }
    }
}