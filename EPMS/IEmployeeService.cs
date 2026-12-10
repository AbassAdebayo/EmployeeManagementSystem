using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EPMS
{
    public interface IEmployeeService
    {
        public void RegisterEmployee(string fullName, decimal basicSalary);
        public void GetAllEmployees();
        public void GenerateEmployeePaySlip(int employeeId);
        public void CalculatePayrollSummary();

    }
}