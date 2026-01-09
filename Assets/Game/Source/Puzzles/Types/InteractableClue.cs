using System;
using Game.Source.WorldItems;

namespace Game.Source.Puzzles.Types
{
    public class InteractableClue : Clue, IInteractable
    {
        public event Action OnInteract;
        public void Interact()
        {
            Find();
        }
    }
}