using System;
using UnityEngine;

namespace VisualScript.Runtime.Functions
{
    [Serializable]
    public class FunctionParameters
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeReference] private FunctionParameter[] m_Parameters;

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameters()
        {
            this.m_Parameters = Array.Empty<FunctionParameter>();
        }

        public FunctionParameters(params FunctionParameter[] parameters)
        {
            this.m_Parameters = parameters;
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public void Write(Args caller, Args function)
        {
            foreach (FunctionParameter parameter in this.m_Parameters)
            {
                parameter?.Write(caller, function);
            }
        }
    }
}