using System.ComponentModel.Design;
using EPMS.EmployeeManager;
using MySql.Data.MySqlClient;

string connectionString = "Server=localhost;Database=epms;User Id=root;Password=DefinedCodes;";
MySqlConnection connection = new MySqlConnection(connectionString);

Run();


void Run()
{
    bool run;
    do
    {
        DisplayMenu();
        run = Start();

    } while (run);
}


bool Start()
{
    EmployeeService manager = new EmployeeService(connection);

    switch (int.Parse(Console.ReadLine()!))
    {
        case 1:
            Console.Write("Enter employee fullname: ");
            string fullName = Console.ReadLine()!;
            if (string.IsNullOrEmpty(fullName)) Console.Write("Enter valid employee name");

            Console.Write("Enter employee basic salary: ");
            decimal basicSalary = decimal.Parse(Console.ReadLine()!);

            if (basicSalary <= 0) Console.WriteLine("Enter valid basic salary");
            manager.RegisterEmployee(fullName, basicSalary);
            return true;


        case 2:
            manager.GetAllEmployees();
            return true;

        case 3:
            Console.Write("Enter employee Id: ");
            int employeeId = int.Parse(Console.ReadLine()!);
            manager.GenerateEmployeePaySlip(employeeId);
            return true;

        case 4:
            manager.CalculatePayrollSummary();
            return true;

        case 5:
            return false;

        default:
            return true;

    }

}

void DisplayMenu()
{
    Console.WriteLine("Welcome to EPMS....");
    Console.WriteLine("Please select an option:");
    Console.WriteLine("1. Register Employee\n2. View Employees\n3. Generate Payslip\n4. View Payroll Summary\n5. Exit");


}


