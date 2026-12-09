using System;

namespace CookApp.Domain.Recipes_Data;

/// <summary>Один шаг инструкции по приготовлению.</summary>
public sealed record RecipeStep
{
    public int StepNumber { get; }
    public string Text { get; }
    public StepTimer? Timer { get; }
    public bool HasTimer => Timer is not null;

    // Один публичный конструктор сохраняет совместимость с System.Text.Json.
    // Для старых JSON-документов без StepNumber используется значение 1.
    public RecipeStep(string text, StepTimer? timer = null, int stepNumber = 1)
    {
        if (stepNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(stepNumber), "Номер шага должен быть положительным.");
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Текст шага не может быть пустым", nameof(text));
        if (text.Trim().Length > 2_000)
            throw new ArgumentException("Текст шага не должен превышать 2000 символов", nameof(text));

        StepNumber = stepNumber;
        Text = text.Trim();
        Timer = timer;
    }
}
