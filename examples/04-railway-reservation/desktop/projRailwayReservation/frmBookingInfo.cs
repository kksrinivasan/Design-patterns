using Org.BouncyCastle.Tls.Crypto;
using projRailwayReservation.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace projRailwayReservation
{
    public partial class frmBookingInfo : Form
    {
        public static string TrainInfo;
        public static int TrainId;
        public static string BookingId;
        public DataSet dsPopulateGrid;
        public DataSet dsPopulateCombo1;
        public DataSet dsPopulateCombo2;

        public string UserName;
        public int UserId;

        Boolean StationComboPopulateFlag;
        Boolean AddFlag;

        ConnectionPooling objConn = new ConnectionPooling();
        SqlConnection connSQL = new SqlConnection();
        public frmBookingInfo()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmdAddSeatInfo_Click(object sender, EventArgs e)
        {
            if (cmbBoardingStationName.Text.ToString() == cmbDestinationName.Text.ToString())
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this,"The Boarding Station and Destination Station Cannot be Same.","Validation",MessageBoxButtons.OK);
                }
                return;
            }
            frmSeatMaster.TrainId = TrainId;
            frmSeatMaster.TrainInfo = TrainInfo;
            frmSeatMaster.BoardingStationName = cmbBoardingStationName.Text.ToString();
            frmSeatMaster.BoardingStationId = Convert.ToInt32(cmbBoardingStationName.SelectedValue);
            frmSeatMaster.BookingDate = dtpBookingDate.Value;
            frmSeatMaster.DateOfJourney = dtpDateOfJourney.Value;
            frmSeatMaster.BookingStatus = cmbBookingStatus.Text.ToString();
            frmSeatMaster.DestinationStationName = cmbDestinationName.Text.ToString();
            //frmSeatMaster.Age = "";

            frmSeatMaster.BookingId = txtBookingId.Text;
  
            frmSeatMaster frm = new frmSeatMaster();

            frm.ShowDialog();

            
        }

        private void lnkTrainName_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PopulateStationCombo()
        {

            string sql = "SELECT StationId,StationName FROM StationMaster";

            dsPopulateCombo1 = new DataSet();

            dsPopulateCombo2 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateCombo1, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            dadapter.Fill(dsPopulateCombo2, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbBoardingStationName.DataSource = dsPopulateCombo1.Tables["StationDetails"];
            cmbBoardingStationName.DisplayMember = "StationName";
            cmbBoardingStationName.ValueMember = "StationId";

            cmbBoardingStationName.SelectedIndex = 0;

            cmbDestinationName.DataSource = dsPopulateCombo2.Tables["StationDetails"];
            cmbDestinationName.DisplayMember = "StationName";
            cmbDestinationName.ValueMember = "StationId";

            cmbDestinationName.SelectedIndex = 0;

            //if (dsStationMaster.Tables.Count > 0)
            //{
            //    dgvStationMaster.AutoGenerateColumns = true;
            //    dgvStationMaster.DataSource = dsStationMaster;
            //    dgvStationMaster.DataMember = dsStationMaster.Tables["StationMaster"].ToString();
            //    dgvStationMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //    dgvStationMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
            //    dgvStationMaster.Refresh();
            //}
            //else
            //{
            //    dgvStationMaster.Rows.Clear();
            //    dgvStationMaster.Refresh();
            //}
        }
        private void frmBookingInfo_Load(object sender, EventArgs e)
        {
            //drStationMaster = GetStation(true, 0, "All");

            //if (drStationMaster != null)
            {
                //txtTotalBookedAmount.Text = "0.00";

                lnkTrainName.Text = TrainInfo;

                txtBookingId.Text = BookingId.ToString();

                dtpBookingDate.CustomFormat = "dd-MM-yyyy";
                
                dtpDateOfJourney.CustomFormat = "dd-MM-yyyy";

                StationComboPopulateFlag = true;

                PopulateStationCombo();

                StationComboPopulateFlag = false;

                cmbBoardingStationName.SelectedIndex = 0;

                cmbDestinationName.SelectedIndex = 0;

                //cmbStationName_SelectedIndexChanged(sender, e);

                //txtStationName.Text = drStationMaster.Table.Rows[0]["StationName"].ToString();
                //txtStationNumber.Text = drStationMaster.Table.Rows[0]["StationNumber"].ToString();
                //txtStationLocation.Text = drStationMaster.Table.Rows[0]["StationLocation"].ToString();

                cmdSaveNewRecord.Enabled = true;

                cmbUserName.Items.Add("Administrator");
                cmbUserName.Items.Add("EndUser");

                cmbUserName.SelectedIndex = 0;

                cmbBookingStatus.Items.Add("FRESH");
                cmbBookingStatus.Items.Add("BOOKED");

                cmbBookingStatus.SelectedIndex = 0;

                //cmdSearchCustomer.Enabled = true;
                //txtStationName.Enabled = true;
                //txtStationName.Focus();
            }
        }

        private string GenerateXML(decimal total)
        {
            TrainMaster objTrain = new TrainMaster();
            objTrain.TrainID = TrainId;
            objTrain.TrainName = TrainInfo;

            TrainMaster.StationMaster objTrainStation = new TrainMaster.StationMaster();
            objTrainStation.StationId = Convert.ToInt32(cmbBoardingStationName.SelectedValue);
            objTrainStation.StationName = cmbBoardingStationName.Text;

            TrainMaster.StationMaster.ScheduleMaster objTrainStationSchedule = new TrainMaster.StationMaster.ScheduleMaster();
            objTrainStationSchedule.StationId = Convert.ToInt32(cmbBoardingStationName.SelectedValue);
            objTrainStationSchedule.StationName = cmbBoardingStationName.Text;

            TrainMaster.StationMaster.ScheduleMaster.BookingMaster objTrainStationScheduleBooking = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster();

            objTrainStationScheduleBooking.BookingId = BookingId.ToString();

            objTrainStationScheduleBooking.BookingDate = RailwayReports.StoreDate(dtpBookingDate.Value);

            objTrainStationScheduleBooking.DateOfJourney = RailwayReports.StoreDate(dtpDateOfJourney.Value);

            objTrainStationScheduleBooking.TrainName = TrainInfo;

            objTrainStationScheduleBooking.TrainId = TrainId;

            objTrainStationScheduleBooking.BookingStatus = cmbBookingStatus.Text.ToString();

            objTrainStationScheduleBooking.BoardingStationName = cmbBoardingStationName.Text.ToString();

            objTrainStationScheduleBooking.DestinationStationName = cmbDestinationName.Text.ToString();

            objTrainStationScheduleBooking.TotalBookedAmount = (double)total;

            objTrain.objStation = new List<TrainMaster.StationMaster>();

            objTrain.objStation.Add(objTrainStation);

            objTrain.objStation[0].objSchedule = new List<TrainMaster.StationMaster.ScheduleMaster>();

            objTrain.objStation[0].objSchedule.Add(objTrainStationSchedule);

            objTrain.objStation[0].objSchedule[0].TrainId = TrainId;

            objTrain.objStation[0].objSchedule[0].TrainName = TrainInfo.ToString();

            objTrain.objStation[0].objSchedule[0].objBooking = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster>();

            objTrain.objStation[0].objSchedule[0].objBooking.Add(objTrainStationScheduleBooking);

            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

            var settings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
            };

            string xml;
            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializerOld = new XmlSerializer(objTrain.GetType());
                serializerOld.Serialize(writer, objTrain, emptyNamespaces);
                xml = stream.ToString();
            }

            return xml;
        }

        public Boolean SaveBookingDetails()
        {
            if (cmbUserName.Text == "Administrator")
            {
                UserName = "Administrator";
                UserId = 1;
            }
            else if (cmbUserName.Text == "EndUser")
            {
                UserName = "EndUser";
                UserId = 2;
            }

            try
            {
                using (var connection = new ConnectionPooling().ConnectSQL())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        decimal total;
                        using (var fareCommand = new SqlCommand(@"
SELECT COALESCE(SUM(PerSeatBookingAmount), 0)
FROM dbo.SeatMaster s WHERE " + RailwayReports.SeatTrainId + " = @TrainId AND s.BookingId = @BookingId;", connection, transaction))
                        {
                            fareCommand.Parameters.Add("@TrainId", SqlDbType.Int).Value = TrainId;
                            fareCommand.Parameters.Add("@BookingId", SqlDbType.VarChar, 50).Value = BookingId;
                            total = Convert.ToDecimal(fareCommand.ExecuteScalar());
                        }

                        using (var command = new SqlCommand(@"
INSERT dbo.TrainBookingInfo (TrainId, BookingId, TrainName, BoardingStationName, DestinationStationName,
    UserId, UserName, BookingStatus, DateOfJourney, BookingDate, TotalBookedAmount, TrainIdBookingIdDetXML)
VALUES (@TrainId, @BookingId, @TrainName, @BoardingStation, @Destination, @UserId, @UserName,
    @BookingStatus, @JourneyDate, @BookingDate, @Total, @BookingXml);", connection, transaction))
                        {
                            command.Parameters.Add("@TrainId", SqlDbType.Int).Value = TrainId;
                            command.Parameters.Add("@BookingId", SqlDbType.VarChar, 50).Value = BookingId;
                            command.Parameters.Add("@TrainName", SqlDbType.VarChar, -1).Value = TrainInfo;
                            command.Parameters.Add("@BoardingStation", SqlDbType.VarChar, -1).Value = cmbBoardingStationName.Text;
                            command.Parameters.Add("@Destination", SqlDbType.VarChar, -1).Value = cmbDestinationName.Text;
                            command.Parameters.Add("@UserId", SqlDbType.Int).Value = UserId;
                            command.Parameters.Add("@UserName", SqlDbType.VarChar, -1).Value = UserName;
                            command.Parameters.Add("@BookingStatus", SqlDbType.VarChar, -1).Value = cmbBookingStatus.Text;
                            command.Parameters.Add("@JourneyDate", SqlDbType.Date).Value = dtpDateOfJourney.Value.Date;
                            command.Parameters.Add("@BookingDate", SqlDbType.Date).Value = dtpBookingDate.Value.Date;
                            command.Parameters.Add("@Total", SqlDbType.Money).Value = total;
                            command.Parameters.Add("@BookingXml", SqlDbType.Xml).Value = GenerateXML(total);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                return true;
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                MessageBox.Show(this, ex.Message, "Booking could not be saved", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (cmbBoardingStationName.Text == cmbDestinationName.Text)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Source and Destination Station cannot be same.","Validation",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    return;
                }
            }

            if (!SaveBookingDetails())
            {
                return;
            }

            MessageBox.Show(this, "Booking saved.", "Railway booking", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private void cmdSeatInfo_Click(object sender, EventArgs e)
        {
            frmSeatMaster frmSeat = new frmSeatMaster();
            frmSeat.ShowDialog();
        }

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbBoardingStationName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbDestinationName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            
        }

        private void cmdDeleteBooking_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Delete this booking and its seats?", "Railway booking", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool deleted = ConnectionPooling.DeleteBooking(TrainId, BookingId);
                MessageBox.Show(this, deleted ? "Booking and its seats deleted." : "This booking no longer exists.", "Railway booking");
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Booking could not be deleted", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
