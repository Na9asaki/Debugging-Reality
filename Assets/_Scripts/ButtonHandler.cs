using UnityEngine;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    [Header("Настройки кнопки")]
    [SerializeField] private string buttonText = "Кнопка";
    [SerializeField] private bool closePanelOnClick = true;
    
    private Button button;
    private Text buttonTextComponent;
    
    void Start()
    {
        // Находим компоненты
        button = GetComponent<Button>();
        buttonTextComponent = GetComponentInChildren<Text>();
        
        // Устанавливаем текст кнопки
        if (buttonTextComponent != null)
        {
            buttonTextComponent.text = buttonText;
        }
        
        // Добавляем обработчик нажатия
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
        }
    }
    
    public void OnButtonClick()
    {
        Debug.Log($"Нажата кнопка: {buttonText}");
        
        // Закрываем панель если нужно
        if (closePanelOnClick)
        {
            DialogSystem.HideButtonPanel();
        }
    }
    
    void OnDestroy()
    {
        // Убираем обработчик
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClick);
        }
    }
}
