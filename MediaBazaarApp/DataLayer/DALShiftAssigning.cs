using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using LogicLayer.Container;
using Class_Library.Data_Access_Layer;
using System.Runtime.InteropServices;

namespace DataLayer
{
    public class DALShiftAssigning : IShiftAssigning
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi500105_mediabazar;User Id=dbi500105_mediabazar;Password=OurChosenPassword;" ;


        public void AddToShift(Schedule schedule)
        {
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                string sql = "insert into schedule (employeeid, date, morning, afternoon, evening) values (@employeeid, @date, @morning, @afternoon, @evening);";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@employeeid", schedule.Employee.Id);
                cmd.Parameters.AddWithValue("@date", schedule.Date);
                cmd.Parameters.AddWithValue("@morning", schedule.Morning);
                cmd.Parameters.AddWithValue("@afternoon", schedule.Afternoon);
                cmd.Parameters.AddWithValue("@evening", schedule.Evening);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EditShift(Schedule schedule)
        {
            throw new NotImplementedException();
        }

        public void DeleteShift(Schedule schedule)
        {
            throw new NotImplementedException();
        }

        public List<Schedule> AssignedEmployees()
        {
            throw new NotImplementedException();
        }
    }
}
