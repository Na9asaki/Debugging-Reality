using Game.Source.Puzzles;
using Game.Source.Puzzles.Configs;
using Game.Source.Quests;
using Game.Source.Tasks.Configs;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.GlobalChanges.Changes
{
    public class GamePuzzlesModifier : MonoBehaviour
    {
        [SerializeField] private TaskSO _targetedTask;
        [SerializeField] private PuzzleSO _targetedPuzzle;

        [SerializeField] private ModifierAction _action;
        
        private Puzzle _puzzle;

        private void Start()
        {
            _puzzle = PuzzleContainer.GetPuzzle(_targetedPuzzle);
            _puzzle.OnComplete += Complete;
        }
        
        private void OnDisable()
        {
            _puzzle.OnComplete -= Complete;
        }

        private void Complete(QuestGoal<PuzzleSO> questGoal)
        {
            Apply();
        }

        private void Apply()
        {
            _action.Do();
            var taskItems = FindObjectsByType<ButtonTriggeredTaskItem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var task in taskItems)
            {
                if (task.TaskSo == _targetedTask)
                {
                    Debug.Log($"{task.name} activated");
                    task.Activate();
                }
            }
        }
    }
}