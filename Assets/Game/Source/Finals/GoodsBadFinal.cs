using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Source.Finals
{
    public class GoodsBadFinal : MonoBehaviour
    {
        [SerializeField] private Button _button;
        
        public UnityEvent OnFinal;

        private void Final()
        {
            OnFinal.Invoke();
        }

        public void Activate()
        {
            _button.onClick.AddListener(Final);
        }
    }
}