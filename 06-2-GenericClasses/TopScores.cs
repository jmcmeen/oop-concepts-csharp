namespace _06_2_GenericClasses
{
    /// <summary>
    /// Keeps the highest few values added to it. The constraint "where T : IComparable&lt;T&gt;"
    /// means T can only be a type that knows how to compare itself with another T, so
    /// the class is allowed to call CompareTo on its values.
    /// </summary>
    /// <typeparam name="T">The type of value to keep; it must be comparable</typeparam>
    internal class TopScores<T> where T : IComparable<T>
    {
        private readonly List<T> _values = new List<T>();
        private readonly int _capacity;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="capacity">How many of the highest values to keep</param>
        public TopScores(int capacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "must be at least 1");
            }

            _capacity = capacity;
        }

        /// <summary>
        /// Adds a value, keeping only the highest ones
        /// </summary>
        /// <param name="value">The value to add</param>
        public void Add(T value)
        {
            _values.Add(value);

            //sort highest first. CompareTo is available because of the constraint
            _values.Sort((a, b) => b.CompareTo(a));

            if (_values.Count > _capacity)
            {
                _values.RemoveAt(_values.Count - 1);
            }
        }

        /// <summary>
        /// Creates a string representation of the TopScores
        /// </summary>
        /// <returns>The values kept, highest first</returns>
        public override string ToString()
        {
            return string.Join(", ", _values);
        }
    }
}
