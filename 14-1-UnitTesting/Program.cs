namespace _14_1_UnitTesting
{
    /// <summary>
    /// Demonstrates the classes that the unit tests in 14-1-UnitTesting.Tests check
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //A unit test is a small method that runs one piece of your code and checks the
            //result automatically. Instead of running the program and reading the output
            //by eye, you run "dotnet test" and every check passes or fails on its own.
            //This program just shows the classes working; the real lesson is in the
            //14-1-UnitTesting.Tests project next to this one. Run the tests with:
            //  dotnet test --project 14-1-UnitTesting.Tests
            //or with Test Explorer in Visual Studio (Test, Test Explorer, Run All).

            BankAccount account = new BankAccount("Ada", 100);
            account.Deposit(50);
            account.Withdraw(30);
            Console.WriteLine($"{account.Owner}'s balance: {account.Balance}");

            foreach (int score in new[] { 95, 85, 75, 65, 55 })
            {
                Console.WriteLine($"{score} gets the grade {GradeCalculator.LetterFor(score)}");
            }
        }
    }
}