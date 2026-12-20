using LocoSim.Implementations;
using UnityEngine;

namespace DT4000.Importer
{
    internal class CurrentLimiter : SimComponent
    {
        public readonly PortReference currentLimitOut;
        public readonly PortReference currentLimitValueIn;

        public readonly Port currentLimitFromGadget;

        public CurrentLimiter(CurrentLimiterDefinitionInternal def)
        : base(def.ID)
        {
            currentLimitOut = AddPortReference(def.currentLimitOut);
            currentLimitValueIn = AddPortReference(def.currentLimitValueIn);

            currentLimitFromGadget = AddPort(def.currentLimitFromGadget);
        }

        public override void Tick(float delta)
        {
            float inputLimit = currentLimitValueIn.Value;
            float gadgetLimit = currentLimitFromGadget.Value;

            if (inputLimit == 0f) inputLimit = float.PositiveInfinity;
            if (gadgetLimit == 0f) gadgetLimit = float.PositiveInfinity;

            currentLimitOut.Value = Mathf.Min(inputLimit, gadgetLimit);
        }
    }
}
