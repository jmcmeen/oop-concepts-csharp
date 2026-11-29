using System.Collections;

namespace _08_8_IEnumerable
{
    /// <summary>
    /// Models a Playlist of songs that can be walked through with foreach,
    /// because it implements IEnumerable&lt;string&gt;
    /// </summary>
    internal class Playlist : IEnumerable<string>
    {
        //public auto-implemented property
        public string Name { get; set; }

        private readonly List<string> _songs = new List<string>();

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="name">The playlist's name</param>
        public Playlist(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Adds a song to the end of the playlist
        /// </summary>
        /// <param name="song">The song to add</param>
        public void Add(string song)
        {
            _songs.Add(song);
        }

        /// <summary>
        /// Hands out the songs one at a time, in order. This is the method IEnumerable&lt;T&gt;
        /// requires, and the one foreach calls. yield return writes the enumerator for us.
        /// </summary>
        /// <returns>An enumerator over the songs</returns>
        public IEnumerator<string> GetEnumerator()
        {
            //looping over the List with foreach keeps its safety check: if the playlist is
            //changed in the middle of a foreach, the loop throws instead of going wrong quietly
            foreach (string song in _songs)
            {
                yield return song;
            }
        }

        /// <summary>
        /// The older, non-generic version of GetEnumerator. IEnumerable&lt;T&gt; inherits from
        /// IEnumerable, so we must provide it too; it just calls the generic one.
        /// </summary>
        /// <returns>An enumerator over the songs</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Hands out the songs in a random order, without changing the playlist
        /// </summary>
        /// <returns>The songs, shuffled</returns>
        public IEnumerable<string> Shuffled()
        {
            //the copy is made when the loop starts, not when Shuffled is called
            List<string> copy = new List<string>(_songs);

            while (copy.Count > 0)
            {
                int index = Random.Shared.Next(copy.Count);
                yield return copy[index];
                copy.RemoveAt(index);
            }
        }
    }
}
