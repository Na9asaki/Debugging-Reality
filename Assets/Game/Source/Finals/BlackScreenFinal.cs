using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class BlackScreenFinal : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    
    [SerializeField] private Image  _blackScreenImage;
    [SerializeField] private GameObject _uiPanel;
    [SerializeField] private float _fadeDuration;

    private ChromaticAberration _chromaticAberration;
    public UnityEvent OnComplete;

    private void Awake()
    {
        if (_volume.profile.TryGet(out ChromaticAberration chromaticAberration))
        {
            _chromaticAberration = chromaticAberration;
        }
    }

    private IEnumerator BlackScreenRoutine()
    {
        float t = 0;
        while ( t <= _fadeDuration )
        {
            t += Time.deltaTime;
            _blackScreenImage.color = Color.Lerp(Color.clear, Color.black, t /  _fadeDuration);
            yield return null;
        }
        _uiPanel.SetActive(true);
        OnComplete?.Invoke();
    }
    
    public void Show()
    {
        _chromaticAberration.active = true;
        StartCoroutine(BlackScreenRoutine());
    }
}
