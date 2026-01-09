using UnityEngine.Events;

namespace Game.Source.SmallFeatures
{
    public class RebootUnityEventForward : Rebootable
    {
        public UnityEvent OnReboot;
        
        public override void Init()
        {
        }

        public override void Reboot()
        {
            OnReboot.Invoke();
        }
    }
}