using projRailwayReservation.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace projRailwayReservation
{
    public partial class frmTrainStationSheduleInfo : Form
    {
        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();

        bool StationComboPopulateFlag;

        bool TrainScheduleComboPopulateFlag;

        bool AddFlag;

        DataRow drStationMaster;

        DataSet dsStationMaster = new DataSet();

        DataSet dsPopulateGrid = new DataSet();
        public frmTrainStationSheduleInfo()
        {
            InitializeComponent();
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

            TrainScheduleComboPopulateFlag = true;
            cmbTrainName.DataSource = dsPopulateGrid.Tables["TrainDetails"];
            cmbTrainName.DisplayMember = "TrainName";
            cmbTrainName.ValueMember = "TrainId";
            TrainScheduleComboPopulateFlag = false;

            cmbTrainName.SelectedIndex = 0;

        }

        private void frmTrainStationSheduleInfo_Load(object sender, EventArgs e)
        {
            cmbDayOfArrival.Items.Add("Monday");
            cmbDayOfArrival.Items.Add("Tuesday");
            cmbDayOfArrival.Items.Add("Wednesday");
            cmbDayOfArrival.Items.Add("Thursday");
            cmbDayOfArrival.Items.Add("Friday");
            cmbDayOfArrival.Items.Add("Saturday");
            cmbDayOfArrival.Items.Add("Sunday");

            cmbDayOfArrival.SelectedIndex = 0;

            cmbDayOfDeparture.Items.Add("Monday");
            cmbDayOfDeparture.Items.Add("Tuesday");
            cmbDayOfDeparture.Items.Add("Wednesday");
            cmbDayOfDeparture.Items.Add("Thursday");
            cmbDayOfDeparture.Items.Add("Friday");
            cmbDayOfDeparture.Items.Add("Saturday");
            cmbDayOfDeparture.Items.Add("Sunday");

            cmbDayOfDeparture.SelectedIndex = 0;

            // Set the format to display time based on system regional settings
            dtpArrivalTime.Format = DateTimePickerFormat.Time;

            // Enable the up-down spin buttons instead of the calendar dropdown
            dtpArrivalTime.ShowUpDown = true;

            dtpDepartureTime.Format = DateTimePickerFormat.Time;

            dtpDepartureTime.ShowUpDown = true;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            drStationMaster = GetStation(true, 0, "All");

            if (drStationMaster != null)
            {
                StationComboPopulateFlag = true;

                PopulateTrainCombo();
                
                PopulateStationCombo();

                StationComboPopulateFlag = false;

                //cmbStationName.SelectedIndex = 0;

                //cmbStationName_SelectedIndexChanged(sender, e);

                PopulateGrid();

            }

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

            TrainScheduleComboPopulateFlag = true;
            cmbStationName.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbStationName.DisplayMember = "StationName";
            cmbStationName.ValueMember = "StationId";
            TrainScheduleComboPopulateFlag = false;

            cmbStationName.SelectedIndex = 0;

        }
        public DataRow GetStation(bool GetAllRecord, int StationId, string RecordIndex)
        {
            dsStationMaster = new DataSet();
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
                sql = "select StationId,StationNumber,StationName,StationLocation from StationMaster where StationId = " + StationId + " order by StationId";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                {
                    cmd.Parameters.AddWithValue("StationId", StationId);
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
                        dc[0] = dt.Rows[0].Table.Columns["StationId"];
                        dt.PrimaryKey = dc;

                    }
                }
                return dt.Rows[0];
            }
            else
            {
                sql = "select StationId,StationNumber,StationName,StationLocation from StationMaster order by StationId";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                {
                    cmd.Parameters.AddWithValue("StationId", StationId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        //conn.Open();
                        System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                        adapter.Fill(dt);
                        adapterAll.Fill(dsStationMaster, "StationMaster");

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
                        dc[0] = dt.Rows[0].Table.Columns["StationId"];
                        dt.PrimaryKey = dc;
                    }
                }
                return dt.Rows[0];
            }

        }
        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmdAddNewRecord.Enabled = false;
            cmdCancelNewRecord.Enabled = true;

            AddFlag = true;

            cmdAddNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            cmbStationName.Focus();
        }

        private string GenerateXML(int RowIndex)
        {
            TrainMaster objTrain = new TrainMaster();
            objTrain.TrainID = Convert.ToInt32(cmbTrainName.SelectedValue);
            objTrain.TrainName = cmbTrainName.Text;

            TrainMaster.StationMaster objTrainStation = new TrainMaster.StationMaster();
            objTrainStation.StationId = Convert.ToInt32(cmbStationName.SelectedValue);
            objTrainStation.StationName = cmbStationName.Text;

            objTrain.objStation = new List<TrainMaster.StationMaster>();

            objTrain.objStation.Add(objTrainStation);

            TrainMaster.StationMaster.ScheduleMaster objTrainStationSchedule = new TrainMaster.StationMaster.ScheduleMaster();

            objTrainStationSchedule.TrainId = Convert.ToInt32(cmbTrainName.SelectedValue);
            objTrainStationSchedule.StationId = Convert.ToInt32(cmbStationName.SelectedValue);
            objTrainStationSchedule.TrainName = cmbTrainName.Text.ToString();
            objTrainStationSchedule.StationName = cmbStationName.Text.ToString();
            objTrainStationSchedule.DayOfArrival = cmbDayOfArrival.Text.ToString();
            objTrainStationSchedule.DayOfDeparture = cmbDayOfDeparture.Text.ToString();
            objTrainStationSchedule.ArrivalTime = dtpArrivalTime.Value.ToShortTimeString();
            objTrainStationSchedule.DepartureTime = dtpDepartureTime.Value.ToShortTimeString();

            objTrain.objStation[0].objSchedule = new List<TrainMaster.StationMaster.ScheduleMaster>();

            objTrain.objStation[0].objSchedule.Add(objTrainStationSchedule);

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
        private bool SaveTrainStationScheduleDetails()
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";

            //  INSERT INTO[dbo].[TrainScheduleMaster]
            //  ([TrainName]
            //, [StationName]
            //, [DayOfArrival]
            //, [DayOfDeparture]
            //, [ArrivalTime]
            //, [DepartureTime])

            string TrainScheduleIdXML = GenerateXML(1);

            try
            {

                InsertSQL = "Insert into TrainScheduleMaster (TrainId,StationId,TrainName,StationName,DayOfArrival,DayOfDeparture,ArrivalTime,DepartureTime,TrainScheduleIdDet) values (";
                InsertSQL = InsertSQL + cmbTrainName.SelectedValue + "," + cmbStationName.SelectedValue + ",'" + cmbTrainName.Text.ToString() + "','" + cmbStationName.Text.ToString() + "','" + cmbDayOfArrival.Text.ToString() + "','" + cmbDayOfDeparture.Text.ToString() + "','" + dtpArrivalTime.Text.ToString() + "','" + dtpDepartureTime.Text.ToString() + "','" + TrainScheduleIdXML + "')";
                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch(Exception ex) 
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(ex.Message.ToString());
                    return false;
                }
            }

            return true;
        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (AddFlag == false)
            {
                return;
            }

            if (SaveTrainStationScheduleDetails() == true)
            {
                //RepopulateFlag = true;
                //StationComboPopulateFlag = true;
                //RepopulateSavedValues();
                //AssignValuesToAllControls();
                //RepopulateFlag = false;
                PopulateGrid();
                cmdAddNewRecord.Enabled = true;
                cmdCancelNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Train Schedule Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbStationName.Focus();
                }

                cmbStationName.Visible = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //dtpArrivalTime.Text = DateTime.Now.ToString("hh:mm:ss");

            //dtpDepartureTime.Text = DateTime.Now.ToString("hh:mm:ss");
        }

        private void dgvStationMaster_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbStationName_SelectedIndexChanged(object sender, EventArgs e)
        {
            TrainScheduleComboPopulateFlag = true;
            PopulateGrid();
            TrainScheduleComboPopulateFlag = false;
        }

        private void PopulateGrid()
        {
            string sql = "SELECT * FROM TrainScheduleMaster where TrainName = '" + cmbTrainName.Text + "'";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "TrainDetails");

            //dgvTrainStation.CurrentCell = dgvTrainStation.Rows[i].Cells[0];

            //dgvTrainSchedule.Columns[0].Frozen = true;

            //dgvTrainSchedule.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

            dgvTrainSchedule.Columns.Clear();

            dgvTrainSchedule.Columns.Add("TrainId", "TrainId");
            dgvTrainSchedule.Columns.Add("StationId", "StationId");
            dgvTrainSchedule.Columns.Add("TrainName", "TrainName");
            dgvTrainSchedule.Columns.Add("StationName", "StationName");
            dgvTrainSchedule.Columns.Add("DayOfArrival", "DayOfArrival");
            dgvTrainSchedule.Columns.Add("DayOfDeparture", "DayOfDeparture");
            dgvTrainSchedule.Columns.Add("ArrivalTime", "ArrivalTime");
            dgvTrainSchedule.Columns.Add("DepartureTime", "DepartureTime");

            dgvTrainSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dgvTrainSchedule.Rows.Clear();

            for (int i = 0; i < dsPopulateGrid.Tables[0].Rows.Count; i++)
            {
                dgvTrainSchedule.Rows.Add();

                //  SELECT[TrainName]
                //,[StationName]
                //,[DayOfArrival]
                //,[DayOfDeparture]
                //,[ArrivalTime]
                //,[DepartureTime]
                //,[TrainScheduleIdDet]

                dgvTrainSchedule.Rows[i].Cells[0].Value = dsPopulateGrid.Tables[0].Rows[i]["TrainId"].ToString();
                dgvTrainSchedule.Rows[i].Cells[1].Value = dsPopulateGrid.Tables[0].Rows[i]["StationId"].ToString();
                dgvTrainSchedule.Rows[i].Cells[2].Value = dsPopulateGrid.Tables[0].Rows[i]["TrainName"].ToString();
                dgvTrainSchedule.Rows[i].Cells[3].Value = dsPopulateGrid.Tables[0].Rows[i]["StationName"].ToString();
                dgvTrainSchedule.Rows[i].Cells[4].Value = dsPopulateGrid.Tables[0].Rows[i]["DayOfArrival"].ToString();
                dgvTrainSchedule.Rows[i].Cells[5].Value = dsPopulateGrid.Tables[0].Rows[i]["DayOfDeparture"].ToString();
                dgvTrainSchedule.Rows[i].Cells[6].Value = dsPopulateGrid.Tables[0].Rows[i]["ArrivalTime"].ToString();
                dgvTrainSchedule.Rows[i].Cells[7].Value = dsPopulateGrid.Tables[0].Rows[i]["DepartureTime"].ToString();
            }


        }
        private void cmbTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (TrainScheduleComboPopulateFlag == true || AddFlag == true)
            //{
            //return;
            //}

            //PopulateGrid();

            cmbStationName_SelectedIndexChanged(sender, e);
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

        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {
            try
            {
                string DeleteSQL;

                DeleteSQL = "Delete from TrainScheduleMaster where TrainId = " + cmbTrainName.SelectedValue + " and StationId = " + cmbStationName.SelectedValue + "";

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(DeleteSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "The Train Schedule Details are Deleted Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmbStationName.Focus();
                    }
                    PopulateGrid();
                }
            }
            catch (Exception ex)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        

        private void dgvTrainSchedule_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvTrainSchedule_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (TrainScheduleComboPopulateFlag == true)
            {
                return;
            }
            try
            {
                cmbTrainName.SelectedValue = dsPopulateGrid.Tables[0].Rows[e.RowIndex]["TrainId"].ToString();
                cmbStationName.SelectedValue = dsPopulateGrid.Tables[0].Rows[e.RowIndex]["StationId"].ToString();
                cmbDayOfArrival.Text = dsPopulateGrid.Tables[0].Rows[e.RowIndex]["DayOfArrival"].ToString();
                cmbDayOfDeparture.Text = dsPopulateGrid.Tables[0].Rows[e.RowIndex]["DayOfDeparture"].ToString();
                dtpArrivalTime.Value = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[e.RowIndex]["ArrivalTime"].ToString());
                dtpDepartureTime.Value = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[e.RowIndex]["DepartureTime"].ToString());

            }
            catch (Exception ex)
            {
                GC.Collect();

            }
        }

        private void dgvTrainSchedule_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvTrainSchedule.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvTrainSchedule.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvTrainSchedule.RowHeadersWidth < (int)(size.Width + 20)) dgvTrainSchedule.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvTrainSchedule.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }
    }
}
