namespace _10_2_IObservable
{
    /// <summary>
    /// Demonstrates the observer pattern with IObservable and IObserver
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //In the observer pattern, one object (the observable, or provider) sends
            //updates to any number of other objects (the observers) that have subscribed
            //to it. The provider doesn't need to know what the observers do with the updates.
            //.NET has two interfaces for this: IObservable<T> and IObserver<T>.

            WeatherStation station = new WeatherStation();

            TemperatureDisplay lobby = new TemperatureDisplay("Lobby display");
            TemperatureDisplay phone = new TemperatureDisplay("Phone app");

            //Subscribe returns an IDisposable. Disposing of it unsubscribes the observer
            IDisposable lobbySubscription = station.Subscribe(lobby);
            IDisposable phoneSubscription = station.Subscribe(phone);

            //Every reading goes to every subscribed observer
            station.Report(21.5);
            station.Report(23.0);
            Console.WriteLine();

            //The phone app unsubscribes, so it stops getting readings
            phoneSubscription.Dispose();
            station.Report(24.5);
            Console.WriteLine();

            //A bad reading is sent to observers as an error
            station.Report(-999);
            Console.WriteLine();

            //When the station shuts down it tells its observers there's nothing more coming
            station.Shutdown();

            lobbySubscription.Dispose();
        }
    }
}