namespace _06_2_GenericClasses
{
    /// <summary>
    /// Demonstrates writing generic classes, with one or more type parameters and constraints
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //In 06-1-GenericMethods a single method worked with any type. A generic class
            //does the same for a whole class: the T is filled in when you create an object,
            //and the compiler checks every use of it. List<T> is a generic class you already know.

            /*------------------one type parameter-------------------*/
            Box<int> intBox = new Box<int>(42);
            Box<string> stringBox = new Box<string>("hello");

            Console.WriteLine(intBox);
            Console.WriteLine(stringBox);

            //intBox.Contents is an int, so we can do int math with it, no casting needed
            int doubled = intBox.Contents * 2;
            Console.WriteLine($"double the int: {doubled}");

            //If you uncomment the line below, you will see the compiler stop you
            //intBox.Contents = "not a number";
            Console.WriteLine();

            /*------------------two type parameters-------------------*/
            Pair<string, int> age = new Pair<string, int>("Ada", 36);
            Pair<string, double> gpa = new Pair<string, double>("Grace", 3.9);
            Console.WriteLine(age);
            Console.WriteLine(gpa);

            //Swap returns a new Pair with the types the other way round
            Pair<int, string> swapped = age.Swap();
            Console.WriteLine($"swapped: {swapped}\n");

            /*------------------constraints-------------------*/
            //TopScores only accepts types that can be compared (where T : IComparable<T>),
            //because it needs to know which value is bigger
            TopScores<int> scores = new TopScores<int>(3);
            foreach (int s in new[] { 72, 95, 88, 61, 99, 84 })
            {
                scores.Add(s);
            }
            Console.WriteLine($"top 3 scores: {scores}");

            //strings can be compared too (alphabetically), so this works. "Highest" for strings
            //means last in alphabetical order
            TopScores<string> words = new TopScores<string>(2);
            foreach (string w in new[] { "pear", "apple", "zucchini", "mango" })
            {
                words.Add(w);
            }
            Console.WriteLine($"top 2 words: {words}");

            //Box<int> doesn't implement IComparable<Box<int>>, so uncommenting this would not compile
            //TopScores<Box<int>> boxes = new TopScores<Box<int>>(2);
        }
    }
}