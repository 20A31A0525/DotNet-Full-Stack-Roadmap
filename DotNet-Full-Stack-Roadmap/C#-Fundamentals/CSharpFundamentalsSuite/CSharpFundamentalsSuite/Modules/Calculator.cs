using CSharpFundamentalsSuite.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpFundamentalsSuite.Modules
{
    public class Calculator
    {
        public void Start()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== CALUCLATOR =====");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Subtract");
                Console.WriteLine("3. Multiiply");
                Console.WriteLine("4. Divide");
                Console.WriteLine("5. Back to Main Page");
                Console.WriteLine("Choose:");

                string choice = Console.ReadLine();
                if (choice == "5")
                {
                    return;
                }

                double a = InputHelper.GetDouble("Enter First Number: ");
                double b = InputHelper.GetDouble("Enter Second Number: ");

                double result = 0;

                try
                {
                    switch (choice)
                    {

                        case "1": result = a + b; break;
                        case "2": result = a - b; break;
                        case "3": result = a * b; break;
                        case "4": result = a / b; break;
                        default: throw new Exception("Invalid Option");
                    }

                }
                catch (Exception e) 
                {
                    Console.WriteLine("Error: " + e.Message);
                }
                Console.WriteLine("Output : " + result);
                Console.WriteLine("Press Enter to continure");
                Console.ReadLine();
            }
        }
    }
}
