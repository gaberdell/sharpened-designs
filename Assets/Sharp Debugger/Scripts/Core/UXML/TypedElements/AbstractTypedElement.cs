using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Sharp.Core.UXML.TypedElements
{
    /// <summary>
    /// Base class for a UI element which represents some typed data which can be bound to.
    /// Composed together to form the generic value element widget.
    /// </summary>
    internal abstract class AbstractTypedElement
    {
        /// <summary>
        /// A sentinel object used to ensure that the 'last set value' is never equal to
        /// the first value set into this element.
        /// </summary>
        private static readonly object _sentinel = new();

        /// <summary>
        /// The visual element underlying this widget.
        /// </summary>
        public VisualElement visual_element { get; }

        /// <summary>
        /// The type of data that was last assigned to this element.
        /// </summary>
        private Type _last_set_value_type;
        /// <summary>
        /// The value that was lsat assigned to this element.
        /// </summary>
        protected object _last_set_value { get; private set; } = _sentinel;

        public AbstractTypedElement(VisualElement visual_element)
        {
            this.visual_element = visual_element;
        }

        /// <summary>
        /// Attempt to assign the provided value to this widget.
        /// Returns 'true' if assignment was successful, and returns 'false'
        /// and hides the underlying UI element if the assignment failed.
        /// </summary>
        public bool TrySetValue(object value, Type value_type = null)
        {
            value_type ??= value?.GetType();
            var shown = Supports(value_type);

            // Optimization; only update value if it has changed //
            if (object.Equals(_last_set_value, value))
            {
                return shown;
            }

            if (shown)
            {
                // Optimization; only update style if needed //
                if (visual_element.style.display != DisplayStyle.Flex)
                {
                    visual_element.style.display = DisplayStyle.Flex;
                }

                if(_last_set_value_type != value_type)
                {
                    _last_set_value_type = value_type;
                    UpdateType(value_type);
                }

                SetValue(value, value_type);

                _last_set_value_type = value_type;
            }
            else
            {
                // Optimization; only update style if needed //
                if (visual_element.style.display != DisplayStyle.None)
                {
                    visual_element.style.display = DisplayStyle.None;
                }
            }

            _last_set_value = value;
            return shown;
        }

        /// <summary>
        /// Determine if the provided data type can be assigned into this widget.
        /// </summary>
        public abstract bool Supports(Type value_type);
        /// <summary>
        /// Implementation of setting the value within this widget; only called
        /// if <see cref="Supports(Type)"/> returned true for <paramref name="value_type"/>.
        /// </summary>
        protected abstract void SetValue(object value, Type value_type);
        /// <summary>
        /// Callback used when the type of value assigned to this widget has changed after
        /// verifying <see cref="Supports(Type)"/> but before calling <see cref="SetValue(object, Type)"/>.
        /// </summary>
        protected abstract void UpdateType(Type new_value_type);
    }
}
