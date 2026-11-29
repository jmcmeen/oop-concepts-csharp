namespace _05_3_AbstractClasses
{
    /// <summary>
    /// Models an abstract WritingTool. It can't be instantiated, but it holds what
    /// every writing tool has in common.
    /// </summary>
    public abstract class WritingTool
    {
        //public auto-implemented properties
        public string Brand { get; set; }
        public int TimesUsed { get; private set; }

        /// <summary>
        /// Parameterized constructor. Abstract classes can have constructors; derived
        /// classes call them with base(...).
        /// </summary>
        /// <param name="brand">The tool's brand</param>
        protected WritingTool(string brand)
        {
            Brand = brand;
        }

        /// <summary>
        /// Writes some text. Each kind of writing tool writes differently, so this is
        /// abstract: it has no body here, and every derived class must override it.
        /// </summary>
        /// <param name="text">The text to write</param>
        public abstract void Write(string text);

        /// <summary>
        /// A concrete method shared by every writing tool. Derived classes inherit it
        /// as it is.
        /// </summary>
        protected void CountUse()
        {
            TimesUsed++;
        }

        /// <summary>
        /// Creates a string representation of the WritingTool
        /// </summary>
        /// <returns>The string representation of the WritingTool</returns>
        public override string ToString()
        {
            string times = TimesUsed == 1 ? "time" : "times";
            return $"{GetType().Name} by {Brand}, used {TimesUsed} {times}";
        }
    }
}
