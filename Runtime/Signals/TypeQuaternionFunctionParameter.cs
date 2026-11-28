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
    [Image(typeof(IconQuaternion), ColorTheme.Type.Lime, typeof(BadgeEnterRight))]

    [Keywords("Function", "Parameter", "Argument", "Input", "Call", "Run")]

    [Serializable]
    public class TypeQuaternionFunctionParameter : TypeQuaternion
    {
        [SerializeField] private FunctionParameterName m_Name = new FunctionParameterName();

        public TypeQuaternionFunctionParameter()
        { }

        public TypeQuaternionFunctionParameter(string name)
        {
            this.m_Name = new FunctionParameterName(name);
        }

        public override Quaternion Get(Args args)
        {
            return args.TryConvertParameter(this.m_Name.Id, out Quaternion value) ? value : default;
        }

        public override string ToString()
        {
            return this.m_Name.ToString();
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}