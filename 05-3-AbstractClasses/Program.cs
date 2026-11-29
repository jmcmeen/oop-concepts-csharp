namespace _05_3_AbstractClasses
{
    /// <summary>
    /// Program demonstrating abstract classes with abstract methods, concrete methods
    /// and constructors
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point
        /// </summary>
        static void Main()
        {
            //If you uncomment the line below, you will see you can not instantiate an abstract type
            //WritingTool tool = new WritingTool("Generic");

            //Instantiate concrete types, using the abstract type for the references
            WritingTool pen = new Pen("Bic", "blue");
            WritingTool pencil = new Pencil("Ticonderoga");

            List<WritingTool> pencilCase = new List<WritingTool>();
            pencilCase.Add(pen);
            pencilCase.Add(pencil);

            //Every WritingTool must have a Write method, so we can call it on all of them
            foreach (WritingTool tool in pencilCase)
            {
                tool.Write("The quick brown fox jumps over the lazy dog.");
            }

            Console.WriteLine();

            //Write until the pencil gets dull
            for (int i = 1; i <= 4; i++)
            {
                pencil.Write($"Line {i}");
            }

            //Sharpen only exists on Pencil, so we need a Pencil reference to call it
            if (pencil is Pencil realPencil)
            {
                realPencil.Sharpen();
                realPencil.Write("Line 5, nice and sharp");
            }

            Console.WriteLine();

            //ToString and TimesUsed are inherited from the abstract class
            foreach (WritingTool tool in pencilCase)
            {
                Console.WriteLine(tool);
            }
        }
    }
}