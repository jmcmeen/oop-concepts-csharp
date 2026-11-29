namespace _10_2_IObservable
{
    /// <summary>
    /// Models a WeatherStation that sends temperature readings to its observers
    /// </summary>
    internal class WeatherStation : IObservable<double>
    {
        private const double _LOWEST_POSSIBLE = -273.15;

        //the observers currently subscribed
        private List<IObserver<double>> _observers = new List<IObserver<double>>();

        /// <summary>
        /// Subscribes an observer to temperature readings. This is the one method
        /// IObservable requires.
        /// </summary>
        /// <param name="observer">The observer to send readings to</param>
        /// <returns>An object that unsubscribes the observer when it is disposed</returns>
        public IDisposable Subscribe(IObserver<double> observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }

            return new Unsubscriber(_observers, observer);
        }

        /// <summary>
        /// Sends a temperature reading to every observer, or an error if the reading
        /// is impossible
        /// </summary>
        /// <param name="celsius">The temperature in degrees Celsius</param>
        public void Report(double celsius)
        {
            Console.WriteLine($"Station reports {celsius} C");

            //loop over a copy, in case an observer unsubscribes while we're notifying
            foreach (IObserver<double> observer in _observers.ToList())
            {
                if (celsius < _LOWEST_POSSIBLE)
                {
                    observer.OnError(new ArgumentOutOfRangeException(nameof(celsius), "colder than absolute zero"));
                }
                else
                {
                    observer.OnNext(celsius);
                }
            }
        }

        /// <summary>
        /// Tells every observer that no more readings are coming, then forgets them
        /// </summary>
        public void Shutdown()
        {
            foreach (IObserver<double> observer in _observers.ToList())
            {
                observer.OnCompleted();
            }

            _observers.Clear();
        }

        /// <summary>
        /// Removes an observer from the station's list when it is disposed
        /// </summary>
        private class Unsubscriber : IDisposable
        {
            private List<IObserver<double>> _observers;
            private IObserver<double> _observer;

            /// <summary>
            /// Parameterized constructor
            /// </summary>
            /// <param name="observers">The station's list of observers</param>
            /// <param name="observer">The observer to remove</param>
            public Unsubscriber(List<IObserver<double>> observers, IObserver<double> observer)
            {
                _observers = observers;
                _observer = observer;
            }

            /// <summary>
            /// Unsubscribes the observer
            /// </summary>
            public void Dispose()
            {
                _observers.Remove(_observer);
            }
        }
    }
}