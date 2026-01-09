using UnityEngine;
using UnityEngine.Events;

namespace Game.Source.GlobalChanges.Changes
{
    public class PCGameViewChangerModifierAction : ModifierAction
    {
        [SerializeField] private CardSet _cardSet;
        [SerializeField] private GameManager _gameManager;
        public UnityEvent OnChanged;
        
        public override void Do()
        {
            _gameManager.SetCardSet(_cardSet);
            OnChanged.Invoke();
        }
    }
}