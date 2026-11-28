using UnityEditor;
using UnityEngine.UIElements;
using VisualScript.Runtime.Functions;

namespace VisualScript.Editor.Functions
{
    [CustomPropertyDrawer(typeof(FunctionParameters))]
    public class FunctionParametersDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty parameters = property.FindPropertyRelative("m_Parameters");
            return new ContentListFieldProperty(parameters, typeof(FunctionParameter), true, false);
        }
    }
}