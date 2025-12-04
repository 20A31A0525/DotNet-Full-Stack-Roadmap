// See https://aka.ms/new-console-template for more information
using CSharpFundamentalsSuite.Modules;

namespace CSharpFundamentalsSuite
{
    public class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            StringFormatter formatter = new StringFormatter();
            EmployeeCrud employeeCrud = new EmployeeCrud();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== C# Fundamentals Suite =====");
                Console.WriteLine("1. Calculator");
                Console.WriteLine("2. String Formatter");
                Console.WriteLine("3. Employee CRUD System");
                Console.WriteLine("4. Exit");
                Console.WriteLine("Choose an option");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": calculator.Start(); break;
                    case "2": formatter.Start(); break;
                    case "3": employeeCrud.Start(); break;
                    case "4": Console.WriteLine("Thank you for using this project"); Console.ReadLine();return;
                    default: Console.WriteLine("Invlaid choice. Please Enter to retry...");break;
                }
            }
        }
    }
}
