using UnityEngine;

namespace Game.Source.Finals
{
    public class PCGameBadFinal : MonoBehaviour
    {
        [SerializeField] private GameObject[] _needToDeactivate;
        [SerializeField] private GameObject[] _needToActivate;

        public void Activate()
        {
            foreach (var @gameObject in _needToActivate)
            {
                @gameObject.SetActive(true);
            }
            foreach (var @gameObject in _needToDeactivate)
            {
                @gameObject.SetActive(false);
            }
        }
    }
}