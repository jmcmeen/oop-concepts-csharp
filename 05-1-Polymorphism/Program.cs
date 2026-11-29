namespace _05_1_Polymorphism
{
    /// <summary>
    /// Demonstrates polymorphism with virtual and override methods
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //Polymorphism means "many forms". A reference of a base (parent) type can point
            //to an object of any derived (child) type, and calling a virtual method runs
            //the child's version of it, decided while the program runs
            Vehicle v1 = new Car("Hatchback");
            Vehicle v2 = new Bicycle("Road bike");
            Vehicle v3 = new Truck("Dump truck");

            //All three references are of type Vehicle, but each one honks differently
            v1.Honk();
            v2.Honk();
            v3.Honk();
            Console.WriteLine();

            //This is most useful with a collection of the base type
            List<Vehicle> garage = new List<Vehicle>();
            garage.Add(new Car("Sedan"));
            garage.Add(new Bicycle("Mountain bike"));
            garage.Add(new Truck("Fire truck"));
            garage.Add(new Vehicle("Mystery vehicle"));

            //The loop doesn't need to know which kind of vehicle each one is
            foreach (Vehicle v in garage)
            {
                Console.WriteLine(v.Describe());
                v.Honk();
                Console.WriteLine();
            }

            //Sometimes you do need the child type. The "is" keyword checks the actual type of
            //the object and, if it matches, gives you a reference of that type to use
            foreach (Vehicle v in garage)
            {
                if (v is Truck truck)
                {
                    truck.DumpLoad();
                }
            }
        }
    }
}