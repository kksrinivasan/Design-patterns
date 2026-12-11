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

        internal static bool DeleteBooking(int trainId, string bookingId)
        {
            using (var connection = new ConnectionPooling().ConnectSQL())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                using (var command = new SqlCommand(@"
DELETE dbo.SeatMaster WHERE TrainId = @TrainId AND BookingId = @BookingId;
DECLARE @DeletedSeats int = @@ROWCOUNT;
DELETE dbo.TrainBookingInfo WHERE TrainId = @TrainId AND BookingId = @BookingId;
SELECT @DeletedSeats + @@ROWCOUNT;", connection, transaction))
                {
                    command.Parameters.Add("@TrainId", SqlDbType.Int).Value = trainId;
                    command.Parameters.Add("@BookingId", SqlDbType.VarChar, 50).Value = bookingId;
                    bool deleted = Convert.ToInt32(command.ExecuteScalar()) > 0;
                    transaction.Commit();
                    return deleted;
                }
            }
        }

    }
}
