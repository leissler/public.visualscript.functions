using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Game Object")]
    [Category("Game Object")]

    [Description("Passes a Game Object value to the Function")]
    [Image(typeof(IconCubeOutline), ColorTheme.Type.TextLight)]

    [Serializable]
    public class FunctionParameterGameObject : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetGameObject m_Value = new GetGameObject();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterGameObject()
        { }

        public FunctionParameterGameObject(string name, GetGameObject value) : base(name)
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