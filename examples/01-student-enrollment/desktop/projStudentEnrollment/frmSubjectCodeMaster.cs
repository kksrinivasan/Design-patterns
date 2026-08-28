using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace projStudentEnrollment
{
    public partial class frmSubjectCodeMaster : Form
    {

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();

        SubjectCodeMaster objSubjectCode = new SubjectCodeMaster();

        OleDbConnection conn = new OleDbConnection();

        Boolean SubjectComboPopulateFlag = false;

        private Boolean ComboPopulateFlag = false;
        private Boolean IsDeleted = false;

        private int GlobalComboIndex;
        private int MaxSubjectIdGenerated;

        public DataSet dsSubjectCodeMaster;
        public DataSet dsSubjectCodegenerated;
        public DataRow drSubjectMaster;
        public DataSet dsPopulateGrid;
        public DataSet dsPopulateGrid2;
        public DataSet dsFacultyMaster;

        private bool SaveReleaseFlag;
        private bool RepopulateFlag;
        private bool OldPrevButtonState;
        private bool OldNextButtonState;
        public frmSubjectCodeMaster()
        {
            InitializeComponent();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public DataRow GetSubject(int SubjectCode)
        {
            dsSubjectCodeMaster = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtFirst = new DataTable();
            DataTable dtLast = new DataTable();

            string sql;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (connSQL)
            {

                string sql1 = "select * from SubjectCodeMaster where SubjectCode = " + SubjectCode + " order by SubjectCode";

                string sql2 = "select * from SubjectCodeMaster order by SubjectCode";

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql1, connSQL))
                {
                    cmd.Parameters.AddWithValue("SubjectCode", SubjectCode);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        //conn.Open();
                        adapter.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            //pnlScroll.Enabled = false;
                            return null;
                        }
                        else
                        {
                            pnlScroll.Enabled = true;
                        }
                        conn.Close();
                    }
                }
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql2, connSQL))
                {
                    cmd.Parameters.AddWithValue("SubjectCode", SubjectCode);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql2, connSQL);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);

                        adapterAll.Fill(dsSubjectCodeMaster, "SubjectMaster");

                        if (dt.Rows.Count == 0)
                        {
                            pnlScroll.Enabled = false;
                            return null;
                        }
                        else
                        {
                            pnlScroll.Enabled = true;
                        }
                        conn.Close();
                    }

                }

                return dt.Rows[0];

            }

        }
        private void frmSubjectCodeMaster_Load(object sender, EventArgs e)
        {
            cmdCancelNewRecord.Enabled = false;
            dgvSubjectCodeMaster.AllowUserToAddRows = false;
            dgvSubjectCodeMaster.MultiSelect = false;

            cmbSubjectCode.Visible = false;

            cmbFacultyName.Visible = false;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            string sql = "SELECT SubjectCode,SubjectName FROM SubjectCodeMaster order by SubjectCode";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "SubjectDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (dsPopulateGrid.Tables[0].Rows.Count >= 1)
            {

                ComboPopulateFlag = true;

                cmbSubjectCode.DataSource = dsPopulateGrid.Tables["SubjectDetails"];
                cmbSubjectCode.DisplayMember = "SubjectName";
                cmbSubjectCode.ValueMember = "SubjectCode";

                cmbSubjectCode.SelectedIndex = 0;

                cmdAddNewRecord.Enabled = true;

                ComboPopulateFlag = false;

                cmbSubjectCode.SelectedIndex = 0;

                cmdAddNewRecord.Enabled = true;

                ComboPopulateFlag = false;

                drSubjectMaster = GetSubject(Convert.ToInt32(cmbSubjectCode.SelectedValue));

                ComboPopulateFlag = false;

                if (dsSubjectCodeMaster.Tables.Count > 0)
                {
                    dgvSubjectCodeMaster.AutoGenerateColumns = true;
                    dgvSubjectCodeMaster.DataSource = dsSubjectCodeMaster;
                    dgvSubjectCodeMaster.DataMember = dsSubjectCodeMaster.Tables["SubjectMaster"].ToString();
                    dgvSubjectCodeMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvSubjectCodeMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

                    dgvSubjectCodeMaster.Refresh();
                }
                else
                {
                    dgvSubjectCodeMaster.Rows.Clear();
                    dgvSubjectCodeMaster.Refresh();
                }

                //cmbSubjectCode_SelectedIndexChanged(sender, e);
            }

            if (drSubjectMaster != null)
            {
                ComboPopulateFlag = true;

                cmbSubjectCode.SelectedIndex = 0;

                cmbSubjectCode_SelectedIndexChanged(sender, e);

                objSubjectCode.SubjectCode = Convert.ToInt32(drSubjectMaster.Table.Rows[0]["SubjectCode"].ToString());

                objSubjectCode.SubjectName = drSubjectMaster.Table.Rows[0]["SubjectName"].ToString();

                objSubjectCode.SubjectDescription = drSubjectMaster.Table.Rows[0]["SubjectDescription"].ToString();

                txtSubjectDescription.Text = objSubjectCode.SubjectDescription;

                txtSubjectCodeId.Text = cmbSubjectCode.SelectedValue.ToString();

                PopulateFaculty();

                cmbFacultyName.SelectedIndex = 0;

                cmbFacultyName_SelectedIndexChanged(sender, e);

                cmdSaveNewRecord.Enabled = true;

                AssignValuesToAllControls();

            }
            else
            {
                cmdAddNewRecord_Click(sender, e);
                //txtFacultyId.Text = "";
                txtSubjectName.Text = "";
                txtSubjectDescription.Text = "";
                txtSubjectName.Focus();
                cmdSaveNewRecord.Enabled = true;
                cmdDeleteRecord.Enabled = false;
            }
        }

        private void PopulateFaculty()
        {
            //if (cmdCancelNewRecord.Enabled == true)
            {
                string sql;

                if (cmdAddNewRecord.Enabled == false)
                {
                    sql = "SELECT FacultyId,FacultyName FROM SubjectFacultyMaster";
                }
                else
                {
                    sql = "SELECT FacultyId,FacultyName FROM SubjectCodeMaster where SubjectCode = " + cmbSubjectCode.SelectedValue + " order by FacultyId";
                }

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                dsPopulateGrid = new DataSet();

                SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

                dadapter.Fill(dsPopulateGrid, "FacultyDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                ComboPopulateFlag = true;

                cmbFacultyName.DataSource = dsPopulateGrid.Tables["FacultyDetails"];
                cmbFacultyName.DisplayMember = "FacultyName";
                cmbFacultyName.ValueMember = "FacultyId";

                ComboPopulateFlag = false;

                cmbFacultyName.Visible = true;
                cmbFacultyName.SelectedIndex = 0;
                txtFacultyId.Text = cmbFacultyName.SelectedValue.ToString();
                txtFacultyId.Visible  = true;
                
            }
        }
        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmdCancelNewRecord.Enabled = true;
            cmdAddNewRecord.Enabled = false;
            txtSubjectName.Text = "";
            txtSubjectDescription.Text = "";
            txtSubjectName.Focus();
            cmbSubjectCode.Visible = false;
            PopulateFaculty();
            cmbFacultyName.Visible = true;
            cmbFacultyName.SelectedIndex = 0;
        }

        private void cmbSubjectCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (GlobalComboIndex == 0)
            //{
            //    cmdPrevRecord.Enabled = false;
            //    cmdNextRecord.Enabled = true;
            //}

            if (ComboPopulateFlag == true)
            {
                return;
            }

            drSubjectMaster = GetSubject(Convert.ToInt32(cmbSubjectCode.SelectedValue.ToString()));

            if (drSubjectMaster != null)
            {
                AssignValuesToAllControls();
            }

            txtSubjectCodeId.Text = cmbSubjectCode.SelectedValue.ToString();

            objSubjectCode.SubjectCode = Convert.ToInt32(txtSubjectCodeId.Text.ToString());

            string sql = "Select distinct FacultyName,FacultyId from SubjectCodeMaster where SubjectCode = " + objSubjectCode.SubjectCode.ToString() + "";

            dsPopulateGrid2 = new DataSet();

            if (dsPopulateGrid2.Tables.Count > 0)
            {
                dsPopulateGrid2.Tables[0].Rows.Clear();
            }

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid2, "FacultyDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbFacultyName.DataSource = dsPopulateGrid2.Tables["FacultyDetails"];
            cmbFacultyName.DisplayMember = "FacultyName";
            cmbFacultyName.ValueMember = "FacultyId";

            cmbFacultyName.SelectedIndex = 0;

            cmbFacultyName_SelectedIndexChanged(sender, e);

            ComboPopulateFlag = false;

            dgvSubjectCodeMaster.Rows[cmbSubjectCode.SelectedIndex].Selected = true;

            dgvSubjectCodeMaster.CurrentCell = dgvSubjectCodeMaster.Rows[cmbSubjectCode.SelectedIndex].Cells[0];

        }

        private void cmbFacultyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFacultyName.SelectedValue != null)
            {
                txtFacultyId.Text = cmbFacultyName.SelectedValue.ToString();
            }

        }

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmbSubjectCode.SelectedIndex = 0;

            cmbSubjectCode_SelectedIndexChanged(sender, e);
        }

        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction;

            string sql = "";

            sql = "Delete from SubjectCodeMaster where SubjectName = '" + cmbSubjectCode.Text.ToString() + "' and FacultyId = " + Convert.ToInt32(txtFacultyId.Text.ToString());

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            transaction = connSQL.BeginTransaction();
            using (conn)
            {
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }

            using (new BoldMessageBox(this))
            {
                MessageBox.Show("The Subject Code details are deleted sucessfully.", "Validation Message");
            }

            RepopulateSavedValues();

        }

        private void dgvSubjectCodeMaster_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSubjectCodeMaster.CurrentRow != null)
            {
                if (dgvSubjectCodeMaster.CurrentRow.Index >= dgvSubjectCodeMaster.Rows.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                    cmdPrevRecord.Enabled = true;

                }
                else if (dgvSubjectCodeMaster.CurrentRow.Index == 0)
                {
                    cmdNextRecord.Enabled = true;
                    cmdPrevRecord.Enabled = false;
                }
                else
                {
                    cmdNextRecord.Enabled = true;
                    cmdPrevRecord.Enabled = true;
                }

                dgvSubjectCodeMaster.Refresh();
            }
        }

        private void dgvSubjectCodeMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                ComboPopulateFlag = true;

                cmbFacultyName.DataSource = dsPopulateGrid.Tables["FacultyDetails"];
                cmbFacultyName.DisplayMember = "FacultyName";
                cmbFacultyName.ValueMember = "FacultyId";

                ComboPopulateFlag = false;

                cmbSubjectCode.SelectedValue = dgvSubjectCodeMaster.Rows[e.RowIndex].Cells[0].Value;

                cmbFacultyName.SelectedValue = Convert.ToInt32(dgvSubjectCodeMaster.Rows[e.RowIndex].Cells[3].Value);

                cmbFacultyName.Visible = true;

                int rowIndex = e.RowIndex; // Target row index

                dgvSubjectCodeMaster.Rows[rowIndex].Selected = true;



            }
            catch (Exception ex)
            {
                GC.Collect();

            }
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbSubjectCode.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;

            if (dgvSubjectCodeMaster.Rows.Count > 0)
            {
                dgvSubjectCodeMaster.Rows[0].Selected = true;
            }
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbSubjectCode.Items.Count > 1 && cmbSubjectCode.SelectedIndex < cmbSubjectCode.Items.Count - 1)
            {
                cmbSubjectCode.SelectedIndex = cmbSubjectCode.SelectedIndex + 1;
                if (cmbSubjectCode.SelectedIndex == cmbSubjectCode.Items.Count - 1)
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
            if (cmbSubjectCode.Items.Count > 1 && cmbSubjectCode.SelectedIndex > 0)
            {
                cmbSubjectCode.SelectedIndex = cmbSubjectCode.SelectedIndex - 1;
                if (cmbSubjectCode.SelectedIndex == 0)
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
            cmbSubjectCode.SelectedIndex = cmbSubjectCode.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
        }

        private void dgvSubjectCodeMaster_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            e.Column.SortMode = DataGridViewColumnSortMode.Automatic;
        }

        private void dgvSubjectCodeMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvSubjectCodeMaster.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvSubjectCodeMaster.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvSubjectCodeMaster.RowHeadersWidth < (int)(size.Width + 20)) dgvSubjectCodeMaster.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvSubjectCodeMaster.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private int FetchMaxSubjectIdGenerated()
        {
            dsSubjectCodegenerated = new DataSet();
            string sql = "Select Max(SubjectCode) from SubjectCodeMaster";

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dsSubjectCodegenerated, "SubjectMaster");
                }
            }
            if (dsSubjectCodegenerated.Tables[0].Rows.Count > 0)
            {
                if (dsSubjectCodegenerated.Tables[0].Rows[0][0].ToString() != "")
                {
                    return Convert.ToInt32(dsSubjectCodegenerated.Tables[0].Rows[0][0].ToString()) + 1;
                }
                else
                {
                    return 1;
                }
            }
            return 1;
        }
        private void SaveFacultyDetails(bool IsNewRecord)
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";
            SqlTransaction transaction;

            //GatherFacultyDetails();

            if (IsNewRecord == true)
            {
                MaxSubjectIdGenerated = FetchMaxSubjectIdGenerated();

                InsertSQL = "Insert into SubjectCodeMaster (SubjectCode,SubjectName,SubjectDescription,FacultyId,FacultyName) values (";
                ValueSQL = ValueSQL + MaxSubjectIdGenerated + ",'" + txtSubjectName.Text.ToString() + "','" + txtSubjectDescription.Text.ToString() + "','" + txtFacultyId.Text.ToString() + "','" + cmbFacultyName.Text.ToString() + "')";
                InsertSQL = InsertSQL + ValueSQL;

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                transaction = connSQL.BeginTransaction();

                using (conn)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Subject Code details are updated sucessfully.", "Validation Message");
                }

            }
            else if (IsNewRecord == false)
            {
                MaxSubjectIdGenerated = Convert.ToInt32(cmbSubjectCode.SelectedValue);

                UpdateSQL = "Update SubjectCodeMaster set SubjectName  = '" + txtSubjectName.Text.ToString() + "',FacultyId = " + cmbFacultyName.SelectedValue + ",";
                UpdateSQL = UpdateSQL + "SubjectDescription = '" + txtSubjectDescription.Text.ToString() + "',FacultyName = '" + cmbFacultyName.Text.ToString() + "' where SubjectCode = " + cmbSubjectCode.SelectedValue;

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                transaction = connSQL.BeginTransaction();
                using (connSQL)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(UpdateSQL, connSQL, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Subject Code details are updated sucessfully.", "Validation Message");
                }

            }

        }

        private void RepopulateSavedValues()
        {
            drSubjectMaster = GetSubject(Convert.ToInt32(MaxSubjectIdGenerated));
            ComboPopulateFlag = true;
            cmbSubjectCode.DataSource = dsSubjectCodeMaster.Tables["SubjectMaster"];
            cmbSubjectCode.DisplayMember = "SubjectName";
            cmbSubjectCode.ValueMember = "SubjectCode";
            ComboPopulateFlag = false;

            PopulateFaculty();

            cmbFacultyName.SelectedIndex = 0;
            cmbSubjectCode.SelectedIndex = 0;

            ComboPopulateFlag = false;

            if (dsSubjectCodeMaster.Tables.Count > 0)
            {
                dgvSubjectCodeMaster.AutoGenerateColumns = true;
                dgvSubjectCodeMaster.DataSource = dsSubjectCodeMaster;
                dgvSubjectCodeMaster.DataMember = dsSubjectCodeMaster.Tables["SubjectMaster"].ToString();
                dgvSubjectCodeMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvSubjectCodeMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

                dgvSubjectCodeMaster.Refresh();
            }
            else
            {
                //dgvSubjectCodeMaster.Rows.Clear();
                //dgvSubjectCodeMaster.Refresh();
            }
        }
        private void ClearControls()
        {
            txtFacultyId.Text = "";
            txtSubjectCodeId.Text = "";
            txtSubjectDescription.Text = "";
        }
        private void AssignValuesToAllControls()
        {
            ClearControls();

            objSubjectCode.SubjectCode = Convert.ToInt32(drSubjectMaster["SubjectCode"].ToString());
            objSubjectCode.SubjectName = drSubjectMaster["SubjectName"].ToString();
            txtSubjectDescription.Text = drSubjectMaster["SubjectDescription"].ToString();
            txtFacultyId.Text = drSubjectMaster["FacultyId"].ToString();

            txtSubjectCodeId.Text = objSubjectCode.SubjectCode.ToString();

            cmbSubjectCode.SelectedIndex = cmbSubjectCode.FindStringExact(objSubjectCode.SubjectName.ToString());

            txtSubjectName.Text = objSubjectCode.SubjectName;

            cmbSubjectCode.Visible = true;

            PopulateFaculty();

            cmbFacultyName.SelectedIndex = 0;

            //ComboPopulateFlag = true;

            //ComboPopulateFlag = false;
        }

        private bool ValidateSubjectDetails()
        {
            //if (txtSubjectCodeId.Text.Trim() == "")
            //{
            //    using (new BoldMessageBox(this))
            //    {
            //        MessageBox.Show(this, "The Subject Code cannot be Empty.", "Application No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        txtSubjectCodeId.Focus();
            //        return false;
            //    }
            //}
            //else if (txtSubjectDescription.Text.Trim() == "")
            //{
            //    using (new BoldMessageBox(this))
            //    {
            //        MessageBox.Show(this, "The Subject Decription cannot be Empty.", "Customer Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        txtSubjectDescription.Focus();
            //        return false;
            //    }
            //}

            return true;

        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateSubjectDetails() == true)
            {
                if (cmdAddNewRecord.Enabled == true)
                {
                    SaveFacultyDetails(false);
                }
                else
                {
                    SaveFacultyDetails(true);
                }
                RepopulateFlag = true;
                ComboPopulateFlag = true;
                RepopulateSavedValues();
                AssignValuesToAllControls();
                RepopulateFlag = false;
                cmdAddNewRecord.Enabled = true;
                cmdCancelNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdDeleteRecord.Enabled = true;
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Subject Code Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //dgvSubjectCodeMaster.Rows[0].Selected = true;
                    //txtSubjectName.Text = dgvSubjectCodeMaster.Rows[0].Cells[1].Value.ToString();
                    cmbSubjectCode.SelectedIndex = 0;
                    cmbSubjectCode_SelectedIndexChanged(sender, e);
                }

                cmbFacultyName.Visible = true;
            }
        }

        private void cmdSaveNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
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

        private void cmdPrevRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdPrevRecord.Enabled == false)
            {
                // Set the background color to red
                cmdPrevRecord.BackColor = System.Drawing.Color.MistyRose;

                //cmdPrevRecord.Enabled = true;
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

                //cmdNextRecord .Enabled = true;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdNextRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void dgvSubjectCodeMaster_TabStopChanged(object sender, EventArgs e)
        {

        }
    }
}
