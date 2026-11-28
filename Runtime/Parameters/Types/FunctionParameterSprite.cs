using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Sprite")]
    [Category("Sprite")]

    [Description("Passes a Sprite value to the Function")]
    [Image(typeof(IconSprite), ColorTheme.Type.Purple)]

    [Serializable]
    public class FunctionParameterSprite : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetSprite m_Value = new GetSprite();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterSprite()
        { }

        public FunctionParameterSprite(string name, GetSprite value) : base(name)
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