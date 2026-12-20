using DT4000.Types;
using LocoSim.Definitions;
using LocoSim.Implementations;

namespace DT4000.Importer
{
    [MapsFrom(typeof(CurrentLimiterDefinition))]
    internal class CurrentLimiterDefinitionInternal : SimComponentDefinition
    {
        public readonly PortReferenceDefinition currentLimitOut = new(PortValueType.AMPS, "CURRENT_LIMIT_OUT", writeAllowed: true);
        public readonly PortReferenceDefinition currentLimitValueIn = new(PortValueType.GENERIC, "CURRENT_LIMIT_VALUE_IN");

        public readonly PortDefinition currentLimitFromGadget = new(PortType.EXTERNAL_IN, PortValueType.AMPS, "CURRENT_LIMIT_GADGET_EXT_IN");

        public override SimComponent InstantiateImplementation()
        {
            return new CurrentLimiter(this);
        }
    }
}
