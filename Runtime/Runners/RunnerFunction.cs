using System;
using UnityEngine;

namespace VisualScript.Runtime.Functions
{
    [Serializable]
    public class RunnerFunction : RunnerInstructions
    {
        // EVENTS: --------------------------------------------------------------------------------

        [field: NonSerialized] public event Action<InstanceInstructions> EventRunInstance;

        // PUBLIC METHODS: ------------------------------------------------------------------------

        public async Awaitable RunInstance(Args args, IdString poolId, ICancelToken cancelToken = null)
        {
            this.RequireTemplate();
            if (this.m_Template.Value.IsEmpty) return;

            bool isAvailable = RunnerPool.Pick(poolId, out InstanceInstructions runner);
            if (!isAvailable || runner == null) runner = this.m_Template.Create();

            try
            {
                this.EventRunInstance?.Invoke(runner);
                await runner.Value.Run(args, cancelToken ?? this);
            }
            finally
            {
                RunnerPool.Return(poolId, runner);
            }
        }
    }
}
