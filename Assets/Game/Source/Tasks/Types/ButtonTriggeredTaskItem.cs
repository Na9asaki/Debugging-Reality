using Game.Source.WorldItems;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Source.Tasks.Types
{
    [RequireComponent(typeof(Button))]
    public class ButtonTriggeredTaskItem : TaskItem, ITriggerable
    {
        [SerializeField] private bool _enabled = true;
        [SerializeField] private bool _isFlipHidenButton = false;
        private Button _button;
        private bool _isActivated = false;

        private void Start()
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }
            _button.onClick.AddListener(Triggered);
            if (!_isActivated)
            {
                if (!_isFlipHidenButton)
                {
                    _button.interactable = _enabled;   
                }
            }
                
        }

        public override void SetInteractive(bool isActive)
        {
            if (_button == null) _button = GetComponent<Button>();
            //_button.interactable = isActive;
        }

        public void Activate()
        {
            if (_button == null) _button = GetComponent<Button>();
            _isActivated = true;
            _button.interactable = true;
        }

        public void Triggered()
        {
            Done();
        }
    }
}