using CSharpFundamentalsSuite.Models;
using CSharpFundamentalsSuite.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CSharpFundamentalsSuite.Modules
{
    public class EmployeeCrud
    {
        private List<Employees> employess = new List<Employees>();

        public void Start()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== EMPLOYEE CRUD SYSTEM =====");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. View All Employees");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch(choice){
                    case "1": AddEmployee(); break;
                    case "2": ViewEmployees(); break;
                    case "3": UpdateEmployee(); break;
                    case "4": DeleteEmployee(); break;
                    case "5": return;
                    default: Console.WriteLine("Not valid option. Try again");
                        Console.ReadLine();
                        break;
                }

            }
        }

        private void AddEmployee()
        {
            Console.WriteLine("=== Add Employee ===");
            int age = InputHelper.GetInt("Age");
            string name = InputHelper.GetString("name");
            employess.Add(new Employees(name,age));
            Console.WriteLine("Employee added successfully");
            Console.ReadLine();
        }

        private void ViewEmployees()
        {
            Console.WriteLine("=== Employees List ===");
            if(employess.Count == 0)
            {
                Console.WriteLine("No Employees found");
                Console.ReadLine();
            }
            else
            {
                foreach (Employees employee in employess) 
                {
                    Console.WriteLine("Employee Name : " + employee.Name + "   Employee Age : " + employee.Age);
                }
                Console.ReadLine();
            }
        }

        private void UpdateEmployee()
        {
            Console.WriteLine("=== Updating Employee ===");
            int id = InputHelper.GetInt("Enter Id to find employee");
            Employees employee = employess.FirstOrDefault(x => x.Id == id);
            if(employee == null)
            {
                Console.WriteLine("Employee not found");
                Console.ReadLine();
            }
            else
            {
                employee.Name = InputHelper.GetString("New Name :");
                employee.Age = InputHelper.GetInt("New Age :");
            }

        }
        private void DeleteEmployee()
        {
            Console.WriteLine("=== Deleting Employee ===");
            int id = InputHelper.GetInt("Enter employee id to delete: ");
            Employees employee = employess.FirstOrDefault(y => y.Id == id);
            if (employee == null)
            {
                Console.WriteLine("No Employee Found");
            }
            else
            {
                employess.Remove(employee);
                Console.WriteLine("Employee Deleted Successfully");
                Console.ReadLine();
            }

        }

    }
}
