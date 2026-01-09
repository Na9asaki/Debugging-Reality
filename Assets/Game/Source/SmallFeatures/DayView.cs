using System.Collections;
using Game.Source.GlobalChanges;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Source.SmallFeatures
{
    public class DayView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private float _delay;
        [SerializeField] private float _timeToRead;
        [SerializeField] private float _timeToFade;
        [SerializeField] private Volume _volume;
        [SerializeField] private float _endVignetteValue;
        [SerializeField] private float _startVignetteValue;

        public UnityEvent OnFinished;
        public UnityEvent OnSymboilWrote;
        
        private Vignette _vignette;

        private IEnumerator WriteRoutine(string text)
        {
            var delay = new WaitForSeconds(_delay);

            for (int i = 0; i < text.Length; i++)
            {
                _text.text += text[i];
                OnSymboilWrote.Invoke();
                yield return delay;
            }
            yield return new WaitForSeconds(_timeToRead);
            float t = _timeToFade;
            float startAlpha = _text.color.a;

            while (t > 0)
            {
                t -= Time.deltaTime;
                _text.color = new Color(_text.color.r, _text.color.g, _text.color.b,
                        Mathf.Lerp(0, startAlpha, t / _timeToFade));
                _vignette.intensity.value = Mathf.Lerp(_endVignetteValue, _startVignetteValue, t / _timeToFade);
                yield return new WaitForSeconds(Time.deltaTime);
            }
            
            OnFinished.Invoke();
        }

        private void Show(int day)
        {
            _vignette.intensity.value = _startVignetteValue;
            _text.color =  new Color(_text.color.r, _text.color.g, _text.color.b, 1f);;
            _text.text = string.Empty;
            StartCoroutine(WriteRoutine($"День {day}"));
        }

        private void OnEnable()
        {
            if (_volume.profile.TryGet(out Vignette vignette))
            {
                _startVignetteValue = vignette.intensity.value;
                _vignette = vignette;
            }
            DayService.OnDayChange += Show;
        }

        private void OnDisable()
        {
            DayService.OnDayChange -= Show;
        }
    }
}