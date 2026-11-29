namespace _14_1_UnitTesting
{
    /// <summary>
    /// Turns a numeric score into a letter grade
    /// </summary>
    public static class GradeCalculator
    {
        /// <summary>
        /// Gets the letter grade for a score: 90 and up is an A, 80 to 89 a B, 70 to 79 a C,
        /// 60 to 69 a D, and below 60 an F
        /// </summary>
        /// <param name="score">A score from 0 to 100</param>
        /// <returns>The letter grade</returns>
        public static char LetterFor(int score)
        {
            if (score < 0 || score > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(score), "A score must be from 0 to 100.");
            }

            if (score >= 90)
            {
                return 'A';
            }
            else if (score >= 80)
            {
                return 'B';
            }
            else if (score >= 70)
            {
                return 'C';
            }
            else if (score >= 60)
            {
                return 'D';
            }

            return 'F';
        }
    }
}
