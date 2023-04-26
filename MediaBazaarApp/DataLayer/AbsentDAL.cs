using Class_Library.Data_Access_Layer;
using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class AbsentDAL : IAbsent
    {
        public void AddAbsent(Absent absent)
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
                cmd.ExecuteNonQuery();
            }
        }
    }
}
