using Class_Library.Data_Access_Layer;
using LogicLayer;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class SickEmployeeDAL : ISickEmployeeDAL
    {
        public void AddSick(Employee employee, DateTime dateTime)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"INSERT INTO SickEmployee(EmployeeID, DateSick)
                               VALUES(@EmployeeID, @DateSick);";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employee.Id);
                cmd.Parameters.AddWithValue("@DateSick", dateTime);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Employee> ViewAllSickEmployees()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT e.*, s.DateSick FROM SickEmployee as s inner join Employee as e on s.EmployeeID = e.id order BY s.DateSick";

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
                    employee.Phone = dr.GetInt64("phone");
                    employee.Salary = dr.GetInt32("salary");
                    employee.BSN = dr.GetInt64("BSN");
                    employee.employeePassword = dr.GetString("EmployeePassword");
                    employee.employeePasswordSalt = dr.GetString("employeePasswordSalt");
                    employee.EmployeeStatus = dr.IsDBNull("employeeStatus") ? "Hired" : dr.GetString("employeeStatus");
                    employee.EmployeeIBAN = dr.IsDBNull("BankAccount") ? null : dr.GetString("BankAccount");
                    employee.HireDate = dr.IsDBNull("HiredDate") ? null : dr.GetDateTime("HiredDate");
                    employee.emergencyCont = dr.IsDBNull("emergencyContact") ? 00000000 : dr.GetInt64("emergencyContact");
                    employee.Address = dr.IsDBNull("Adress") ? null : dr.GetString("Adress");
                    employee.City = dr.IsDBNull("City") ? null : dr.GetString("City");
                    employee.State = dr.IsDBNull("State") ? null : dr.GetString("State");
                    employee.Country = dr.IsDBNull("Country") ? null : dr.GetString("Country");
                    employee.Zipcode = dr.IsDBNull("Zipcode") ? null : dr.GetString("Zipcode");
                    employee.EmpDepartment = dr.IsDBNull("Department") ? null : dr.GetString("Department");
                    employee.WorkLoad = dr.IsDBNull("WorkLoad") ? 0 : dr.GetInt32("WorkLoad");
                    employee.isManager = dr.GetBoolean("isManager");
                    employee.DateTime = Convert.ToString(dr.GetDateTime("DateSick"));
                    employee.DateOnly = dr.GetDateTime("DateSick");
                    employees.Add(employee);
                }
                return employees;
            }
        }

        public List<string> GetAllSickDates()
        {
            List<string> sickdates = new List<string>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT DateSick FROM SickEmployee", conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    sickdates.Add(reader.GetDateTime(0).ToString("yyyy/MM/dd HH:mm:ss.fff"));
                }
                reader.Close();
            }
            return sickdates;
        }

        public int GetNumEmployeesPerDate(string datesick)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                var cmd = new SqlCommand(
                   "select count(EmployeeID) from SickEmployee where DateSick = @DateSick;",
                   conn);
                conn.Open();

                cmd.Parameters.AddWithValue("DateSick", datesick);

                var result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }
    }
}
