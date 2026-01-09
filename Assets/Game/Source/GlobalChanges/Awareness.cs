using System;
using Game.Source.Quests;
using UnityEngine;

namespace Game.Source.GlobalChanges
{
    [Serializable]
    public class Awareness
    {
        [field: SerializeField] public float CurrentValue { get; private set; }
        private float _initialValue;
        public event Action<float> OnValueChanged; 

        public Awareness(float value)
        {
            _initialValue = value;
            CurrentValue = value;
        }

        public void Update(AwarenessInfluencer influencer)
        {
            CurrentValue += influencer.Points;
            if (CurrentValue < 0) CurrentValue = 0;
            if (CurrentValue > _initialValue) CurrentValue = _initialValue;
            
            OnValueChanged?.Invoke(CurrentValue);
        }
    }
}