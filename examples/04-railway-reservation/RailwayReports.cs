using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

// The desktop and web reports read the same XML records. Match the journey date
// against the booking's SQL date where possible. Older standalone seat records
// carry only the date text written by the original desktop program.
internal static class RailwayReports
{
    internal static DataTable GetBookings(SqlConnection connection, int trainId, string station, DateTime? journeyDate)
    {
        const string sql = @"
SELECT TrainIdBookingIdDetXML FROM dbo.TrainBookingInfo
WHERE TrainId = @TrainId AND BoardingStationName = @StationName
  AND (@JourneyDate IS NULL OR DateOfJourney = @JourneyDate)
ORDER BY DateOfJourney, BookingId";

        using (var command = new SqlCommand(sql, connection))
        {
            command.Parameters.Add("@StationName", SqlDbType.VarChar, -1).Value = station;
            return LoadReport(command, trainId, journeyDate);
        }
    }

    internal static DataTable GetSeats(SqlConnection connection, int trainId, string status, DateTime? journeyDate)
    {
        const string sql = @"
SELECT s.SeatMasterIdDet
FROM dbo.SeatMaster s
LEFT JOIN dbo.TrainBookingInfo b
    ON b.TrainId = COALESCE(s.TrainId, s.SeatMasterIdDet.value('(TrainMaster/TrainID)[1]', 'int'))
    AND b.BookingId = s.BookingId
WHERE COALESCE(s.TrainId, s.SeatMasterIdDet.value('(TrainMaster/TrainID)[1]', 'int')) = @TrainId
  AND UPPER(s.AvailableStatus) = @Status
  AND (@JourneyDate IS NULL OR b.DateOfJourney = @JourneyDate
       OR (b.BookingId IS NULL AND s.SeatMasterIdDet.value(
           '(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/DateOfJourney)[1]',
           'varchar(80)') IN (@IsoDate, @ShortDate, @LongDate)))
ORDER BY s.BookingId, s.SeatNumber";

        using (var command = new SqlCommand(sql, connection))
        {
            DateTime date = journeyDate.GetValueOrDefault();
            command.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = status;
            command.Parameters.Add("@IsoDate", SqlDbType.VarChar, 80).Value = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            command.Parameters.Add("@ShortDate", SqlDbType.VarChar, 80).Value = date.ToShortDateString();
            command.Parameters.Add("@LongDate", SqlDbType.VarChar, 80).Value = date.ToLongDateString();
            return LoadReport(command, trainId, journeyDate);
        }
    }

    private static DataTable LoadReport(SqlCommand command, int trainId, DateTime? journeyDate)
    {
        command.Parameters.Add("@TrainId", SqlDbType.Int).Value = trainId;
        command.Parameters.Add("@JourneyDate", SqlDbType.Date).Value = (object)journeyDate ?? DBNull.Value;
        using (var adapter = new SqlDataAdapter(command))
        {
            var rows = new DataTable();
            adapter.Fill(rows);
            return rows;
        }
    }
}
