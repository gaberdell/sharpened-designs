using UnityEngine;
using UnityEngine.UIElements;

namespace Sharp.Tabs.Hierarchy 
{
    [UxmlElement]
    internal partial class HierarchyComponent : VisualElement 
    {
        public Label label;

        public HierarchyComponent() 
        { 
            var template = Resources.Load<VisualTreeAsset>("[[Sharp Debugger]] HierarchyComponent");
            template.CloneTree(this);

            label = this.Q<Label>();
        }
    }
}
