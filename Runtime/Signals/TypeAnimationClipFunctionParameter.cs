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
    [Image(typeof(IconAnimationClip), ColorTheme.Type.Teal, typeof(BadgeEnterRight))]

    [Keywords("Function", "Parameter", "Argument", "Input", "Call", "Run")]

    [Serializable]
    public class TypeAnimationClipFunctionParameter : TypeAnimationClip
    {
        [SerializeField] private FunctionParameterName m_Name = new FunctionParameterName();

        public TypeAnimationClipFunctionParameter()
        { }

        public TypeAnimationClipFunctionParameter(string name)
        {
            this.m_Name = new FunctionParameterName(name);
        }

        public override AnimationClip Get(Args args)
        {
            return args.TryConvertParameter(this.m_Name.Id, out AnimationClip value) ? value : default;
        }

        public override string ToString()
        {
            return this.m_Name.ToString();
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}