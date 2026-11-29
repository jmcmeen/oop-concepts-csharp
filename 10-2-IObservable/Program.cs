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

            WeatherStation station = new WeatherStation("Rooftop station");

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

            //The rules of IObserver: an observer gets any number of OnNext calls, then at
            //most one OnError OR one OnCompleted, and nothing after that. Both end the stream.

            //When the station shuts down normally, it calls OnCompleted
            station.Shutdown();
            station.Report(25.0); //nobody is listening any more, so nothing is shown
            Console.WriteLine();

            //A second station has a broken sensor. A failure is sent with OnError,
            //which also ends the stream: the station stops sending to its observers
            WeatherStation backup = new WeatherStation("Backup station");
            IDisposable backupSubscription = backup.Subscribe(phone);
            backup.Report(19.0);
            backup.Report(-999);
            backup.Report(20.0); //the stream has ended, so this reading isn't sent

            lobbySubscription.Dispose();
            backupSubscription.Dispose();
        }
    }
}