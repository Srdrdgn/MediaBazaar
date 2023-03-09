using Class_Library.Data_Access_Layer;
using LogicLayer;
using SharedLibrary.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class EmployeeRepository : IEmployeeDAL
    {
        public EnumManager enumManager = new EnumManager();

        public List<Employee> GetAllEmployees()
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
        public void UpdateEmployee(Employee employee)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET EmployeeName=@EmployeeName, EmployeeEmail=@EmployeeMail, EmployeePhone=@EmployeePhone, EmployeeBSN=@EmployeeBSN, DateHired=@DateHired, EmployeeSalary=@EmployeeSalary, BankAccount=@BankAccount, EmergencyContact=@EmergencyContact, Adress=@Adress, City=@City, State=@State, Country=@Country, Zipcode=@Zipcode, Department=@Department, WorkLoad=@WorkLoad WHERE EmployeeId=@EmployeeId";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("EmployeeId", employee.employeeId);
                cmd.Parameters.AddWithValue("EmployeeName", employee.name);
                cmd.Parameters.AddWithValue("EmployeeMail", employee.employeeEmail);
                cmd.Parameters.AddWithValue("EmployeePhone", employee.Phone);
                cmd.Parameters.AddWithValue("EmployeeBSN", employee.BSN);
                cmd.Parameters.AddWithValue("DateHired", employee.HireDate);
                cmd.Parameters.AddWithValue("EmployeeSalary", employee.Salary);
                cmd.Parameters.AddWithValue("BankAccount", employee.EmployeeIBAN);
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

        public void UpdateEmpStatus(Employee employee)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET EmployeeStatus=@EmployeeStatus WHERE EmployeeId=@EmployeeId";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("EmployeeId", employee.employeeId);
                cmd.Parameters.AddWithValue("EmployeeStatus", employee.EmployeeStatus);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Employee GetEmpByBSN(long bsn, string email)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Employee WHERE EmployeeBSN = @EmployeeBSN AND EmployeeEmail = @EmployeeEmail";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("EmployeeBSN", bsn);
                cmd.Parameters.AddWithValue("EmployeeEmail", email);

                Employee employee = null;
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();


                while (dr.Read())
                {
                    employee = new Employee();
                    employee.employeeId = dr.GetInt32("EmployeeId");
                    employee.name = dr.GetString("EmployeeName");
                    employee.BSN = dr.GetInt64("EmployeeBSN");
                }
                return employee;
            }
        }

        public void CreateEmployee(Employee employee, string type)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"DECLARE @passwordSalt varchar(max) = dbo.Base64Encode(crypt_gen_random(16));
                                INSERT INTO Employee(EmployeeName, EmployeeEmail, EmployeePassword, EmployeePasswordSalt, UserType, EmployeeBSN,
                                EmployeePhone, EmployeeSalary, EmployeeStatus, BankAccount, DateHired, EmergencyContact, Adress, City, State,
                                Country, Zipcode, Department, WorkLoad)
                                VALUES(@EmployeeName, @EmployeeEmail,
                                dbo.Base64Encode(hashbytes('SHA2_256', convert(varchar(max), concat(convert(varchar(max), @EmployeePassword), @passwordSalt)))),
                                @passwordSalt, @UserType, @EmployeeBSN, @EmployeePhone, @EmployeeSalary, @EmployeeStatus, @BankAccount,
                                @DateHired, @EmergencyContact, @Address, @City, @State, @Country, @Zipcode, @Department, @WorkLoad);";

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

        public void UpdatePassword(Employee employee) //for password change web part
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"DECLARE @passwordSalt varchar(max) = dbo.Base64Encode(crypt_gen_random(16));
                                UPDATE Employee
                                SET
                                    EmployeePassword = dbo.Base64Encode(hashbytes('SHA2_256', convert(varchar(max), concat(convert(varchar(max), @Password), @passwordSalt)))),
                                    EmployeePasswordSalt = @passwordSalt
                                WHERE
                                    EmployeeId = @EmployeeId;";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("EmployeeId", employee.employeeId);
                cmd.Parameters.AddWithValue("Password", employee.employeePassword);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEmployee(Employee employee)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"DELETE from Employee WHERE EmployeeId = @EmployeeId";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("EmployeeId", employee.employeeId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        
        

        public void UpdateEmpStatus(Employee employee)
        {
            throw new NotImplementedException();
        }
    }
}
