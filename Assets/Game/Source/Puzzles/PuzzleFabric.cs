using Game.Source.Puzzles.Configs;
using Game.Source.Quests;

namespace Game.Source.Puzzles
{
    public class PuzzleFabric : QuestFabric<PuzzleSO>
    {

        public override void Fill()
        {
            foreach (var puzzleSo in _tasks)
            {
                PuzzleContainer.Add(new Puzzle(puzzleSo));
            }
        }
    }
}