using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Tasks.TaskCompletedActions
{
    [RequireComponent(typeof(TaskItem))]
    public abstract class TaskCompletedAction : MonoBehaviour
    {
        private TaskItem _taskItem;
        private void Awake()
        {
            _taskItem = GetComponent<TaskItem>();
            
            _taskItem.OnCompleted += Do;
        }

        protected abstract void Do(TaskItem task);
    }
}