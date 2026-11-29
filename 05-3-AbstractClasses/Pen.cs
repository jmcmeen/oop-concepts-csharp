namespace _05_3_AbstractClasses
{
    /// <summary>
    /// Models a Pen derived from WritingTool
    /// </summary>
    public class Pen : WritingTool
    {
        //public auto-implemented property
        public string InkColor { get; set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="brand">The pen's brand</param>
        /// <param name="inkColor">The pen's ink color</param>
        public Pen(string brand, string inkColor) : base(brand)
        {
            InkColor = inkColor;
        }

        /// <summary>
        /// Writes text in ink. Ink can't be erased!
        /// </summary>
        /// <param name="text">The text to write</param>
        public override void Write(string text)
        {
            CountUse();
            Console.WriteLine($"[{InkColor} ink] {text}");
        }
    }
}
