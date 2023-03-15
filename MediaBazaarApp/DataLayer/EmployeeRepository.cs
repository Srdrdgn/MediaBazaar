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
    public class EmployeeRepository
    {
        EnumManager enumManager = new EnumManager();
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
        public void CreateEmployee(Employee employee, string type)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"DECLARE @passwordSalt varchar(max) = dbo.Base64Encode(crypt_gen_random(16));
                               INSERT INTO Employee(employeeName, email, phone, salary, BSN, EmployeePassword, employeePasswordSalt, employeeStatus, UserType, BankAccount, HiredDate, emergencyContact, Adress,  City, [State],  Country, Zipcode, Department, [WorkLoad])
                               VALUES(@employeeName, @email, @phone, @salary, @BSN, dbo.Base64Encode(hashbytes('SHA2_256', convert(varchar(max), concat(convert(varchar(max), @EmployeePassword), @employeePasswordSalt)))), @employeePasswordSalt, @employeeStatus, @UserType, @BankAccount, @HiredDate, @emergencyContact, @EmployeeStatus,  @UserType, @BankAccount, @HiredDate, @emergencyContact, @Adress, @City,  @[State], @Country, @Zipcode, @Department, @[WorkLoad]);";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("EmployeeName", employee.name);
                cmd.Parameters.AddWithValue("EmployeeEmail", employee.employeeEmail);
                cmd.Parameters.AddWithValue("EmployeePassword", employee.employeePassword);
                cmd.Parameters.AddWithValue("UserType", enumManager.userType(type).ToString());
                cmd.Parameters.AddWithValue("EmployeeBSN", employee.BSN);
                cmd.Parameters.AddWithValue("EmployeePhone", employee.Phone);
                cmd.Parameters.AddWithValue("EmployeeSalary", employee.Salary);
                cmd.Parameters.AddWithValue("EmployeeStatus", employee.EmployeeStatus);
                cmd.Parameters.AddWithValue("BankAccount", employee.EmployeeIBAN);
                cmd.Parameters.AddWithValue("DateHired", employee.HireDate);
                cmd.Parameters.AddWithValue("EmergencyContact", employee.emergencyCont);
                cmd.Parameters.AddWithValue("Adress", employee.Address);
                cmd.Parameters.AddWithValue("City", employee.City);
                cmd.Parameters.AddWithValue("State", employee.State);
                cmd.Parameters.AddWithValue("Country", employee.Country);
                cmd.Parameters.AddWithValue("Zipcode", employee.Zipcode);
                cmd.Parameters.AddWithValue("Department", employee.EmpDepartment);
                cmd.Parameters.AddWithValue("WorkLoad", employee.WorkLoad);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
