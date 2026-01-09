using UnityEngine;

namespace Game.Source.GlobalChanges.Changes
{
    public abstract class RuleChanger : MonoBehaviour
    {
        public abstract void Apply();
    }
}