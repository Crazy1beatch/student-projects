using System;

namespace CookApp.Domain.Recipes_Data
{
    public sealed record RecipeText
    {
        public const int MaxLength = 10_000;
        public string Value { get; }

        public RecipeText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Текст рецепта не может быть пустым", nameof(value));
            if (value.Length > MaxLength)
                throw new ArgumentException($"Текст длиннее {MaxLength} символов", nameof(value));
            Value = value.Trim();
        }

        public override string ToString() => Value;
    }
}