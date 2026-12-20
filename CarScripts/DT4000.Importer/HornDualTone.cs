using LocoSim.Implementations;

namespace DT4000.Importer
{
    internal class HornDualTone : SimComponent
    {
        public readonly FuseReference powerFuseRef;

        public readonly PortReference hornControlReader;

        public readonly Port hornReadOut;

        public HornDualTone(HornDualToneDefinitionInternal hDef)
        : base(hDef.ID)
        {
            powerFuseRef = AddFuseReference(hDef.PowerFuseId);
            hornControlReader = AddPortReference(hDef.hornControlReader);
            hornReadOut = AddPort(hDef.hornReadOut);

            Main.LogWarning("Activating horn dual tone");
        }

        public override void Tick(float delta)
        {
            float num = hornControlReader.Value;
            num = num * 2f - 1f;
            hornReadOut.Value = powerFuseRef.ProcessInput(num);
        }
    }
}
