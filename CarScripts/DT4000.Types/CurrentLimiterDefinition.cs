using CCL.Types.Proxies.Ports;
using System.Collections.Generic;

namespace DT4000.Types
{
    public class CurrentLimiterDefinition : SimComponentDefinitionProxy
    {
        public override IEnumerable<PortReferenceDefinition> ExposedPortReferences =>
        [
            new PortReferenceDefinition(DVPortValueType.AMPS, "CURRENT_LIMIT_OUT", writeAllowed: true),
            new PortReferenceDefinition(DVPortValueType.GENERIC, "CURRENT_LIMIT_VALUE_IN")
        ];

        public override IEnumerable<PortDefinition> ExposedPorts =>
        [
            new PortDefinition(DVPortType.EXTERNAL_IN, DVPortValueType.AMPS, "CURRENT_LIMIT_GADGET_EXT_IN")
        ];
    }
}
