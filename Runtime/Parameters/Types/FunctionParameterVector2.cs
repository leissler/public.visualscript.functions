using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Vector2")]
    [Category("Vector2")]

    [Description("Passes a Vector2 value to the Function")]
    [Image(typeof(IconVector2), ColorTheme.Type.Lime)]

    [Serializable]
    public class FunctionParameterVector2 : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetVector2 m_Value = new GetVector2();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterVector2()
        { }

        public FunctionParameterVector2(string name, GetVector2 value) : base(name)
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