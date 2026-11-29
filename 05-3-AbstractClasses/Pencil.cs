namespace _05_3_AbstractClasses
{
    /// <summary>
    /// Models a Pencil derived from WritingTool
    /// </summary>
    public class Pencil : WritingTool
    {
        private const int _MAX_SHARPNESS = 3;
        private int _sharpness = _MAX_SHARPNESS;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="brand">The pencil's brand</param>
        public Pencil(string brand) : base(brand)
        {
        }

        /// <summary>
        /// Writes text in graphite. The pencil gets duller each time it is used.
        /// </summary>
        /// <param name="text">The text to write</param>
        public override void Write(string text)
        {
            if (_sharpness == 0)
            {
                Console.WriteLine("[pencil] (too dull to write, sharpen me!)");
                return;
            }

            CountUse();
            _sharpness--;
            Console.WriteLine($"[pencil] {text}");
        }

        /// <summary>
        /// Sharpens the pencil. Only pencils can do this, so it is not in WritingTool.
        /// </summary>
        public void Sharpen()
        {
            _sharpness = _MAX_SHARPNESS;
            Console.WriteLine("[pencil] grind grind... sharp again!");
        }
    }
}