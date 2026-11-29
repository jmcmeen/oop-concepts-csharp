namespace _09_5_IDisposable
{
    /// <summary>
    /// Demonstrates IDisposable and the using statement
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //Some objects hold on to things the garbage collector doesn't manage for us,
            //like open files, network connections or database connections. Classes like
            //that implement IDisposable, which means they have a Dispose method that
            //releases those resources. We should call Dispose as soon as we are done.

            string path = Path.Combine(Path.GetTempPath(), "dispose-demo.txt");
            File.Delete(path); //start with an empty file (Delete does nothing if it isn't there)

            /*------------------calling Dispose yourself-------------------*/
            //If an exception happened before Dispose, the file would stay open,
            //so this needs a try/finally to be safe
            LogFile log1 = new LogFile(path);
            try
            {
                log1.Write("first line");
            }
            finally
            {
                log1.Dispose();
            }

            Console.WriteLine();

            /*------------------the using statement-------------------*/
            //using does the try/finally for us: Dispose is called when the block ends,
            //even if an exception is thrown inside it
            using (LogFile log2 = new LogFile(path))
            {
                log2.Write("second line");
                log2.Write("third line");
            }   //log2.Dispose() is called here

            Console.WriteLine();

            /*------------------the using declaration-------------------*/
            //A using declaration has no block: Dispose is called when the variable
            //goes out of scope, here at the end of ShowUsingDeclaration
            ShowUsingDeclaration(path);

            Console.WriteLine();

            /*------------------using after Dispose-------------------*/
            //Once an object is disposed, it shouldn't be used again
            LogFile log4 = new LogFile(path);
            log4.Dispose();
            try
            {
                log4.Write("too late");
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }

            Console.WriteLine();

            //Everything we wrote ended up in the file
            Console.WriteLine($"Contents of {path}:");
            Console.WriteLine(File.ReadAllText(path));

            File.Delete(path);
        }

        /// <summary>
        /// Writes to a LogFile using a using declaration
        /// </summary>
        /// <param name="path">The file to write to</param>
        static void ShowUsingDeclaration(string path)
        {
            using LogFile log3 = new LogFile(path);
            log3.Write("fourth line");
            Console.WriteLine("leaving ShowUsingDeclaration");
        }   //log3.Dispose() is called here
    }
}