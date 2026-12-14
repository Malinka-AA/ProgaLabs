using Lab3.FactoryMethod;

namespace Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Factory Method");

            LoggerCreator console = new ConsoleCreator();
            LoggerCreator file = new FileCreator();

            console.LogMessage("Hello console");
            file.LogMessage("Hello file");
        }
    }
}
