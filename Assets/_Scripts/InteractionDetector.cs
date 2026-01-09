using _Scripts;
using UnityEngine;

public class InteractionDetector : MonoBehaviour
{
public float maxInteractDistance = 3f;
public LayerMask interactableLayer; // слой для объектов, с которыми можно взаимодействовать
public Camera playerCamera; // камера персонажа (часто MainCamera родитель может быть)

// UI подсказка
public GameObject interactionHint; // ссылка на UI элемент подсказки
public string hintText = "Нажмите E чтобы взаимодействовать";

// При необходимости можно использовать TextMeshPro
// public TMP_Text hintTMP;

private GameObject currentInteractable;

void Start()
{
    if (interactionHint != null)
    {
        interactionHint.SetActive(false);
    }
    // если камера не назначена в инспекторе, попробуйте найти её как дочерний объект
    if (playerCamera == null)
    {
        var cam = GetComponentInChildren<Camera>();
        if (cam != null) playerCamera = cam;
    }
}

void Update()
{
    DetectInteractable();
    HandleInput();
}

void DetectInteractable()
{
    Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
    RaycastHit hit;
    if (Physics.Raycast(ray, out hit, maxInteractDistance, interactableLayer))
    {
        // Можно проверить тег/слой конкретного объекта
        currentInteractable = hit.collider.gameObject;
        ShowHint(true);
    }
    else
    {
        currentInteractable = null;
        ShowHint(false);
    }
}

void HandleInput()
{
    if (currentInteractable != null && Input.GetKeyDown(KeyCode.E))
    {
        // Вызов взаимодействия. Объект может иметь свой компонент, например IInteractable
        var interactable = currentInteractable.GetComponent<IInteractable>();
        if (interactable != null)
        {
            interactable.Interact();
        }
        // Можно также просто вызвать событие на объекте
    }
}

void ShowHint(bool show)
{
    if (interactionHint != null)
    {
        interactionHint.SetActive(show);
        if (show)
        {
            // при необходимости можно обновлять текст
            // если используете TextMeshPro: hintTMP.text = hintText;
        }
    }
}
}
