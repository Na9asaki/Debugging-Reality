using Game.Source.Puzzles.Configs;
using UnityEngine;

namespace Game.Source.GlobalChanges.Changes
{
    public abstract class ModifierAction : MonoBehaviour
    {
        [field: SerializeField] public PuzzleSO Puzzle { get; protected set; }
        public abstract void Do();
    }
}