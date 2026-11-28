using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Material")]
    [Category("Material")]

    [Description("Passes a Material value to the Function")]
    [Image(typeof(IconMaterial), ColorTheme.Type.Blue)]

    [Serializable]
    public class FunctionParameterMaterial : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetMaterial m_Value = new GetMaterial();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterMaterial()
        { }

        public FunctionParameterMaterial(string name, GetMaterial value) : base(name)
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