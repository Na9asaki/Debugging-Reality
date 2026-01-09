using System;
using System.Collections.Generic;
using Game.Source.Puzzles;
using Game.Source.Puzzles.Configs;
using Game.Source.Tasks.Configs;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Quests
{
    public abstract class QuestContainer<T, Q> : MonoBehaviour where T : QuestGoal<Q> where Q : TaskSO
    {
        protected static Dictionary<string, T>  _puzzles = new Dictionary<string, T>();

        public static void Add(T puzzle)
        {
            _puzzles.Add(puzzle.Name, puzzle);
        }

        public static void AddTaskItemToPuzzle(TaskItem taskItem)
        {
            if (!_puzzles.ContainsKey(taskItem.TaskSo.Name)) return;
            _puzzles[taskItem.TaskSo.Name].Add(taskItem);
        }

        public static T GetPuzzle(string name)
        {
            return _puzzles[name];
        }
        
        public static T GetPuzzle(Q so)
        {
            return _puzzles[so.Name];
        }

        public virtual void Reset()
        {
            foreach (var puzzle in _puzzles)
            {
                puzzle.Value.Reset();
            }
        }

        private void OnDestroy()
        {
            _puzzles.Clear();
        }
    }
}