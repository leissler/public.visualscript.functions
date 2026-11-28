using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Scriptable Object")]
    [Category("Scriptable Object")]

    [Description("Passes a Scriptable Object value to the Function")]
    [Image(typeof(IconCubeOutline), ColorTheme.Type.Blue)]

    [Serializable]
    public class FunctionParameterScriptableObject : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetScriptableObject m_Value = new GetScriptableObject();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterScriptableObject()
        { }

        public FunctionParameterScriptableObject(string name, GetScriptableObject value) : base(name)
        {
            this.m_Value = value;
        }

        // OVERRIDE METHODS: ----------------------------------------------------------------------

        protected override void Write(PropertyName id, Args caller, Args function)
        {
            function.SetParameter(id, this.m_Value.Get(caller));
        }
    }
}