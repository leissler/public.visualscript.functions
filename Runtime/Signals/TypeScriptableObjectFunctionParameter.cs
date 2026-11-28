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
    [Image(typeof(IconCubeOutline), ColorTheme.Type.Blue, typeof(BadgeEnterRight))]

    [Keywords("Function", "Parameter", "Argument", "Input", "Call", "Run")]

    [Serializable]
    public class TypeScriptableObjectFunctionParameter : TypeScriptableObject
    {
        [SerializeField] private FunctionParameterName m_Name = new FunctionParameterName();

        public TypeScriptableObjectFunctionParameter()
        { }

        public TypeScriptableObjectFunctionParameter(string name)
        {
            this.m_Name = new FunctionParameterName(name);
        }

        public override ScriptableObject Get(Args args)
        {
            return args.TryConvertParameter(this.m_Name.Id, out ScriptableObject value) ? value : default;
        }

        public override string ToString()
        {
            return this.m_Name.ToString();
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}