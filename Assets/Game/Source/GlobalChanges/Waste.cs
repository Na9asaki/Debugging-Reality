using System;
using UnityEngine;

namespace Game.Source.GlobalChanges
{
    public class Waste : MonoBehaviour
    {
        [SerializeField] private GameObject[] _group1;
        [SerializeField] private GameObject[] _group2;
        [SerializeField] private GameObject[] _group3;
        
        public void Activate()
        {
            AwarenessInfluenceProvider.OnAwarenessChanged += Change;
        }

        private void SetActiveGroup(GameObject[] group, bool active)
        {
            foreach (var go in group)
            {
                go.SetActive(active);
            }
        }

        private void Change(float value)
        {
            if (value == 100)
            {
                SetActiveGroup(_group1, false);
                SetActiveGroup(_group2, false);
                SetActiveGroup(_group3, false);
            } else if (value >= 50)
            {
                SetActiveGroup(_group1, true);
                SetActiveGroup(_group2, true);
                SetActiveGroup(_group3, false);
            }
            else 
            {
                SetActiveGroup(_group1, true);
                SetActiveGroup(_group2, true);
                SetActiveGroup(_group3, true);
            }
        }

        private void OnDestroy()
        {
            AwarenessInfluenceProvider.OnAwarenessChanged -= Change;
        }
    }
}