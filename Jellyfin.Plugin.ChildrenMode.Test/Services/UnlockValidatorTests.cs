using Jellyfin.Plugin.ChildrenMode.Services;
using Xunit;

namespace Jellyfin.Plugin.ChildrenMode.Test.Services;

/// <summary>
/// Unit tests for UnlockValidator.
/// </summary>
public class UnlockValidatorTests
{
    private readonly UnlockValidator _validator;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnlockValidatorTests"/> class.
    /// </summary>
    public UnlockValidatorTests()
    {
        _validator = new UnlockValidator();
    }

    /// <summary>
    /// Tests that GenerateQuestion creates a valid question.
    /// </summary>
    [Fact]
    public void GenerateQuestion_ShouldCreateValidQuestion()
    {
        // Act
        var question = _validator.GenerateQuestion();

        // Assert
        Assert.NotNull(question);
        Assert.InRange(question.Number1, 0, 100);
        Assert.InRange(question.Number2, 0, 100);
        Assert.True(question.Operator == "+" || question.Operator == "-");
        Assert.NotEmpty(question.QuestionText);
        Assert.False(question.IsExpired);
    }

    /// <summary>
    /// Tests that ValidateAnswer correctly validates addition.
    /// </summary>
    [Fact]
    public void ValidateAnswer_Addition_ShouldReturnTrue()
    {
        // Arrange
        var question = new MathQuestion
        {
            Number1 = 5,
            Number2 = 3,
            Operator = "+",
            Answer = 8,
            QuestionText = "5 + 3 = ?",
        };

        // Act
        var result = _validator.ValidateAnswer(question, 8);

        // Assert
        Assert.True(result);
    }

    /// <summary>
    /// Tests that ValidateAnswer correctly rejects wrong answer.
    /// </summary>
    [Fact]
    public void ValidateAnswer_WrongAnswer_ShouldReturnFalse()
    {
        // Arrange
        var question = new MathQuestion
        {
            Number1 = 5,
            Number2 = 3,
            Operator = "+",
            Answer = 8,
            QuestionText = "5 + 3 = ?",
        };

        // Act
        var result = _validator.ValidateAnswer(question, 10);

        // Assert
        Assert.False(result);
    }

    /// <summary>
    /// Tests that ValidateAnswer works with string input.
    /// </summary>
    [Fact]
    public void ValidateAnswer_StringInput_ShouldWork()
    {
        // Arrange
        var question = new MathQuestion
        {
            Number1 = 10,
            Number2 = 5,
            Operator = "-",
            Answer = 5,
            QuestionText = "10 - 5 = ?",
        };

        // Act
        var result = _validator.ValidateAnswer(question, "5");

        // Assert
        Assert.True(result);
    }

    /// <summary>
    /// Tests that ValidateAnswer handles null question.
    /// </summary>
    [Fact]
    public void ValidateAnswer_NullQuestion_ShouldReturnFalse()
    {
        // Act
        var result = _validator.ValidateAnswer(null!, 5);

        // Assert
        Assert.False(result);
    }
}
