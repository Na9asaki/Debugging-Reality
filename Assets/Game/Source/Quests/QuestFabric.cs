using System.Collections.Generic;
using Game.Source.Tasks.Configs;
using UnityEngine;

namespace Game.Source.Quests
{
    public abstract class QuestFabric<T> : MonoBehaviour where T : TaskSO
    {
        [SerializeField] protected List<T> _tasks;

        public abstract void Fill();
    }
}