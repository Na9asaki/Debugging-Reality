using System;
using UnityEngine;
using TMPro;
using System.Collections;

public class DialogSystem : MonoBehaviour
{
    [Header("UI элементы")]
    [SerializeField] private TextMeshProUGUI dialogText; // Текстовое поле для вывода диалогов
    [SerializeField] private RectTransform buttonPanel; // Панель с кнопками
    
    [Header("Настройки анимации")]
    [SerializeField] private float textDisplayDuration = 3f; // Время отображения текста
    [SerializeField] private float fadeInDuration = 0.3f; // Время появления
    [SerializeField] private float fadeOutDuration = 0.3f; // Время исчезновения
    [SerializeField] private float panelSlideDuration = 0.5f; // Время выезда панели
    
    [Header("Настройки текста")]
    [SerializeField] private bool useTypewriterEffect = true; // Эффект печатной машинки
    [SerializeField] private float typewriterSpeed = 0.05f; // Скорость печати
    
    // Singleton instance
    private Coroutine typewriterCoroutine;
    private static DialogSystem _instance;
    public static DialogSystem Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DialogSystem>();
                
                if (_instance == null)
                {
                    GameObject go = new GameObject("DialogSystem");
                    _instance = go.AddComponent<DialogSystem>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }
    
    // Приватные переменные
    private CanvasGroup canvasGroup;
    private Coroutine currentDialogCoroutine;
    private bool isDialogActive = false;
    
    // Переменные для панели с кнопками
    private Vector2 buttonPanelStartPos;
    private Vector2 buttonPanelEndPos;
    private Coroutine currentPanelCoroutine;
    private bool isButtonPanelActive = false;
    
    // Переменные для управления камерой
    [SerializeField]private MonoBehaviour cameraController;
    [SerializeField]private bool wasCameraControllerEnabled = false;
    
    void Awake()
    {
        // Singleton pattern implementation
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDialogSystem();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (_instance == this)
        {
            InitializeDialogSystem();
        }
    }
    
    private void InitializeDialogSystem()
    {
        // Находим CanvasGroup или создаем его
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        // Находим текстовое поле если не назначено
        if (dialogText == null)
        {
            dialogText = GetComponentInChildren<TextMeshProUGUI>();
            
        }
        
        // Скрываем диалог в начале
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        
        if (dialogText != null)
        {
            dialogText.text = "";
        }
        
        // Инициализируем панель с кнопками
        if (buttonPanel != null)
        {
            // Устанавливаем фиксированные позиции для показа и скрытия
            // Показанная позиция - в нижней части канваса, но видимая
            buttonPanelEndPos = new Vector2(0f, -430f);
            
            // Скрытая позиция - ниже канваса
            buttonPanelStartPos = new Vector2(0f, -800f);
            
            // Скрываем панель в начале
            buttonPanel.anchoredPosition = buttonPanelStartPos;
        }
        
        // Находим контроллер камеры
        FindCameraController();
    }
    
    /// <summary>
    /// Показать диалог с текстом (статический метод для вызова откуда угодно)
    /// </summary>
    /// <param name="text">Текст для отображения</param>
    public static void Ask(string text)
    {
        if (Instance != null)
        {
            Instance.ShowDialog(text);
        }
        else
        {
            Debug.LogError("DialogSystem не найден в сцене!");
        }
    }
    
    /// <summary>
    /// Показать диалог с текстом (экземплярный метод)
    /// </summary>
    /// <param name="text">Текст для отображения</param>
    public void ShowDialog(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Debug.LogWarning("Попытка показать пустой диалог");
            return;
        }
        
        if (dialogText == null)
        {
            Debug.LogError("Текстовое поле не назначено!");
            return;
        }
        
        // Останавливаем предыдущий диалог если он активен
        if (currentDialogCoroutine != null)
        {
            StopCoroutine(currentDialogCoroutine);
        }
        
