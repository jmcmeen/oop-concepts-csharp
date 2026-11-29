namespace _05_1_Polymorphism
{
    /// <summary>
    /// Models a Car derived from Vehicle
    /// </summary>
    internal class Car : Vehicle
    {
        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The car's name</param>
        public Car(string name) : base(name)
        {
        }

        /// <summary>
        /// Makes a Car horn sound
        /// </summary>
        public override void Honk()
        {
            Console.WriteLine($"{Name}: Beep beep!");
        }

        /// <summary>
        /// Describes the car, building on the Vehicle description with base
        /// </summary>
        /// <returns>A description of the car</returns>
        public override string Describe()
        {
            return base.Describe() + " with four wheels";
        }
    }
}
