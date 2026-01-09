using Game.Source.Quests;
using Game.Source.Tasks.Configs;
using UnityEngine;

namespace Game.Source.Tasks
{
    public class TaskFabric : QuestFabric<TaskSO>
    {
        public override void Fill()
        {
            foreach (var task in _tasks)
            {
                TaskContainer.Add(new GameTask(task));
            }
        }
    }
}