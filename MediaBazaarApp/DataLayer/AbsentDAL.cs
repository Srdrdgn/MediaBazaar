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
                string sql = "insert into absent (employeeID, startDate, endDate, reason) values (@employeeID, @startDate, @endDate, @reason);";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@employeeID", absent.Employee.Id);
                cmd.Parameters.AddWithValue("@startDate", absent.StartDate);
                cmd.Parameters.AddWithValue("@endDate", absent.EndDate);
                cmd.Parameters.AddWithValue("@reason", absent.Reason);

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
            List<Absent> absentRequests = new List<Absent>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "SELECT * FROM Absent ORDER BY id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                Absent _absentRequest = new Absent();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    _absentRequest = new Absent();
                    _absentRequest.Id = dr.GetInt32("id");
                    //_absentRequest.Employee.employeeId = dr.GetInt32("employeeID");
                    _absentRequest.StartDate = dr.GetDateTime("startDate");//GetDateTime
                    _absentRequest.EndDate = dr.GetDateTime("endDate");
                    _absentRequest.Reason = dr.GetString("reason");
                    absentRequests.Add(_absentRequest);
                }
                return absentRequests;
            }
        }
        public void AcceptAbsenceRequest(Absent absent)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = "UPDATE absent SET (employeeID=@employeeID, stardate=@startDate, endDate=@endDate, reason=@reason) WHERE id=@id;";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@employeeID", absent.Employee.Id);
                    cmd.Parameters.AddWithValue("@startDate", absent.StartDate);
                    cmd.Parameters.AddWithValue("@endDate", absent.EndDate);
                    cmd.Parameters.AddWithValue("@reason", absent.Reason);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Couldn't accept the request, try again", ex.Message);
            }
        }
        public void RejectAbsenceRequest(Absent absent)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = @"DELETE FROM absent WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@id", absent.Id);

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
