using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Texture")]
    [Category("Texture")]

    [Description("Passes a Texture value to the Function")]
    [Image(typeof(IconTexture), ColorTheme.Type.Blue)]

    [Serializable]
    public class FunctionParameterTexture : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetTexture m_Value = new GetTexture();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterTexture()
        { }

        public FunctionParameterTexture(string name, GetTexture value) : base(name)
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