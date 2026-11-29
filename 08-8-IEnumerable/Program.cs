namespace _08_8_IEnumerable
{
    /// <summary>
    /// Demonstrates IEnumerable and yield return: how to make your own class work with foreach
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //foreach works on arrays and Lists because they have a GetEnumerator method,
            //which the IEnumerable<T> interface guarantees.
            //If our own class implements it too, foreach (and LINQ) work on it as well.

            /*------------------a class that works with foreach-------------------*/
            Playlist playlist = new Playlist("Road Trip");
            playlist.Add("Song A");
            playlist.Add("Song B");
            playlist.Add("Song C");

            Console.WriteLine($"Playlist: {playlist.Name}");
            foreach (string song in playlist)
            {
                Console.WriteLine($"playing {song}");
            }
            Console.WriteLine();

            //Because Playlist is IEnumerable<string>, LINQ methods work on it too
            Console.WriteLine($"songs: {playlist.Count()}, last: {playlist.Last()}\n");

            //A class can offer more than one way to walk through it
            Console.WriteLine("shuffled order:");
            foreach (string song in playlist.Shuffled())
            {
                Console.WriteLine($"  {song}");
            }
            Console.WriteLine();

            /*------------------yield return in a method-------------------*/
            //A method that uses yield return hands back one value at a time. The code
            //inside only runs as far as needed to produce the next value
            foreach (int n in CountTo(5))
            {
                Console.Write($"{n} ");
            }
            Console.WriteLine("\n");

            /*------------------values made on demand-------------------*/
            //Evens never ends on its own, but that's fine: each value is only made
            //when foreach asks for it, and we stop asking with break
            foreach (int even in Evens())
            {
                if (even > 10)
                {
                    break;
                }
                Console.Write($"{even} ");
            }
            Console.WriteLine("\n");

            //Watch the order of the messages: each value is made just before it is used
            foreach (int n in NoisyCountTo(3))
            {
                Console.WriteLine($"  foreach got {n}");
            }
        }

        /// <summary>
        /// Produces the numbers from 1 up to a limit, one at a time
        /// </summary>
        /// <param name="limit">The last number to produce</param>
        /// <returns>The numbers 1 to limit</returns>
        static IEnumerable<int> CountTo(int limit)
        {
            for (int i = 1; i <= limit; i++)
            {
                yield return i;
            }
        }

        /// <summary>
        /// Produces even numbers forever: 0, 2, 4, ...
        /// </summary>
        /// <returns>An endless sequence of even numbers</returns>
        static IEnumerable<int> Evens()
        {
            int n = 0;
            while (true)
            {
                yield return n;
                n += 2;
            }
        }

        /// <summary>
        /// Produces the numbers from 1 up to a limit, saying when each one is made
        /// </summary>
        /// <param name="limit">The last number to produce</param>
        /// <returns>The numbers 1 to limit</returns>
        static IEnumerable<int> NoisyCountTo(int limit)
        {
            for (int i = 1; i <= limit; i++)
            {
                Console.WriteLine($"making {i}");
                yield return i;
            }
            Console.WriteLine("no more numbers");
        }
    }
}