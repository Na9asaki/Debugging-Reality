using Game.Source.WorldItems;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Source.Player.Interactions
{
    public class InteractProvider : MonoBehaviour
    {
        [SerializeField] private TutorialPartService _tutorialPartService;
        
        [SerializeField] private float _distance;
        [SerializeField] private LayerMask _layerMask;
        
        private Camera _camera;
        private PCInput _input;

        public IInteractable Current
        {
            get; private set;
        }
        
        private IInteractiveObject _interactiveObject;
        
        private Ray ViewPointRay => _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        public void Init(PCInput input)
        {
            _input = input;
            _camera = Camera.main;

            _input.Controller.Interact.started += Provide;
        }
        
        private void FixedTick()
        {
            Cast();
        }

        private void Cast()
        {
            if (Physics.Raycast(ViewPointRay, out RaycastHit hit, _distance, _layerMask))
            {
                if (Current != null && hit.collider.GetComponent<IInteractable>() == Current)
                {
                    return;
                }
                Current = hit.collider.GetComponent<IInteractable>();
                if (Current is IInteractiveObject interactiveObject)
                {
                    _interactiveObject = interactiveObject;
                    _interactiveObject.Enter();
                    _tutorialPartService.Show();
                }
            }
            else
            {
                _interactiveObject?.Exit();
                _tutorialPartService.Hide();
                Current = null;
                _interactiveObject = null;
            }
        }

        private void Provide(InputAction.CallbackContext ctx)
        {
            _tutorialPartService.Hide();
            Current?.Interact();
        }

        private void OnDestroy()
        {
            _input.Controller.Interact.started -= Provide;
        }
        
        private void OnEnable()
        {
            CoreLoop.OnFixedUpdate += FixedTick;
        }

        private void OnDisable()
        {
            _interactiveObject?.Exit();
            _tutorialPartService.Hide();
            _interactiveObject = null;
            Current = null;
            CoreLoop.OnFixedUpdate -= FixedTick;
        }
    }
}