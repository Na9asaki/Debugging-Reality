using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Tasks.TaskCompletedActions
{
    [RequireComponent(typeof(TaskItem))]
    public  class ActivateItemAction : TaskCompletedAction
    {
        [SerializeField] private GameObject _objectToActivate;
        
        protected override void Do(TaskItem item)
        {
            _objectToActivate.SetActive(true);
        }
    }
}