using System;
using UnityEngine;
using VisualScript.Icons;

namespace VisualScript.Runtime.Functions
{
    [Get]

    [ScopeByType(typeof(Function))]

    [Title("Function Parameter")]
    [Category("Parameters/Function Parameter")]

    [Description("The value that Run Function passed to this Function under a name")]
    [Image(typeof(IconTexture), ColorTheme.Type.Blue, typeof(BadgeEnterRight))]

    [Keywords("Function", "Parameter", "Argument", "Input", "Call", "Run")]

    [Serializable]
    public class TypeTextureFunctionParameter : TypeTexture
    {
        [SerializeField] private FunctionParameterName m_Name = new FunctionParameterName();

        public TypeTextureFunctionParameter()
        { }

        public TypeTextureFunctionParameter(string name)
        {
            this.m_Name = new FunctionParameterName(name);
        }

        public override Texture Get(Args args)
        {
            return args.TryConvertParameter(this.m_Name.Id, out Texture value) ? value : default;
        }

        public override string ToString()
        {
            return this.m_Name.ToString();
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}