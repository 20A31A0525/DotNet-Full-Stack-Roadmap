using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpFundamentalsSuite.Models
{
    public class Employees
    {
        private static int _nextId = 1;
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public Employees(string name, int age)
        {
            Id = _nextId++;
            Name = name;
            Age = age;
        }
        
    }
}
