using UnityEngine;

namespace Game.Source.SmallFeatures
{
    public abstract class Rebootable : MonoBehaviour
    {
        public abstract void Init();
        public abstract void Reboot();
    }
}