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
    [Image(typeof(IconVector3), ColorTheme.Type.Lime, typeof(BadgeEnterRight))]

    [Keywords("Function", "Parameter", "Argument", "Input", "Call", "Run")]

    [Serializable]
    public class TypeVector3FunctionParameter : TypeVector3
    {
        [SerializeField] private FunctionParameterName m_Name = new FunctionParameterName();

        public TypeVector3FunctionParameter()
        { }

        public TypeVector3FunctionParameter(string name)
        {
            this.m_Name = new FunctionParameterName(name);
        }

        public override Vector3 Get(Args args)
        {
            return args.TryConvertParameter(this.m_Name.Id, out Vector3 value) ? value : default;
        }

        public override string ToString()
        {
            return this.m_Name.ToString();
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}