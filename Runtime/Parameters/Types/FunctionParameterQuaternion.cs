using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Quaternion")]
    [Category("Quaternion")]

    [Description("Passes a Quaternion value to the Function")]
    [Image(typeof(IconQuaternion), ColorTheme.Type.Lime)]

    [Serializable]
    public class FunctionParameterQuaternion : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetQuaternion m_Value = new GetQuaternion();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterQuaternion()
        { }

        public FunctionParameterQuaternion(string name, GetQuaternion value) : base(name)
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