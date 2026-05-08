namespace ConsoleApp734ö295439ö539ö4868934539459ö3845ö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Friend!");
            List<C_> tags = FileManager.readFile("html.txt");
            foreach (C_ tag in tags)
                {
                    Console.WriteLine(tag);
            }
        }
    }
}
