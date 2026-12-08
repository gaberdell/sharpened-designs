using Sharp.Core.UXML.TypedElements;
using System;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace Sharp.Core.UXML
{
    /// <summary>
    /// The UXML element that is used to render information about some arbitrarily typed value.
    /// 
    /// <para>
    /// It is worth noting that this class' methodology of hiding unneeded UI elements
    /// is quite harsh on the garbage collector and on the UI layouting engine.
    /// 
    /// In the future, this implementation should be replaced with one that only instantiates
    /// the relevant visual elements and deletes the rest.
    /// </para>
    /// </summary>
    [UxmlElement]
    internal partial class GenericValueVisualElement : VisualElement
    {
        /// <summary>
        /// Widget used to display a warning if a type cannot currently be
        /// displayed by this widget.
        /// </summary>
        private readonly VisualElement _unsupported;
        /// <summary>
        /// List of all typed elements which comprise this generic value element.
        /// Order determines which typed elements are queried first.
        /// </summary>
        private readonly AbstractTypedElement[] _contained_typed_elements;

        public TypedElement typed_element { get; }

        /// <summary>
        /// Property to get a nice name of the type expected.
        /// </summary>
        private string _type_name => typed_element?._value_type?.Name ?? "null";

        /// <summary>
        /// Display text for the 'unsupported' label.
        /// </summary>
        [CreateProperty]
        private string _unsupported_label => $"Cannot view value of unsupported type {_type_name}";

        public GenericValueVisualElement()
        {
            var template = Resources.Load<VisualTreeAsset>("[[Sharp Debugger]] GenericValue");
            template.CloneTree(this);

            // Populate the list of typed elements from the structure defined in the
            // hand-authored template loaded above.
            _unsupported = this.Q("Unsupported");
            _contained_typed_elements = new AbstractTypedElement[]
            {
                new ReflectiveTypedElement(this.Q<TextField>("String")),
                new UnityObjectTypedElement(this.Q("UObject")),
                new EnumTypedElement(this.Q<DropdownField>("Dropdown")),
                new ReflectiveTypedElement(this.Q<Toggle>("Bool")),
                new ReflectiveTypedElement(this.Q<IntegerField>("Int")),
                new ReflectiveTypedElement(this.Q<LongField>("Long")),
                new ReflectiveTypedElement(this.Q<UnsignedIntegerField>("UInt")),
                new ReflectiveTypedElement(this.Q<UnsignedLongField>("ULong")),
                new ReflectiveTypedElement(this.Q<FloatField>("Float")),
                new ReflectiveTypedElement(this.Q<DoubleField>("Double")),
                new ReflectiveTypedElement(this.Q<Vector2Field>("Vector2")),
                new ReflectiveTypedElement(this.Q<Vector3Field>("Vector3")),
                new ReflectiveTypedElement(this.Q<Vector4Field>("Vector4")),
                new ReflectiveTypedElement(this.Q<Vector2IntField>("Vector2Int")),
                new ReflectiveTypedElement(this.Q<Vector3IntField>("Vector3Int")),
                new ListTypedElement(this.Q<ListView>("List")),
            };

            typed_element = new TypedElement(this);
            _unsupported.dataSource = this;
        }

        public void SetValue(object value, Type expected_value_type)
        {
            if(value != null)
            {
                expected_value_type = value.GetType();
            }

            typed_element.TrySetValue(value, expected_value_type);
        }

        /// <summary>
        /// The <see cref="AbstractTypedElement"/> subclass which underlies every <see cref="GenericValueVisualElement"/>.
        /// Also used when a nested typed element needs to refer to a value with unknown type.
        /// </summary>
        internal class TypedElement : AbstractTypedElement
        {
            private AbstractTypedElement _active_element;
            internal Type _value_type;

            public new GenericValueVisualElement visual_element => base.visual_element as GenericValueVisualElement;

            public TypedElement(GenericValueVisualElement visual_element)
                : base(visual_element)
            { }

            public override bool Supports(Type value_type)
            {
                return true;
            }

            protected override void SetValue(object value, Type value_type)
            {
                _active_element?.TrySetValue(value, value_type);
            }

            protected override void UpdateType(Type value_type)
            {
                // Find the first widget that supports the provided value type
                _active_element = null;
                _value_type = value_type;

                foreach (var element in visual_element._contained_typed_elements)
                {
                    if (element.Supports(value_type))
                    {
                        _active_element = element;
                        break;
                    }
                }

                foreach (var element in visual_element._contained_typed_elements)
                {
                    if(element != _active_element)
                    {
                        element.visual_element.style.display = DisplayStyle.None;
                    }
                }

                // Show the 'unsupported' widget if no other widgets can display the type
                if (_active_element == null)
                {
                    visual_element._unsupported.style.display = DisplayStyle.Flex;
                }
                else
                {
                    visual_element._unsupported.style.display = DisplayStyle.None;
                }
            }
        }
    }
}
