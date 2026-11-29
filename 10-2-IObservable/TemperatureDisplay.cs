namespace _10_2_IObservable
{
    /// <summary>
    /// Models a display that shows temperature readings from a WeatherStation
    /// </summary>
    internal class TemperatureDisplay : IObserver<double>
    {
        private string _name;

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The display's name</param>
        public TemperatureDisplay(string name)
        {
            _name = name;
        }

        /// <summary>
        /// Called by the provider with each new reading
        /// </summary>
        /// <param name="celsius">The temperature in degrees Celsius</param>
        public void OnNext(double celsius)
        {
            double fahrenheit = celsius * 9 / 5 + 32;
            Console.WriteLine($"  {_name}: {celsius} C ({fahrenheit} F)");
        }

        /// <summary>
        /// Called by the provider when something went wrong
        /// </summary>
        /// <param name="error">What went wrong</param>
        public void OnError(Exception error)
        {
            Console.WriteLine($"  {_name}: bad reading ({error.Message})");
        }

        /// <summary>
        /// Called by the provider when there are no more readings
        /// </summary>
        public void OnCompleted()
        {
            Console.WriteLine($"  {_name}: the station has shut down");
        }
    }
}
