using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

// The desktop and web reports read the same XML records. Match the journey date
// against the booking's SQL date where possible. Older standalone seat records
// carry only the date text written by the original desktop program.
internal static class RailwayReports
{
    // Use this expression wherever SeatMaster is aliased as s. Early databases
    // sometimes stored the train only in the XML. An explicit column takes priority.
    internal const string SeatTrainId =
        "COALESCE(s.TrainId, TRY_CONVERT(int, NULLIF(s.SeatMasterIdDet.value('(TrainMaster/TrainID/text())[1]', 'nvarchar(max)'), N'')))";

    internal static string StoreDate(DateTime date)
    {
        return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    internal static bool TryReadJourneyDate(bool allDates, string text, out DateTime? journeyDate)
    {
        journeyDate = null;
        if (allDates)
            return true;

        if (!DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime date))
            return false;

        journeyDate = date;
        return true;
    }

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
SELECT s.SeatMasterIdDet,
       CASE WHEN @JourneyDate IS NOT NULL AND b.BookingId IS NULL THEN
           ISNULL(s.SeatMasterIdDet.value(
               '(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/DateOfJourney/text())[1]',
               'nvarchar(100)'), N'')
       END AS StandaloneDate
FROM dbo.SeatMaster s
LEFT JOIN dbo.TrainBookingInfo b ON b.TrainId = @TrainId AND b.BookingId = s.BookingId
WHERE " + SeatTrainId + @" = @TrainId
  AND (@Status IS NULL OR UPPER(s.AvailableStatus) = @Status)
  AND (@JourneyDate IS NULL OR b.DateOfJourney = @JourneyDate OR b.BookingId IS NULL)
ORDER BY s.BookingId, s.SeatNumber";

        using (var command = new SqlCommand(sql, connection))
        {
            // Passenger reports include all seat statuses.
            command.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = (object)status ?? DBNull.Value;
            DataTable rows = LoadReport(command, trainId, journeyDate);
            if (journeyDate.HasValue)
            {
                foreach (DataRow row in rows.Select("StandaloneDate IS NOT NULL"))
                {
                    if (!MatchesStandaloneDate((string)row["StandaloneDate"], journeyDate.Value.Date))
                    {
                        rows.Rows.Remove(row);
                    }
                }
            }

            rows.Columns.Remove("StandaloneDate");
            return rows;
        }
    }

    private static bool MatchesStandaloneDate(string text, DateTime date)
    {
        // Preserve the local interpretation of ambiguous numeric dates. Named
        // months in older English records can be read across regional settings.
        text = text.Trim();
        if (text == StoreDate(date) || text == date.ToShortDateString() || text == date.ToLongDateString())
        {
            return true;
        }

        return DateTime.TryParseExact(text, LegacyDateFormats, CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces, out DateTime savedDate) && savedDate == date;
    }

    private static readonly string[] LegacyDateFormats =
    {
        "dddd, MMMM d, yyyy", "dddd, d MMMM yyyy", "dddd d MMMM yyyy", "d MMMM yyyy", "MMMM d, yyyy"
    };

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
