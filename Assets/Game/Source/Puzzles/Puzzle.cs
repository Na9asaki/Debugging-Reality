using Game.Source.Puzzles.Configs;
using Game.Source.Quests;

namespace Game.Source.Puzzles
{
    public class Puzzle : QuestGoal<PuzzleSO>
    {
        public Puzzle(PuzzleSO puzzleSo) : base(puzzleSo)
        {
            Name = puzzleSo.Name;
        }
    }
}