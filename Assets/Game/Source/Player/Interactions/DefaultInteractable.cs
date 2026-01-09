using System;
using Game.Source.WorldItems;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Source.Player.Interactions
{
    public class DefaultInteractable : MonoBehaviour, IInteractiveObject
    {
        [SerializeField] private bool multipleInteractions;
        
        public UnityEvent OnUnityEventInteract;
        public UnityEvent OnEnter;
        public UnityEvent OnExit;
        
        public event Action OnInteract;
        
        private InteractedState _interactedState;

        public void Enter()
        {
            
            OnEnter.Invoke();
        }

        public void Exit()
        {
            OnExit.Invoke();
        }

        public void Interact()
        {
            Debug.Log("Interacting...");
            OnInteract?.Invoke();
            OnUnityEventInteract.Invoke();
            if (!multipleInteractions)
            {
                _interactedState = InteractedState.Interacted;
            } 
            
        }

        private enum InteractedState
        {
            None,
            Entered,
            Interacted
        }
    }
}