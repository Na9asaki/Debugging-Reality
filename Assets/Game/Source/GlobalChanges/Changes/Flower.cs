using System;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Source.GlobalChanges.Changes
{
    public class Flower : MonoBehaviour
    {
        [SerializeField] private HeroFace _heroFace;
        
        [SerializeField] private GameObject _happy;
        [SerializeField] private GameObject _rising;
        [SerializeField] private GameObject _sad;
        
        [SerializeField] private GameObject _currentRenderer;

        public UnityEvent OnHappy;
        public UnityEvent OnRising;
        public UnityEvent OnSad;

        public void Activate2()
        {
            _heroFace.OnHappy.AddListener(ActivateHappy);
            _heroFace.OnSad.AddListener(ActivateRising);
            _heroFace.OnLost.AddListener(ActivateSad);
            ActivateSad();
        }

        private void Activate(GameObject meshRenderer)
        {
            _currentRenderer.SetActive(false);
            _currentRenderer =  meshRenderer;
            _currentRenderer.SetActive(true);
        }
        
        private void ActivateHappy()
        {
            OnHappy.Invoke();
            Activate(_happy);
        }

        private void ActivateRising()
        {
            OnRising.Invoke();
            Activate(_rising);
        }

        private void ActivateSad()
        {
            OnSad.Invoke();
            Activate(_sad);
        }
    }
}