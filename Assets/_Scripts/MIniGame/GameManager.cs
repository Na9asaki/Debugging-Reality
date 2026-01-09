using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using TMPro;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private CardSet cardSet;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform gameBoard;
    [SerializeField] private int gridWidth = 4;
    [SerializeField] private int gridHeight = 4;
    
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Button restartButton;
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private GameObject dialogPanel;
    [SerializeField] private TMP_Text finalScoreText;
    
    [Header("Game State")]
    [SerializeField] private float cardFlipDelay = 1f;
    [SerializeField] private float cardSpacing = 1.1f;
    
    private List<Card> allCards = new List<Card>();
    private Card firstCard;
    private Card secondCard;
    private bool canClick = true;
    private int score = 0;
    private int matchedPairs = 0;
    private float gameTime = 0f;
    private bool gameActive = false;
    
    [HideInInspector] public int totalPairs = 2;

    private void Awake()
    {
    }

    private void Start()
    {
        //InitializeGame();
        dialogPanel.SetActive(true);
        

    }

    public void SetCardSet(CardSet cardSet)
    {
        this.cardSet = cardSet;
    }

    public void StartGame()
    {
        InitializeGame();
        //dialogPanel.SetActive(true);
        dialogPanel.SetActive(false);
        gameActive = true;
        SetupUI();
    }

    public void LeaveGame()
    {
        InitializeGame();
        //dialogPanel.SetActive(true);
        dialogPanel.SetActive(false);

        SetupUI();
    }

    private void Update()
    {
        if (gameActive)
        {
            gameTime += Time.deltaTime;
            UpdateTimer();
        }
    }

    private void InitializeGame()
    {
        if (cardSet == null || cardPrefab == null)
        {
            Debug.LogError("CardSet or CardPrefab not assigned!");
            return;
        }

        CreateGameBoard();
        SetupCardEvents();
        gameActive = true;
    }

    private void CreateGameBoard()
    {
        // Очищаем доску
        foreach (Transform child in gameBoard)
        {
            Destroy(child.gameObject);
        }
        allCards.Clear();
        Debug.Log($"Creating game board {totalPairs}");
        // Создаем пары карт
        List<int> pairIds = new List<int>();
        for (int i = 0; i < totalPairs; i++)
        {
            pairIds.Add(i);
            pairIds.Add(i); // Добавляем дважды для пары
        }

        // Перемешиваем карты
        ShuffleList(pairIds);

        // Размещаем карты на доске
        int cardIndex = 0;
        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                if (cardIndex >= pairIds.Count) break;

                GameObject cardObj = Instantiate(cardPrefab, Vector3.zero, Quaternion.identity);
                cardObj.transform.SetParent(gameBoard, false);
                Card card = cardObj.GetComponent<Card>();
                card.transform.localScale = new Vector3(3.713593f, 8.331751f, -9.797848e-06f);

                if (card != null)
                {
                    int pairId = pairIds[cardIndex];
                    Sprite faceSprite = cardSet.sprites[pairId % cardSet.sprites.Count];
                    
                    card.Setup(faceSprite, cardSet.backSprite, pairId);
                    allCards.Add(card);
                }

                cardIndex++;
            }
        }
    }

    private void SetupCardEvents()
    {
        foreach (var card in allCards)
        {
            card.OnClicked += OnCardClicked;
        }
    }

    private void OnCardClicked(Card clickedCard)
    {
        if (!canClick || clickedCard.IsMatched || clickedCard.IsFaceUp)
            return;


        if (firstCard == null)
        {
            // Первая карта
            firstCard = clickedCard;
            clickedCard.SetFaceUp(true);
        }
        else if (secondCard == null && clickedCard != firstCard)
        {
            // Вторая карта
            secondCard = clickedCard;
            clickedCard.SetFaceUp(true);
            canClick = false;

            // Проверяем совпадение
            StartCoroutine(CheckMatch());
        }
    }

    private IEnumerator CheckMatch()
    {
        yield return new WaitForSeconds(cardFlipDelay);

        if (firstCard.PairId == secondCard.PairId)
        {
            firstCard.LockMatched();
            secondCard.LockMatched();
            
            score += 100;
            matchedPairs++;
            
            UpdateScore();
            
            if (matchedPairs >= totalPairs)
            {
                StartCoroutine(GameOver());
            }
        }
        else
        {
            firstCard.SetFaceUp(false);
            secondCard.SetFaceUp(false);
            

            score = Mathf.Max(0, score - 10);
            UpdateScore();
        }

        firstCard = null;
        secondCard = null;
        canClick = true;
    }

    private void SetupUI()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        UpdateScore();
        UpdateTimer();
    }

    private void UpdateScore()
    {
        if (scoreText != null)
            scoreText.text = $"Очки: {score}";
    }

    private void UpdateTimer()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60f);
            int seconds = Mathf.FloorToInt(gameTime % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private IEnumerator GameOver()
    {
        gameActive = false;
        yield return new WaitForSeconds(1f);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = $"Final Score: {score}\nTime: {timerText.text}";
        }
    }

    public void RestartGame()
    {
   
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

    
        score = 0;
        matchedPairs = 0;
        gameTime = 0f;
        firstCard = null;
        secondCard = null;
        canClick = true;

        // Пересоздаем доску
        //InitializeGame();
        //UpdateScore();
        //UpdateTimer();
       dialogPanel.SetActive(true);
       gameActive = false;
       foreach (Transform child in gameBoard)
        {
            Destroy(child.gameObject);
        }
        allCards.Clear();
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    // Публичные методы для UI
    public void PauseGame()
    {
        gameActive = false;
        canClick = false;
    }

    public void ResumeGame()
    {
        gameActive = true;
        canClick = true;
    }
}