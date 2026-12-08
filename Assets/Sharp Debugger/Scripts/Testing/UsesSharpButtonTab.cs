using UnityEngine;
using Sharp.Tabs.ObjectButton;
using System.Collections.Generic;

namespace Sharp.Testing
{
    /// <summary>
    /// Used to test if ObjectButton works
    /// </summary>
    internal class UsesSharpButtonTab : MonoBehaviour
    {
        [SharpButton]
        public void TestMessage() 
        {
            Debug.Log("Print Message!");
        }

        public List<Quaternion> k;
    }
}
