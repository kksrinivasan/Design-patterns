using System.Data;
using System.Data.SqlClient;

namespace projASPWebRailways
{
    internal static class RailwayConnectionFactory
    {
        public static SqlConnection Configure(SqlConnection connection)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.ConnectionString = CompanionConfiguration.GetRequiredConnectionString("RailwayReservation");
            }

            return connection;
        }
    }
}
