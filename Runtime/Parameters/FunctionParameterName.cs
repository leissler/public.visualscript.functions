using System;
using UnityEngine;

namespace VisualScript.Runtime.Functions
{
    [Serializable]
    public class FunctionParameterName : ISerializationCallbackReceiver
    {
        public const string PREFIX = "vs:function:";

        // EXPOSED MEMBERS: -----------------------------------------------------------------------

        [SerializeField] private string m_Name = string.Empty;

        // MEMBERS: -------------------------------------------------------------------------------

        [NonSerialized] private PropertyName m_Id;
        [NonSerialized] private string m_IdName;

        // PROPERTIES: ----------------------------------------------------------------------------

        public PropertyName Id
        {
            get
            {
                if (!ReferenceEquals(this.m_IdName, this.m_Name))
                {
                    this.m_Id = IdOf(this.m_Name);
                    this.m_IdName = this.m_Name;
                }

                return this.m_Id;
            }
        }

        // CONSTRUCTORS: --------------------------------------------------------------------------

        public FunctionParameterName()
        { }

        public FunctionParameterName(string name)
        {
            this.m_Name = TextUtils.MakeId(name);
        }

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public static PropertyName IdOf(string name)
        {
            return PREFIX + TextUtils.MakeId(name);
        }

        // STRING: --------------------------------------------------------------------------------

        public override string ToString()
        {
            return !string.IsNullOrEmpty(this.m_Name)
                ? this.m_Name
                : TextUtils.TEXT_EMPTY;
        }

        // SERIALIZATION: -------------------------------------------------------------------------

        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
            if (AssemblyUtils.IsReloading) return;
            this.m_Name = TextUtils.MakeId(this.m_Name);
        }

        void ISerializationCallbackReceiver.OnAfterDeserialize()
        { }
    }
}