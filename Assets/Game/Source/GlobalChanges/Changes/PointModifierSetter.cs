using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.GlobalChanges.Changes
{
    public class PointModifierSetter : RuleChanger
    {
        [SerializeField] private TaskItem _task;
        [SerializeField] private int _modifier;
        
        public override void Apply()
        {
            _task.PointsModifier = _modifier;
        }
    }
}