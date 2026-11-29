namespace _12_3_LamdaExpressions
{
    /// <summary>
    /// Demonstrates lambda expressions, Func and Action
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            /*------------------expression-bodied methods-------------------*/
            //The => arrow can replace the body of a short method (see Add and Multiply below)
            Console.WriteLine(Add(2, 2));
            Console.WriteLine(Multiply(3, 3));
            Console.WriteLine();

            /*------------------lambda expressions-------------------*/
            //A lambda expression is a method with no name, written inline:
            //  (parameters) => expression
            //We can store one in a delegate variable. Func<int, int, int> is a built-in
            //delegate type for a method that takes two ints and returns an int
            Func<int, int, int> subtract = (x, y) => x - y;
            Console.WriteLine(subtract(10, 4));

            //The last type in Func is always the return type. This one takes an int and returns a bool
            Func<int, bool> isEven = n => n % 2 == 0;
            Console.WriteLine($"is 7 even? {isEven(7)}");

            //Action is a built-in delegate type for a method that returns nothing (void)
            Action<string> shout = message => Console.WriteLine(message.ToUpper() + "!");
            shout("lambdas are handy");

            //A lambda can have a block body with several statements
            Action<int> countdown = start =>
            {
                for (int i = start; i > 0; i--)
                {
                    Console.Write($"{i}... ");
                }
                Console.WriteLine("liftoff!");
            };
            countdown(5);
            Console.WriteLine();

            /*------------------passing lambdas to methods-------------------*/
            //Lambdas are most useful when a method needs to be told what to do.
            //Many List methods take a lambda
            List<int> numbers = new List<int> { 5, 12, 8, 3, 21, 16, 7 };

            List<int> evens = numbers.FindAll(n => n % 2 == 0);
            Console.WriteLine($"evens: {string.Join(", ", evens)}");

            int firstOverTen = numbers.Find(n => n > 10);
            Console.WriteLine($"first number over 10: {firstOverTen}");

            numbers.Sort((a, b) => b.CompareTo(a));
            Console.WriteLine($"sorted largest first: {string.Join(", ", numbers)}");

            numbers.ForEach(n => Console.Write($"[{n}] "));
            Console.WriteLine("\n");

            //We can pass our own lambdas to our own methods, too
            ApplyToAll(numbers, n => n * 10);
            ApplyToAll(numbers, n => n * n);

            /*------------------capturing variables-------------------*/
            //A lambda can use variables from the method around it
            int threshold = 10;
            Func<int, bool> isBig = n => n > threshold;
            Console.WriteLine($"is 12 big? {isBig(12)}");

            //It uses the variable itself, not a copy, so changes are seen later
            threshold = 20;
            Console.WriteLine($"is 12 big now? {isBig(12)}");
        }

        /// <summary>
        /// Adds two numbers, written as an expression-bodied method
        /// </summary>
        static int Add(int x, int y) => x + y;

        /// <summary>
        /// Multiplies two numbers, written as an expression-bodied method
        /// </summary>
        static int Multiply(int x, int y) => x * y;

        /// <summary>
        /// Applies a calculation to every number in a list and prints the results
        /// </summary>
        /// <param name="numbers">The numbers to use</param>
        /// <param name="calculation">What to do to each number</param>
        static void ApplyToAll(List<int> numbers, Func<int, int> calculation)
        {
            foreach (int n in numbers)
            {
                Console.Write($"{calculation(n)} ");
            }
            Console.WriteLine();
        }
    }
}