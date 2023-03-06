using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Library.Data_Access_Layer
{
    public class DataBaseConnection
    {
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi500105_mediabazar;User Id=dbi500105_mediabazar;Password=OurChosenPassword;");
        }
    }
}
