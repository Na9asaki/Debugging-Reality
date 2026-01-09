using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using UnityEngine.Events;

public class Card : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Components")]
    [SerializeField] private Image image;
    [SerializeField] private Sprite backSprite;
    
    [Header("Visual Settings")]
    [SerializeField] private Color cardColor = Color.white; // Цвет карты
    [SerializeField] private bool useCustomColor = true; // Использовать ли кастомный цвет
    
    [Header("Animation Settings")]
    [SerializeField] private float flipDuration = 0.15f;
    [SerializeField] private float matchScale = 1.1f;
    [SerializeField] private float matchDuration = 0.2f;
    
    public int PairId { get; private set; }
    public bool IsMatched { get; private set; }
    public bool IsFaceUp { get; private set; }
    
    private Sprite faceSprite;
    private bool isAnimating = false;
    private Vector3 originalScale;

    public event Action<Card> OnClicked;
    public UnityEvent OnUnityEventClicked;

    private void Awake()
    {
        originalScale = transform.localScale;
        
        // Проверяем и настраиваем компоненты
        if (image == null)
            image = GetComponent<Image>();
            
        if (image != null)
        {
            image.raycastTarget = true;
            
            // Устанавливаем цвет карты
            if (useCustomColor)
            {
                image.color = cardColor;
            }
        }
    }

    private void Start()
    {
        // Добавляем Button компонент для надежности
        if (GetComponent<Button>() == null)
        {
            Button button = gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => {
                HandleClick();
            });
        }
    }

    public void Setup(Sprite face, Sprite back, int pairId)
    {
        faceSprite = face;
        backSprite = back;
        PairId = pairId;
        IsMatched = false;
        SetFaceUp(false);
        
        // Устанавливаем цвет при настройке
        if (useCustomColor && image != null)
        {
            image.color = cardColor;
        }
    }

    // IPointerClickHandler
    public void OnPointerClick(PointerEventData eventData)
    {
        HandleClick();
    }

    // IPointerDownHandler
    public void OnPointerDown(PointerEventData eventData)
    {
    }

    // IPointerUpHandler
    public void OnPointerUp(PointerEventData eventData)
    {
    }

    private void HandleClick()
    {
        if (IsMatched)
        {
            return;
        }
        
        if (IsFaceUp)
        {
            return;
        }
        
        if (isAnimating)
        {
            return;
        }
        OnUnityEventClicked?.Invoke();
        OnClicked?.Invoke(this);
    }

    // ... existing code ...
    public void SetFaceUp(bool up)
    {
        if (isAnimating) return;
        
        IsFaceUp = up;
        StartCoroutine(FlipAnimation(up));
    }

    private IEnumerator FlipAnimation(bool faceUp)
    {
        isAnimating = true;
        
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;
        
        // Анимация "сжатия" карты по горизонтали
        while (elapsed < flipDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / flipDuration;
            
            // Синусоидальная кривая для плавности
            float curve = Mathf.Sin(progress * Mathf.PI);
            
            // Карта сжимается до 20% ширины в середине анимации
            Vector3 newScale = startScale;
            newScale.x = startScale.x * (1f - curve * 0.8f);
            transform.localScale = newScale;
            
            yield return null;
        }
        
        // Меняем спрайт когда карта максимально сжата
        image.sprite = faceUp ? faceSprite : backSprite;
        
        // Возвращаем к исходному размеру
        transform.localScale = startScale;
        isAnimating = false;
    }

    public void LockMatched()
    {
        IsMatched = true;
        if (image) image.raycastTarget = false;
        
        StartCoroutine(MatchAnimation());
    }

    private IEnumerator MatchAnimation()
    {
        // Увеличиваем карту
        float elapsed = 0f;
        Vector3 startScale = originalScale;
        Vector3 targetScale = originalScale * matchScale;
        
        while (elapsed < matchDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / matchDuration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
            yield return null;
        }
        
        // Уменьшаем обратно
        elapsed = 0f;
        while (elapsed < matchDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / matchDuration;
            transform.localScale = Vector3.Lerp(targetScale, startScale, progress);
            yield return null;
        }
        
        transform.localScale = originalScale;
    }

    // Дополнительные анимации без DOTween
    public void ShakeOnWrong()
    {
        if (isAnimating) return;
        StartCoroutine(ShakeAnimation());
    }

    private IEnumerator ShakeAnimation()
    {
        Vector3 originalPosition = transform.localPosition;
        float shakeDuration = 0.3f;
        float shakeIntensity = 0.1f;
        float elapsed = 0f;
        
        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / shakeDuration;
            float intensity = shakeIntensity * (1f - progress); // затухание
            
            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-intensity, intensity),
                UnityEngine.Random.Range(-intensity, intensity),
                0f
            );
            
            transform.localPosition = originalPosition + randomOffset;
            yield return null;
        }
        
        transform.localPosition = originalPosition;
    }

    public void FlipWithDelay(float delay)
    {
        StartCoroutine(DelayedFlip(delay));
    }

    private IEnumerator DelayedFlip(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetFaceUp(!IsFaceUp);
    }
    
    // Публичные методы для изменения цвета карты
    public void SetCardColor(Color newColor)
    {
        cardColor = newColor;
        if (image != null)
        {
            image.color = cardColor;
        }
    }
    
    // Метод для установки белого цвета
    public void SetWhiteColor()
    {
        SetCardColor(Color.white);
    }
    
    // Метод для установки исходного цвета
    public void ResetToOriginalColor()
    {
        if (image != null)
        {
            image.color = Color.white; // или любой другой исходный цвет
        }
    }
}