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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using static projRailwayReservation.Models.TrainMaster;

namespace projRailwayReservation
{
    public partial class frmTrainPassengerInfo : Form
    {

        bool RepopulateFlag;

        bool PassengerComboPopulateFlag;

        public static string BookingId;

        public int GlobalComboIndex;

        public DataRow drPassenger;

        public DataSet dsPassenger;

        public DataSet dsPopulateGrid;

        public int PassengerIdGenerated;

        PassengerMaster objPassenger = new PassengerMaster();

        DataSet dsPassengerIdgenerated;

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();
        public frmTrainPassengerInfo()
        {
            InitializeComponent();
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmdAddNewRecord.Enabled = false;
            cmbPassengerInfo.Visible = false;
            cmdCancelNewRecord.Enabled = true;

            cmdAddNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            ClearControls();
            txtPassengerName.Select();
            txtPassengerName.Focus();
        }

        private void ClearControls()
        {
            txtPassengerName.Text = "";
            txtAge.Text = "";
            rtbAddress.Text = "";
        }

        public DataRow GetPassenger(bool GetAllRecord, int PassengerId)
        {
            dsPassenger = new DataSet();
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
                sql = "select PassengerId,PassengerName,Age,Address from PassengerMaster where PassengerId = " + PassengerId + " order by PassengerId";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                {
                    cmd.Parameters.AddWithValue("PassengerId", PassengerId);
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
                        dc[0] = dt.Rows[0].Table.Columns["PassengerId"];
                        dt.PrimaryKey = dc;

                    }
                }
                return dt.Rows[0];
            }
            else
            {
                sql = "select PassengerId,PassengerName,Age,Address from PassengerMaster order by PassengerId";
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                {
                    cmd.Parameters.AddWithValue("PassengerId", PassengerId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        //conn.Open();
                        System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                        adapter.Fill(dt);
                        adapterAll.Fill(dsPassenger, "PassengerMaster");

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
                        dc[0] = dt.Rows[0].Table.Columns["PassengerId"];
                        dt.PrimaryKey = dc;
                    }
                }
                return dt.Rows[0];
            }

        }

        private void RepopulateSavedValues()
        {
            GetPassenger(true, Convert.ToInt32(PassengerIdGenerated));

            PassengerComboPopulateFlag = true;
            PopulatePassengerCombo();
            PassengerComboPopulateFlag = false;

            AssignValuesToAllControls();

        }

        private void AssignValuesToAllControls()
        {
            ClearControls();

            objPassenger.PassengerId = Convert.ToInt32(drPassenger["PassengerId"].ToString());
            objPassenger.PassengerName = drPassenger["PassengerName"].ToString();
            objPassenger.Age = Convert.ToInt32(drPassenger["Age"].ToString());
            objPassenger.Address= drPassenger["Address"].ToString();

            txtPassengerName.Text = drPassenger.Table.Rows[0]["PassengerName"].ToString();
            txtAge.Text = drPassenger.Table.Rows[0]["Age"].ToString();
            rtbAddress.Text = drPassenger.Table.Rows[0]["Address"].ToString();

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

            cmbPassengerInfo.SelectedIndex = 0;

            if (dsPassenger.Tables.Count > 0)
            {
                dgvPassengerInfo.AutoGenerateColumns = true;
                dgvPassengerInfo.DataSource = dsPassenger;
                dgvPassengerInfo.DataMember = dsPassenger.Tables["PassengerMaster"].ToString();
                dgvPassengerInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvPassengerInfo.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
                dgvPassengerInfo.Refresh();
            }
            else
            {
                dgvPassengerInfo.Rows.Clear();
                dgvPassengerInfo.Refresh();
            }
            PassengerComboPopulateFlag = false;
        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidatePassengerDetails() == true)
            {
                if (cmdAddNewRecord.Enabled == true)
                {
                    SavePassengerDetails(false);
                }
                else
                {
                    SavePassengerDetails(true);
                }
                RepopulateFlag = true;
                PassengerComboPopulateFlag = false;
                RepopulateFlag = false;
                //frmTrainMaster_Load(sender, e);
                RepopulateSavedValues();
                //AssignValuesToAllControls();
                cmbPassengerInfo_SelectedIndexChanged(sender, e);
                cmdAddNewRecord.Enabled = true;
                cmdCancelNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Passenger Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassengerName.Focus();
                }

                cmbPassengerInfo.Visible = true;
            }
        }

        private void cmbPassengerInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PassengerComboPopulateFlag == false && RepopulateFlag == false)
            {
                if (cmbPassengerInfo.SelectedValue != null)
                {
                    drPassenger = GetPassenger(false, Convert.ToInt32(cmbPassengerInfo.SelectedValue.ToString()));
                    if (drPassenger != null)
                    {
                        AssignValuesToAllControls();

                        int rowIndex = objPassenger.PassengerId - 1; // Example: Third row

                        dgvPassengerInfo.MultiSelect = false;

                        dgvPassengerInfo.Rows[rowIndex].Selected = true;

                    }
                    if (cmbPassengerInfo.Visible == true)
                    {
                        GlobalComboIndex = cmbPassengerInfo.SelectedIndex;
                        if (GlobalComboIndex == 0)
                        {
                            cmdPrevRecord.Enabled = false;
                            cmdNextRecord.Enabled = true;
                        }
                        else if (GlobalComboIndex == cmbPassengerInfo.Items.Count - 1)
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

                    dgvPassengerInfo.Rows[cmbPassengerInfo.SelectedIndex].Selected = true;

                    dgvPassengerInfo.CurrentCell = dgvPassengerInfo.Rows[cmbPassengerInfo.SelectedIndex].Cells[0];
                }
            }
        }

        private int FetchMaxPassengerIdGenerated()
        {
            dsPassengerIdgenerated = new DataSet();

            string sql = "Select Max(PassengerId) as PassengerId from PassengerMaster";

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
                        DataTable dtPassengerIdGenerated = new DataTable("MaxId");

                        //Load DataReader into the DataTable.
                        dtPassengerIdGenerated.Load(sdr);

                        if (dtPassengerIdGenerated.Rows.Count > 0)
                        {
                            if (dtPassengerIdGenerated.Rows[0][0].ToString() != "")
                            {
                                return Convert.ToInt32(dtPassengerIdGenerated.Rows[0][0].ToString()) + 1;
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
            PassengerMaster passengerMaster = new PassengerMaster();
            passengerMaster.PassengerId = PassengerIdGenerated;
            passengerMaster.PassengerName = txtPassengerName.Text.ToString();
            passengerMaster.Age = Convert.ToInt32(txtAge.Text.ToString());
            passengerMaster.Address = rtbAddress.Text;

            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

            var settings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
            };

            string xml;
            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializerOld = new XmlSerializer(passengerMaster.GetType());
                serializerOld.Serialize(writer, passengerMaster, emptyNamespaces);
                xml = stream.ToString();
            }

            return xml;
        }

        private void SavePassengerDetails(bool IsNewRecord)
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";
            SqlTransaction transaction;

            PassengerIdGenerated = FetchMaxPassengerIdGenerated();

            string TrainIdXML = GenerateXML();

            if (IsNewRecord == true)
            {
                InsertSQL = "Insert into PassengerMaster (PassengerId,PassengerName,Age,Address,PassengerIdDet) values (";
                InsertSQL = InsertSQL + PassengerIdGenerated + ",'" + txtPassengerName.Text.ToString() + "','" + txtAge.Text.ToString() + "','" + rtbAddress.Text.ToString() + "','" + TrainIdXML + "')";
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

                UpdateSQL = "Update PassengerMaster set PassengerName = '" + txtPassengerName.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "Age = '" + txtAge.Text.ToString() + "',Address = '" + rtbAddress.Text.ToString() + "',PassengerIdDet = '" + TrainIdXML + "' where PassengerId = " + cmbPassengerInfo.SelectedValue;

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
        private bool ValidatePassengerDetails()
        {
            if (txtPassengerName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Passenger Name cannot be Empty.", "Train Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassengerName.Focus();
                    return false;
                }
            }
            else if (txtAge.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Age cannot be Empty.", "Station Number Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return false;
                }
            }
            else if (rtbAddress.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Address Details cannot be Empty.", "Station Number Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    rtbAddress.Focus();
                    return false;
                }
            }

            return true;

        }

        private void frmTrainPassengerInfo_Load(object sender, EventArgs e)
        {
            dgvPassengerInfo.AllowUserToAddRows = false;
            dgvPassengerInfo.MultiSelect = false;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            drPassenger = GetPassenger(true, 1);

            if (drPassenger != null)
            {
                PassengerComboPopulateFlag = true;

                PopulatePassengerCombo();

                PassengerComboPopulateFlag = false;

                cmbPassengerInfo.SelectedIndex = 0;

                cmbPassengerInfo_SelectedIndexChanged(sender, e);

                txtPassengerName.Text = drPassenger.Table.Rows[0]["PassengerName"].ToString();
                txtAge.Text = drPassenger.Table.Rows[0]["Age"].ToString();
                rtbAddress.Text = drPassenger.Table.Rows[0]["Address"].ToString();

                cmdSaveNewRecord.Enabled = true;

                txtPassengerName.Enabled = true;
                txtPassengerName.Focus();
            }
            else
            {
                cmdAddNewRecord_Click(sender, e);
                cmdSaveNewRecord.Enabled = true;
                //cmdSearchCustomer.Enabled = false;
            }
        }

        private void txtPassengerName_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbPassengerInfo.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbPassengerInfo.Items.Count > 1 && cmbPassengerInfo.SelectedIndex < cmbPassengerInfo.Items.Count - 1)
            {
                cmbPassengerInfo.SelectedIndex = cmbPassengerInfo.SelectedIndex + 1;
                if (cmbPassengerInfo.SelectedIndex == cmbPassengerInfo.Items.Count - 1)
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
            if (cmbPassengerInfo.Items.Count > 1 && cmbPassengerInfo.SelectedIndex > 0)
            {
                cmbPassengerInfo.SelectedIndex = cmbPassengerInfo.SelectedIndex - 1;
                if (cmbPassengerInfo.SelectedIndex == 0)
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
            cmbPassengerInfo.SelectedIndex = cmbPassengerInfo.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;

        }

        private void dgvPassengerInfo_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                PassengerComboPopulateFlag = true;

                cmbPassengerInfo.DataSource = dsPopulateGrid.Tables["PassengerDetails"];
                cmbPassengerInfo.DisplayMember = "PassengerName";
                cmbPassengerInfo.ValueMember = "PassengerId";

                PassengerComboPopulateFlag = false;

                cmbPassengerInfo.SelectedValue = dgvPassengerInfo.Rows[e.RowIndex].Cells[0].Value;

                cmbPassengerInfo.Visible = true;

                int rowIndex = e.RowIndex; // Target row index

                dgvPassengerInfo.Rows[rowIndex].Selected = true;

            }
            catch (Exception ex)
            {
                GC.Collect();

            }
        }

        private void dgvPassengerInfo_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvPassengerInfo.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvPassengerInfo.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvPassengerInfo.RowHeadersWidth < (int)(size.Width + 20)) dgvPassengerInfo.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvPassengerInfo.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }
    }
}
