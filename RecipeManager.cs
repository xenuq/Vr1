using System;
using System.Collections.Generic;
using UnityEngine;

public enum StepState { NotStarted, InProgress, Done, NeedsRetry }

[Serializable]
public class RecipeStep
{
    public string title;            // текст шага для панели рецепта
    public string hint;             // подсказка при бездействии
    public StepState state = StepState.NotStarted;
}

/// Линейная последовательность шагов рецепта (MVP, раздел 3.7 дизайн-документа).
public class RecipeManager : MonoBehaviour
{
    public List<RecipeStep> steps = new List<RecipeStep>();
    public float idleHintDelay = 8f;

    public event Action<int> OnStepStarted;
    public event Action<string> OnError;      // сообщение для UI/звука
    public event Action OnRecipeCompleted;

    int current = -1;
    float lastActionTime;

    public RecipeStep Current => current >= 0 && current < steps.Count ? steps[current] : null;

    public void StartRecipe() { current = -1; lastActionTime = Time.time; Advance(); }

    /// Вызывается, когда игрок правильно выполнил текущий шаг.
    public void Advance()
    {
        if (Current != null) Current.state = StepState.Done;
        current++;
        lastActionTime = Time.time;
        if (current >= steps.Count) { OnRecipeCompleted?.Invoke(); return; }
        steps[current].state = StepState.InProgress;
        OnStepStarted?.Invoke(current);
    }

    /// Ошибка не блокирует прохождение: шаг помечается для повтора.
    public void Fail(string message)
    {
        if (Current != null) Current.state = StepState.NeedsRetry;
        lastActionTime = Time.time;
        OnError?.Invoke(message);
        if (Current != null) Current.state = StepState.InProgress;
    }

    void Update()
    {
        if (Current != null && Time.time - lastActionTime > idleHintDelay)
        {
            OnError?.Invoke("Подсказка: " + Current.hint);
            lastActionTime = Time.time;
        }
    }
}
