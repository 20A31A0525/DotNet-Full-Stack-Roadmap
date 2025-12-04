using CSharpFundamentalsSuite.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpFundamentalsSuite.Modules
{
    public class StringFormatter
    {
        public void Start()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== STRING FORMATTER =====");
                Console.WriteLine("1. To Uppercase");
                Console.WriteLine("2. To Lowercase");
                Console.WriteLine("3. Reverse String");
                Console.WriteLine("4. Character Count");
                Console.WriteLine("5. Palindrome Check");
                Console.WriteLine("6. Back to Main Menu");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();
                if (choice == "6") return;

                string input = InputHelper.GetString("Enter a string: ");
                string output = "";

                switch (choice)
                {
                    case "1": output = input.ToUpper(); break;
                    case "2": output = input.ToLower(); break;
                    case "3": output = new string(input.Reverse().ToArray()); break;
                    case "4": output = input.Count().ToString(); break;
                    case "5": string reverseString = new string(input.Reverse().ToArray());
                              output = input == reverseString ? "Palindrome" : "Non-Palindrome";
                                break;
                    default: Console.WriteLine("Invalid Option");
                             Console.ReadLine();
                             break;
                }
                Console.WriteLine("Output : " + output);
                Console.WriteLine("Press Enter to Continuee..");
                Console.ReadLine();
            }
        }
    }
}
