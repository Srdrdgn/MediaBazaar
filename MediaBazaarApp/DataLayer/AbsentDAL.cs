using Class_Library.Data_Access_Layer;
using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class AbsentDAL : IAbsent
    {
        public bool AddAbsent(Absent absent)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "insert into Absent (employeeID, startDate, endDate, reason, status) values (@employeeID, @startDate, @endDate, @reason, @status);";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@employeeID", absent.Employee.Id);
                cmd.Parameters.AddWithValue("@startDate", absent.StartDate);
                cmd.Parameters.AddWithValue("@endDate", absent.EndDate);
                cmd.Parameters.AddWithValue("@reason", absent.Reason);
                cmd.Parameters.AddWithValue("@status", "Pending");

                conn.Open();
                

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    return true;
                }
            }
            return false;
        
        }
        public List<Absent> GetAbsentRequest()
        {
            
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = @"SELECT [Absent].id, Employee.employeeName, Employee.email, startDate, endDate, reason, status FROM Absent 
                               INNER JOIN Employee ON Employee.id = Absent.employeeID  ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                
                List<Absent> absentRequests = new List<Absent>();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Employee employee;
                    //_absentRequest = new Absent();
                    //_absentRequest.Id = dr.GetInt32("id");
                    //_absentRequest.Employee.employeeId = dr.GetInt32("employeeID");
                    //_absentRequest.Employee.employeeEmail = dr.GetString("email");
                    //_absentRequest.StartDate = dr.GetDateTime("startDate");
                    //_absentRequest.EndDate = dr.GetDateTime("endDate");
                    //_absentRequest.Reason = dr.GetString("reason");
                    //_absentRequest.status = dr.GetString("status");
                    employee = new Employee(dr[1].ToString(), dr[2].ToString());
                    Absent _absentRequest = new Absent(Convert.ToInt32(dr[0]), Convert.ToDateTime(dr[3]), Convert.ToDateTime(dr[4]), dr[5].ToString(), dr[6].ToString(), employee);
                    absentRequests.Add(_absentRequest);
                }
                return absentRequests;
            }
        }

        public List<Absent> GetAbsenceDatesbyEmployee(Employee employee)
        {
            List<Absent> absentRequests = new List<Absent>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT id, employeeID, startDate, endDate, status FROM Absent where employeeID=@id and status='Accepted' ORDER BY employeeID";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", employee.employeeId);
                conn.Open();

                Absent _absentRequest = new Absent();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _absentRequest = new Absent();
                    _absentRequest.Id = dr.GetInt32("id");
                    _absentRequest.Employee.employeeId = dr.GetInt32("employeeID");
                    _absentRequest.StartDate = dr.GetDateTime("startDate");
                    _absentRequest.EndDate = dr.GetDateTime("endDate");
                    _absentRequest.status = dr.GetString("status");
                    absentRequests.Add(_absentRequest);
                }
                return absentRequests;
            }
        }


        public void AcceptAbsenceRequest(int employeeID, DateTime startDate, DateTime endDate, string reason)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = "UPDATE absent SET startDate=@startDate, endDate=@endDate, reason=@reason, status=@status WHERE id=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", employeeID);
                    cmd.Parameters.AddWithValue("@startDate", startDate);
                    cmd.Parameters.AddWithValue("@endDate", endDate);
                    cmd.Parameters.AddWithValue("@reason", reason);
                    cmd.Parameters.AddWithValue("@status", "Accepted");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Couldn't accept the request, try again", ex.Message);
            }
        }
        public void RejectAbsenceRequest(int id)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = @"DELETE FROM absent WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Couldn't accept the request, try again", ex.Message);
            }
            
        }
        
    }
}
