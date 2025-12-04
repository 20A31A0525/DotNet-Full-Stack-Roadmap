using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpFundamentalsSuite.Utils
{
    public class InputHelper
    {
        public static int GetInt(string message)
        {
            int value;
            while (true)
            {
                Console.WriteLine(message);
                if(int.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }
                else
                {
                    Console.WriteLine("Invalid Integer Please Try again...");
                }
            }
        }
        public static double GetDouble(string message)
        {
            double value;
            while (true)
            {
                Console.WriteLine(message);
                if(double.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }
                else
                {
                    Console.WriteLine("Invalid number.Try again");
                }
            }
        }
        public static string GetString(string message) 
        {
            Console.WriteLine(message);
            return Console.ReadLine() ?? "";
        }
    }
}
