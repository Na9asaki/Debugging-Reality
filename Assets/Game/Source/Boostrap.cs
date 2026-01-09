using Game.Source.Finals;
using Game.Source.GlobalChanges;
using Game.Source.Puzzles;
using Game.Source.SmallFeatures;
using Game.Source.Tasks;
using UnityEngine;
using UnityEngine.Playables;

namespace Game.Source
{
    public class Boostrap : MonoBehaviour
    {
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private TaskService _taskService;
        [SerializeField] private PuzzleService _puzzleService;
        [SerializeField] private CoreLoop _coreLoop;
        [SerializeField] private DayService _dayService;
        [SerializeField] private RebootService _rebootService;
        [SerializeField] private FinalResult _finalResult;
        
        [SerializeField] private PlayableDirector _wakeUp;
        [SerializeField] private PlayableDirector _sleep;
        
        private Vector3 _playerStartPosition;
        private Quaternion _playerStartRotation;

        private bool _lastDay;
        
        private void Awake()
        {
            _playerStartPosition = _playerController.transform.position;
            _playerStartRotation = _playerController.transform.rotation;
            
            _wakeUp.gameObject.SetActive(true);
            _taskService.Init();
            _puzzleService.Run();
            _playerController.Init();
            _dayService.Init(_taskService);
            _rebootService.Init();
            DayService.OnLastDay += TurnLastDay;
            _dayService.Run();
        }

        private void TurnLastDay()
        {
            Debug.Log("Last day enabled in Boostrap");
            _lastDay = true;
        }

        public void Cinematic()
        {
            _wakeUp.Play();
        }

        public void Run()
        {
            _playerController.Activate();
            _taskService.Run();
            _coreLoop.Activate();
            if (_lastDay)
            {
                _finalResult.Result();
            }
        }

        private void OnEnable()
        {
            DayService.OnReset += _sleep.Play;
            EyeBlink.OnFinish += Reset;
        }

        private void OnDisable()
        {
            DayService.OnReset -= _sleep.Play;
            EyeBlink.OnFinish -= Reset;
            DayService.OnLastDay -= TurnLastDay;
        }

        public void Reset()
        {
            _playerController.Deactivate();
            _coreLoop.Deactivate();
            _playerController.transform.position = _playerStartPosition;
            _playerController.transform.rotation = _playerStartRotation;
            _playerController.gameObject.SetActive(false);
            _rebootService.GlobalReset();
            // засыпание
            _dayService.Run();
        }
    }
}