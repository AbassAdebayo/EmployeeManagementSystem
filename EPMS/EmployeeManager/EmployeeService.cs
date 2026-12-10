using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EPMS.Repositories;
using MySql.Data.MySqlClient;

namespace EPMS.EmployeeManager
{
    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeRepository _employeeRepository;
        public EmployeeService(MySqlConnection mySqlConnection)
        {
            _employeeRepository = new EmployeeRepository(mySqlConnection);
        }
        public void RegisterEmployee(string fullName, decimal basicSalary)
        {
            var employeeExists = _employeeRepository.EmployeeExists(fullName);
            if (employeeExists)
            {
                Console.WriteLine($"Employee with name {fullName} already exists.");
                return;
            }
            var employee = new Employee(fullName, basicSalary);
            var createEmployee = _employeeRepository.RegisterEmployee(employee);
            var result = createEmployee ? "Employee created successfully" : "Unable to create employee";
            Console.WriteLine(result);
        }
        public void GetAllEmployees()
        {
            // if (!employees.Any())
            // {
            //     Console.WriteLine("No employees found.");
            //     return new List<Employee>();
            // }


            // foreach (var employee in listOfEmployees)
            // {
            //     Console.WriteLine($"ID: {employee.Id} | Fullname: {employee.FullName} | Basic Salary {employee.BasicSalary}");
            // }
        }
        public void GenerateEmployeePaySlip(int employeeId)
        {
            var getEmployee = _employeeRepository.GetEmployeeBasicSalary(employeeId);
            if (getEmployee is null)
            {
                Console.WriteLine($"Employee with ID: {employeeId} couldn't be retrieved.");
                return;
            }

            var housingAllowance = 0.2m * getEmployee.BasicSalary;
            var transportAllowance = 0.1m * getEmployee.BasicSalary;
            var grossSalary = getEmployee.BasicSalary + housingAllowance + transportAllowance;
            var tax = 0.05m * grossSalary;
            var pension = 0.08m * getEmployee.BasicSalary;
            var totalDeductions = tax + pension;
            var netSalary = grossSalary - totalDeductions;

            Console.WriteLine($"FullName: {getEmployee.FullName}\nBasic Salary: {getEmployee.BasicSalary}\nHousing Allowance: {housingAllowance}\nTransport Allowance: {transportAllowance}\nGross Salary: {grossSalary}\nTax: {tax}\nPension: {pension}\nTotal Deductions: {totalDeductions}\nNet Salary: {netSalary}");

        }

        public void CalculatePayrollSummary()
        {
            // var listOfEmployees = _employees.ToList();
            // if (!listOfEmployees.Any())
            // {
            //     Console.WriteLine("No employee found!");
            //     return;
            // }

            // foreach (var employee in listOfEmployees)
            // {
            //     var housingAllowance = 0.2m * employee.BasicSalary;
            //     var transportAllowance = 0.1m * employee.BasicSalary;
            //     var grossSalary = employee.BasicSalary + housingAllowance + transportAllowance;
            //     var tax = 0.05m * grossSalary;
            //     var pension = 0.08m * employee.BasicSalary;
            //     var totalDeductions = tax + pension;
            //     var netSalary = grossSalary - totalDeductions;

            //     Console.WriteLine($"\nFullname: {employee.FullName}\nBasic Salary: {employee.BasicSalary}\nHousing Allowance: {housingAllowance}\nTransport Allowance: {transportAllowance}\nGross Salary: {grossSalary}\nTax: {tax}\nPension: {pension}\nTotal Deductions: {totalDeductions}\nNet Salary: {netSalary}\n");
            // }

        }


    }
}