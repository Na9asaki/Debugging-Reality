using System;
using System.Collections;
using UnityEngine;
using Game.Source.WorldItems;
using Unity.Cinemachine;
using UnityEngine.Events;

[System.Serializable]
public struct PanelData
{
    public Vector3 originalPosition;
    public Vector3 originalScale;
}

public class Computer : MonoBehaviour, IInteractable
{
    [Header("Camera setup")]
    public Transform playerCamera;
    public Transform cameraTarget; // целевая позиция и поворот для камеры

    [Header("Numeric Target (world space)")]
    public bool useNumericTarget = false;
    public Vector3 targetWorldPosition = Vector3.zero;
    public Vector3 targetWorldEulerAngles = Vector3.zero;

    [Header("Transition")]
    public float moveDurationSeconds = 0.8f;
    public AnimationCurve easing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private CinemachineBrain cinemachineBrain;
    private Coroutine activeTransitionRoutine;
    private bool isInComputerMode = false;

    private Vector3 savedCameraPosition;
    private Quaternion savedCameraRotation;
    private bool savedBrainEnabled = true;
    
    private PanelData[] panelDataArray;
    private int currentOpenPanelIndex = -1; // -1 означает, что ни одна панель не открыта

    [Header("Программы")]
    public GameObject[] panels; // Массив всех панелей
    
    [Header("Анимация панелей")]
    [Tooltip("Длительность анимации открытия панели (в секундах)")]
    [Range(0.1f, 1.0f)]
    public float openAnimationDuration = 0.3f;
    
    [Tooltip("Длительность анимации закрытия панели (в секундах)")]
    [Range(0.1f, 1.0f)]
    public float closeAnimationDuration = 0.2f;
    public GameManager gameManager;

    public UnityEvent OnEnter;
    public UnityEvent OnExit;

    void Awake()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        if (playerCamera != null)
        {
            cinemachineBrain = playerCamera.GetComponent<CinemachineBrain>();
        }
        
