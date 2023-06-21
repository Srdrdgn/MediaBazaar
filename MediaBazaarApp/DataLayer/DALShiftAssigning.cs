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
using LogicLayer;

namespace DataLayer
{
    public class DALShiftAssigning : IShiftAssigning
    {
        //private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi500105_mediabazar;User Id=dbi500105_mediabazar;Password=OurChosenPassword;" ;


        public void AddToShift(Schedule schedule)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                conn.Open();

                string sql = "insert into Schedule (employeeid, date, morning, afternoon, evening) values (@employeeid, @date, @morning, @afternoon, @evening);";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@employeeid", schedule.Employee.employeeId);
                cmd.Parameters.AddWithValue("@date", schedule.Date);
                cmd.Parameters.AddWithValue("@morning", schedule.Morning);
                cmd.Parameters.AddWithValue("@afternoon", schedule.Afternoon);
                cmd.Parameters.AddWithValue("@evening", schedule.Evening);

                cmd.ExecuteNonQuery();
            }
        }

        public void EditShift(Schedule schedule)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "update schedule set employeeid=@employeeid, date=@date, morning=@morning, afternoon=@afternoon, evening=@evening where id=@id;";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", schedule.Id);
                cmd.Parameters.AddWithValue("@employeeid", schedule.Employee.Id);
                cmd.Parameters.AddWithValue("@date", schedule.Date);
                cmd.Parameters.AddWithValue("@morning", schedule.Morning);
                cmd.Parameters.AddWithValue("@afternoon", schedule.Afternoon);
                cmd.Parameters.AddWithValue("@evening", schedule.Evening);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteShift(Schedule schedule)
        {
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "DELETE FROM schedule WHERE id=@id;";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", schedule.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        } 

        public List<Schedule> AssignedEmployees()
        {
            List<Schedule> listSchedule = new List<Schedule>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "select s.id, s.employeeid, e.employeeName, CONVERT(VARCHAR(10), s.date, 101) as DateOnly, s.morning, s.afternoon, s.evening from Schedule as s inner join Employee as e on s.employeeid = e.id order by DateOnly ASC";

                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();

                SqlDataReader sqlDataReader = cmd.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    int id = sqlDataReader.GetInt32(0);
                    int employeeid = sqlDataReader.GetInt32(1);
                    string employeename = sqlDataReader.GetString(2);
                    string date = sqlDataReader["DateOnly"].ToString();
                    bool morning = Convert.ToBoolean(sqlDataReader.GetByte(4));
                    bool afternoon = Convert.ToBoolean(sqlDataReader.GetByte(5));
                    bool evening = Convert.ToBoolean(sqlDataReader.GetByte(6));

                    Employee employee = new(employeeid, employeename, null);
                    Schedule schedule = new(id, employee, date, morning, afternoon, evening);
                    listSchedule.Add(schedule);
                }
            }
            return listSchedule;
        }

        public List<Schedule> ReadShiftsByDate(string selectedDate)
        {
            List<Schedule> listSchedule = new List<Schedule>();
            using (SqlConnection conn = DataBaseConnection.CreateConnection())
            {
                string sql = "select s.id, s.employeeid, e.employeeName, CONVERT(VARCHAR(10), s.date, 101) as DateOnly, s.morning, s.afternoon, s.evening from Schedule as s inner join Employee as e on s.employeeid = e.id WHERE s.date = @selectedDate order by DateOnly ASC ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@selectedDate", selectedDate);

                conn.Open();

                SqlDataReader sqlDataReader = cmd.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    int id = sqlDataReader.GetInt32(0);
                    int employeeid = sqlDataReader.GetInt32(1);
                    string employeename = sqlDataReader.GetString(2);
                    string date = sqlDataReader["DateOnly"].ToString();
                    bool morning = Convert.ToBoolean(sqlDataReader.GetByte(4));
                    bool afternoon = Convert.ToBoolean(sqlDataReader.GetByte(5));
                    bool evening = Convert.ToBoolean(sqlDataReader.GetByte(6));

                    Employee employee = new(employeeid, employeename, null);
                    Schedule schedule = new(id, employee, date, morning, afternoon, evening);
                    listSchedule.Add(schedule);
                }
            }
            return listSchedule;
        }
    }
}
