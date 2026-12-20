using DT4000.Types;
using LocoSim.Definitions;
using LocoSim.Implementations;

namespace DT4000.Importer
{
    [MapsFrom(typeof(HornDualToneDefinition))]
    internal class HornDualToneDefinitionInternal : SimComponentDefinition
    {
        public string PowerFuseId = string.Empty;

        public readonly PortReferenceDefinition hornControlReader = new(PortValueType.CONTROL, "HORN_CONTROL");

        public readonly PortDefinition hornReadOut = new(PortType.READONLY_OUT, PortValueType.CONTROL, "HORN");

        public override SimComponent InstantiateImplementation()
        {
            return new HornDualTone(this);
        }
    }
}
