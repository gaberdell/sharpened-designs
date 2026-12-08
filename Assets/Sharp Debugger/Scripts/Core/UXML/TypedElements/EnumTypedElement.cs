using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Sharp.Core.UXML.TypedElements
{
    /// <summary>
    /// Typed element used to represent enum-typed values.
    /// Wraps around a <see cref="DropdownField"/>.
    /// </summary>
    internal class EnumTypedElement : AbstractTypedElement
    {
        /// <summary>
        /// The index in <see cref="_enum_options"/> where the 'Unknown'
        /// value resides. This value will be displayed if an enum typed value
        /// is not associated with any statically defined enumerators.
        /// </summary>
        public const int UnknownIndex = 0;

        /// <summary>
        /// Strongly typed wrapper around <see cref="AbstractTypedElement.visual_element"/>.
        /// </summary>
        public new DropdownField visual_element => base.visual_element as DropdownField;

        /// <summary>
        /// The list of enumerator names that are provided to the <see cref="DropdownField"/>
        /// as potential options.
        /// </summary>
        private List<string> _enum_options;
        /// <summary>
        /// The list of enumerator values used to determine which index a given value should
        /// be associated with.
        /// </summary>
        private List<int> _enum_values;

        public EnumTypedElement(DropdownField visual_element)
            : base(visual_element)
        {}

        public override bool Supports(Type value_type)
        {
            return value_type.IsEnum;
        }

        protected override void SetValue(object value, Type value_type)
        {
            var index = _enum_values.IndexOf(Convert.ToInt32(value));

            if (index == -1)
            {
                // Fallback to the 'unknown' value we inserted as option zero
                visual_element.index = UnknownIndex;
            }
            else
            {
                // Offset our found index by one to account for the unknown value at zero
                visual_element.index = index + 1;
            }
        }

        protected override void UpdateType(Type value_type)
        {
            _enum_options = Enum.GetNames(value_type).ToList();
            _enum_options.Insert(UnknownIndex, "<Unknown>");

            _enum_values = Enumerable.ToList(
                from e in Enum.GetValues(value_type).Cast<object>()
                select Convert.ToInt32(e));

            visual_element.choices = _enum_options;
            visual_element.index = UnknownIndex;
        }
    }
}
