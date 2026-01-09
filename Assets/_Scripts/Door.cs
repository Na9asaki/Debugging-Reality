using System;
using Game.Source.WorldItems;
using UnityEngine;
using Random = UnityEngine.Random;

public class Door: MonoBehaviour, IInteractable
{
    [Header("Случайные фразы")]
    [SerializeField] private string[] randomPhrases = {
        "Кто там?",
        "Кто стучится в дверь?",
        "Кто это там?",
        "Кто пришел?",
        "Кто там ходит?"
    };

    public event Action OnInteract;

    public void Interact()
    {
        Debug.Log("Door interacted");
        
        // Выбираем случайную фразу
        string randomPhrase = randomPhrases[Random.Range(0, randomPhrases.Length)];
        DialogSystem.Ask(randomPhrase);
    }
}
