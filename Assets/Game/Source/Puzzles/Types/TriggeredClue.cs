using Game.Source.WorldItems;

namespace Game.Source.Puzzles.Types
{
    public class TriggeredClue : Clue, ITriggerable
    {
        public void Triggered()
        {
            Find();
        }
    }
}