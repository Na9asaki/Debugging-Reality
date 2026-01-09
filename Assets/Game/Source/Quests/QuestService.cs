using Game.Source.Tasks.Configs;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Quests
{
    public abstract class QuestService<T, Q> : MonoBehaviour where T : QuestFabric<Q> where Q : TaskSO
    {
        protected T _puzzleFabric;

        private void Awake()
        {
            _puzzleFabric = GetComponent<T>();
        }

        protected TaskItem[] Collect()
        {
            return FindObjectsByType<TaskItem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }

        public abstract void Run();

    }
}