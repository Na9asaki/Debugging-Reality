using System;
using Game.Source.WorldItems;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Source.Tasks.Types
{
    public class InteractableTaskItem : TaskItem, IInteractiveObject
    {
        public event Action OnInteract;
        public UnityEvent OnEnter;
        public UnityEvent OnExit;
        public void Interact()
        {
            OnInteract?.Invoke();
            Done();
        }

        public void Enter()
        {
            OnEnter?.Invoke();
        }

        public void Exit()
        {
            OnExit?.Invoke();
        }
    }
}