using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace EPMS.Repositories
{
    public class EmployeeRepository
    {
        private readonly MySqlConnection _connection;
        public EmployeeRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public bool RegisterEmployee(Employee employee)
        {
            string createEmployeeQuery = "insert into Employees (fullName, basicSalary)" +
                                     "values (@FullName, @BasicSalary)";
            int result = 0;

            try
            {
                _connection.Open();
                using (MySqlCommand command = new MySqlCommand(createEmployeeQuery, _connection))
                {
                    command.Parameters.AddWithValue("@FullName", employee.FullName);
                    command.Parameters.AddWithValue("@BasicSalary", employee.BasicSalary);

                    result = command.ExecuteNonQuery();
                    return result == 1 ? true : false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Error creating employee: {ex.Message}");
                throw new ApplicationException("An error occurred while creating the employee record.", ex);
            }
            finally
            {
                _connection.Close();
            }
        }

        public bool EmployeeExists(string fullName)
        {
            try
            {
                string query = "Select Count(*) from Employees Where fullName = @FullName";
                _connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@FullName", fullName);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking employee existence: {ex.Message}");
                return false;
            }
            finally
            {
                _connection.Close();
            }
        }

        public Employee GetEmployeeBasicSalary(int employeeId)
        {
            try
            {
                string userQuery = "SELECT * from Employees WHERE id = @employeeId";

                _connection.Open();

                using (MySqlCommand command = new MySqlCommand(userQuery, _connection))
                {
                    command.Parameters.AddWithValue("@employeeId", employeeId);

                    MySqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        decimal basicSalary = (decimal)reader["basicSalary"];
                        string fullName = (string)reader["fullName"];
                        Employee employee  = new Employee(fullName, basicSalary);

                        return employee;

                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error fetching employee data: {ex.Message}");
                return null;
            }
            finally
            {
                _connection.Close();
            }

            return null;


        }
    }
}