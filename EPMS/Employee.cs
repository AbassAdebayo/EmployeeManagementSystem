using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EPMS
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public decimal BasicSalary { get; set; }

        public Employee(string fullName, decimal basicSalary)
        {
            FullName = fullName;
            BasicSalary = basicSalary;

        }

    }
}