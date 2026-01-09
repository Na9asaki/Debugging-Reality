using System;
using UnityEngine;

namespace Game.Source
{
    public class CoreLoop : MonoBehaviour
    {
        public static event Action OnUpdate;
        public static event Action OnFixedUpdate;
        public static event Action OnLateUpdate;
        
        private bool _enabled = false;

        public void Activate()
        {
            _enabled = true;
        }

        public void Deactivate()
        {
            _enabled = false;
        }

        private void Update()
        {
            if (!_enabled) return;
            OnUpdate?.Invoke();
        }

        private void LateUpdate()
        {
            if (!_enabled) return;
            OnLateUpdate?.Invoke();
        }

        private void FixedUpdate()
        {
            if (!_enabled) return;
            OnFixedUpdate?.Invoke();
        }
    }
}