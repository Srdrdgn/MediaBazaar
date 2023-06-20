using Class_Library.Data_Access_Layer;
using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using LogicLayer.Management;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DataLayer
{
    public class DALEmployeeAdministration : IEmployeeDAL
    {
        EnumManager enumManager = new EnumManager();

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Employee ORDER BY id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                Employee employee = new();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    employee = new Employee();
                    employee.employeeId = dr.GetInt32("id");
                    employee.name = dr.GetString("employeeName");
                    employee.employeeEmail = dr.GetString("email");
                    employee.Phone = dr.GetString("phone");
                    employee.Salary = dr.GetInt32("salary");
                    employee.BSN = dr.GetInt64("BSN");
                    employee.employeePassword = dr.GetString("EmployeePassword");
                    employee.employeePasswordSalt = dr.GetString("employeePasswordSalt");
                    employee.EmployeeStatus = dr.IsDBNull("employeeStatus") ? "Hired" : dr.GetString("employeeStatus");
                    employee.EmployeeIBAN = dr.IsDBNull("BankAccount") ? null : dr.GetString("BankAccount");
                    employee.HireDate = dr.IsDBNull("HiredDate") ? null : dr.GetDateTime("HiredDate");
                    employee.emergencyCont = dr.IsDBNull("emergencyContact") ? null : dr.GetString("emergencyContact");
                    employee.Address = dr.IsDBNull("Adress") ? null : dr.GetString("Adress");
                    employee.City = dr.IsDBNull("City") ? null : dr.GetString("City");
                    employee.State = dr.IsDBNull("State") ? null : dr.GetString("State");
                    employee.Country = dr.IsDBNull("Country") ? null : dr.GetString("Country");
                    employee.Zipcode = dr.IsDBNull("Zipcode") ? null : dr.GetString("Zipcode");
                    employee.EmpDepartment = dr.IsDBNull("Department") ? null : dr.GetString("Department");
                    employee.WorkLoad = dr.IsDBNull("WorkLoad") ? 0 : dr.GetInt32("WorkLoad");
                    employee.isManager = dr.GetBoolean("isManager");
                    employees.Add(employee);
                }
                return employees;
            }
        }

        public List<Employee> GetAllEmployeesNoManager()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Employee Where isManager = 0 ORDER BY id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                Employee employee = new();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    employee = new Employee();
                    employee.employeeId = dr.GetInt32("id");
                    employee.name = dr.GetString("employeeName");
                    employee.employeeEmail = dr.GetString("email");
                    employee.Phone = dr.GetString("phone");
                    employee.Salary = dr.GetInt32("salary");
                    employee.BSN = dr.GetInt64("BSN");
                    employee.employeePassword = dr.GetString("EmployeePassword");
                    employee.employeePasswordSalt = dr.GetString("employeePasswordSalt");
                    employee.EmployeeStatus = dr.IsDBNull("employeeStatus") ? "Hired" : dr.GetString("employeeStatus");
                    employee.EmployeeIBAN = dr.IsDBNull("BankAccount") ? null : dr.GetString("BankAccount");
                    employee.HireDate = dr.IsDBNull("HiredDate") ? null : dr.GetDateTime("HiredDate");
                    employee.emergencyCont = dr.IsDBNull("emergencyContact") ? null : dr.GetString("emergencyContact");
                    employee.Address = dr.IsDBNull("Adress") ? null : dr.GetString("Adress");
                    employee.City = dr.IsDBNull("City") ? null : dr.GetString("City");
                    employee.State = dr.IsDBNull("State") ? null : dr.GetString("State");
                    employee.Country = dr.IsDBNull("Country") ? null : dr.GetString("Country");
                    employee.Zipcode = dr.IsDBNull("Zipcode") ? null : dr.GetString("Zipcode");
                    employee.EmpDepartment = dr.IsDBNull("Department") ? null : dr.GetString("Department");
                    employee.WorkLoad = dr.IsDBNull("WorkLoad") ? 0 : dr.GetInt32("WorkLoad");
                    employee.isManager = dr.GetBoolean("isManager");
                    employees.Add(employee);
                }
                return employees;
            }
        }
        public Employee[] GetAllHRManagers()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT id, email, isManager FROM Employee Where isManager = 1 ORDER BY id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                Employee employee = new();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    employee = new Employee();
                    employee.employeeId = dr.GetInt32("id");
                    employee.employeeEmail = dr.GetString("email");
                    employee.isManager = dr.GetBoolean("isManager");
                    employees.Add(employee);
                }
                return employees.ToArray();
            }
        }
        public Employee GetEmployeeByEmail(string email)
        {
            Employee employee = new Employee();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Employee WHERE email = @email ORDER BY id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("email", email);

                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    employee = new Employee();
                    employee.employeeId = dr.GetInt32("id");
                    employee.name = dr.GetString("employeeName");
                    employee.employeeEmail = dr.GetString("email");
                    employee.Phone = dr.GetString("phone");
                    employee.Salary = dr.GetInt32("salary");
                    employee.BSN = dr.GetInt64("BSN");
                    employee.employeePassword = dr.GetString("EmployeePassword");
                    employee.employeePasswordSalt = dr.GetString("employeePasswordSalt");
                    employee.EmployeeStatus = dr.IsDBNull("employeeStatus") ? "Hired" : dr.GetString("employeeStatus");
                    employee.EmployeeIBAN = dr.IsDBNull("BankAccount") ? null : dr.GetString("BankAccount");
                    employee.HireDate = dr.IsDBNull("HiredDate") ? null : dr.GetDateTime("HiredDate");
                    employee.emergencyCont = dr.IsDBNull("emergencyContact") ? null : dr.GetString("emergencyContact");
                    employee.Address = dr.IsDBNull("Adress") ? null : dr.GetString("Adress");
                    employee.City = dr.IsDBNull("City") ? null : dr.GetString("City");
                    employee.State = dr.IsDBNull("State") ? null : dr.GetString("State");
                    employee.Country = dr.IsDBNull("Country") ? null : dr.GetString("Country");
                    employee.Zipcode = dr.IsDBNull("Zipcode") ? null : dr.GetString("Zipcode");
                    employee.EmpDepartment = dr.IsDBNull("Department") ? null : dr.GetString("Department");
                    employee.WorkLoad = dr.IsDBNull("WorkLoad") ? 0 : dr.GetInt32("WorkLoad");
                    employee.isManager = dr.GetBoolean("isManager");
                }
                return employee;
            }
        }

        public void CreateEmployee(string email, string password, string passwordSalt, string empName, string phone, int salary, long bsn, string emerCont, string iban, string adress, string country, string state, string city, string zipcode, DateTime? HireDate, string status, string department, int workLoad, bool isManager)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"INSERT INTO Employee(employeeName, email, phone, salary, BSN, EmployeePassword, employeePasswordSalt, employeeStatus, BankAccount, HiredDate, emergencyContact, Adress,  City, State,  Country, Zipcode, Department, WorkLoad, isManager)
                               VALUES(@employeeName, @email, @phone, @salary, @BSN, @EmployeePassword, @employeePasswordSalt, @employeeStatus, @BankAccount, @HiredDate, @emergencyContact, @Adress, @City,  @State, @Country, @Zipcode, @Department, @WorkLoad, @isManager);";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("employeeName", empName);
                cmd.Parameters.AddWithValue("email", email);
                cmd.Parameters.AddWithValue("phone", phone);
                cmd.Parameters.AddWithValue("salary", salary);
                cmd.Parameters.AddWithValue("BSN", bsn);
                cmd.Parameters.AddWithValue("EmployeePassword", password);
                cmd.Parameters.AddWithValue("employeePasswordSalt", passwordSalt);
                cmd.Parameters.AddWithValue("employeeStatus", status);
                cmd.Parameters.AddWithValue("BankAccount", iban);
                cmd.Parameters.AddWithValue("HiredDate", HireDate);
                cmd.Parameters.AddWithValue("emergencyContact", emerCont);
                cmd.Parameters.AddWithValue("Adress", adress);
                cmd.Parameters.AddWithValue("City", city);
                cmd.Parameters.AddWithValue("State", state);
                cmd.Parameters.AddWithValue("Country", country);
                cmd.Parameters.AddWithValue("Zipcode", zipcode);
                cmd.Parameters.AddWithValue("Department", department);
                cmd.Parameters.AddWithValue("WorkLoad", workLoad);
                cmd.Parameters.AddWithValue("isManager", isManager);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateEmployee(Employee employee)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET employeeName=@employeeName, email=@email, phone=@phone, salary=@salary, BSN=@BSN, BankAccount=@BankAccount, HiredDate=@HiredDate, emergencyContact=@emergencyContact, Adress=@Adress, City=@City, State=@State, Country=@Country, Zipcode=@Zipcode, Department=@Department, WorkLoad=@WorkLoad, isManager=@isManager WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("id", employee.employeeId);
                cmd.Parameters.AddWithValue("employeeName", employee.name);
                cmd.Parameters.AddWithValue("email", employee.employeeEmail);
                cmd.Parameters.AddWithValue("phone", employee.Phone);
                cmd.Parameters.AddWithValue("salary", employee.Salary);
                cmd.Parameters.AddWithValue("BSN", employee.BSN);
                cmd.Parameters.AddWithValue("BankAccount", employee.EmployeeIBAN);
                cmd.Parameters.AddWithValue("HiredDate", employee.HireDate);
                cmd.Parameters.AddWithValue("emergencyContact", employee.emergencyCont);
                cmd.Parameters.AddWithValue("Adress", employee.Address);
                cmd.Parameters.AddWithValue("City", employee.City);
                cmd.Parameters.AddWithValue("State", employee.State);
                cmd.Parameters.AddWithValue("Country", employee.Country);
                cmd.Parameters.AddWithValue("Zipcode", employee.Zipcode);
                cmd.Parameters.AddWithValue("Department", employee.EmpDepartment);
                cmd.Parameters.AddWithValue("WorkLoad", employee.WorkLoad);
                cmd.Parameters.AddWithValue("isManager", employee.isManager);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool UpdateEmployeeDetails(int id, string phone, string emergencyContact, string address, string zipcode, string city, string state, string country)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET phone=@phone, emergencyContact=@emergencyContact, Adress=@Adress, Zipcode=@Zipcode, City=@City, State=@State, Country=@Country WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("phone", phone);
                cmd.Parameters.AddWithValue("emergencyContact", emergencyContact);
                cmd.Parameters.AddWithValue("Adress", address);
                cmd.Parameters.AddWithValue("Zipcode", zipcode);
                cmd.Parameters.AddWithValue("City", city);
                cmd.Parameters.AddWithValue("State", state);
                cmd.Parameters.AddWithValue("Country", country);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public void UpdateEmpStatus(Employee employee)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET employeeStatus=@employeeStatus WHERE id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("id", employee.employeeId);
                cmd.Parameters.AddWithValue("employeeStatus", employee.EmployeeStatus);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEmployee(Employee employee)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"DELETE FROM Employee WHERE id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("id", employee.employeeId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePassword(string email, string password, string salt)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "UPDATE Employee SET EmployeePassword=@EmployeePassword, employeePasswordSalt=@employeePasswordSalt WHERE email=@email";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("email", email);
                cmd.Parameters.AddWithValue("EmployeePassword", password);
                cmd.Parameters.AddWithValue("employeePasswordSalt", salt);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Employee> GetLeastWorkingEmployees()
        {
          using(SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                List<int> employeeIDs = new List<int>();
                try
                {
                    conn.Open();
                    string sql = " SELECT Employee.id, COUNT(Schedule.employeeid) AS COUNT " +
                        "FROM Employee " +
                        "LEFT JOIN Schedule ON Schedule.employeeid = Employee.id " +
                        "LEFT JOIN Absent ON Absent.employeeid = Employee.id " +
                        "WHERE Employee.IsManager = 0 " +
                        "AND Employee.employeeStatus = 'Active'" +
                        " AND (Absent.status IS NULL OR Absent.status IN ('Rejected', 'Pending'))" +
                        "GROUP BY Employee.id " +
                        "ORDER BY COUNT ASC;";
                    
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataReader rd = cmd.ExecuteReader();

                    while(rd.Read())
                    {
                        employeeIDs.Add(rd.GetInt32("id"));
                    }

                }
                catch(Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
                return GetEmployees(employeeIDs);
            }
        }
        public List<Employee> GetEmployees(List<int> IDs)
        {
            if (IDs == null || IDs.Count == 0) throw new ArgumentNullException();

            List<Employee> employees = new List<Employee>();

            foreach (int i in IDs)
            {
                employees.Add(GetEmployee(i));
            }

            return employees;
        
        }


        public Employee GetEmployee(int id)
        {
            using(SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                Employee employee = new Employee();
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM Employee WHERE id=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        employee = new Employee();
                        employee.employeeId = dr.GetInt32("id");
                        employee.name = dr.GetString("employeeName");
                        employee.employeeEmail = dr.GetString("email");
                        employee.Phone = dr.GetString("phone");
                        employee.Salary = dr.GetInt32("salary");
                        employee.BSN = dr.GetInt64("BSN");
                        employee.employeePassword = dr.GetString("EmployeePassword");
                        employee.employeePasswordSalt = dr.GetString("employeePasswordSalt");
                        employee.EmployeeStatus = dr.IsDBNull("employeeStatus") ? "Hired" : dr.GetString("employeeStatus");
                        employee.EmployeeIBAN = dr.IsDBNull("BankAccount") ? null : dr.GetString("BankAccount");
                        employee.HireDate = dr.IsDBNull("HiredDate") ? null : dr.GetDateTime("HiredDate");
                        employee.emergencyCont = dr.IsDBNull("emergencyContact") ? null : dr.GetString("emergencyContact");
                        employee.Address = dr.IsDBNull("Adress") ? null : dr.GetString("Adress");
                        employee.City = dr.IsDBNull("City") ? null : dr.GetString("City");
                        employee.State = dr.IsDBNull("State") ? null : dr.GetString("State");
                        employee.Country = dr.IsDBNull("Country") ? null : dr.GetString("Country");
                        employee.Zipcode = dr.IsDBNull("Zipcode") ? null : dr.GetString("Zipcode");
                        employee.EmpDepartment = dr.IsDBNull("Department") ? null : dr.GetString("Department");
                        employee.WorkLoad = dr.IsDBNull("WorkLoad") ? 0 : dr.GetInt32("WorkLoad");
                        employee.isManager = dr.GetBoolean("isManager");
                    }
                    return employee;
                }
                catch(Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }

        }
        //public List<Employee> GetEmployeesByDepartment()
        //{
        //    List<Employee> employees = new List<Employee>();
        //    using (SqlConnection conn = DataBaseConnection.CreateConnection())
        //    {
        //        string sql = "SELECT id, employeeName, email, Departments, WorkLoad FROM Employee ORDER BY id";

        //        SqlCommand cmd = new SqlCommand(sql, conn);
        //        conn.Open();

        //        Employee employee = new();
        //        SqlDataReader dr = cmd.ExecuteReader();

        //        while (dr.Read())
        //        {
        //            employee = new Employee();
        //            employee.employeeId = dr.GetInt32("id");
        //            employee.name = dr.GetString("employeeName");
        //            employee.employeeEmail = dr.GetString("email");
        //            employee.EmpDepartment = dr.IsDBNull("Department") ? null : dr.GetString("Department");
        //            employee.WorkLoad = dr.IsDBNull("WorkLoad") ? 0 : dr.GetInt32("WorkLoad");
        //            employees.Add(employee);
        //        }
        //        return employees;
        //    }
        //}
    }
}
