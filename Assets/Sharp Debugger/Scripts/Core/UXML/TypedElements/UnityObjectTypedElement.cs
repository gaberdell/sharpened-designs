using System;
using System.Text;
using UnityEditor.MemoryProfiler;
using UnityEngine;
using UnityEngine.UIElements;

namespace Sharp.Core.UXML.TypedElements
{
    /// <summary>
    /// Typed element used to represent <see cref="UnityEngine.Object"/>-typed values.
    /// Wraps around a custom visual element hierarchy, defined to contain a <see cref="TextField"/>
    /// labeled 'UObject-Name'.
    /// </summary>
    internal class UnityObjectTypedElement : AbstractTypedElement
    {
        /// <summary>
        /// The text field which will display the object name.
        /// </summary>
        private readonly TextField _name_field;

        public UnityObjectTypedElement(VisualElement visual_element)
            : base(visual_element)
        {
            _name_field = visual_element.Q<TextField>("UObject-Name");
        }

        /// <summary>
        /// Helper function to convert a game object to a readable name.
        /// Will be displayed directly to the user.
        /// </summary>
        private static string GameObjectToString(GameObject game_object)
        {
            var result = new StringBuilder();

            var object_iter = game_object;
            while(object_iter)
            {
                result.Insert(0, $"/{object_iter.name}");
                var parent_transform = object_iter.transform.parent;

                object_iter = parent_transform ? parent_transform.gameObject : null;
            }

            result.Insert(0, $"Scene {game_object.scene.name}");
            result.Insert(0, $"{game_object.name}: ");

            return result.ToString();
        }

        public override bool Supports(Type value_type)
        {
            return typeof(UnityEngine.Object).IsAssignableFrom(value_type);
        }

        protected override void SetValue(object value, Type value_type)
        {
            var text_value = "null";

            // Depending on the type of the data, make a meaningful name //
            if (value is GameObject game_object && game_object)
            {
                text_value = GameObjectToString(game_object);
            }
            else if (value is Component component && component)
            {
                text_value = GameObjectToString(component.gameObject);
            }
            else if (value is UnityEngine.Object uobject && uobject)
            {
                text_value = uobject.name;
            }

            _name_field.value = $"({value_type.Name}) {text_value}";
        }

        protected override void UpdateType(Type value_type)
        {
            // Nothing to do here; we only care about the concrete type once
            // we get to binding an actual value.
        }
    }
}