        // Запускаем новый диалог
        currentDialogCoroutine = StartCoroutine(DialogCoroutine(text));
    }
    
    /// <summary>
    /// Показать диалог с кастомной длительностью
    /// </summary>
    /// <param name="text">Текст для отображения</param>
    /// <param name="duration">Длительность отображения</param>
    public static void Ask(string text, float duration)
    {
        if (Instance != null)
        {
            Instance.ShowDialog(text, duration);
        }
    }
    
    public void ShowDialog(string text, float duration)
    {
        if (string.IsNullOrEmpty(text))
        {
            Debug.LogWarning("Попытка показать пустой диалог");
            return;
        }
        
        if (dialogText == null)
        {
            Debug.LogError("Текстовое поле не назначено!");
            return;
        }
        
        // Останавливаем предыдущий диалог если он активен
        if (currentDialogCoroutine != null)
        {
            dialogText.text = string.Empty;
            StopAllCoroutines();
            StopCoroutine(currentDialogCoroutine);
        }
        
        // Запускаем новый диалог с кастомной длительностью
        currentDialogCoroutine = StartCoroutine(DialogCoroutine(text, duration));
    }
    
    /// <summary>
    /// Скрыть диалог принудительно
    /// </summary>
    public static void Hide()
    {
        if (Instance != null)
        {
            Instance.HideDialog();
        }
    }
    
    public void HideDialog()
    {
        if (currentDialogCoroutine != null)
        {
            StopCoroutine(currentDialogCoroutine);
            currentDialogCoroutine = null;
        }
        
        StartCoroutine(FadeOutCoroutine());
    }
    
    private IEnumerator DialogCoroutine(string text, float customDuration = -1f)
    {
        isDialogActive = true;
        dialogText.text = String.Empty;
        float displayDuration = customDuration > 0 ? customDuration : textDisplayDuration;

        yield return StartCoroutine(FadeInCoroutine());

        if (useTypewriterEffect)
        {
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
            }
            typewriterCoroutine = StartCoroutine(TypewriterEffect(text));
            yield return typewriterCoroutine;
        }
        else
        {
            dialogText.text = text;
        }

        yield return new WaitForSeconds(displayDuration);
        yield return StartCoroutine(FadeOutCoroutine());

        isDialogActive = false;
        currentDialogCoroutine = null;
    }
    
    private IEnumerator FadeInCoroutine()
    {
        float elapsed = 0f;
        
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = alpha;
            }
            
            yield return null;
        }
        
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
    }
    
    private IEnumerator FadeOutCoroutine()
    {
        float elapsed = 0f;
        
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = alpha;
            }
            
            yield return null;
        }
        
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        
        // Очищаем текст
        if (dialogText != null)
        {
            dialogText.text = "";
        }
    }
    
    private IEnumerator TypewriterEffect(string text)
    {
        dialogText.text = "";
        
        for (int i = 0; i < text.Length; i++)
        {
            dialogText.text += text[i];
            yield return new WaitForSeconds(typewriterSpeed);
        }
    }
    
    /// <summary>
    /// Проверить, активен ли диалог
    /// </summary>
    public static bool IsDialogActive()
    {
        return Instance != null && Instance.isDialogActive;
    }
    
    /// <summary>
    /// Получить текущий текст диалога
    /// </summary>
    public static string GetCurrentText()
    {
        return Instance != null && Instance.dialogText != null ? Instance.dialogText.text : "";
    }
    
    /// <summary>
    /// Показать панель с кнопками (статический метод для вызова откуда угодно)
    /// </summary>
    public static void ShowButtonPanel()
    {
        if (Instance != null)
        {
            Instance.ShowButtonPanelInternal();
        }
        else
        {
            Debug.LogError("DialogSystem не найден в сцене!");
        }
    }
    
    /// <summary>
    /// Скрыть панель с кнопками (статический метод для вызова откуда угодно)
    /// </summary>
    public static void HideButtonPanel()
    {
        if (Instance != null)
        {
            Instance.HideButtonPanelInternal();
        }
    }
    
    /// <summary>
    /// Проверить, активна ли панель с кнопками
    /// </summary>
    public static bool IsButtonPanelActive()
    {
        return Instance != null && Instance.isButtonPanelActive;
    }
    
    /// <summary>
    /// Внутренний метод показа панели с кнопками
    /// </summary>
    private void ShowButtonPanelInternal()
    {
        if (buttonPanel == null)
        {
            Debug.LogError("Панель с кнопками не назначена!");
            return;
        }
        
        if (isButtonPanelActive)
        {
            Debug.LogWarning("Панель с кнопками уже активна!");
            return;
        }
        
        // Останавливаем предыдущую анимацию если она активна
        if (currentPanelCoroutine != null)
        {
            StopCoroutine(currentPanelCoroutine);
        }
        
        // Разблокируем курсор
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        // Отключаем управление камерой
        DisableCameraController();
        
        // Запускаем анимацию выезда панели
        currentPanelCoroutine = StartCoroutine(ShowButtonPanelCoroutine());
    }
    
    /// <summary>
    /// Внутренний метод скрытия панели с кнопками
    /// </summary>
    private void HideButtonPanelInternal()
    {
        if (buttonPanel == null)
        {
            Debug.LogError("Панель с кнопками не назначена!");
            return;
        }
        
        if (!isButtonPanelActive)
        {
            Debug.LogWarning("Панель с кнопками уже скрыта!");
            return;
        }
        
        // Останавливаем предыдущую анимацию если она активна
        if (currentPanelCoroutine != null)
        {
            StopCoroutine(currentPanelCoroutine);
        }
        
        // Блокируем курсор
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Включаем управление камерой обратно
        EnableCameraController();
        
        // Запускаем анимацию скрытия панели
        currentPanelCoroutine = StartCoroutine(HideButtonPanelCoroutine());
    }
    
    /// <summary>
    /// Обработчик нажатия на кнопку (вызывать из кнопок)
    /// </summary>
    public void OnButtonClicked()
    {
        HideButtonPanelInternal();
    }
    
    /// <summary>
    /// Корутина показа панели с кнопками
    /// </summary>
    private IEnumerator ShowButtonPanelCoroutine()
    {
        isButtonPanelActive = true;
        float elapsed = 0f;
        
        while (elapsed < panelSlideDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / panelSlideDuration;
            t = Mathf.SmoothStep(0f, 1f, t); // Плавная кривая
            
            // Анимируем позицию панели
            buttonPanel.anchoredPosition = Vector2.Lerp(buttonPanelStartPos, buttonPanelEndPos, t);
            
            yield return null;
        }
        
        // Финальная позиция
        buttonPanel.anchoredPosition = buttonPanelEndPos;
        currentPanelCoroutine = null;
    }
    
    /// <summary>
    /// Корутина скрытия панели с кнопками
    /// </summary>
    private IEnumerator HideButtonPanelCoroutine()
    {
        isButtonPanelActive = false;
        float elapsed = 0f;
        
        while (elapsed < panelSlideDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / panelSlideDuration;
            t = Mathf.SmoothStep(0f, 1f, t); // Плавная кривая
            
            // Анимируем позицию панели
            buttonPanel.anchoredPosition = Vector2.Lerp(buttonPanelEndPos, buttonPanelStartPos, t);
            
            yield return null;
        }
        
        // Финальная позиция
        buttonPanel.anchoredPosition = buttonPanelStartPos;
        currentPanelCoroutine = null;
    }
    
    /// <summary>
    /// Найти контроллер камеры в сцене
    /// </summary>
    private void FindCameraController()
    {
        // Ищем скрипт управления камерой (может быть MouseLook, CameraController, PlayerController и т.д.)
        //cameraController = FindFirstObjectByType<MonoBehaviour>();
        
        // Если не нашли, попробуем найти по имени
        //if (cameraController == null)
        //{
        //    GameObject camera = GameObject.Find("Main Camera");
        //    if (camera != null)
            //{
            //    cameraController = camera.GetComponent<MonoBehaviour>();
          //  }
        //}
    }
    
    /// <summary>
    /// Отключить управление камерой
    /// </summary>
    private void DisableCameraController()
    {
        if (cameraController != null)
        {
            wasCameraControllerEnabled = cameraController.enabled;
            cameraController.enabled = false;
        }
    }
    
    /// <summary>
    /// Включить управление камерой
    /// </summary>
    private void EnableCameraController()
    {
        if (cameraController != null && wasCameraControllerEnabled)
        {
            cameraController.enabled = true;
        }
    }
    
    void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}
