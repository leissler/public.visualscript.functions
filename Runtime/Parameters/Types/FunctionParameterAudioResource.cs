using System;
using UnityEngine;
using UnityEngine.Audio;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Title("Audio Resource")]
    [Category("Audio Resource")]

    [Description("Passes a Audio Resource value to the Function")]
    [Image(typeof(IconAudioClip), ColorTheme.Type.Yellow)]

    [Serializable]
    public class FunctionParameterAudioResource : FunctionParameter
    {
        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private GetAudioResource m_Value = new GetAudioResource();

        // PROPERTIES: ----------------------------------------------------------------------------

        protected override string Value => this.m_Value.ToString();

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterAudioResource()
        { }

        public FunctionParameterAudioResource(string name, GetAudioResource value) : base(name)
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