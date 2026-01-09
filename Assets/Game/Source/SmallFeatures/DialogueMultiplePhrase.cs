using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Source.SmallFeatures
{
    public class DialogueMultiplePhrase : MonoBehaviour
    {
        [Serializable]
        public struct PhrasesSet
        {
            public string[] phrases;
        }
        
        [SerializeField] private PhrasesSet[] _phrases;
        private int _activeSet = 0;

        public void AskRandom()
        {
            int variant = Random.Range(0, _phrases[_activeSet].phrases.Length);
            DialogSystem.Ask(_phrases[_activeSet].phrases[variant]);
        }

        public void SetPhrase(int activeSet)
        {
            _activeSet = activeSet;
        }
    }
}