using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace projStudentEnrollment
{
    public class ConnectionPooling
    {
        SqlConnection connSQL = new SqlConnection();
        public SqlConnection ConnectSQL()
        {
            if (connSQL.State != ConnectionState.Open)
            {
                connSQL.ConnectionString = CompanionConfiguration.GetRequiredConnectionString("StudentEnrollment");
            }

            return connSQL;
        }

    }
}
