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

namespace projRailwayReservation
{
    public partial class frmStationMaster : Form
    {
        Boolean RepopulateFlag;

        ConnectionPooling objConn = new ConnectionPooling();

        Boolean StationComboPopulateFlag;

        public static StationMaster objStation = new StationMaster();

        public DataSet dsStationIdgenerated;

        public DataSet dsPopulateGrid;

        public DataSet dsStationMaster;

        public DataRow drStationMaster;

        public int StationIdGenerated;

        private int GlobalComboIndex;

        SqlConnection connSQL = new SqlConnection();
        public frmStationMaster()
        {
            InitializeComponent();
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
        private void frmStationMaster_Load(object sender, EventArgs e)
        {
            dgvStationMaster.AllowUserToAddRows = false;
            dgvStationMaster.MultiSelect = false;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            drStationMaster = GetStation(true, 0, "All");

            if (drStationMaster != null)
            {
                StationComboPopulateFlag = true;

                PopulateStationCombo();

                StationComboPopulateFlag = false;

                cmbStationName.SelectedIndex = 0;

                cmbStationName_SelectedIndexChanged(sender, e);

                txtStationName.Text = drStationMaster.Table.Rows[0]["StationName"].ToString();
                txtStationNumber.Text = drStationMaster.Table.Rows[0]["StationNumber"].ToString();
                txtStationLocation.Text = drStationMaster.Table.Rows[0]["StationLocation"].ToString();

                cmdSaveNewRecord.Enabled = true;

                //cmdSearchCustomer.Enabled = true;
                txtStationName.Enabled = true;
                txtStationName.Focus();
            }
            else
            {
                cmdAddNewRecord_Click(sender, e);
                cmdSaveNewRecord.Enabled = true;
                //cmdSearchCustomer.Enabled = false;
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

            cmbStationName.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbStationName.DisplayMember = "StationName";
            cmbStationName.ValueMember = "StationMaster.StationId";

            cmbStationName.SelectedIndex = 0;

            if (dsStationMaster.Tables.Count > 0)
            {
                dgvStationMaster.AutoGenerateColumns = true;
                dgvStationMaster.DataSource = dsStationMaster;
                dgvStationMaster.DataMember = dsStationMaster.Tables["StationMaster"].ToString();
                dgvStationMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvStationMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
                dgvStationMaster.Refresh();
            }
            else
            {
                dgvStationMaster.Rows.Clear();
                dgvStationMaster.Refresh();
            }
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmbStationName.Visible = false;
            cmdCancelNewRecord.Enabled = true;

            cmdAddNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            ClearControls();
            txtStationName.Select();
            txtStationName.Focus();
        }

        private void ClearControls()
        {
            txtStationName.Text = "";
            txtStationLocation.Text = "";
            txtStationNumber.Text = "";

        }

        private bool ValidateStationDetails()
        {
            if (txtStationName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Station Name cannot be Empty.", "Station Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStationName.Focus();
                    return false;
                }
            }
            else if (txtStationNumber.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Station Number cannot be Empty.", "Station Number Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStationNumber.Focus();
                    return false;
                }
            }
            else if (txtStationLocation.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Station Location cannot be Empty.", "Station Location Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStationLocation.Focus();
                    return false;
                }
            }
            return true;

        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateStationDetails() == true)
            {
                if (cmdAddNewRecord.Enabled == true)
                {
                    SaveStationDetails(false);
                }
                else
                {
                    SaveStationDetails(true);
                }
                RepopulateFlag = true;
                StationComboPopulateFlag = true;
                RepopulateSavedValues();
                AssignValuesToAllControls();
                RepopulateFlag = false;
                cmdAddNewRecord.Enabled = true;
                cmdCancelNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Station Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtStationName.Focus();
                }

