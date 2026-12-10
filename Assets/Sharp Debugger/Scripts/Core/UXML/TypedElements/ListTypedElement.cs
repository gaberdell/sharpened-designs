using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Sharp.Core.UXML.TypedElements
{
    /// <summary>
    /// Typed element used to represent list-typed values.
    /// Wraps around a <see cref="ListView"/> of <see cref="GenericValueVisualElement"/>.
    /// </summary>
    internal class ListTypedElement : AbstractTypedElement
    {
        /// <summary>
        /// Strongly typed wrapper around <see cref="AbstractTypedElement.visual_element"/>.
        /// </summary>
        public new ListView visual_element => base.visual_element as ListView;

        /// <summary>
        /// Cache of the element type that we have bound to.
        /// </summary>
        private Type _element_type;

        /// <summary>
        /// A hash of the contents of the value that was previously assigned into this typed element.
        /// Used to prevent a full rebuild of the list UI every time its value is assigned, in the common
        /// case that the list's contents remained the same frame over frame.
        /// </summary>
        private int _previous_sequence_hash;

        public ListTypedElement(ListView visual_element)
            : base(visual_element)
        {
            visual_element.makeItem = () => new GenericValueVisualElement();
            visual_element.bindItem = (element, index) =>
            {
                var generic_element = element as GenericValueVisualElement;
                var typed_element = generic_element.typed_element;

                var value = visual_element.itemsSource[index];

                typed_element.TrySetValue(value, _element_type);
            };
        }

        public override bool Supports(Type value_type)
        {
            return typeof(IList).IsAssignableFrom(value_type);
        }

        protected override void SetValue(object value, Type value_type)
        {
            // Optimization; do not refresh list items unless the contents of the list has changed //
            var new_sequence_hash = 0;
            var value_list = value as IList;
            if (value_list != null)
            {
                foreach (var item in value_list)
                {
                    new_sequence_hash = HashCode.Combine(new_sequence_hash, item?.GetHashCode());
                }
            }

            if (_previous_sequence_hash != new_sequence_hash)
            {
                if (value_list != null)
                {
                    visual_element.itemsSource = value_list;
                }
                else
                {
                    visual_element.itemsSource = Array.Empty<object>();
                }

                visual_element.Rebuild();
            }

            _previous_sequence_hash = new_sequence_hash;
        }

        protected override void UpdateType(Type value_type)
        {
            // Get the element type of the list we are being bound to //
            _element_type = typeof(object);
            var interfaces = value_type.GetInterfaces();

            foreach (var iface in interfaces)
            {
                if (iface.IsConstructedGenericType)
                {
                    var generic_type_def = iface.GetGenericTypeDefinition();
                    if (generic_type_def == typeof(IList<>) || generic_type_def == typeof(IReadOnlyList<>))
                    {
                        var generic_args = iface.GetGenericArguments();
                        _element_type = generic_args[0];
                    }
                }
            }
        }
    }
}
