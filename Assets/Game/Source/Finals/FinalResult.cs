using Game.Source.GlobalChanges;
using Game.Source.Puzzles;
using Game.Source.Puzzles.Configs;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Source.Finals
{
    public class FinalResult : MonoBehaviour
    {
        [SerializeField] private AwarenessInfluenceProvider  _awarenessInfluenceProvider;
        [SerializeField] private PuzzleSO _goods;
        [SerializeField] private PuzzleSO _pcGame;
        [SerializeField] private float _valueToGoodEnd;
        
        private Awareness _awareness;

        public UnityEvent OnGoodsBadEnd;
        public UnityEvent OnPcGameBadEnd;
        public UnityEvent OnGoodEnd;

        public UnityEvent OnGoodsBadEndChanged;
        public UnityEvent OnPcGameBadEndChanged;
        public UnityEvent OnGoodEndChanged;

        private void Awake()
        {
            _awareness = _awarenessInfluenceProvider.Awareness;
        }

        private void OnEnable()
        {
            DayService.OnLastDay += DoChange;
        }

        private void OnDisable()
        {
            DayService.OnLastDay -= DoChange;
        }

        private void DoChange()
        {
            if (_awareness.CurrentValue >= _valueToGoodEnd)
                OnGoodEndChanged.Invoke();
            else
            {
                var puzzleGoods = PuzzleContainer.GetPuzzle(_goods);
                if (puzzleGoods.Completed != true)
                {
                    
                    OnGoodsBadEndChanged.Invoke();   
                } else 
                    OnPcGameBadEndChanged.Invoke();
            }
        }

        public void Result()
        {
            Debug.Log("Result is");
            if (_awareness.CurrentValue >= _valueToGoodEnd)
            {
                Debug.Log("Good");
                OnGoodEnd.Invoke();
            }
            else
            {
                var puzzleGoods = PuzzleContainer.GetPuzzle(_goods);
                if (puzzleGoods.Completed != true)
                {
                    Debug.Log("Bad goods");
                    OnGoodsBadEnd.Invoke();   
                }
                else
                {
                    Debug.Log("Bad pc");
                    OnPcGameBadEnd.Invoke();
                }
            }
        }
    }
}