        // Инициализируем данные панелей
        InitializePanels();
    }
    
    private void InitializePanels()
    {
        if (panels == null || panels.Length == 0) return;
        
        panelDataArray = new PanelData[panels.Length];
        
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null)
            {
                panelDataArray[i] = new PanelData
                {
                    originalPosition = panels[i].transform.position,
                    originalScale = panels[i].transform.localScale
                };
                
                // Скрываем панель в начале
                panels[i].SetActive(false);
            }
        }
    }
    
    private bool IsValidPanelIndex(int index)
    {
        return index >= 0 && index < panels.Length && panels[index] != null;
    }

    public event Action OnInteract;

    public void Interact()
    {
        OnEnter?.Invoke();
        Debug.Log("Interacting with computer");

        if (isInComputerMode)
        {
            //return;
        }

        // Save current state
        if (playerCamera != null)
        {
            savedCameraPosition = playerCamera.position;
            savedCameraRotation = playerCamera.rotation;
        }
        if (cinemachineBrain != null)
        {
            savedBrainEnabled = cinemachineBrain.enabled;
            cinemachineBrain.enabled = false; // отключаем бленды виртуальных камер, чтобы вручную двигать трансформ
        }

        if (activeTransitionRoutine != null)
        {
            StopCoroutine(activeTransitionRoutine);
        }
        activeTransitionRoutine = StartCoroutine(EnterComputerModeRoutine());
        isInComputerMode = true;
        
        // Разблокируем курсор для управления компьютером
        SetCursorForComputerMode();
    }

    void Update()
    {
        if (isInComputerMode && Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentOpenPanelIndex >= 0)
            {
                HidePanel(currentOpenPanelIndex);
            }
            else
            {
                ReturnToPreviousState();
            }
        }
    }

    private void ReturnToPreviousState()
    {
        if (activeTransitionRoutine != null)
        {
            StopCoroutine(activeTransitionRoutine);
        }
        activeTransitionRoutine = StartCoroutine(ExitComputerModeRoutine());
    }

    private IEnumerator EnterComputerModeRoutine()
    {
        yield return SmoothMoveCameraToTarget();
        activeTransitionRoutine = null;
    }

    private IEnumerator ExitComputerModeRoutine()
    {
        // Скрываем все открытые панели
        if (currentOpenPanelIndex >= 0)
        {
            yield return HidePanelRoutine(currentOpenPanelIndex);
        }
        
        yield return SmoothMoveCamera(savedCameraPosition, savedCameraRotation);
        if (cinemachineBrain != null)
        {
            cinemachineBrain.enabled = savedBrainEnabled;
        }
        isInComputerMode = false;
        activeTransitionRoutine = null;
        
        // Блокируем курсор обратно для игрового режима
        SetCursorForGameplay();
        OnExit?.Invoke();
    }

    private IEnumerator SmoothMoveCameraToTarget()
    {
        if (playerCamera == null)
        {
            yield break;
        }

        // Определяем целевые позицию и поворот
        Vector3 endPosition;
        Quaternion endRotation;
        if (useNumericTarget)
        {
            endPosition = targetWorldPosition;
            endRotation = Quaternion.Euler(targetWorldEulerAngles);
        }
        else
        {
            if (cameraTarget == null)
            {
                yield break;
            }
            endPosition = cameraTarget.position;
            endRotation = cameraTarget.rotation;
        }

        yield return SmoothMoveCamera(endPosition, endRotation);
    }

    private IEnumerator SmoothMoveCamera(Vector3 endPosition, Quaternion endRotation)
    {
        Vector3 startPosition = playerCamera.position;
        Quaternion startRotation = playerCamera.rotation;

        float elapsed = 0f;
        while (elapsed < moveDurationSeconds)
        {
            float t = moveDurationSeconds > 0f ? elapsed / moveDurationSeconds : 1f;
            t = easing != null ? easing.Evaluate(t) : t;

            playerCamera.position = Vector3.Lerp(startPosition, endPosition, t);
            playerCamera.rotation = Quaternion.Slerp(startRotation, endRotation, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        playerCamera.SetPositionAndRotation(endPosition, endRotation);
    }
    
    // Экспортная функция для открытия панели по индексу
    public void ShowPanel(int panelIndex)
    {
        if (IsValidPanelIndex(panelIndex) && currentOpenPanelIndex == -1)
        {
            Debug.Log($"ShowPanel: Открываем панель {panelIndex}");
            StartCoroutine(ShowPanelRoutine(panelIndex));
            gameManager.RestartGame();
        }
        else
        {
            Debug.Log($"ShowPanel: Не удалось открыть панель {panelIndex}. Valid: {IsValidPanelIndex(panelIndex)}, Current: {currentOpenPanelIndex}");
        }
    }
    
    // Экспортная функция для скрытия панели по индексу
    public void HidePanel(int panelIndex)
    {
        if (IsValidPanelIndex(panelIndex) && currentOpenPanelIndex == panelIndex)
        {
            StartCoroutine(HidePanelRoutine(panelIndex));
        }
    }
    
    // Экспортная функция для открытия панели по имени (для удобства)
    public void ShowPanelByName(string panelName)
    {
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null && panels[i].name == panelName)
            {
                ShowPanel(i);
                break;
            }
        }
    }
    
    private IEnumerator ShowPanelRoutine(int panelIndex)
    {
        if (!IsValidPanelIndex(panelIndex)) yield break;
        
        currentOpenPanelIndex = panelIndex;
        GameObject panel = panels[panelIndex];
        PanelData data = panelDataArray[panelIndex];
        
        // Активируем панель
        panel.SetActive(true);
        
        // Простая анимация появления как в Windows
        float elapsed = 0f;
        float duration = openAnimationDuration;
        
        // Начинаем с нулевого масштаба
        panel.transform.localScale = Vector3.zero;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            t = Mathf.SmoothStep(0f, 1f, t); // Плавная кривая
            
            // Анимируем только масштаб
            panel.transform.localScale = Vector3.Lerp(Vector3.zero, data.originalScale, t);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Финальный размер
        panel.transform.localScale = data.originalScale;
    }
    
    private IEnumerator HidePanelRoutine(int panelIndex)
    {
        if (!IsValidPanelIndex(panelIndex)) yield break;
        
        GameObject panel = panels[panelIndex];
        PanelData data = panelDataArray[panelIndex];
        
        // Простая анимация исчезновения как в Windows
        float elapsed = 0f;
        float duration = closeAnimationDuration;
        
        Vector3 startScale = panel.transform.localScale;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            t = Mathf.SmoothStep(0f, 1f, t); // Плавная кривая
            
            // Анимируем только масштаб
            panel.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Скрываем панель
        panel.SetActive(false);
        currentOpenPanelIndex = -1;
    }
    
    private void SetCursorForComputerMode()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    private void SetCursorForGameplay()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
