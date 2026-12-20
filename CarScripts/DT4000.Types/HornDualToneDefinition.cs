using CCL.Types.Proxies.Ports;
using System.Collections.Generic;

namespace DT4000.Types
{
    public class HornDualToneDefinition : SimComponentDefinitionProxy
    {
        [FuseId]
        public string PowerFuseId = string.Empty;

        public override IEnumerable<PortReferenceDefinition> ExposedPortReferences =>
        [
            new PortReferenceDefinition(DVPortValueType.CONTROL, "HORN_CONTROL", false)
        ];

        public override IEnumerable<PortDefinition> ExposedPorts =>
        [
            new PortDefinition(DVPortType.READONLY_OUT, DVPortValueType.CONTROL, "HORN")
        ];
    }
}
