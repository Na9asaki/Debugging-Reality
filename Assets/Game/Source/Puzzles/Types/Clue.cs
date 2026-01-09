using System;
using UnityEngine;

namespace Game.Source.Puzzles.Types
{
    public abstract class Clue : MonoBehaviour
    {
        public event Action OnFinded;

        protected void Find()
        {
            OnFinded?.Invoke();
        }
    }
}