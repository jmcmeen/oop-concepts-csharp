using _14_1_UnitTesting;

namespace _14_1_UnitTesting.Tests
{
    /// <summary>
    /// Unit tests for GradeCalculator
    /// </summary>
    public class GradeCalculatorTests
    {
        //Good tests check the boundaries, where bugs like to hide: 89 vs 90, 59 vs 60.
        //If someone writes "score > 90" instead of "score >= 90", the 90 case fails.
        //Try it: change >= 90 to > 90 in GradeCalculator.cs and run the tests again.

        /// <summary>
        /// Checks the letter grade for scores on both sides of every boundary
        /// </summary>
        /// <param name="score">The score to grade</param>
        /// <param name="expected">The letter grade it should get</param>
        [Theory]
        [InlineData(100, 'A')]
        [InlineData(90, 'A')]
        [InlineData(89, 'B')]
        [InlineData(80, 'B')]
        [InlineData(79, 'C')]
        [InlineData(70, 'C')]
        [InlineData(69, 'D')]
        [InlineData(60, 'D')]
        [InlineData(59, 'F')]
        [InlineData(0, 'F')]
        public void LetterFor_ReturnsTheRightGrade(int score, char expected)
        {
            char actual = GradeCalculator.LetterFor(score);

            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// Scores outside 0 to 100 are refused
        /// </summary>
        /// <param name="score">A score that should be refused</param>
        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public void LetterFor_OutOfRange_Throws(int score)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => GradeCalculator.LetterFor(score));
        }
    }
}
