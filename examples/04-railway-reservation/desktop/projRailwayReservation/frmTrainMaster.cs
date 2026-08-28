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
using System.Xml.Serialization;
using static projRailwayReservation.Models.TrainMaster;

namespace projRailwayReservation
{
    public partial class frmTrainMaster : Form
    {
        Boolean RepopulateFlag;

        ConnectionPooling objConn = new ConnectionPooling();

        Boolean TrainComboPopulateFlag;

        Boolean PopulateStationComboFlag;

        public TrainMasterMain objTrain = new TrainMasterMain();

        public DataSet dsTrainIdgenerated;

        public DataSet dsPopulateGrid;

        public DataSet dsTrainMaster;

        public DataRow drTrainMaster;

        public int TrainIdGenerated;

        private int GlobalComboIndex;

        SqlConnection connSQL = new SqlConnection();
        public frmTrainMaster()
        {
            InitializeComponent();
        }

        private void cmdReserveTrain_Click(object sender, EventArgs e)
        {
            TrainMaster myObject = new TrainMaster();
            myObject.TrainID = 1;
            myObject.TrainNumber = "T100";
            myObject.TrainName = "Shatabdi";

            TrainMaster.StationMaster routeMaster = new TrainMaster.StationMaster();
            routeMaster.StationId = 1;
            routeMaster.StationNumber = "S100";
            routeMaster.StationName = "Chennai";
            routeMaster.StationLocation = "TamilNadu";

            myObject.objStation = new List<TrainMaster.StationMaster>();
            myObject.objStation.Add(routeMaster);

            TrainMaster.StationMaster.ScheduleMaster objSchedule1 = new TrainMaster.StationMaster.ScheduleMaster();

            //objSchedule1.ScheduleId = 1;
            // Year, Month, Day, Hour, Minute, Second
            DateTime dateArrivalTime = new DateTime(2026, 12, 25, 10, 30, 0);
            DateTime dateDepartureTime = new DateTime(2026, 12, 25, 10, 30, 0);

            //objSchedule1.ArrivalTime = dateArrivalTime;
            //objSchedule1.DepartureTime = dateDepartureTime;
            //objSchedule1.DaysOfOperation = "Mondady,Wednesday,Friday";

            myObject.objStation[0].objSchedule = new List<TrainMaster.StationMaster.ScheduleMaster>();
            myObject.objStation[0].objSchedule.Add(objSchedule1);

            TrainMaster.StationMaster.ScheduleMaster objSchedule2 = new TrainMaster.StationMaster.ScheduleMaster();

            //objSchedule2.ScheduleId = 2;
            //objSchedule2.ArrivalTime = dateArrivalTime;
            //objSchedule2.DepartureTime = dateDepartureTime;
            //objSchedule2.DaysOfOperation = "Mondady,Wednesday,Friday";

            //myObject.objStation[1].objSchedule = new List<TrainMaster.StationMaster.ScheduleMaster>();
            myObject.objStation[0].objSchedule.Add(objSchedule2);

            TrainMaster.StationMaster.ScheduleMaster.BookingMaster objBookingMaster = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster();

            objBookingMaster.BookingId = "B1";
            //objBookingMaster.BookingDate = Convert.ToDateTime("12-12-2026");
            objBookingMaster.BookingStatus = "Booked";

            myObject.objStation[0].objSchedule[0].objBooking = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster>();

            myObject.objStation[0].objSchedule[0].objBooking.Add(objBookingMaster);

            TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster objSeatMaster = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster();

            objSeatMaster.SeatNumber = "S1";
            objSeatMaster.TrainId = 1;
            objSeatMaster.SeatId = 1;
            objSeatMaster.AvailabilityStatus = "Available";
            objSeatMaster.ClassType = "First Class";

            myObject.objStation[0].objSchedule[0].objBooking[0].objSeat = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster>();

            myObject.objStation[0].objSchedule[0].objBooking[0].objSeat.Add(objSeatMaster);

            TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster objPassengerMaster = new TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster();
            objPassengerMaster.PassengerId = 1;
            objPassengerMaster.PassengerName = "Murugan";
            //objPassengerMaster.Age = 50;
            //objPassengerMaster.Address = "Chennai";


            myObject.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger = new List<TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster.PassengerMaster>();

            myObject.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger.Add(objPassengerMaster);


            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            var settings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
            };

            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializerOld = new XmlSerializer(myObject.GetType());
                serializerOld.Serialize(writer, myObject, emptyNamespaces);
                string xml = stream.ToString();

