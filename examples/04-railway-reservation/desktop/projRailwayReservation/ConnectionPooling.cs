using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projRailwayReservation
{
    public class ConnectionPooling
    {
        SqlConnection connSQL = new SqlConnection();
        public SqlConnection ConnectSQL()
        {
            if (connSQL.State != ConnectionState.Open)
            {
                connSQL.ConnectionString = CompanionConfiguration.GetRequiredConnectionString("RailwayReservation");
            }

            return connSQL;
        }

    }
}
