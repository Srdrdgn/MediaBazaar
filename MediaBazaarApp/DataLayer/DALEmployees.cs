using LogicLayer;
using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class DALEmployees /*: IEmployeeDAL*/
    {
        //private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi500105_mediabazar;User Id=dbi500105_mediabazar;Password=OurChosenPassword;";

        //public List<Employee> seeAllEmployees()
        //{
        //    List<Employee> listEmployees = new List<Employee>();
        //    using (SqlConnection sqlConn = new(connectionString))
        //    {
        //        string sql = "select id, employeeName, email from Employee";

        //        SqlCommand cmd = new SqlCommand(sql, sqlConn);

        //        sqlConn.Open();

        //        SqlDataReader sqlDataReader = cmd.ExecuteReader();
        //        while (sqlDataReader.Read())
        //        { 
        //              int id = sqlDataReader.GetInt32(0);
        //              string name = sqlDataReader.GetString(1);
        //              string email = sqlDataReader.GetString(2);

        //              Employee employee = new(id, name, email);
        //              listEmployees.Add(employee);
        //        }
        //    }
        //    return listEmployees;
        //}
    }
}