                cmbStationName.Visible = true;
            }
        }

        private void RepopulateSavedValues()
        {
            drStationMaster = GetStation(true, Convert.ToInt32(StationIdGenerated), "");
            StationComboPopulateFlag = true;
            PopulateStationCombo();
            StationComboPopulateFlag = false;
        }

        private void AssignValuesToAllControls()
        {
            ClearControls();

            objStation.StationId = Convert.ToInt32(drStationMaster["StationId"].ToString());
            objStation.StationName = drStationMaster["StationName"].ToString();
            objStation.StationNumber = drStationMaster["StationNumber"].ToString();
            objStation.StationLocation = drStationMaster["StationLocation"].ToString();

            txtStationName.Text = drStationMaster.Table.Rows[0]["StationName"].ToString();
            txtStationNumber.Text = drStationMaster.Table.Rows[0]["StationNumber"].ToString();
            txtStationLocation.Text = drStationMaster.Table.Rows[0]["StationLocation"].ToString();

        }
        private int FetchMaxStationIdGenerated()
        {
            dsStationIdgenerated = new DataSet();

            string sql = "Select Max(StationId) as MaxId from StationMaster";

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
            StationMaster routeMaster = new StationMaster();
            routeMaster.StationId = StationIdGenerated;
            routeMaster.StationNumber = txtStationNumber.Text.ToString();
            routeMaster.StationName = txtStationName.Text.ToString();
            routeMaster.StationLocation = txtStationLocation.Text.ToString();

            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

            var settings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
            };

            string xml;
            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializerOld = new XmlSerializer(routeMaster.GetType());
                serializerOld.Serialize(writer, routeMaster, emptyNamespaces);
                xml = stream.ToString();
            }

            return xml;
        }
        private void SaveStationDetails(bool IsNewRecord)
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";
            SqlTransaction transaction;

            StationIdGenerated = FetchMaxStationIdGenerated();

            string StationIdXML = GenerateXML();

            if (IsNewRecord == true)
            {
                InsertSQL = "Insert into StationMaster (StationId,StationName,StationNumber,StationLocation,StationIdDet) values (";
                InsertSQL = InsertSQL + StationIdGenerated + ",'" + txtStationName.Text.ToString() + "','" + txtStationNumber.Text.ToString() + "','" + txtStationLocation.Text.ToString() + "','" + StationIdXML + "')";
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

                UpdateSQL = "Update StationMaster set StationName = '" + txtStationName.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "StationNumber = '" + txtStationNumber.Text.ToString() + "',StationLocation = '" + txtStationLocation.Text.ToString() + "',StationIdDet = '" + StationIdXML + "' where StationId = " + cmbStationName.SelectedValue;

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

        private void cmbStationName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (StationComboPopulateFlag == false && RepopulateFlag == false)
            {
                if (cmbStationName.SelectedValue != null)
                {
                    drStationMaster = GetStation(false, Convert.ToInt32(cmbStationName.SelectedValue.ToString()), "None");
                    if (drStationMaster != null)
                    {
                        AssignValuesToAllControls();

                        int rowIndex = objStation.StationId - 1; // Example: Third row

                        dgvStationMaster.MultiSelect = false;

                        dgvStationMaster.Rows[rowIndex].Selected = true;

                    }
                    if (cmbStationName.Visible == true)
                    {
                        GlobalComboIndex = cmbStationName.SelectedIndex;
                        if (GlobalComboIndex == 0)
                        {
                            cmdPrevRecord.Enabled = false;
                            cmdNextRecord.Enabled = true;
                        }
                        else if (GlobalComboIndex == cmbStationName.Items.Count - 1)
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

                    dgvStationMaster.Rows[cmbStationName.SelectedIndex].Selected = true;

                    dgvStationMaster.CurrentCell = dgvStationMaster.Rows[cmbStationName.SelectedIndex].Cells[0];
                }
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

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbStationName.Items.Count > 1 && cmbStationName.SelectedIndex < cmbStationName.Items.Count - 1)
            {
                cmbStationName.SelectedIndex = cmbStationName.SelectedIndex + 1;
                if (cmbStationName.SelectedIndex == cmbStationName.Items.Count - 1)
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
            if (cmbStationName.Items.Count > 1 && cmbStationName.SelectedIndex > 0)
            {
                cmbStationName.SelectedIndex = cmbStationName.SelectedIndex - 1;
                if (cmbStationName.SelectedIndex == 0)
                {
                    cmdPrevRecord.Enabled = false;
                    cmdNextRecord.Enabled = true;

                }
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
        }

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmbStationName.Enabled = true;
            cmbStationName.Visible = true;
            cmdCancelNewRecord.Enabled = false;
            cmdAddNewRecord.Enabled = true;
            StationComboPopulateFlag = false;
            txtStationName.Text = "";

            if (cmbStationName.Items.Count > 0)
            {
                cmbStationName_SelectedIndexChanged(sender, e);
                cmdSaveNewRecord.Enabled = true;
            }
            else
            {
                cmdSaveNewRecord.Enabled = false;
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
            cmdFirstRecord.Focus();
        }

        private void dgvStationMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvStationMaster.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvStationMaster.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvStationMaster.RowHeadersWidth < (int)(size.Width + 20)) dgvStationMaster.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvStationMaster.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private void dgvStationMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                StationComboPopulateFlag = true;

                cmbStationName.DataSource = dsPopulateGrid.Tables["StationDetails"];
                cmbStationName.DisplayMember = "StationName";
                cmbStationName.ValueMember = "StationId";

                StationComboPopulateFlag = false;

                cmbStationName.SelectedValue = dgvStationMaster.Rows[e.RowIndex].Cells[0].Value;

                cmbStationName.Visible = true;

                int rowIndex = e.RowIndex; // Target row index

                dgvStationMaster.Rows[rowIndex].Selected = true;



            }
            catch (Exception ex)
            {
                GC.Collect();

            }
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbStationName.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbStationName.SelectedIndex = cmbStationName.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;

        }

        private void cmdSelect_Click(object sender, EventArgs e)
        {
            objStation.StationId = Convert.ToInt32(cmbStationName.SelectedValue);
            objStation.StationName = cmbStationName.Text;
            objStation.StationNumber = txtStationNumber.Text;
            objStation.StationLocation = txtStationLocation.Text;
            frmTrainStation.SelectFlag = true;

            this.Close();
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmStationMaster_FormClosing(object sender, FormClosingEventArgs e)
        {
            //objStation.StationId = 0;
        }

        private void pnlScroll_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
