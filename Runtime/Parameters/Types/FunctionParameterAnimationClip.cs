using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Animation Clip")]
    [Category("Animation Clip")]

    [Description("Passes a Animation Clip value to the Function")]
    [Image(typeof(IconAnimationClip), ColorTheme.Type.Teal)]

    [Serializable]
    public class FunctionParameterAnimationClip : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetAnimationClip m_Value = new GetAnimationClip();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterAnimationClip()
        { }

        public FunctionParameterAnimationClip(string name, GetAnimationClip value) : base(name)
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