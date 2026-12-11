using projRailwayReservation.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace projRailwayReservation
{
    public partial class frmSeatMaster : Form
    {
        public static string BookingId;

        public static int TrainId;
        public static string TrainInfo;
        public static string BoardingStationName;
        public static int BoardingStationId;
        public static DateTime BookingDate;
        public static DateTime DateOfJourney;
        public static string BookingStatus;
        public static string DestinationStationName;
        private const string SeatPrompt = "--SELECT--";
        private const string BookingFilter =
            "s.BookingId = @BookingId AND (" + RailwayReports.SeatTrainId + " = @TrainId OR (" +
            RailwayReports.SeatTrainId + " IS NULL AND @TrainId IS NULL))";

        private readonly ConnectionPooling connections = new ConnectionPooling();
        private SqlConnection connection;
        private DataTable seats = new DataTable();
        private bool bindingSeats;

        private DataRow SelectedBooking => (cmbBookingId.SelectedItem as DataRowView)?.Row;
        private string SelectedSeatNumber => cmbSeatNumber.SelectedIndex > 0 ? cmbSeatNumber.SelectedItem as string : null;
        private DataRow SelectedSeat => seats.Rows.Cast<DataRow>().FirstOrDefault(
            row => string.Equals((string)row["SeatNumber"], SelectedSeatNumber, StringComparison.OrdinalIgnoreCase));

        public frmSeatMaster()
        {
            InitializeComponent();
        }

        private SqlConnection GetOpenConnection()
        {
            connection = connection ?? connections.ConnectSQL();
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }

            return connection;
        }

        private SqlCommand CreateBookingCommand(string sql, DataRow booking, SqlTransaction transaction = null)
        {
            var command = new SqlCommand(sql, transaction?.Connection ?? GetOpenConnection(), transaction);
            command.Parameters.Add("@BookingId", SqlDbType.VarChar, 255).Value = booking["BookingId"];
            command.Parameters.Add("@TrainId", SqlDbType.Int).Value = booking["TrainId"];
            return command;
        }

        private DataTable LoadBookings()
        {
            const string sql = @"
SELECT b.BookingId, b.TrainId, b.TrainName, b.BoardingStationName, b.DestinationStationName,
       b.BookingStatus, b.BookingDate, b.DateOfJourney,
       COALESCE((SELECT MIN(StationId) FROM dbo.StationMaster WHERE StationName = b.BoardingStationName), 0) AS BoardingStationId,
       CAST(1 AS bit) AS CanSave
FROM dbo.TrainBookingInfo b
UNION ALL
SELECT DISTINCT s.BookingId, seat.TrainId, t.TrainName, CAST(NULL AS varchar(max)), CAST(NULL AS varchar(max)),
       CAST(NULL AS varchar(50)), CAST(NULL AS date), CAST(NULL AS date), 0, CAST(0 AS bit)
FROM dbo.SeatMaster s
CROSS APPLY (VALUES (" + RailwayReports.SeatTrainId + @")) seat(TrainId)
LEFT JOIN dbo.TrainMaster t ON t.TrainId = seat.TrainId
WHERE NOT EXISTS (SELECT 1 FROM dbo.TrainBookingInfo b WHERE b.BookingId = s.BookingId AND b.TrainId = seat.TrainId)
ORDER BY BookingId, TrainId";

            var bookings = new DataTable();
            using (var adapter = new SqlDataAdapter(sql, GetOpenConnection()))
            {
                adapter.Fill(bookings);
            }

            if (BookingId != null)
            {
                bookings = bookings.Clone();
                bookings.Rows.Add(BookingId, TrainId, TrainInfo, BoardingStationName, DestinationStationName,
                    BookingStatus, BookingDate, DateOfJourney, BoardingStationId, true);
            }

            bookings.Columns.Add("DisplayName");
            foreach (DataRow booking in bookings.Rows)
            {
                string train = booking["TrainName"].ToString();
                if (train.Length == 0 && booking["TrainId"] != DBNull.Value)
                {
                    train = "Train " + booking["TrainId"];
                }

                booking["DisplayName"] = train.Length == 0 ? booking["BookingId"] : booking["BookingId"] + " (" + train + ")";
            }

            return bookings;
        }

        private void frmSeatMaster_Load(object sender, EventArgs e)
        {
            lnkBookingId.Text = BookingId ?? string.Empty;
            cmbClassType.Items.AddRange(new[] { "AC", "FIRST CLASS", "SECOND CLASS", "UNRESERVED", "Standard" });
            cmbAvailableStatus.Items.AddRange(new[] { "AVAILABLE", "BOOKED", "CANCELLED" });
            PopulatePassengerCombo();

            bindingSeats = true;
            try
            {
                cmbBookingId.DisplayMember = "DisplayName";
                cmbBookingId.ValueMember = "BookingId";
                cmbBookingId.DataSource = LoadBookings();
                cmbBookingId.Enabled = BookingId == null;
                pnlScroll.Enabled = cmbBookingId.Enabled && cmbBookingId.Items.Count > 1;
            }
            finally
            {
                bindingSeats = false;
            }

            PopulateSeatCombo();
        }

        private void PopulatePassengerCombo()
        {
            var passengers = new DataTable();
            using (var adapter = new SqlDataAdapter(
                "SELECT PassengerId, PassengerName, Age, Address FROM dbo.PassengerMaster ORDER BY PassengerId", GetOpenConnection()))
            {
                adapter.Fill(passengers);
            }

            cmbPassengerInfo.DisplayMember = "PassengerName";
            cmbPassengerInfo.ValueMember = "PassengerId";
            cmbPassengerInfo.DataSource = passengers;
        }

        private void PopulateSeatCombo(string preferredSeat = null)
        {
            DataRow booking = SelectedBooking;
            lblTrainName.Text = booking?["TrainName"].ToString() ?? string.Empty;
            seats = new DataTable();
            if (booking != null)
            {
                const string sql = "SELECT SeatNumber, AvailableStatus, PassengerId, ClassType, PerSeatBookingAmount FROM dbo.SeatMaster s WHERE ";
                using (var command = CreateBookingCommand(sql + BookingFilter + " ORDER BY SeatNumber", booking))
                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(seats);
                }
            }

            var seatNumbers = new[] { SeatPrompt }
                .Concat(seats.Rows.Cast<DataRow>().Select(row => (string)row["SeatNumber"]))
                .Concat(Enumerable.Range(1, 20).Select(number => "S" + number))
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            bindingSeats = true;
            try
            {
                cmbSeatNumber.DataSource = seatNumbers;
                cmbSeatNumber.SelectedIndex = 0;
                if (preferredSeat != null && seatNumbers.Contains(preferredSeat, StringComparer.OrdinalIgnoreCase))
                {
                    cmbSeatNumber.SelectedItem = seatNumbers.First(number => string.Equals(number, preferredSeat, StringComparison.OrdinalIgnoreCase));
                }
            }
            finally
            {
                bindingSeats = false;
            }

            ShowSelectedSeat();
        }

        private static void SelectOption(ComboBox selector, string value)
        {
            string item = selector.Items.Cast<string>().FirstOrDefault(
                option => string.Equals(option, value, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                selector.Items.Add(value);
            }

            selector.SelectedItem = item ?? value;
        }

        private void ShowSelectedSeat()
        {
            DataRow seat = SelectedSeat;
            SelectOption(cmbAvailableStatus, seat?["AvailableStatus"].ToString() ?? "AVAILABLE");
            SelectOption(cmbClassType, seat?["ClassType"].ToString() ?? "AC");
            if (seat != null)
            {
                cmbPassengerInfo.SelectedValue = seat["PassengerId"];
            }

            txtPerSeatBookingAmount.Text = (seat == null ? 0m : (decimal)seat["PerSeatBookingAmount"]).ToString("F2");
            txtTotalBookedAmount.Text = seats.Rows.Cast<DataRow>().Sum(row => (decimal)row["PerSeatBookingAmount"]).ToString("F2");

            DataRow booking = SelectedBooking;
            bool canSave = booking != null && (bool)booking["CanSave"] && SelectedSeatNumber != null;
            cmdSaveNewRecord.Enabled = canSave && BookingId != null;
            cmdSaveSelected.Enabled = canSave;
            cmdDeleteSeatBooked.Enabled = seat != null && BookingId == null;
        }

        private string GenerateSeatXml(DataRow booking, DataRow passenger, decimal amount, decimal total)
        {
            int trainId = (int)booking["TrainId"];
            int stationId = (int)booking["BoardingStationId"];
            string trainName = booking["TrainName"].ToString();
            string stationName = booking["BoardingStationName"].ToString();

            var seat = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster
            {
                TrainId = trainId,
                SeatNumber = SelectedSeatNumber,
                AvailabilityStatus = cmbAvailableStatus.Text,
                ClassType = cmbClassType.Text,
                PerSeatBookedAmount = (double)amount,
                TotalBookedAmount = (double)total,
                objPassenger = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster>
                {
                    new TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster
                    {
                        PassengerId = (int)passenger["PassengerId"],
                        PassengerName = passenger["PassengerName"].ToString(),
                        Age = passenger["Age"] == DBNull.Value ? 0 : Convert.ToInt32(passenger["Age"]),
                        Address = passenger["Address"].ToString()
                    }
                }
            };

            var bookingXml = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster
            {
                TrainId = trainId,
                TrainName = trainName,
                BookingId = booking["BookingId"].ToString(),
                BoardingStationName = stationName,
                DestinationStationName = booking["DestinationStationName"].ToString(),
                BookingStatus = booking["BookingStatus"].ToString(),
                BookingDate = RailwayReports.StoreDate((DateTime)booking["BookingDate"]),
                DateOfJourney = RailwayReports.StoreDate((DateTime)booking["DateOfJourney"]),
                TotalBookedAmount = (double)total,
                objSeat = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster> { seat }
            };
            var schedule = new TrainMaster.StationMaster.ScheduleMaster
            {
                TrainId = trainId,
                TrainName = trainName,
                StationId = stationId,
                StationName = stationName,
                objBooking = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster> { bookingXml }
            };
            var station = new TrainMaster.StationMaster
            {
                StationId = stationId,
                StationName = stationName,
                objSchedule = new List<TrainMaster.StationMaster.ScheduleMaster> { schedule }
            };
            var train = new TrainMaster
            {
                TrainID = trainId,
                TrainName = trainName,
                objStation = new List<TrainMaster.StationMaster> { station }
            };

            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            var settings = new XmlWriterSettings { OmitXmlDeclaration = true };
            using (var stream = new StringWriter())
            {
                using (var writer = XmlWriter.Create(stream, settings))
                {
                    new XmlSerializer(typeof(TrainMaster)).Serialize(writer, train, emptyNamespaces);
                }

                return stream.ToString();
            }
        }

        private decimal GetOtherSeatTotal(DataRow booking, SqlTransaction transaction)
        {
            string sql = "SELECT COALESCE(SUM(PerSeatBookingAmount), 0) FROM dbo.SeatMaster s WHERE "
                + BookingFilter + " AND SeatNumber <> @SeatNumber";
            using (var command = CreateBookingCommand(sql, booking, transaction))
            {
                command.Parameters.Add("@SeatNumber", SqlDbType.VarChar, 50).Value = SelectedSeatNumber;
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        private void UpdateBookingTotal(DataRow booking, decimal total, SqlTransaction transaction)
        {
            string sql = "UPDATE s SET TotalBookedAmount = @Total FROM dbo.SeatMaster s WHERE " + BookingFilter
                + "; UPDATE dbo.TrainBookingInfo SET TotalBookedAmount = @Total WHERE BookingId = @BookingId AND TrainId = @TrainId";
            using (var command = CreateBookingCommand(sql, booking, transaction))
            {
                command.Parameters.Add("@Total", SqlDbType.Money).Value = total;
                command.ExecuteNonQuery();
            }
        }

        private void SaveSeat()
        {
            DataRow booking = SelectedBooking;
            var passenger = (cmbPassengerInfo.SelectedItem as DataRowView)?.Row;
            if (booking == null || !(bool)booking["CanSave"] || passenger == null || SelectedSeatNumber == null)
            {
                throw new InvalidOperationException("Choose a saved or in-progress booking, a seat and a passenger.");
            }

            if (!decimal.TryParse(txtPerSeatBookingAmount.Text, out decimal amount) || amount < 0)
            {
                throw new InvalidOperationException("Enter a valid per-seat amount.");
            }

            if (cmbAvailableStatus.Text == "AVAILABLE")
            {
                throw new InvalidOperationException("Choose Booked or Cancelled before saving the seat.");
            }

            decimal total;
            using (var transaction = GetOpenConnection().BeginTransaction(IsolationLevel.Serializable))
            {
                total = GetOtherSeatTotal(booking, transaction) + amount;
                string xml = GenerateSeatXml(booking, passenger, amount, total);
                string sql = @"UPDATE s
SET AvailableStatus = @Status, PassengerId = @PassengerId, PassengerName = @PassengerName,
    ClassType = @ClassType, PerSeatBookingAmount = @Fare, TotalBookedAmount = @Total, SeatMasterIdDet = @SeatXml
FROM dbo.SeatMaster s WHERE SeatNumber = @SeatNumber AND " + BookingFilter + @";
IF @@ROWCOUNT = 0
    INSERT dbo.SeatMaster (SeatNumber, BookingId, TrainId, AvailableStatus, PassengerId, PassengerName,
                           ClassType, PerSeatBookingAmount, TotalBookedAmount, SeatMasterIdDet)
    VALUES (@SeatNumber, @BookingId, @TrainId, @Status, @PassengerId, @PassengerName, @ClassType, @Fare, @Total, @SeatXml);";
                using (var command = CreateBookingCommand(sql, booking, transaction))
                {
                    command.Parameters.Add("@SeatNumber", SqlDbType.VarChar, 50).Value = SelectedSeatNumber;
                    command.Parameters.Add("@Status", SqlDbType.VarChar, -1).Value = cmbAvailableStatus.Text;
                    command.Parameters.Add("@PassengerId", SqlDbType.Int).Value = passenger["PassengerId"];
                    command.Parameters.Add("@PassengerName", SqlDbType.VarChar, -1).Value = passenger["PassengerName"];
                    command.Parameters.Add("@ClassType", SqlDbType.VarChar, 50).Value = cmbClassType.Text;
                    command.Parameters.Add("@Fare", SqlDbType.Money).Value = amount;
                    command.Parameters.Add("@Total", SqlDbType.Money).Value = total;
                    command.Parameters.Add("@SeatXml", SqlDbType.Xml).Value = xml;
                    command.ExecuteNonQuery();
                }

                UpdateBookingTotal(booking, total, transaction);
                transaction.Commit();
            }

        }

        private void DeleteSeat()
        {
            DataRow booking = SelectedBooking;
            if (booking == null || SelectedSeat == null)
            {
                throw new InvalidOperationException("Choose a saved seat to delete.");
            }

            using (var transaction = GetOpenConnection().BeginTransaction(IsolationLevel.Serializable))
            {
                decimal total = GetOtherSeatTotal(booking, transaction);
                using (var command = CreateBookingCommand(
                    "DELETE s FROM dbo.SeatMaster s WHERE SeatNumber = @SeatNumber AND " + BookingFilter + "; SELECT @@ROWCOUNT",
                    booking, transaction))
                {
                    command.Parameters.Add("@SeatNumber", SqlDbType.VarChar, 50).Value = SelectedSeatNumber;
                    if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                    {
                        throw new InvalidOperationException("The selected seat no longer exists.");
                    }
                }

                UpdateBookingTotal(booking, total, transaction);
                transaction.Commit();
            }

        }

        private void RefreshAfterChange(string success)
        {
            try
            {
                PopulateSeatCombo(SelectedSeatNumber);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, success + " Reopen Seat Details to refresh the display. " + ex.Message,
                    "Seat Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(this, success, "Seat Details");
        }

        private void SaveSelectedSeat()
        {
            try
            {
                SaveSeat();
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException || ex is OverflowException)
            {
                MessageBox.Show(this, ex.Message, "Seat could not be saved", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshAfterChange("Seat details saved.");
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            SaveSelectedSeat();
        }

        private void cmdSaveSelected_Click(object sender, EventArgs e)
        {
            SaveSelectedSeat();
        }

        private void cmdDeleteSeatBooked_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Delete the selected seat?", "Seat Details",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DeleteSeat();
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                MessageBox.Show(this, ex.Message, "Seat could not be deleted", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshAfterChange("The selected seat was deleted.");
        }

        private void cmbSeatNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!bindingSeats)
            {
                ShowSelectedSeat();
            }
        }

        private void cmbBookingId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!bindingSeats)
            {
                PopulateSeatCombo();
            }
        }

        private void frmSeatMaster_FormClosed(object sender, FormClosedEventArgs e)
        {
            BookingId = null;
            connection?.Dispose();
        }

        private void cmdSaveNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdSaveNewRecord.Enabled == false)
            {
                // Set the background color to red
                cmdSaveNewRecord.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdSaveNewRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbBookingId.SelectedIndex = cmbBookingId.Items.Count == 0 ? -1 : 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbBookingId.Items.Count > 1 && cmbBookingId.SelectedIndex < cmbBookingId.Items.Count - 1)
            {
                cmbBookingId.SelectedIndex = cmbBookingId.SelectedIndex + 1;
                if (cmbBookingId.SelectedIndex == cmbBookingId.Items.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                    cmdPrevRecord.Enabled = true;

                }

            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbBookingId.SelectedIndex = cmbBookingId.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {
            if (cmbBookingId.Items.Count > 1 && cmbBookingId.SelectedIndex > 0)
            {
                cmbBookingId.SelectedIndex = cmbBookingId.SelectedIndex - 1;
                if (cmbBookingId.SelectedIndex == 0)
                {
                    cmdPrevRecord.Enabled = false;
                    cmdNextRecord.Enabled = true;

                }
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
        }

        private void cmdAddPassenger_Click(object sender, EventArgs e)
        {
            frmTrainPassengerInfo frm = new frmTrainPassengerInfo();
            frm.ShowDialog();
            PopulatePassengerCombo();
            ShowSelectedSeat();
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbPassengerInfo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbAvailableStatus_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void cmdSaveSelected_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdSaveSelected.Enabled == false)
            {
                // Set the background color to red
                cmdSaveSelected.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdSaveSelected.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdDeleteSeatBooked_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdDeleteSeatBooked.Enabled == false)
            {
                // Set the background color to red
                cmdDeleteSeatBooked.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdDeleteSeatBooked.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void lnkBookingId_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }
    }
}
