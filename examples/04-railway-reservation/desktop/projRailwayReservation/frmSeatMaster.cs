using projRailwayReservation.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
        public static int Age;

        public Boolean SeatComboPopulateFlag;
        public Boolean BookingComboPopulateFlag;

        public DataSet dsBookingId;
        public DataSet dsPopulateGrid;
        public Boolean PassengerComboPopulateFlag;

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();
        public frmSeatMaster()
        {
            InitializeComponent();
        }

        private void PopulateBookingCombo()
        {

            string sql = "SELECT BookingId FROM TrainBookingInfo UNION Select BookingId from SeatMaster";

            dsBookingId = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsBookingId, "BookingDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            BookingComboPopulateFlag = true;
            cmbBookingId.DataSource = dsBookingId.Tables["BookingDetails"];
            cmbBookingId.DisplayMember = "BookingId";
            cmbBookingId.ValueMember = "BookingId";
            BookingComboPopulateFlag = false;

            cmbBookingId.SelectedIndex = 0;

            //if (BookingId == null)
            //{
            //    cmbBookingId.Enabled = true;
            //}
            //else
            //{
            //    cmbBookingId.Enabled = false;
            //}

            cmbBookingId.Enabled = true;
        }

        private void PopulateSeatCombo()
        {
            string sql = "SELECT SeatId,SeatNumber,AvailableStatus,PerSeatBookingAmount,TotalBookedAmount FROM SeatMaster where BookingId = '" + cmbBookingId.Text.ToString() + "'";

            dsBookingId = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsBookingId, "SeatDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            //SeatComboPopulateFlag = true;
            //cmbSeatNumber.DataSource = dsBookingId.Tables["SeatDetails"];
            //cmbSeatNumber.DisplayMember = "SeatId";
            //cmbSeatNumber.ValueMember = "SeatNumber";
            //SeatComboPopulateFlag = false;

            //if (cmbSeatNumber.Items.Count > 0)
            //{
            //    cmbSeatNumber.SelectedIndex = 0;
            //}

            if (dsBookingId.Tables["SeatDetails"].Rows.Count > 0)
            {

                cmbSeatNumber.Text = dsBookingId.Tables["SeatDetails"].Rows[0]["SeatNumber"].ToString();

                cmbAvailableStatus.Text = dsBookingId.Tables["SeatDetails"].Rows[0]["AvailableStatus"].ToString();

                double value = Convert.ToDouble(dsBookingId.Tables["SeatDetails"].Rows[0]["PerSeatBookingAmount"]);

                txtPerSeatBookingAmount.Text = value.ToString("F2");

                double value2 = Convert.ToDouble(dsBookingId.Tables["SeatDetails"].Rows[0]["TotalBookedAmount"]);

                txtTotalBookedAmount.Text = value2.ToString("F2");

                cmbSeatNumber.Enabled = true;
            }

        }
        private void frmSeatMaster_Load(object sender, EventArgs e)
        {
            lblTrainName.Text = BookingId == null ? string.Empty : TrainInfo;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            if (BookingId == null)
            {
                lnkBookingId.Text = "";
                cmdSaveNewRecord.Enabled = false;
                cmdSaveSelected.Enabled = false;
            }
            else
            {
                lnkBookingId.Text = BookingId.ToString();
                cmdDeleteSeatBooked.Enabled = false;
            }

            cmbClassType.Items.Add("AC");
            cmbClassType.Items.Add("FIRST CLASS");
            cmbClassType.Items.Add("SECOND CLASS");
            cmbClassType.Items.Add("UNRESERVED");
            cmbClassType.SelectedIndex = 0;

            cmbAvailableStatus.Items.Add("AVAILABLE");
            cmbAvailableStatus.Items.Add("BOOKED");
            cmbAvailableStatus.Items.Add("CANCELLED");
            cmbAvailableStatus.SelectedIndex = 0;

            //if (BookingId == null)
            {
                List<KeyValuePair<string, string>> data = new List<KeyValuePair<string, string>>();
                data.Add(new KeyValuePair<string, string>("1", "S1"));
                data.Add(new KeyValuePair<string, string>("2", "S2"));
                data.Add(new KeyValuePair<string, string>("3", "S3"));
                data.Add(new KeyValuePair<string, string>("4", "S4"));
                data.Add(new KeyValuePair<string, string>("5", "S5"));
                data.Add(new KeyValuePair<string, string>("6", "S6"));
                data.Add(new KeyValuePair<string, string>("7", "S7"));
                data.Add(new KeyValuePair<string, string>("8", "S8"));
                data.Add(new KeyValuePair<string, string>("9", "S9"));
                data.Add(new KeyValuePair<string, string>("10", "S10"));
                data.Add(new KeyValuePair<string, string>("11", "S11"));
                data.Add(new KeyValuePair<string, string>("12", "S12"));
                data.Add(new KeyValuePair<string, string>("13", "S13"));
                data.Add(new KeyValuePair<string, string>("14", "S14"));
                data.Add(new KeyValuePair<string, string>("15", "S15"));
                data.Add(new KeyValuePair<string, string>("16", "S16"));
                data.Add(new KeyValuePair<string, string>("17", "S17"));
                data.Add(new KeyValuePair<string, string>("18", "S18"));
                data.Add(new KeyValuePair<string, string>("19", "S19"));
                data.Add(new KeyValuePair<string, string>("20", "S20"));

                SeatComboPopulateFlag = true;
                cmbSeatNumber.DataSource = data;
                cmbSeatNumber.DisplayMember = "Value";
                cmbSeatNumber.ValueMember = "Key";
                SeatComboPopulateFlag = false;

                cmbSeatNumber.SelectedIndex = 0;

                PopulateBookingCombo();

                PopulateSeatCombo();

                PopulatePassengerCombo();
            }
            //else
            //{

            //}
            //drBooking = GetBooking(true, 0, "All");

            //if (drStationMaster != null)
            //{
            //    StationComboPopulateFlag = true;

            //    PopulateStationCombo();

            //    StationComboPopulateFlag = false;

            //    cmbStationName.SelectedIndex = 0;

            //    cmbStationName_SelectedIndexChanged(sender, e);

            //    //txtStationName.Text = drStationMaster.Table.Rows[0]["StationName"].ToString();
            //    //txtStationNumber.Text = drStationMaster.Table.Rows[0]["StationNumber"].ToString();
            //    //txtStationLocation.Text = drStationMaster.Table.Rows[0]["StationLocation"].ToString();

            //    //cmdSaveNewRecord.Enabled = true;

            //    ////cmdSearchCustomer.Enabled = true;
            //    //txtStationName.Enabled = true;
            //    //txtStationName.Focus();
            //}
            //else
            //{
            //    //cmdAddNewRecord_Click(sender, e);
            //    //cmdSaveNewRecord.Enabled = true;
            //    //cmdSearchCustomer.Enabled = false;
            //}
        }

        private void PopulatePassengerCombo()
        {

            string sql = "SELECT PassengerId,PassengerName FROM PassengerMaster";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "PassengerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            PassengerComboPopulateFlag = true;
            cmbPassengerInfo.DataSource = dsPopulateGrid.Tables["PassengerDetails"];
            cmbPassengerInfo.DisplayMember = "PassengerName";
            cmbPassengerInfo.ValueMember = "PassengerId";
            PassengerComboPopulateFlag = false;

            cmbPassengerInfo.SelectedIndex = 0;
        }

        private void cmdAddPassenger_Click(object sender, EventArgs e)
        {
            frmTrainPassengerInfo frm = new frmTrainPassengerInfo();
            frm.ShowDialog();
            PopulatePassengerCombo();
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private Boolean ValidateSeatDetails()
        {
            if (txtPerSeatBookingAmount.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Per Seat Booking Amount cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbSeatNumber.Focus();
                    return false;
                }

            }

            string input = txtTotalBookedAmount.Text.ToString();

            // Use double.TryParse for general numeric checks (handles decimals)
            if (double.TryParse(input, out double result))
            {
                //Console.WriteLine($"Valid number: {result}");
            }
            else
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Total Booked Amount is invalid.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            if (cmbAvailableStatus.Text == "AVAILABLE")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Change the availability status to Cancelled or Booked before saving the Seat Details.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbSeatNumber.Focus();
                    return false;
                }

            }

            return true;
        }

        private string GenerateXML(int RowIndex)
        {
            TrainMaster objTrain = new TrainMaster();
            objTrain.TrainID = TrainId;
            objTrain.TrainName = TrainInfo;

            TrainMaster.StationMaster objTrainStation = new TrainMaster.StationMaster();
            objTrainStation.StationId = BoardingStationId;
            objTrainStation.StationName = BoardingStationName;

            TrainMaster.StationMaster.ScheduleMaster objTrainStationSchedule = new TrainMaster.StationMaster.ScheduleMaster();
            objTrainStationSchedule.StationId = BoardingStationId;
            objTrainStationSchedule.StationName = BoardingStationName;

            TrainMaster.StationMaster.ScheduleMaster.BookingMaster objTrainStationScheduleBooking = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster();

            objTrainStationScheduleBooking.BookingId = BookingId;

            objTrainStationScheduleBooking.BookingDate = BookingDate.ToLongDateString();

            objTrainStationScheduleBooking.DateOfJourney = DateOfJourney.ToLongDateString();

            objTrainStationScheduleBooking.TrainName = TrainInfo;

            objTrainStationScheduleBooking.TrainId = TrainId;

            objTrainStationScheduleBooking.BookingStatus = BookingStatus.ToString();

            objTrainStationScheduleBooking.BoardingStationName = BoardingStationName.ToString();

            objTrainStationScheduleBooking.DestinationStationName = DestinationStationName.ToString();

            //objTrainStationScheduleBooking.per

            objTrainStationScheduleBooking.TotalBookedAmount = Convert.ToDouble(txtTotalBookedAmount.Text.ToString());

            objTrain.objStation = new List<TrainMaster.StationMaster>();

            objTrain.objStation.Add(objTrainStation);

            objTrain.objStation[0].objSchedule = new List<TrainMaster.StationMaster.ScheduleMaster>();

            objTrain.objStation[0].objSchedule.Add(objTrainStationSchedule);

            objTrain.objStation[0].objSchedule[0].TrainId = TrainId;

            objTrain.objStation[0].objSchedule[0].TrainName = TrainInfo.ToString();

            objTrain.objStation[0].objSchedule[0].objBooking = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster>();

            objTrain.objStation[0].objSchedule[0].objBooking.Add(objTrainStationScheduleBooking);

            TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster objSeatMaster = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster();

            objSeatMaster.SeatNumber = cmbSeatNumber.Text.ToString();
            objSeatMaster.TrainId = TrainId;
            objSeatMaster.SeatId = Convert.ToInt32(cmbSeatNumber.SelectedValue);
            objSeatMaster.AvailabilityStatus = cmbAvailableStatus.Text.ToString();
            objSeatMaster.ClassType = cmbClassType.Text.ToString();
            objSeatMaster.PerSeatBookedAmount = Convert.ToDouble(txtPerSeatBookingAmount.Text.ToString());
            objSeatMaster.TotalBookedAmount = Convert.ToDouble(txtTotalBookedAmount.Text.ToString());

            objTrain.objStation[0].objSchedule[0].objBooking[0].objSeat = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster>();

            objTrain.objStation[0].objSchedule[0].objBooking[0].objSeat.Add(objSeatMaster);

            TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster objPassengerMaster = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster();
            objPassengerMaster.PassengerId = Convert.ToInt32(cmbPassengerInfo.SelectedValue);
            objPassengerMaster.PassengerName = cmbPassengerInfo.Text.ToString();

            string sql = "SELECT * FROM PassengerMaster where PassengerId = " + Convert.ToInt32(cmbPassengerInfo.SelectedValue) + "";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "PassengerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte
            objPassengerMaster.Age = Convert.ToInt32(dsPopulateGrid.Tables[0].Rows[0]["Age"]);
            objPassengerMaster.Address = dsPopulateGrid.Tables[0].Rows[0]["Address"].ToString();

            objTrain.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster>();

            objTrain.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger.Add(objPassengerMaster);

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
        private Boolean SaveSeatDetails()
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string DeleteSQL = "";
            SqlTransaction transaction;

            //StationIdGenerated = FetchMaxStationIdGenerated();

            string SeatIdXML = GenerateXML(1);

            //  SELECT[SeatId]
            //,[AvailableStatus]
            //,[PassengerId]
            //,[PassengerName]
            //,[SeatNumber]
            //,[ClasssType]
            //,[PerSeatBookingAmount]
            //,[BookingId]
            //,[SeatMasterIdDet]

            DeleteSQL = "Delete from SeatMaster where BookingId = '" + BookingId + "' and SeatId = '" + cmbSeatNumber.SelectedValue.ToString() + "'";

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            //transaction = connSQL.BeginTransaction();

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(DeleteSQL, connSQL))
            {
                cmd.ExecuteNonQuery();
                //transaction.Commit();
            }

            InsertSQL = "Insert into SeatMaster (TrainId,BookingId,SeatId,AvailableStatus,PassengerId,PassengerName,SeatNumber,ClassType,PerSeatBookingAmount,TotalBookedAmount,SeatMasterIdDet) values (";
            InsertSQL = InsertSQL + TrainId + ",'" + BookingId + "'," + cmbSeatNumber.SelectedValue.ToString() + ",'" + cmbAvailableStatus.Text.ToString() + "'," + Convert.ToInt32(cmbPassengerInfo.SelectedValue) + ",'" + cmbPassengerInfo.Text.ToString() + "','" + cmbSeatNumber.Text.ToString() + "','" + cmbClassType.Text.ToString() + "'," + Convert.ToDouble(txtPerSeatBookingAmount.Text.ToString()) + "," + Convert.ToDouble(txtPerSeatBookingAmount.Text.ToString()) + ",'" + SeatIdXML + "')";
            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }
            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL))
            {
                cmd.ExecuteNonQuery();
            }

            UpdateSQL = "Update TrainBookingInfo set TotalBookedAmount = " + Convert.ToDouble(txtTotalBookedAmount.Text.ToString()) + " where BookingId = '" + BookingId.ToString() + "'";
            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(UpdateSQL, connSQL))
            {
                cmd.ExecuteNonQuery();
            }

            return true;
        }

        private Boolean SaveExistingSeatDetails()
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string DeleteSQL = "";
            SqlTransaction transaction;

            //StationIdGenerated = FetchMaxStationIdGenerated();

            string SeatIdXML = GenerateXML(1);

            //  SELECT[SeatId]
            //,[AvailableStatus]
            //,[PassengerId]
            //,[PassengerName]
            //,[SeatNumber]
            //,[ClasssType]
            //,[PerSeatBookingAmount]
            //,[BookingId]
            //,[SeatMasterIdDet]

            DeleteSQL = "Delete from SeatMaster where BookingId = '" + cmbBookingId.Text.ToString() + "' and SeatId = '" + cmbSeatNumber.SelectedValue.ToString() + "'";

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            //transaction = connSQL.BeginTransaction();

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(DeleteSQL, connSQL))
            {
                cmd.ExecuteNonQuery();
                //transaction.Commit();
            }

            InsertSQL = "Insert into SeatMaster (TrainId,BookingId,SeatId,AvailableStatus,PassengerId,PassengerName,SeatNumber,ClassType,PerSeatBookingAmount,TotalBookedAmount,SeatMasterIdDet) values (";
            InsertSQL = InsertSQL + TrainId + ",'" + cmbBookingId.Text.ToString() + "'," + cmbSeatNumber.SelectedValue.ToString() + ",'" + cmbAvailableStatus.Text.ToString() + "'," + Convert.ToInt32(cmbPassengerInfo.SelectedValue) + ",'" + cmbPassengerInfo.Text.ToString() + "','" + cmbSeatNumber.Text.ToString() + "','" + cmbClassType.Text.ToString() + "'," + Convert.ToDouble(txtPerSeatBookingAmount.Text.ToString()) + "," + Convert.ToDouble(txtTotalBookedAmount.Text) + ",'" + SeatIdXML + "')";
            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL))
            {
                cmd.ExecuteNonQuery();
            }

            UpdateSQL = "Update TrainBookingInfo set TotalBookedAmount = " + Convert.ToDouble(txtTotalBookedAmount.Text.ToString()) + " where BookingId = '" + cmbBookingId.Text.ToString() + "'";
            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(UpdateSQL, connSQL))
            {
                cmd.ExecuteNonQuery();
            }

            return true;
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateSeatDetails() == true)
            {
                  SaveSeatDetails();

            //    RepopulateFlag = true;
            //    StationComboPopulateFlag = true;
            //    RepopulateSavedValues();
            //    AssignValuesToAllControls();
            //    RepopulateFlag = false;
            //    cmdAddNewRecord.Enabled = true;
            //    cmdCancelNewRecord.Enabled = false;
            //    cmdSaveNewRecord.Enabled = true;
            //    cmdFirstRecord.Enabled = true;
            //    cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Seat Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbSeatNumber.Focus();
                }

            }
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbBookingId.SelectedIndex = cmbBookingId.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbBookingId.SelectedIndex = 0;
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

        private void cmbAvailableStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            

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

        private void cmbSeatNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SeatComboPopulateFlag == true)
            {
                return;
            }

            string selectedValue = ((KeyValuePair<string, string>)cmbSeatNumber.SelectedItem).Value;

            String sql = "select AvailableStatus,PerSeatBookingAmount,TotalBookedAmount from SeatMaster where SeatNumber = '" + selectedValue.ToString() + "' and BookingId = '" + cmbBookingId.SelectedValue.ToString() + "'";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "PassengerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (dsPopulateGrid.Tables[0].Rows.Count > 0)
            {
                cmbAvailableStatus.Text = dsPopulateGrid.Tables[0].Rows[0]["AvailableStatus"].ToString();
            }
            else
            {
                cmbAvailableStatus.Text = "AVAILABLE";
            }

            if (dsPopulateGrid.Tables[0].Rows.Count > 0)
            {

                txtPerSeatBookingAmount.Text = dsPopulateGrid.Tables[0].Rows[0]["PerSeatBookingAmount"].ToString();
                //txtTotalBookedAmount.Text = dsPopulateGrid.Tables[0].Rows[0]["TotalBookedAmount"].ToString();

                sql = "select AvailableStatus,PerSeatBookingAmount from SeatMaster where BookingId = '" + cmbBookingId.SelectedValue.ToString() + "'";

                dsPopulateGrid = new DataSet();

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                SqlDataAdapter dadapter2 = new SqlDataAdapter(sql, connSQL);

                dadapter.Fill(dsPopulateGrid, "PassengerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                double TotalBookingAmount = 0.00;

                if (dsPopulateGrid.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsPopulateGrid.Tables[0].Rows.Count; i++)
                    {
                        TotalBookingAmount = TotalBookingAmount + Convert.ToDouble(dsPopulateGrid.Tables[0].Rows[0]["PerSeatBookingAmount"].ToString());
                    }
                }

                txtTotalBookedAmount.Text = TotalBookingAmount.ToString();
            }
            else
            {
                txtTotalBookedAmount.Text = "0.00";
                txtPerSeatBookingAmount.Text = "0.00";
            }
        }

        private void cmbBookingId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (BookingComboPopulateFlag == true)
            {
                return;
            }

            string selectedValue = ((KeyValuePair<string, string>)cmbSeatNumber.SelectedItem).Value;

            String sql = "select AvailableStatus,PerSeatBookingAmount,TotalBookedAmount from SeatMaster where SeatNumber = '" + selectedValue.ToString() + "' and BookingId = '" + cmbBookingId.SelectedValue.ToString() + "'";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "PassengerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (dsPopulateGrid.Tables[0].Rows.Count > 0)
            {
                cmbAvailableStatus.Text = dsPopulateGrid.Tables[0].Rows[0]["AvailableStatus"].ToString();
                txtPerSeatBookingAmount.Text = dsPopulateGrid.Tables[0].Rows[0]["PerSeatBookingAmount"].ToString();
                txtTotalBookedAmount.Text = dsPopulateGrid.Tables[0].Rows[0]["TotalBookedAmount"].ToString();
            }
            else
            {
                cmbAvailableStatus.Text = "AVAILABLE";
                txtPerSeatBookingAmount.Text = "0.00";
                txtTotalBookedAmount.Text = "0.00";
            }

        }

        private void cmbPassengerInfo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lnkBookingId_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }

        private void frmSeatMaster_FormClosed(object sender, FormClosedEventArgs e)
        {
            BookingId = null;
        }

        private void cmdSaveSelected_Click(object sender, EventArgs e)
        {
            if (ValidateSeatDetails() == true)
            {
                SaveExistingSeatDetails();

                string sql = "select AvailableStatus,PerSeatBookingAmount from SeatMaster where BookingId = '" + cmbBookingId.SelectedValue.ToString() + "'";

                dsPopulateGrid = new DataSet();

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

                dadapter.Fill(dsPopulateGrid, "BookingDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                double TotalBookingAmount = 0.00;

                if (dsPopulateGrid.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsPopulateGrid.Tables[0].Rows.Count; i++)
                    {
                        TotalBookingAmount = TotalBookingAmount + Convert.ToDouble(dsPopulateGrid.Tables[0].Rows[0]["PerSeatBookingAmount"].ToString());
                    }
                }

                txtTotalBookedAmount.Text = TotalBookingAmount.ToString();

                //    RepopulateFlag = true;
                //    StationComboPopulateFlag = true;
                //    RepopulateSavedValues();
                //    AssignValuesToAllControls();
                //    RepopulateFlag = false;
                //    cmdAddNewRecord.Enabled = true;
                //    cmdCancelNewRecord.Enabled = false;
                //    cmdSaveNewRecord.Enabled = true;
                //    cmdFirstRecord.Enabled = true;
                //    cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Seat Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbSeatNumber.Focus();
                }

            }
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

        private void cmdDeleteSeatBooked_Click(object sender, EventArgs e)
        {

            using (new BoldMessageBox(this))
            {
                if (MessageBox.Show("Are you sure to Delete the Selected Record ?", "Confirmation", MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    string DeleteSQL = "Delete from SeatMaster where BookingId = '" + cmbBookingId.Text.ToString() + "' and SeatId = '" + cmbSeatNumber.SelectedValue.ToString() + "'";

                    if (connSQL.State == ConnectionState.Closed)
                    {
                        connSQL = objConn.ConnectSQL();
                        connSQL.Open();
                    }

                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(DeleteSQL, connSQL))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string sql = "select AvailableStatus,PerSeatBookingAmount from SeatMaster where BookingId = '" + cmbBookingId.SelectedValue.ToString() + "'";

                    dsPopulateGrid = new DataSet();

                    if (connSQL.State == ConnectionState.Closed)
                    {
                        connSQL = objConn.ConnectSQL();
                        connSQL.Open();
                    }

                    SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

                    dadapter.Fill(dsPopulateGrid, "BookingDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                    double TotalBookingAmount = 0.00;

                    if (dsPopulateGrid.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsPopulateGrid.Tables[0].Rows.Count; i++)
                        {
                            TotalBookingAmount = TotalBookingAmount + Convert.ToDouble(dsPopulateGrid.Tables[0].Rows[0]["PerSeatBookingAmount"].ToString());
                        }
                    }

                    txtTotalBookedAmount.Text = TotalBookingAmount.ToString();

                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "The Seat Details are Deleted Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmbSeatNumber.Focus();
                    }

                    cmbBookingId_SelectedIndexChanged(sender, e);

                }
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
    }
}
