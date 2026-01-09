using System;
using System.Collections;
using Game.Source.SmallFeatures;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Book
{
    public class ReadTimeSkip : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private float _time;
        [SerializeField] private float _timeInDark;
        
        private Vector3 _originalPosition;
        private Quaternion _originalRotation;
        
        public UnityEvent OnSkipped;

        private void Awake()
        {
            _originalPosition = transform.position;
            _originalRotation = transform.rotation;
        }

        private IEnumerator SkipRoutine()
        {
            float t = 0;
            while (t < _time / 2)
            {
                t += Time.deltaTime;
                _image.color = Color.Lerp(Color.clear, Color.black, t / (_time / 2));
                yield return null;
            }
            GetComponent<RebootPosition>().Reboot();
            yield return new WaitForSeconds(_timeInDark);
            t = _time / 2;

            while (t > 0)
            {
                t -= Time.deltaTime;
                _image.color = Color.Lerp(Color.clear, Color.black, t / (_time / 2));
                yield return null;
            }
            OnSkipped?.Invoke();
        }

        public void Reset()
        {
            transform.rotation = _originalRotation;
            transform.position = _originalPosition;
        }
        
        public void Skip()
        {
            StartCoroutine(SkipRoutine());
        }
    }
}