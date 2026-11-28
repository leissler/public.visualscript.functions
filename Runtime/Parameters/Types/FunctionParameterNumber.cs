using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Number")]
    [Category("Number")]

    [Description("Passes a Number value to the Function")]
    [Image(typeof(IconNumber), ColorTheme.Type.Teal)]

    [Serializable]
    public class FunctionParameterNumber : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetNumber m_Value = new GetNumber();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterNumber()
        { }

        public FunctionParameterNumber(string name, GetNumber value) : base(name)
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