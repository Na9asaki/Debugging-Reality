using System.Collections.Generic;
using System.Linq;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Tasks.Configs
{
    [CreateAssetMenu(fileName = "OnlyOne", menuName = "Game/Task/OnlyOne")]
    public class OnlyOneTaskCompletedCondition : TaskCompletedCondition
    {
        public override bool IsCompleted(List<TaskItem> tasks)
        {
            return tasks.Any(x => x.Completed);
        }
    }
}