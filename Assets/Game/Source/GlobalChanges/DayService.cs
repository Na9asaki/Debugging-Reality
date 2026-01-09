using System;
using Game.Source.Tasks;
using UnityEngine;

namespace Game.Source.GlobalChanges
{
    public class DayService : MonoBehaviour
    {
        [SerializeField] private int _numberOfLastDay = 7;
        [SerializeField] private GameManager _gameManager;
        private int _currentDay = 0;
        
        public static Action<int> OnDayChange;
        public static Action OnReset;
        public static Action OnLastDay;
        
        private TaskService _taskService;

        public void Init(TaskService taskService)
        {
            _taskService = taskService;
            _taskService.OnAllTasksCompleted += Finish;
        }

        public void Run()
        {
            _currentDay++;
            _gameManager.totalPairs = 1 + _currentDay;
            if (_currentDay == _numberOfLastDay)
            {
                Debug.Log("Last day");
                OnLastDay?.Invoke();
            }
            OnDayChange?.Invoke(_currentDay);
        }

        private void Finish()
        {
            OnReset?.Invoke();
        }

        private void OnDestroy()
        {
            if (_taskService != null)
                _taskService.OnAllTasksCompleted -= Finish;
        }
    }
}