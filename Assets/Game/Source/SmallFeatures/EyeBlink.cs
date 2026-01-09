using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace Game.Source.SmallFeatures
{
    public class EyeBlink : MonoBehaviour
    {
        [SerializeField] private int _blinkCounts;
        [SerializeField] private Vector2 _blinkInterval;
        [SerializeField] private Volume _volume;

        public static event Action OnFinish; 
        
        private Vignette  _vignette;

        private void Awake()
        {
            if (_volume.profile.TryGet(out Vignette vignette))
            {
                _vignette = vignette;
            }
        }

        private IEnumerator BlinkRoutine()
        {
            _vignette.rounded.value = true;
            for (int i = 0; i < _blinkCounts; i++)
            {
                float blinkTime = Random.Range(_blinkInterval.x, _blinkInterval.y);
                float t = 0;
                while (t < blinkTime/2f)
                {
                    t += Time.deltaTime;
                    _vignette.intensity.value = Mathf.Lerp(0, 1, t / (blinkTime/2f));
                    yield return null;
                }
                
                if (i == _blinkCounts - 1) break;
                t = blinkTime;
                

                while (t > 0)
                {
                    t -= Time.deltaTime;
                    _vignette.intensity.value = Mathf.Lerp(0, 1, t / (blinkTime/2f));
                    yield return null;
                }
            }
            gameObject.SetActive(false);
            _vignette.rounded.value = false;
            OnFinish?.Invoke();
        }

        public void Blinking()
        {
            gameObject.SetActive(true);
            StartCoroutine(BlinkRoutine());
        }
    }
}