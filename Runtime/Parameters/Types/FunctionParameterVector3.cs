using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Vector3")]
    [Category("Vector3")]

    [Description("Passes a Vector3 value to the Function")]
    [Image(typeof(IconVector3), ColorTheme.Type.Lime)]

    [Serializable]
    public class FunctionParameterVector3 : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetVector3 m_Value = new GetVector3();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterVector3()
        { }

        public FunctionParameterVector3(string name, GetVector3 value) : base(name)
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