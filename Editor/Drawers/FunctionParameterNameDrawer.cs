using UnityEditor;
using UnityEngine.UIElements;
using VisualScript.Runtime.Functions;

namespace VisualScript.Editor.Functions
{
    [CustomPropertyDrawer(typeof(FunctionParameterName))]
    public class FunctionParameterNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty name = property.FindPropertyRelative("m_Name");
            TextField field = new TextField
            {
                label = property.displayName,
                bindingPath = name.propertyPath
            };

            field.AddToClassList(TextField.alignedFieldUssClassName);
            return field;
        }
    }
}