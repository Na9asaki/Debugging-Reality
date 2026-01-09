using UnityEngine;

namespace Game.Source.Player.Controller
{
    public class CameraLook : MonoBehaviour
    {
        [SerializeField] private Transform _cameraTarget;
        [SerializeField] private float _verticalLookSensitivity;
        [SerializeField] private Vector2 _lookLimit;
        [SerializeField, Range(0, 1)] private float _slerpModifier = 2f;
        
        private PCInput _input;

        private float _currentLookY;

        private void LateTick()
        {
            Vector2 horizontal = _input.Controller.Look.ReadValue<Vector2>();
            _currentLookY -= horizontal.y * _verticalLookSensitivity;
            _currentLookY = Mathf.Clamp(_currentLookY, _lookLimit.x, _lookLimit.y);
            _cameraTarget.localRotation = Quaternion.Euler(_currentLookY, 0f, 0f);
        }

        public void Init(PCInput input)
        {
            _input = input;
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnEnable()
        {
            CoreLoop.OnLateUpdate += LateTick;
        }

        private void OnDisable()
        {
            CoreLoop.OnLateUpdate -= LateTick;
        }
    }
}