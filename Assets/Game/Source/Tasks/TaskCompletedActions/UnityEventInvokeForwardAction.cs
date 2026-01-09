using Game.Source.Tasks.Types;
using UnityEngine.Events;

namespace Game.Source.Tasks.TaskCompletedActions
{
    public class UnityEventInvokeForwardAction : TaskCompletedAction
    {
        public UnityEvent OnTaskCompleted;
        
        protected override void Do(TaskItem item)
        {
            OnTaskCompleted?.Invoke();
        }
    }
}