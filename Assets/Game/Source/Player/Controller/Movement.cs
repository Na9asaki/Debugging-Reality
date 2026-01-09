using System;
using UnityEngine;

namespace Game.Source.Player.Controller
{
    [RequireComponent(typeof(CharacterController))]
    public class Movement : MonoBehaviour
    {
        [SerializeField] private float _speed;
        [SerializeField] private float _rotationSpeed;
        [SerializeField, Range(0, 1)] private float _slerpModifier = 1f;
        
        [SerializeField] private Animator _animator;
        [SerializeField] private string _floatVelocityParameter = "Velocity";

        private CharacterController _characterController;
        private PCInput _input;
        
        private void Tick()
        {
            float horizontal = _input.Controller.Horizontal.ReadValue<float>();
            float vertical = _input.Controller.Vertical.ReadValue<float>();

            if (horizontal != 0 || vertical != 0)
            {
               Move(horizontal, vertical);
            }
            _animator.SetFloat(_floatVelocityParameter, Mathf.Abs(horizontal) + Mathf.Abs(vertical));
        }

        private void LateTick()
        {
            RotateBody(_input.Controller.Look.ReadValue<Vector2>().x);
        }

        private void Move(float horizontal, float vertical)
        { 
            Vector3 direction = new Vector3(horizontal, 0, vertical);
            direction = _characterController.transform.TransformDirection(direction.normalized);
            _characterController.Move(direction * _speed * Time.deltaTime);
        }

        private void RotateBody(float delta)
        {
            Quaternion rotation = Quaternion.Euler(0, delta * _rotationSpeed, 0);
            _characterController.transform.rotation *= rotation;
        }

        public void Init(PCInput input)
        {
            _input = input;
            _characterController = GetComponent<CharacterController>();
        }
        
        
        private void OnEnable()
        {
            CoreLoop.OnUpdate += Tick;
            CoreLoop.OnLateUpdate += LateTick;
        }

        private void OnDisable()
        {
            CoreLoop.OnUpdate -= Tick;
            CoreLoop.OnLateUpdate -= LateTick;
        }
    }
}