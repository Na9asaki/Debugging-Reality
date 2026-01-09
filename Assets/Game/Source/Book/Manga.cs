using Game.Source.GlobalChanges;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Book
{
    public class Manga : MonoBehaviour
    {
        [SerializeField] private int _maxAllowedPages;
        [SerializeField] private Animator[] _animators;

        public UnityEvent OnStarted;

        public UnityEvent OnLast;
        public UnityEvent OnPreComplete;
        public UnityEvent OnComplete;
        
        public UnityEvent OnBugFix;
        
        private int _currentPage;
        
        public int AllowedPages { get; private set; } = 1;

        private void AllowPage(int day)
        {
            _currentPage = 0;
            
            foreach (var animator in _animators)
            {
                animator.enabled = true;
            }
            AllowedPages = day;
            if (AllowedPages > _maxAllowedPages) AllowedPages = _maxAllowedPages;
        }

        public void Activate()
        {
            
            foreach (var animator in _animators)
            {
                animator.enabled = true;
            }
            OnStarted.Invoke();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Deactivate()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Reset();
        }

        public void Flip()
        {
            _currentPage++;
            _animators[_currentPage - 1].SetTrigger(_currentPage.ToString());
            if (_currentPage == _maxAllowedPages - 1)
            {
                OnPreComplete.Invoke();
            }
            if (_currentPage == AllowedPages)
            {
                if (_currentPage == _maxAllowedPages) OnComplete?.Invoke();
                OnLast?.Invoke();
            }

            if (AllowedPages == _maxAllowedPages - 1)
            {
                OnBugFix?.Invoke();
            }
        }

        public void Reset()
        {
            _currentPage = 0;
        }

        private void OnDisable()
        {
            DayService.OnDayChange -= AllowPage;
        }
        
        private void OnEnable()
        {
            DayService.OnDayChange += AllowPage;
        }
    }
}