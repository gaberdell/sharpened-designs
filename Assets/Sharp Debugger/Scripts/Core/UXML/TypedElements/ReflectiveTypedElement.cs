using System;
using System.Reflection;
using UnityEngine.UIElements;

namespace Sharp.Core.UXML.TypedElements
{
    /// <summary>
    /// Typed element used to represent any value types that are natively supported by UXML.
    /// Wraps around any <see cref="VisualElement"/> with a settable property that controls its displayed value.
    /// </summary>
    internal class ReflectiveTypedElement : AbstractTypedElement
    {
        /// <summary>
        /// Reflective reference to the 'value' property of the underlying visual element.
        /// </summary>
        private readonly PropertyInfo _value_property;
        /// <summary>
        /// Reflective reference to the type of the underlying visual element.
        /// </summary>
        private readonly Type _value_type;

        public ReflectiveTypedElement(VisualElement inner_element, string property_name = "value")
            : base(inner_element)
        {
            // Throw an error early if the property provided could not be found //
            _value_property = inner_element.GetType().GetProperty(property_name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) 
                ?? throw new InvalidOperationException($"Type {inner_element.GetType()} does not contain a property '{property_name}'");
            _value_type = _value_property.PropertyType;
        }

        public override bool Supports(Type value_type)
        {
            return _value_type == value_type;
        }

        protected override void SetValue(object value, Type value_type)
        {
            // Will throw on type mismatch.
            _value_property.SetValue(visual_element, value);
        }

        protected override void UpdateType(Type value_type)
        {
            // Nothing to do; we assume that the visual_element already takes
            // care of initializing data for its associated type
        }
    }
}
