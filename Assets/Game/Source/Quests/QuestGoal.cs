using System;
using System.Collections.Generic;
using Game.Source.Tasks.Configs;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Quests
{
    public abstract class QuestGoal<T> : AwarenessInfluencer where T : TaskSO
    {
        public string Name { get;  protected set; }
        public bool Completed { get; protected set; }
        
        public event Action<QuestGoal<T>> OnComplete;
        
        protected List<TaskItem> _clues = new List<TaskItem>();
        protected TaskCompletedCondition _completedCondition;
        protected T _so;

        protected QuestGoal(T puzzleSo)
        {
            _so = puzzleSo;
            Points = _so.Points;
        }

        protected void Complete()
        {
            Completed = true;
            OnComplete?.Invoke(this);
        }

        protected virtual void TryComplete(TaskItem item)
        {
            Points *= item.PointsModifier;
            if (_so.CompletedCondition.IsCompleted(_clues))
            {
                Complete();
            }
        }

        public void Add(TaskItem item)
        {
            _clues.Add(item);
            item.OnCompleted += TryComplete;
        }

        public virtual void Reset()
        {
            foreach (var clue in _clues)
            {
                clue.Reset();
            }
        }
    }
}