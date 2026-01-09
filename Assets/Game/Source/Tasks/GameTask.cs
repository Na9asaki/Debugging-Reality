using System;
using Game.Source.Quests;
using Game.Source.Tasks.Configs;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.Tasks
{
    public class GameTask : QuestGoal<TaskSO>
    {
        public string Description { get; private set; }
        public int Priority { get; private set; }
        private bool Activated { get; set; }
        private int _startPoints;
        
        public GameTask(TaskSO taskSo) : base(taskSo)
        {
            Name = taskSo.Name;
            Description = taskSo.Description;
            Priority = taskSo.Priority;
            _startPoints = taskSo.Points;
        }
        
        private void TurnColliders(bool enabled)
        {
            foreach (var task in _clues)
            {
                task.SetInteractive(enabled);
            }
        }

        protected override void TryComplete(TaskItem iten)
        {
            if (!Activated) throw new Exception("Task has not been completed yet. (Not Activated)");
            Debug.Log($"[LOG] Points-task: {iten.PointsModifier}");
            Points *= iten.PointsModifier;
            
            if (_so.CompletedCondition.IsCompleted(_clues))
            {
                Completed = true;
                TurnColliders(false);
                Complete();
            }
        }

        public void Activate()
        {
            TurnColliders(true);

            foreach (var task in _clues)
            {
                task.OnCompleted += TryComplete;
            }
            
            Activated = true;
        }

        public override void Reset()
        {
            Points = _startPoints;
            Activated = false;
            Completed = false;
            base.Reset();
        }
    }
}