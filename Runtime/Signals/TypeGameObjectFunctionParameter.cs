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
    [Image(typeof(IconCubeOutline), ColorTheme.Type.TextLight, typeof(BadgeEnterRight))]

    [Keywords("Function", "Parameter", "Argument", "Input", "Call", "Run")]

    [Serializable]
    public class TypeGameObjectFunctionParameter : TypeGameObject
    {
        [SerializeField] private FunctionParameterName m_Name = new FunctionParameterName();

        public TypeGameObjectFunctionParameter()
        { }

        public TypeGameObjectFunctionParameter(string name)
        {
            this.m_Name = new FunctionParameterName(name);
        }

        public override GameObject Get(Args args)
        {
            return args.GetParameterGameObject(this.m_Name.Id);
        }

        public override string ToString()
        {
            return this.m_Name.ToString();
        }

        protected override SubscriptionMode Subscription => SubscriptionMode.None;
    }
}