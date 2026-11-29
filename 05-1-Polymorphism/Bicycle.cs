namespace _05_1_Polymorphism
{
    /// <summary>
    /// Models a Bicycle derived from Vehicle
    /// </summary>
    internal class Bicycle : Vehicle
    {
        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The bicycle's name</param>
        public Bicycle(string name) : base(name)
        {
        }

        /// <summary>
        /// Makes a Bicycle bell sound
        /// </summary>
        public override void Honk()
        {
            Console.WriteLine($"{Name}: Ring ring!");
        }

        /// <summary>
        /// Describes the bicycle
        /// </summary>
        /// <returns>A description of the bicycle</returns>
        public override string Describe()
        {
            return base.Describe() + " with two wheels and pedals";
        }
    }
}
