namespace _06_2_GenericClasses
{
    /// <summary>
    /// Models a Pair of two values, each of which can be a different type
    /// </summary>
    /// <typeparam name="TFirst">The type of the first value</typeparam>
    /// <typeparam name="TSecond">The type of the second value</typeparam>
    internal class Pair<TFirst, TSecond>
    {
        //public auto-implemented properties
        public TFirst First { get; }
        public TSecond Second { get; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="first">The first value</param>
        /// <param name="second">The second value</param>
        public Pair(TFirst first, TSecond second)
        {
            First = first;
            Second = second;
        }

        /// <summary>
        /// Creates a new Pair with the two values (and their types) swapped
        /// </summary>
        /// <returns>A Pair of TSecond and TFirst</returns>
        public Pair<TSecond, TFirst> Swap()
        {
            return new Pair<TSecond, TFirst>(Second, First);
        }

        /// <summary>
        /// Creates a string representation of the Pair
        /// </summary>
        /// <returns>The string representation of the Pair</returns>
        public override string ToString()
        {
            return $"({First}, {Second})";
        }
    }
}
