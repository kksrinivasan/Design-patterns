using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace projStudentEnrollmentASP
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
