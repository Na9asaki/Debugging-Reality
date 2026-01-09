using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using Game.Source.GlobalChanges;

public class ScoreSoundController : MonoBehaviour
{
    [Header("FMOD Settings")]
    [Tooltip("FMOD Event с параметром ScoreStage")]
    public EventReference fmodEvent;
    [Tooltip("Имя параметра в FMOD (должно совпадать с названием в FMOD Studio)")]
    public string parameterName = "ScoreStage";

    private EventInstance eventInstance;
    private float currentStage = -1;
    private float pendingStage = -1;

    private void OnEnable()
    {
        // Подписка на смену дня через полный путь к классу DayService
        Game.Source.GlobalChanges.DayService.OnDayChange += HandleNewDay;
        AwarenessInfluenceProvider.OnAwarenessChanged += UpdateScore;
    }

    private void OnDisable()
    {
        // Отписка
        Game.Source.GlobalChanges.DayService.OnDayChange -= HandleNewDay;
        AwarenessInfluenceProvider.OnAwarenessChanged -= UpdateScore;
    }

    private void Start()
    {
        // Создаём и запускаем FMOD-ивент
        eventInstance = RuntimeManager.CreateInstance(fmodEvent);
        eventInstance.start();
    }

    /// <summary>
    /// Вызывается при изменении очков
    /// </summary>
    public void UpdateScore(float newScore)
    {
        float stage = GetStageFromScore(newScore);

        if (stage != currentStage)
        {
            pendingStage = stage; // Запомним на следующий день
        }
    }

    /// <summary>
    /// Обновляет параметр FMOD при смене дня
    /// </summary>
    private void HandleNewDay(int day)
    {
        // Первые 3 дня всегда параметр 1
        if (day <= 3)
        {
            currentStage = 1;
            eventInstance.setParameterByName(parameterName, currentStage);
            pendingStage = -1; // Сбрасываем
            return;
        }

        // После 3-го дня — обычная логика
        if (pendingStage != -1 && pendingStage != currentStage)
        {
            currentStage = pendingStage;
            eventInstance.setParameterByName(parameterName, currentStage);
            pendingStage = -1;
        }
    }

    /// <summary>
    /// Возвращает discrete-значение по очкам
    /// </summary>
    private int GetStageFromScore(float score)
    {
        if (score <= 17) return 3;
        else if (score <= 34) return 2;
        else if (score <= 61) return 1;
        else if (score <= 100) return 4;
        else return 4; // На случай, если >100
    }

    private void OnDestroy()
    {
        eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        eventInstance.release();
    }
}
