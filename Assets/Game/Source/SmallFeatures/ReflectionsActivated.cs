using System;
using UnityEngine;

namespace Game.Source.SmallFeatures
{
    public class ReflectionsActivated : MonoBehaviour
    {
        [SerializeField] private ReflectionProbe _reflectionProbe;

        private void OnTriggerEnter(Collider other)
        {
            _reflectionProbe.enabled = true;
        }

        private void OnTriggerExit(Collider other)
        {
            _reflectionProbe.enabled = false;
        }
    }
}