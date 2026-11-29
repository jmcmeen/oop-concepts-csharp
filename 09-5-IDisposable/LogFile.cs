namespace _09_5_IDisposable
{
    /// <summary>
    /// Models a log file that keeps a file open while it is in use, and closes it
    /// when it is disposed.
    /// It is sealed (no class can inherit from it), which keeps Dispose simple. A class
    /// that others can inherit from uses the longer Dispose(bool) pattern instead, so
    /// derived classes can release their own resources too.
    /// </summary>
    internal sealed class LogFile : IDisposable
    {
        private StreamWriter _writer;
        private bool _disposed = false;

        /// <summary>
        /// Parameterized constructor. Opens the file for appending.
        /// </summary>
        /// <param name="path">The file to write to</param>
        public LogFile(string path)
        {
            _writer = new StreamWriter(path, append: true);
            Console.WriteLine("LogFile opened");
        }

        /// <summary>
        /// Writes a line to the log file
        /// </summary>
        /// <param name="message">The line to write</param>
        public void Write(string message)
        {
            //ObjectDisposedException.ThrowIf throws if this object has already been disposed
            ObjectDisposedException.ThrowIf(_disposed, this);

            _writer.WriteLine(message);
            Console.WriteLine($"LogFile wrote: {message}");
        }

        /// <summary>
        /// Closes the file. This is the one method IDisposable requires.
        /// </summary>
        public void Dispose()
        {
            //Dispose should be safe to call more than once
            if (_disposed)
            {
                return;
            }

            //StreamWriter is IDisposable too, so we dispose of it here
            _writer.Dispose();
            _disposed = true;
            Console.WriteLine("LogFile disposed (file closed)");
        }
    }
}
