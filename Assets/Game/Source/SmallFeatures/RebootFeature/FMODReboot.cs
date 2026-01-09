using FMODUnity;

namespace Game.Source.SmallFeatures
{
    public class FMODReboot : Rebootable
    {
        private StudioEventEmitter _emitter;
        public override void Init()
        {
            _emitter = GetComponent<StudioEventEmitter>();
        }

        public override void Reboot()
        {
            _emitter.Play();
        }
    }
}