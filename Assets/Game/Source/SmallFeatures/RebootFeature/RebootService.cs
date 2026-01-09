using UnityEngine;

namespace Game.Source.SmallFeatures
{
    public class RebootService : MonoBehaviour
    {
        private Rebootable[] _resettables;
        
        public void Init()
        {
            _resettables = FindObjectsByType<Rebootable>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var resettable in _resettables)
            {
                resettable.Init();
            }
        }

        public void GlobalReset()
        {
            foreach (var resettable in _resettables)
            {
                resettable.Reboot();
            }
        }
    }
}