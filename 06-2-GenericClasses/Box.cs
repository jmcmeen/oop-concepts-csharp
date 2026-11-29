namespace _06_2_GenericClasses
{
    /// <summary>
    /// Models a Box that holds one item of any type. T is a type parameter: it stands
    /// for whatever type is given when a Box is created, like Box&lt;int&gt; or Box&lt;string&gt;.
    /// </summary>
    /// <typeparam name="T">The type of item the box holds</typeparam>
    internal class Box<T>
    {
        //public auto-implemented property, of type T
        public T Contents { get; set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="contents">The item to put in the box</param>
        public Box(T contents)
        {
            Contents = contents;
        }

        /// <summary>
        /// Creates a string representation of the Box
        /// </summary>
        /// <returns>The string representation of the Box</returns>
        public override string ToString()
        {
            //typeof(T) tells us which type T is for this particular Box. It prints .NET's names:
            //int is C#'s shorthand for System.Int32, and string for System.String
            return $"Box<{typeof(T).Name}> holding {Contents}";
        }
    }
}
