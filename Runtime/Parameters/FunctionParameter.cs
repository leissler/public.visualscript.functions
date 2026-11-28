using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Parameter")]
    [Image(typeof(IconFunction), ColorTheme.Type.TextLight)]

    [Serializable]
    public abstract class FunctionParameter : ITitle
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private FunctionParameterName m_Name = new FunctionParameterName();

        // PROPERTIES: ----------------------------------------------------------------------------

        string ITitle.GetTitle(GameObject source, int index) => $"Set {this.m_Name} = {this.Value}";

        protected abstract string Value { get; }

        // CONSTRUCTORS: --------------------------------------------------------------------------

        protected FunctionParameter()
        { }

        protected FunctionParameter(string name)
        {
            this.m_Name = new FunctionParameterName(name);
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public void Write(Args caller, Args function)
        {
            this.Write(this.m_Name.Id, caller, function);
        }

        // ABSTRACT METHODS: ----------------------------------------------------------------------

        protected abstract void Write(PropertyName id, Args caller, Args function);
    }
}