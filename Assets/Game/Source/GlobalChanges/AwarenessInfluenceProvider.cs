using System;
using System.Collections.Generic;
using Game.Source.Quests;
using Game.Source.Tasks;
using Game.Source.Tasks.Configs;
using UnityEngine;

namespace Game.Source.GlobalChanges
{
    public class AwarenessInfluenceProvider : MonoBehaviour
    {
        [SerializeField] private float _currentAwareness;
        [SerializeField] private TaskService _taskService;
        
        public Awareness Awareness { get; private set; }
        
        public static event Action<float> OnAwarenessChanged;

        private void Awake()
        {
            Awareness = new Awareness(_currentAwareness);
            Subscribe();
        }
        private void OnDestroy()
        {
            UnSubscribe();
        }

        private void Subscribe()
        {
            _taskService.OnTaskCompleted += UpdateValue;
        }
        
        private void UnSubscribe()
        {
            
            _taskService.OnTaskCompleted -= UpdateValue;
        }

        private void UpdateValue(QuestGoal<TaskSO>  questGoal)
        {
            Debug.Log($"[LOG] Task {questGoal.Name} {questGoal.Points}");
            Awareness.Update(questGoal);
            OnAwarenessChanged?.Invoke(Awareness.CurrentValue);
        }
    }
}