                string outputPath = CompanionPaths.GetOutputFile("RailwayReservation", "Sample.xml");
                System.IO.File.WriteAllText(outputPath, xml, System.Text.Encoding.UTF8);
            }

            // ... in your application logic
            string path = CompanionPaths.GetOutputFile("RailwayReservation", "Sample.xml");
            TrainMaster train = null;

            // Construct an instance of the XmlSerializer with the type of the object
            XmlSerializer serializer = new XmlSerializer(typeof(TrainMaster));

            // Use a StreamReader to read the XML data from the file
            using (StreamReader reader = new StreamReader(path))
            {
                // Call the Deserialize method and cast the result to the object type
                train = (TrainMaster)serializer.Deserialize(reader);
            }
        }

        private void PopulateTrainCombo()
        {

            string sql = "SELECT TrainId,TrainName FROM TrainMaster";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "TrainDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            TrainComboPopulateFlag = true;
            cmbTrainName.DataSource = dsPopulateGrid.Tables["TrainDetails"];
            cmbTrainName.DisplayMember = "TrainName";
            cmbTrainName.ValueMember = "TrainId";

            cmbTrainName.SelectedIndex = 0;

            if (dsTrainMaster.Tables.Count > 0)
            {
                dgvTrainMaster.AutoGenerateColumns = true;
                dgvTrainMaster.DataSource = dsTrainMaster;
                dgvTrainMaster.DataMember = dsTrainMaster.Tables["TrainMaster"].ToString();
                dgvTrainMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTrainMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
                dgvTrainMaster.Refresh();
            }
            else
            {
                dgvTrainMaster.Rows.Clear();
                dgvTrainMaster.Refresh();
            }
            TrainComboPopulateFlag = false;
        }

        private void RepopulateSavedValues()
        {
            GetTrain(true, Convert.ToInt32(cmbTrainName.SelectedValue));

            TrainComboPopulateFlag = true;
            PopulateTrainCombo();
            TrainComboPopulateFlag = false;

            PopulateStationComboFlag = true;
            PopulateStationCombo();
            PopulateStationComboFlag = false;

            AssignValuesToAllControls();
        }
        private void PopulateStationCombo()
        {

            string sql = "SELECT StationId,StationName FROM StationMaster";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbSourceStation.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbSourceStation.DisplayMember = "StationName";
            cmbSourceStation.ValueMember = "StationId";

            cmbSourceStation.SelectedIndex = 0;

            sql = "SELECT StationId,StationName FROM StationMaster where StationId NOT IN (" + cmbSourceStation.SelectedValue + ")";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter2 = new SqlDataAdapter(sql, connSQL);

            dadapter2.Fill(dsPopulateGrid, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbDestinationStation.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbDestinationStation.DisplayMember = "StationName";
            cmbDestinationStation.ValueMember = "StationId";

            cmbDestinationStation.SelectedIndex = 0;


        }
        private void frmTrainMaster_Load(object sender, EventArgs e)
        {
            dgvTrainMaster.AllowUserToAddRows = false;
            dgvTrainMaster.MultiSelect = false;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            PopulateStationComboFlag = true;

            PopulateStationCombo();

            PopulateStationComboFlag = false;

            drTrainMaster = GetTrain(true, Convert.ToInt32(cmbTrainName.SelectedValue));
            if (drTrainMaster != null)
            {
                TrainComboPopulateFlag = true;

                PopulateTrainCombo();

                TrainComboPopulateFlag = false;

                cmbTrainName.SelectedIndex = 0;

                cmbTrainInfo_SelectedIndexChanged(sender, e);

                txtTrainName.Text = drTrainMaster.Table.Rows[0]["TrainName"].ToString();
                txtTrainNumber.Text = drTrainMaster.Table.Rows[0]["TrainNumber"].ToString();
                
                cmdSaveNewRecord.Enabled = true;

                txtTrainName.Enabled = true;
                txtTrainName.Focus();
            }
            else
            {
                cmdAddNewRecord_Click(sender, e);
                
                cmdSaveNewRecord.Enabled = true;
            }
        }

        public DataRow GetTrain(bool GetAllRecord, int TrainId)
        {
            dsTrainMaster = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtFirst = new DataTable();
            DataTable dtLast = new DataTable();

            string sql;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            if (GetAllRecord == false)
            {
                sql = "select TrainId,TrainNumber,TrainName,SourceStation,DestinationStation from TrainMaster where TrainId = " + TrainId + " order by TrainId";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                {
                    cmd.Parameters.AddWithValue("TrainId", TrainId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                        if (dt.Rows.Count == 0)
                        {
                            pnlScroll.Enabled = false;
                            return null;
                        }
                        else
                        {
                            pnlScroll.Enabled = true;
                        }
                        DataColumn[] dc;
                        dc = new DataColumn[1];
                        dc[0] = dt.Rows[0].Table.Columns["TrainId"];
                        dt.PrimaryKey = dc;

                    }
                }
                return dt.Rows[0];
            }
            else
            {
                sql = "select TrainId,TrainNumber,TrainName,SourceStation,DestinationStation from TrainMaster order by TrainId";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                {
                    cmd.Parameters.AddWithValue("TrainId", TrainId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        //conn.Open();
                        System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                        adapter.Fill(dt);
                        adapterAll.Fill(dsTrainMaster, "TrainMaster");

                        if (dt.Rows.Count == 0)
                        {
                            pnlScroll.Enabled = false;
                            return null;
                        }
                        else
                        {
                            pnlScroll.Enabled = true;
                        }
                        DataColumn[] dc;
                        dc = new DataColumn[1];
                        dc[0] = dt.Rows[0].Table.Columns["TrainId"];
                        dt.PrimaryKey = dc;
                    }
                }
                return dt.Rows[0];
            }

        }

        private int FetchMaxTrainIdGenerated()
        {
            dsTrainIdgenerated = new DataSet();

            string sql = "Select Max(TrainId) as MaxId from TrainMaster";

            connSQL.Dispose();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (connSQL)
            {
                using (SqlCommand cmd = new SqlCommand(sql))
                {
                    cmd.Connection = connSQL;
                    //connSQL.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        //Create a new DataTable.
                        DataTable dtStudentIdGenerated = new DataTable("MaxId");

                        //Load DataReader into the DataTable.
                        dtStudentIdGenerated.Load(sdr);

                        if (dtStudentIdGenerated.Rows.Count > 0)
                        {
                            if (dtStudentIdGenerated.Rows[0][0].ToString() != "")
                            {
                                return Convert.ToInt32(dtStudentIdGenerated.Rows[0][0].ToString()) + 1;
                            }
                            else
                            {
                                return 1;
                            }
                        }
                    }
                    connSQL.Close();
                }
            }

            return 1;

        }

        private string GenerateXML()
        {
            TrainMaster trainMaster = new TrainMaster();
            trainMaster.TrainID = TrainIdGenerated;
            trainMaster.TrainNumber = txtTrainNumber.Text.ToString();
            trainMaster.SourceStation = cmbSourceStation.Text.ToString();
            trainMaster.DestinationStation = cmbDestinationStation.Text.ToString();

            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

            var settings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
            };

            string xml;
            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializerOld = new XmlSerializer(trainMaster.GetType());
                serializerOld.Serialize(writer, trainMaster, emptyNamespaces);
                xml = stream.ToString();
            }

            return xml;
        }

        private void SaveTrainDetails(bool IsNewRecord)
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";
            SqlTransaction transaction;

            TrainIdGenerated = FetchMaxTrainIdGenerated();

            string TrainIdXML = GenerateXML();

            if (IsNewRecord == true)
            {
                InsertSQL = "Insert into TrainMaster (TrainId,TrainName,TrainNumber,SourceStation,DestinationStation,TrainIdDet) values (";
                InsertSQL = InsertSQL + TrainIdGenerated + ",'" + txtTrainName.Text.ToString() + "','" + txtTrainNumber.Text.ToString() + "','" + cmbSourceStation.Text.ToString() + "','" + cmbDestinationStation.Text.ToString() + "','" + TrainIdXML + "')";
                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                //transaction = connSQL.BeginTransaction();

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                    //transaction.Commit();
                }

            }
            else if (IsNewRecord == false)
            {

                UpdateSQL = "Update TrainMaster set TrainName = '" + txtTrainName.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "TrainNumber = '" + txtTrainNumber.Text.ToString() + "',SourceStation = '" + cmbSourceStation.Text.ToString() + "',DestinationStation = '" + cmbDestinationStation.Text.ToString() + "',TrainIdDet = '" + TrainIdXML + "' where TrainId = " + cmbTrainName.SelectedValue;

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                //transaction = connSQL.BeginTransaction();

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(UpdateSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                    //transaction.Commit();

                }

            }

        }

        private bool ValidateTrainDetails()
        {
            if (txtTrainName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Train Name cannot be Empty.", "Train Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTrainName.Focus();
                    return false;
                }
            }
            else if (txtTrainNumber.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Train Number cannot be Empty.", "Station Number Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTrainNumber.Focus();
                    return false;
                }
            }

            return true;

        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateTrainDetails() == true)
            {
                if (cmdAddNewRecord.Enabled == true)
                {
                    SaveTrainDetails(false);
                }
                else
                {
                    SaveTrainDetails(true);
                }
                RepopulateFlag = true;
                TrainComboPopulateFlag = false;
                RepopulateFlag = false;
                //frmTrainMaster_Load(sender, e);
                RepopulateSavedValues();
                //AssignValuesToAllControls();
                cmbTrainInfo_SelectedIndexChanged(sender, e);                
                cmdAddNewRecord.Enabled = true;
                cmdCancelNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Train Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTrainName.Focus();
                }

                cmbTrainName.Visible = true;
            }
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmdAddNewRecord.Enabled = false;
            cmbTrainName.Visible = false;
            cmdCancelNewRecord.Enabled = true;

            cmdAddNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            ClearControls();
            txtTrainName.Select();
            txtTrainName.Focus();
        }

        private void ClearControls()
        {
            txtTrainName.Text = "";
            txtTrainNumber.Text = "";
        }

        private void AssignValuesToAllControls()
        {
            ClearControls();

            objTrain.TrainID = Convert.ToInt32(drTrainMaster["TrainId"].ToString());
            objTrain.TrainName = drTrainMaster["TrainName"].ToString();
            objTrain.TrainNumber = drTrainMaster["TrainNumber"].ToString();

            txtTrainName.Text = drTrainMaster.Table.Rows[0]["TrainName"].ToString();
            txtTrainNumber.Text = drTrainMaster.Table.Rows[0]["TrainNumber"].ToString();
            cmbSourceStation.Text = drTrainMaster.Table.Rows[0]["SourceStation"].ToString();
            cmbDestinationStation.Text = drTrainMaster.Table.Rows[0]["DestinationStation"].ToString();

            if (dsTrainMaster.Tables.Count > 0)
            {
                dgvTrainMaster.AutoGenerateColumns = true;
                dgvTrainMaster.DataSource = dsTrainMaster;
                dgvTrainMaster.DataMember = dsTrainMaster.Tables["TrainMaster"].ToString();
                dgvTrainMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTrainMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
                dgvTrainMaster.Refresh();
            }
            
        }
        private void cmbTrainInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TrainComboPopulateFlag == false && RepopulateFlag == false)
            {
                if (cmbTrainName.SelectedValue != null)
                {
                    drTrainMaster = GetTrain(false, Convert.ToInt32(cmbTrainName.SelectedValue.ToString()));
                    if (drTrainMaster != null)
                    {
                        AssignValuesToAllControls();

                        int rowIndex = objTrain.TrainID - 1; // Example: Third row

                        dgvTrainMaster.MultiSelect = false;

                        dgvTrainMaster.Rows[rowIndex].Selected = true;

                    }
                    if (cmbTrainName.Visible == true)
                    {
                        GlobalComboIndex = cmbTrainName.SelectedIndex;
                        if (GlobalComboIndex == 0)
                        {
                            cmdPrevRecord.Enabled = false;
                            cmdNextRecord.Enabled = true;
                        }
                        else if (GlobalComboIndex == cmbTrainName.Items.Count - 1)
                        {
                            cmdNextRecord.Enabled = false;
                            cmdPrevRecord.Enabled = true;
                        }
                        else
                        {
                            cmdPrevRecord.Enabled = true;
                            cmdNextRecord.Enabled = true;
                        }
                    }

                    dgvTrainMaster.Rows[cmbTrainName.SelectedIndex].Selected = true;

                    dgvTrainMaster.CurrentCell = dgvTrainMaster.Rows[cmbTrainName.SelectedIndex].Cells[0];
                }
            }
        }

        private void pnlScroll_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbTrainName.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbTrainName.Items.Count > 1 && cmbTrainName.SelectedIndex < cmbTrainName.Items.Count - 1)
            {
                cmbTrainName.SelectedIndex = cmbTrainName.SelectedIndex + 1;
                if (cmbTrainName.SelectedIndex == cmbTrainName.Items.Count - 1)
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
            if (cmbTrainName.Items.Count > 1 && cmbTrainName.SelectedIndex > 0)
            {
                cmbTrainName.SelectedIndex = cmbTrainName.SelectedIndex - 1;
                if (cmbTrainName.SelectedIndex == 0)
                {
                    cmdPrevRecord.Enabled = false;
                    cmdNextRecord.Enabled = true;

                }
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbTrainName.SelectedIndex = cmbTrainName.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
        }

        private void cmbSourceStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PopulateStationComboFlag == true)
            {
                return;
            }
            
            string sql = "SELECT StationId,StationName FROM StationMaster where StationId NOT IN (" + cmbSourceStation.SelectedValue + ")";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbDestinationStation.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbDestinationStation.DisplayMember = "StationName";
            cmbDestinationStation.ValueMember = "StationMaster.StationId";

            cmbDestinationStation.SelectedIndex = 0;
        }

        private void cmbDestinationStation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvTrainMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvTrainMaster.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvTrainMaster.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvTrainMaster.RowHeadersWidth < (int)(size.Width + 20)) dgvTrainMaster.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvTrainMaster.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private void dgvTrainMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (TrainComboPopulateFlag == true)
                {
                    return;
                }
                try
                {
                    GetTrain(true,Convert.ToInt32(cmbTrainName.SelectedValue));
                    cmbTrainName.SelectedValue = dsTrainMaster.Tables[0].Rows[e.RowIndex]["TrainId"].ToString();
                    cmbSourceStation.Text = dsTrainMaster.Tables[0].Rows[e.RowIndex]["SourceStation"].ToString();
                    cmbDestinationStation.Text = dsTrainMaster.Tables[0].Rows[e.RowIndex]["DestinationStation"].ToString();
                    txtTrainName.Text = dsTrainMaster.Tables[0].Rows[e.RowIndex]["TrainName"].ToString();
                    txtTrainNumber.Text = dsTrainMaster.Tables[0].Rows[e.RowIndex]["TrainNumber"].ToString();                    

                }
                catch (Exception ex)
                {
                    GC.Collect();

                }

            }
            catch (Exception ex)
            {
                GC.Collect();

            }
        }

        private void cmdNextRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdNextRecord.Enabled == false)
            {
                // Set the background color to red
                cmdNextRecord.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdNextRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdPrevRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdPrevRecord.Enabled == false)
            {
                // Set the background color to red
                cmdPrevRecord.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdPrevRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
