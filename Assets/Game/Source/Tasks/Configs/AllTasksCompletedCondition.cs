using System.Collections.Generic;
using System.Linq;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Tasks.Configs
{
    [CreateAssetMenu(fileName = "All", menuName = "Game/Task/All")]
    public class AllTasksCompletedCondition : TaskCompletedCondition
    {
        public override bool IsCompleted(List<TaskItem> tasks)
        {
            return tasks.All(x => x.Completed);
        }
    }
}