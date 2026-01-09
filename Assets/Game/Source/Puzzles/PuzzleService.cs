using Game.Source.Puzzles.Configs;
using Game.Source.Quests;
using UnityEngine;

namespace Game.Source.Puzzles
{
    [RequireComponent(typeof(PuzzleContainer), typeof(PuzzleFabric))]
    public class PuzzleService : QuestService<PuzzleFabric, PuzzleSO>
    {
        public override void Run()
        {
            _puzzleFabric.Fill();

            var itemTasks = Collect();
            foreach (var item in itemTasks)
            {
                PuzzleContainer.AddTaskItemToPuzzle(item);
            }
        }
    }
}