using System;
using Game.Source.Puzzles.Configs;
using Game.Source.Quests;
using Game.Source.Tasks.Configs;
using UnityEngine;

namespace Game.Source.Tasks
{
    [RequireComponent(typeof(TaskContainer))]
    public class TaskService : QuestService<TaskFabric, TaskSO>
    {
        private TaskContainer _taskContainer;
        
        public event Action OnAllTasksCompleted;
        
        public event Action<GameTask> OnTaskReady;
        public event Action<QuestGoal<TaskSO>> OnTaskCompleted;
        
        private GameTask _currentTask;
        
        public void Init()
        {
            _puzzleFabric.Fill();
            _taskContainer = GetComponent<TaskContainer>();

            var taskItems = Collect();
            foreach (var item in taskItems)
            {
                item.Init();
                TaskContainer.AddTaskItemToPuzzle(item);
            }
        }

        private void ChangeTask(QuestGoal<TaskSO> task)
        {
            if (task != null)
            {
                Debug.Log($"[LOG] Task {task.Name} {task.Points}");
                OnTaskCompleted?.Invoke(task);
            }
            if (_currentTask != null)
            {
                _currentTask.OnComplete -= ChangeTask;
            }
            if (_taskContainer.AllTaskCompleted)
            {
                OnAllTasksCompleted?.Invoke();
#if  UNITY_EDITOR
                Debug.Log("All tasks completed");
#endif
                return;
            }

            _currentTask = _taskContainer.GetNext();
            _currentTask.Activate();
            _currentTask.OnComplete += ChangeTask;
            OnTaskReady?.Invoke(_currentTask);
        }

        public override void Run()
        {
            _taskContainer.Reset();
            ChangeTask(null);
        }
        
        #if UNITY_EDITOR
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ChangeTask(null);
            }
        }
#endif
    }
}