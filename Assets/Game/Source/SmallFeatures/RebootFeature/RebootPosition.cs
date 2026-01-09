using UnityEngine;

namespace Game.Source.SmallFeatures
{
    public class RebootPosition : Rebootable
    {
        private Vector3 _position;
        private Quaternion _rotation;
        
        public override void Init()
        {
            _position = transform.localPosition;
            _rotation = transform.localRotation;
        }
        
        public override void Reboot()
        {
            transform.localPosition = _position;
            transform.localRotation = _rotation;
            gameObject.SetActive(true);
        }
    }
}