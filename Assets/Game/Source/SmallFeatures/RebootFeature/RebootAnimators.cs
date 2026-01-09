using UnityEngine;

namespace Game.Source.SmallFeatures
{
    public class RebootAnimators : Rebootable
    {
        [SerializeField] private Animator[] _animators;
        private Quaternion[] _rotations;
        
        public override void Init()
        {
            _rotations = new Quaternion[_animators.Length];
            for (int i = 0; i < _animators.Length; i++)
            {
                _rotations[i] = _animators[i].transform.localRotation;
            }
        }

        public override void Reboot()
        {
            Debug.Log("Reboot called");
            for (int i = 0; i < _animators.Length; i++)
            {
                _animators[i].Rebind();
                _animators[i].transform.localRotation = _rotations[i];
            }
        }
    }
}