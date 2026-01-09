using UnityEngine;

namespace Game.Source.Tasks.Configs
{
    [CreateAssetMenu(fileName = "TaskSO", menuName = "Game/TaskSO")]
    public class TaskSO : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public int Priority { get; private set; }
        [field: SerializeField] public int Points { get; private set; }
        [field: SerializeField] public TaskCompletedCondition CompletedCondition { get; private set; }
    }
}