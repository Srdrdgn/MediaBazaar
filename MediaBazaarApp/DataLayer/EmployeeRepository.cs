using Class_Library.Data_Access_Layer;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    internal class EmployeeRepository
    {
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"SELECT * FROM Employee ORDER BY EmployeeId";

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                Employee employee = null;
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    employee = new Employee();
                    //employee.employeeId = dr.GetInt32("EmployeeId");
                    //employee.name = dr.GetString("EmployeeName");
                    //employee.employeeEmail = dr.GetString("EmployeeEmail");
                    //employee.employeePassword = dr.GetString("EmployeePassword");
                    //employee.Phone = dr.GetInt64("EmployeePhone");
                    //employee.Salary = dr.GetInt32("EmployeeSalary");
                    //employee.BSN = dr.GetInt64("EmployeeBSN");
                    //employee.emergencyCont = dr.IsDBNull("EmergencyContact") ? 00000000 : dr.GetInt64("EmergencyContact");
                    //employee.Address = dr.IsDBNull("Adress") ? null : dr.GetString("Adress");
                    //employee.City = dr.IsDBNull("City") ? null : dr.GetString("City");
                    //employee.State = dr.IsDBNull("State") ? null : dr.GetString("State");
                    //employee.Country = dr.IsDBNull("Country") ? null : dr.GetString("Country");
                    //employee.Zipcode = dr.IsDBNull("Zipcode") ? null : dr.GetString("Zipcode");
                    //employee.EnumUserType = employee.SetType(dr.GetString("UserType"));
                    //employee.EmployeeStatus = dr.IsDBNull("EmployeeStatus") ? "Hired" : dr.GetString("EmployeeStatus");
                    //employee.HireDate = dr.IsDBNull("DateHired") ? null : dr.GetDateTime("DateHired");
                    //employee.EmployeeIBAN = dr.IsDBNull("BankAccount") ? null : dr.GetString("BankAccount");
                    //employee.EmpDepartment = dr.IsDBNull("Department") ? null : dr.GetString("Department");
                    //employee.WorkLoad = dr.IsDBNull("WorkLoad") ? 0 : dr.GetInt32("WorkLoad");
                    employees.Add(employee);
                }
                return employees;
            }
        }
    }
}
