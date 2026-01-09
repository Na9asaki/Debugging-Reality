using System;
using System.Linq;
using Game.Source.Quests;
using Game.Source.Tasks.Configs;
using UnityEngine;

namespace Game.Source.Tasks
{
    public class TaskContainer : QuestContainer<GameTask, TaskSO>
    {
        private int _currentTaskPriority = 0;
        public bool AllTaskCompleted => _currentTaskPriority == _puzzles.Count;

        public GameTask GetNext()
        {
            if (AllTaskCompleted) throw new Exception("All tasks are completed");
            var next = _puzzles.Values.FirstOrDefault(x => x.Priority == _currentTaskPriority);
            _currentTaskPriority++;
            return next;
        }

        public override void Reset()
        {
            _currentTaskPriority = 0;
            base.Reset();
        }
    }
}