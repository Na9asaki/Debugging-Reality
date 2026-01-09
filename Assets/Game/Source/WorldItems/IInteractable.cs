using System;

namespace Game.Source.WorldItems
{
    public interface IInteractable
    {
        public event Action OnInteract;
        
        public void Interact();
    }
}