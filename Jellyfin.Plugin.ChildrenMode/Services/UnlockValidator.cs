using System;

namespace Jellyfin.Plugin.ChildrenMode.Services;

/// <summary>
/// Unlock validation service for generating and verifying math questions.
/// </summary>
public class UnlockValidator
{
    private readonly Random _random;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnlockValidator"/> class.
    /// </summary>
    public UnlockValidator()
    {
        _random = new Random();
    }

    /// <summary>
    /// Generates a random math question.
    /// </summary>
    /// <returns>A math question.</returns>
    public MathQuestion GenerateQuestion()
    {
        // Generate two random numbers between 0-100
        var num1 = _random.Next(0, 101);
        var num2 = _random.Next(0, 101);

        // Randomly choose operator (addition or subtraction)
        var operatorType = _random.Next(0, 2);
        var operatorSymbol = operatorType == 0 ? "+" : "-";

        int answer;
        if (operatorType == 0)
        {
            // Addition
            answer = num1 + num2;
        }
        else
        {
            // Subtraction, ensure positive result
            if (num1 < num2)
            {
                (num1, num2) = (num2, num1);
            }

            answer = num1 - num2;
        }

        return new MathQuestion
        {
            Number1 = num1,
            Number2 = num2,
            Operator = operatorSymbol,
            Answer = answer,
            QuestionText = string.Format("{0} {1} {2} = ?", num1, operatorSymbol, num2),
            GeneratedAt = DateTime.UtcNow,
        };
    }

    /// <summary>
    /// Validates the answer to a math question.
    /// </summary>
    /// <param name="question">The math question.</param>
    /// <param name="userAnswer">The user's answer.</param>
    /// <returns>True if the answer is correct; otherwise, false.</returns>
    public bool ValidateAnswer(MathQuestion question, int userAnswer)
    {
        if (question == null)
        {
            return false;
        }

        return question.Answer == userAnswer;
    }

    /// <summary>
    /// Validates the answer to a math question (string format).
    /// </summary>
    /// <param name="question">The math question.</param>
    /// <param name="userAnswer">The user's answer as a string.</param>
    /// <returns>True if the answer is correct; otherwise, false.</returns>
    public bool ValidateAnswer(MathQuestion question, string userAnswer)
    {
        if (question == null || string.IsNullOrWhiteSpace(userAnswer))
        {
            return false;
        }

        if (int.TryParse(userAnswer.Trim(), out var answer))
        {
            return ValidateAnswer(question, answer);
        }

        return false;
    }
}

/// <summary>
/// Math question model.
/// </summary>
public class MathQuestion
{
    /// <summary>
    /// Gets or sets the first number.
    /// </summary>
    public int Number1 { get; set; }

    /// <summary>
    /// Gets or sets the second number.
    /// </summary>
    public int Number2 { get; set; }

    /// <summary>
    /// Gets or sets the operator (+ or -).
    /// </summary>
    public string Operator { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the correct answer.
    /// </summary>
    public int Answer { get; set; }

    /// <summary>
    /// Gets or sets the question text.
    /// </summary>
    public string QuestionText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the generation time.
    /// </summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>
    /// Gets a value indicating whether the question is expired (5-minute validity).
    /// </summary>
    public bool IsExpired => (DateTime.UtcNow - GeneratedAt).TotalMinutes > 5;
}

/// <summary>
/// Unlock validation result.
/// </summary>
public class UnlockResult
{
    /// <summary>
    /// Gets or sets a value indicating whether validation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the error message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the new time limit in minutes.
    /// </summary>
    public int NewTimeLimit { get; set; }

    /// <summary>
    /// Gets or sets the unlock time.
    /// </summary>
    public DateTime UnlockedAt { get; set; }
}
