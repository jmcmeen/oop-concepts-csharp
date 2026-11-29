namespace _05_1_Polymorphism
{
    /// <summary>
    /// Models a Truck derived from Vehicle
    /// </summary>
    internal class Truck : Vehicle
    {
        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The truck's name</param>
        public Truck(string name) : base(name)
        {
        }

        /// <summary>
        /// Makes a Truck horn sound
        /// </summary>
        public override void Honk()
        {
            Console.WriteLine($"{Name}: HOOOONK!");
        }

        //Truck doesn't override Describe, so it uses the version it inherited from Vehicle

        /// <summary>
        /// Something only a Truck can do. It isn't part of Vehicle, so a Vehicle
        /// reference can't call it.
        /// </summary>
        public void DumpLoad()
        {
            Console.WriteLine($"{Name} dumps its load. Crash!");
        }
    }
}
