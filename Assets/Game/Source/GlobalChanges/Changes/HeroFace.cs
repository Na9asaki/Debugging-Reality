using System;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Source.GlobalChanges.Changes
{
    public class HeroFace : MonoBehaviour
    {
        [SerializeField] private SkinnedMeshRenderer _meshRenderers;
        [SerializeField] private Material _happy;
        [SerializeField] private Material _sad;
        [SerializeField] private Material _lost;

        public UnityEvent OnHappy;
        public UnityEvent OnSad;
        public UnityEvent OnLost;
        
        private HeroState _isHappy = HeroState.Happy;

        private void OnEnable()
        {
            AwarenessInfluenceProvider.OnAwarenessChanged += Change;
        }

        private void OnDisable()
        {
            AwarenessInfluenceProvider.OnAwarenessChanged -= Change;
        }

        public void Change(float value)
        {
            HeroState newIsHappy;
            if (value < 50f)
            {
                if (value <= 0)
                {
                    newIsHappy = HeroState.Lost;
                } else
                    newIsHappy = HeroState.Sad;
            } else newIsHappy = HeroState.Happy;

            if (newIsHappy != _isHappy)
            {
                _isHappy = newIsHappy;
                switch (_isHappy)
                {
                    case HeroState.Happy:
                        _meshRenderers.material = _happy;
                        OnHappy?.Invoke();
                        break;
                    case HeroState.Sad:
                        _meshRenderers.material = _sad;
                        OnSad?.Invoke();
                        break;
                    case HeroState.Lost:
                        _meshRenderers.material = _lost;
                        OnLost?.Invoke();
                        break;
                }
            }
        }

        private enum HeroState
        {
            Happy,
            Sad,
            Lost
        }
    }
}