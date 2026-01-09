using System.Collections.Generic;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Tasks.Configs
{
    public abstract class TaskCompletedCondition : ScriptableObject
    {
        public abstract bool IsCompleted(List<TaskItem> tasks);
    }
}