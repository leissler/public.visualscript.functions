using UnityEditor;
using UnityEngine.UIElements;
using VisualScript.Runtime.Functions;

namespace VisualScript.Editor.Functions
{
    [CustomPropertyDrawer(typeof(FunctionParameter), true)]
    public class FunctionParameterDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement root = new VisualElement();
            SerializationUtils.CreateProperties(root, property);

            return root;
        }
    }
}