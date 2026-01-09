using System;
using Game.Source.Tasks.Configs;
using UnityEngine;

namespace Game.Source.Tasks.Types
{
    public abstract class TaskItem : MonoBehaviour
    {
        [field: SerializeField] public TaskSO TaskSo { get; protected set; }
        [field: SerializeField] public int PointsModifier { get; set; } = 1;
        [field: SerializeField] private bool _canDeactivate = false;
        [SerializeField] private bool _enabledOnStart = false;
        [SerializeField] private bool _onlyOneUse = false;
        
        public event Action<TaskItem> OnCompleted;
        public bool Completed { get; private set; }
        public Collider Collider { get; private set; }

        private void Awake()
        {
            Collider = GetComponent<Collider>();
        }

        public void Init()
        {
            Reset();
        }

        public virtual void SetInteractive(bool isActive)
        {
            if (Collider == null) return;
            if (!isActive)
            {
                if (_onlyOneUse)
                    Collider.enabled = false;
            } else Collider.enabled = true;
        }

        public void Reset()
        {
            if (Collider != null) Collider.enabled = _enabledOnStart;
            Completed = false;
            if (_canDeactivate) gameObject.SetActive(false);
        }

        protected void Done()
        {
            Completed = true;
            OnCompleted?.Invoke(this);
        }
    }
}