namespace _05_1_Polymorphism
{
    /// <summary>
    /// Models a Vehicle, the base class for Car, Bicycle and Truck
    /// </summary>
    internal class Vehicle
    {
        //public auto-implemented property
        public string Name { get; set; }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The vehicle's name</param>
        public Vehicle(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Makes the vehicle's horn sound. The virtual keyword lets derived classes
        /// replace this method with their own version.
        /// </summary>
        public virtual void Honk()
        {
            Console.WriteLine($"{Name}: (some kind of noise)");
        }

        /// <summary>
        /// Describes the vehicle
        /// </summary>
        /// <returns>A description of the vehicle</returns>
        public virtual string Describe()
        {
            return $"{Name} is a vehicle";
        }
    }
}
