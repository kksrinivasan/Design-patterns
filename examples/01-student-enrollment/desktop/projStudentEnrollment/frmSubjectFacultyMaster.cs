using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace projStudentEnrollment
{
    public partial class frmSubjectFacultyMaster : Form
    {

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();

        SubjectFacultyMaster objSubjectFaculty = new SubjectFacultyMaster();

        Boolean FacultyComboPopulateFlag = false;

        private Boolean ComboPopulateFlag = false;
        private Boolean IsDeleted = false;

        private int GlobalComboIndex;
        private int FacultyIdGenerated;

        public DataSet dsFacultyMaster;
        public DataSet dsFacultyIdgenerated;
        public DataRow drFacultyMaster;
        public DataSet dsPopulateGrid;

        private bool SaveReleaseFlag;
        private bool RepopulateFlag;
        private bool OldPrevButtonState;
        private bool OldNextButtonState;
        public frmSubjectFacultyMaster()
        {
            InitializeComponent();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PopulateFacultyCombo()
        {

            string sql = "SELECT FacultyId,FacultyName FROM SubjectFacultyMaster";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "FacultyDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbFacultyName.DataSource = dsPopulateGrid.Tables["FacultyDetails"];
            cmbFacultyName.DisplayMember = "FacultyName";
            cmbFacultyName.ValueMember = "SubjectFacultyMaster.FacultyId";

            cmbFacultyName.SelectedIndex = 0;

            if (dsFacultyMaster.Tables.Count > 0)
            {
                dgvFacultyMaster.AutoGenerateColumns = true;
                dgvFacultyMaster.DataSource = dsFacultyMaster;
                dgvFacultyMaster.DataMember = dsFacultyMaster.Tables["FacultyMaster"].ToString();
                dgvFacultyMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvFacultyMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

                for (int i = 0; i < dgvFacultyMaster.Rows.Count; i++)
                {
                    if (dgvFacultyMaster.Rows[i].Cells[4].Value.ToString() == "True")
                    {
                        dgvFacultyMaster.Rows[i].DefaultCellStyle.BackColor = Color.Red;

                        dgvFacultyMaster.Rows[i].Cells["IsDeleted"].Value = "true";

                        chkIsDeleted.Checked = true;
                    }
                    else
                    {
                        dgvFacultyMaster.Rows[i].DefaultCellStyle.BackColor = Color.White;

                        dgvFacultyMaster.Rows[i].Cells["IsDeleted"].Value = "false";

                        chkIsDeleted.Checked = false;
                    }
                }

                dgvFacultyMaster.Refresh();
            }
            else
            {
                dgvFacultyMaster.Rows.Clear();
                dgvFacultyMaster.Refresh();
            }
        }
        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmbFacultyName.Visible = false;
            cmdCancelNewRecord.Enabled = true;
            cmdAddNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            ClearControls();
            txtFacultyName.Select();
            txtFacultyName.Focus();
        }

        private void ClearControls()
        {
            txtFacultyName.Text = "";
            txtDesignation.Text = "";
            //cmbDepartment.Text = "-SELECT-";
            //cmbFacultyName.Text = "-SELECT-";
        }

        private void frmSubjectFacultyMaster_Load(object sender, EventArgs e)
        {
            dgvFacultyMaster.AllowUserToAddRows = false;
            dgvFacultyMaster.MultiSelect = false;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            cmbDepartment.Items.Add("Science");
            cmbDepartment.Items.Add("Physics");
            cmbDepartment.Items.Add("Chemistry");
            cmbDepartment.Items.Add("Biology");
            cmbDepartment.Items.Add("Mathematics");
            cmbDepartment.Items.Add("Humanities");
            cmbDepartment.Items.Add("EEE");
            cmbDepartment.Items.Add("Chemical Engg");
            cmbDepartment.Items.Add("Mechanical Engg");
            cmbDepartment.Items.Add("Computer Science");
            cmbDepartment.Items.Add("Information Systems");
            cmbDepartment.SelectedIndex = 0;

            drFacultyMaster = GetFaculty(true, 0, "All");
            if (drFacultyMaster != null)
            {
                FacultyComboPopulateFlag = true;

                //cmbFacultyName.DataSource- = dsFacultyMaster;

                PopulateFacultyCombo();

                cmbFacultyName.SelectedIndex = 0;
                cmbFacultyName_SelectedIndexChanged(sender, e);

                objSubjectFaculty.Department = drFacultyMaster.Table.Rows[0]["Department"].ToString();

                objSubjectFaculty.Designation = drFacultyMaster.Table.Rows[0]["Designation"].ToString();

                cmbDepartment.Text = objSubjectFaculty.Department.ToString();

                txtDesignation.Text = objSubjectFaculty.Designation.ToString();

                txtFacultyName.Text = drFacultyMaster.Table.Rows[0]["FacultyName"].ToString();

                //cmbFacultyName.SelectedIndex = cmbFacultyName.FindStringExact(txtFacultyName.Text);

                //cmbFacultyName_SelectedIndexChanged(sender, e);

                cmdSaveNewRecord.Enabled = true;

                //cmdSearchCustomer.Enabled = true;
                txtFacultyName.Enabled = true;
                txtDesignation.Enabled = true;
                txtFacultyName.Focus();
            }
            else
            {
                cmdAddNewRecord_Click(sender, e);
                cmdSaveNewRecord.Enabled = true;
                
            }


        }

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmbFacultyName.Enabled = true;
            cmbFacultyName.Visible = true;
            cmbDepartment.Enabled = true;
            cmbDepartment.Visible = true;
            cmdCancelNewRecord.Enabled = false;
            cmdAddNewRecord.Enabled = true;
            FacultyComboPopulateFlag = false;
            txtFacultyName.Text = "";

            if (cmbFacultyName.Items.Count > 0)
            {
                cmbFacultyName_SelectedIndexChanged(sender, e);
                cmdSaveNewRecord.Enabled = true;
            }
            else
            {
                cmdSaveNewRecord.Enabled = false;
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
            cmdPrevRecord.Enabled = OldPrevButtonState;
            cmdNextRecord.Enabled = OldNextButtonState;
            cmdFirstRecord.Focus();
        }

        private void AssignValuesToAllControls()
        {
            ClearControls();

            objSubjectFaculty.FacultyId = Convert.ToInt32(drFacultyMaster["FacultyId"].ToString());
            objSubjectFaculty.FacultyName = drFacultyMaster["FacultyName"].ToString();
            objSubjectFaculty.Department = drFacultyMaster["Department"].ToString();
            objSubjectFaculty.Designation = drFacultyMaster["Designation"].ToString();
            IsDeleted = Convert.ToBoolean(drFacultyMaster["IsDeleted"].ToString());

            // Source - https://stackoverflow.com/a/450073
            // Posted by Spence
            // Retrieved 2026-03-22, License - CC BY-SA 2.5

            cmbDepartment.SelectedIndex = cmbDepartment.Items.IndexOf(objSubjectFaculty.Department.ToString());

            //cmbDepartment.SelectedIndex = cmbDepartment.FindStringExact(objSubjectFaculty.Department.ToString());

            txtFacultyName.Text = objSubjectFaculty.FacultyName;
            txtFacultyName.Visible = true;
            txtDesignation.Text = objSubjectFaculty.Designation;
            txtDesignation.Visible = true;

            if (IsDeleted == false)
            {
                chkIsDeleted.Checked = false;
            }
            else
            {
                chkIsDeleted.Checked = true;
            }

            ComboPopulateFlag = true;
            dgvFacultyMaster.Rows[objSubjectFaculty.FacultyId - 1].Selected = true;
            // Set the arrow to row 10, first visible column
            dgvFacultyMaster.CurrentCell = dgvFacultyMaster.Rows[objSubjectFaculty.FacultyId - 1].Cells[0];

            ComboPopulateFlag = false;

        }

        private int FetchMaxFacultyIdGenerated()
        {
            dsFacultyIdgenerated = new DataSet();
            string sql = "Select Max(FacultyId) from SubjectFacultyMaster";

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dsFacultyIdgenerated, "FacultyMaster");
                }
            }
            if (dsFacultyIdgenerated.Tables[0].Rows.Count > 0)
            {
                if (dsFacultyIdgenerated.Tables[0].Rows[0][0].ToString() != "")
                {
                    return Convert.ToInt32(dsFacultyIdgenerated.Tables[0].Rows[0][0].ToString()) + 1;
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

            //GatherFacultyDetails();

            if (IsNewRecord == true)
            {
                FacultyIdGenerated = FetchMaxFacultyIdGenerated();
                InsertSQL = "Insert into SubjectFacultyMaster (FacultyId,IsDeleted,FacultyName,Department,Designation) values (";

                if (chkIsDeleted.Checked == true)
                {
                    ValueSQL = ValueSQL + FacultyIdGenerated + "," + 1 + ",'" + txtFacultyName.Text.ToString() + "','" + cmbDepartment.Text.ToString() + "','" + txtDesignation.Text.ToString() + "')";
                }
                else
                {
                    ValueSQL = ValueSQL + FacultyIdGenerated + "," + 0 + ",'" + txtFacultyName.Text.ToString() + "','" + cmbDepartment.Text.ToString() + "','" + txtDesignation.Text.ToString() + "')";
                }
                
                InsertSQL = InsertSQL + ValueSQL;

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                //SqlTransaction transaction;

                //transaction = connSQL.BeginTransaction();

                //transaction.Commit();

                using (connSQL)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL))
                    {
                        cmd.ExecuteNonQuery();
                        //transaction.Commit();
                    }
                }

            }
            else if (IsNewRecord == false)
            {
                if (chkIsDeleted.Checked == true)
                {
                    UpdateSQL = "Update SubjectFacultyMaster set FacultyName = '" + txtFacultyName.Text.ToString() + "',IsDeleted = " + 1 + ",";
                }
                else
                {
                    UpdateSQL = "Update SubjectFacultyMaster set FacultyName = '" + txtFacultyName.Text.ToString() + "',IsDeleted = " + 0 + ",";
                }

                UpdateSQL = UpdateSQL + "Department = '" + cmbDepartment.Text.ToString() + "',Designation = '" + txtDesignation.Text.ToString() + "' where FacultyId = " + cmbFacultyName.SelectedValue;

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                //SqlTransaction transaction;

                //transaction = connSQL.BeginTransaction();

                //transaction.Commit();

                //transaction = connSQL.BeginTransaction();

                using (connSQL)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(UpdateSQL, connSQL))
                    {
                        cmd.ExecuteNonQuery();
                        //transaction.Commit();
                        connSQL.Close();
                    }
                }

            }

        }

        private void RepopulateSavedValues()
        {

            drFacultyMaster = GetFaculty(true, FacultyIdGenerated, "");
            
            //cmbFacultyName.DataSource = dsFacultyMaster;
            //PopulateFacultyCombo();
            //drEnrollmentMaster = GetEnrollment(Convert.ToInt32(cmbEnrollment.SelectedValue.ToString()));

            ComboPopulateFlag = true;
            cmbFacultyName.DataSource = dsFacultyMaster.Tables["SubjectFaculyMaster"];
            cmbFacultyName.DisplayMember = "FacultyId";
            cmbFacultyName.ValueMember = "FacultyId";
            ComboPopulateFlag = false;

            PopulateFacultyCombo();

            cmbFacultyName.SelectedIndex = 0;

            ComboPopulateFlag = false;

            if (dsFacultyMaster.Tables.Count > 0)
            {
                dgvFacultyMaster.AutoGenerateColumns = true;
                dgvFacultyMaster.DataSource = dsFacultyMaster;
                dgvFacultyMaster.DataMember = dsFacultyMaster.Tables["FacultyMaster"].ToString();
                dgvFacultyMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvFacultyMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

                dgvFacultyMaster.Refresh();
            }
            else
            {
                //dgvEnrollmentMaster.Rows.Clear();
                //dgvEnrollmentMaster.Refresh();
            }
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateFacultyDetails() == true)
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
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Faculty Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtFacultyName.Focus();
                }

                cmbFacultyName.Visible = true;
            }
        }

        private bool ValidateFacultyDetails()
        {
            if (txtFacultyName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Faculty Name cannot be Empty.", "Application No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFacultyName.Focus();
                    return false;
                }
            }
            else if (txtDesignation.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Designation cannot be Empty.", "Customer Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDesignation.Focus();
                    return false;
                }
            }

            return true;

        }
        public DataRow GetFaculty(bool GetAllRecord, int FacultyId, string RecordIndex)
        {
            dsFacultyMaster = new DataSet();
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
                if (GetAllRecord == false)
                {
                    sql = "select * from SubjectFacultyMaster where FacultyId = " + FacultyId + " order by FacultyId";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                    {
                        cmd.Parameters.AddWithValue("FacultyId", FacultyId);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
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
                            DataColumn[] dc;
                            dc = new DataColumn[1];
                            dc[0] = dt.Rows[0].Table.Columns["FacultyId"];
                            dt.PrimaryKey = dc;
                        }
                    }
                    return dt.Rows[0];
                }
                else
                {
                    sql = "select * from SubjectFacultyMaster order by FacultyId";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                    {
                        cmd.Parameters.AddWithValue("FacultyId", FacultyId);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            //conn.Open();
                            System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
                            SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                            adapter.Fill(dt);
                            adapterAll.Fill(dsFacultyMaster, "FacultyMaster");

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
                            dc[0] = dt.Rows[0].Table.Columns["FacultyId"];
                            dt.PrimaryKey = dc;
                        }
                    }
                    return dt.Rows[0];
                }

            }

        }


        private void cmbFacultyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FacultyComboPopulateFlag == false && SaveReleaseFlag == false && RepopulateFlag == false)
            {
                if (cmbFacultyName.SelectedValue != null)
                {
                    drFacultyMaster = GetFaculty(false, Convert.ToInt32(cmbFacultyName.SelectedValue.ToString()), "None");
                    if (drFacultyMaster != null)
                    {
                        AssignValuesToAllControls();
                    }
                    if (cmbFacultyName.Visible == true)
                    {
                        GlobalComboIndex = cmbFacultyName.SelectedIndex;
                        if (GlobalComboIndex == 0)
                        {
                            cmdPrevRecord.Enabled = false;
                            cmdNextRecord.Enabled = true;
                        }
                        else if (GlobalComboIndex == cmbFacultyName.Items.Count - 1)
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
                }
            }
        }

        private void dgvFacultyMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                FacultyComboPopulateFlag = false;

                cmbFacultyName.SelectedValue = dgvFacultyMaster.Rows[e.RowIndex].Cells[0].Value;

                cmbFacultyName_SelectedIndexChanged(sender, e);
            }
            catch (Exception ex)
            {
                GC.Collect();

            }


        }

        private void dgvFacultyMaster_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFacultyMaster.CurrentRow != null)
            {
                if (dgvFacultyMaster.CurrentRow.Index >= dgvFacultyMaster.Rows.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                    cmdPrevRecord.Enabled = true;

                }
                else if (dgvFacultyMaster.CurrentRow.Index == 0)
                {
                    cmdNextRecord.Enabled = true;
                    cmdPrevRecord.Enabled = false;
                }
                else
                {
                    cmdNextRecord.Enabled = true;
                    cmdPrevRecord.Enabled = true;
                }

                int i = dgvFacultyMaster.CurrentRow.Index;

                if (dgvFacultyMaster.Rows[i].Cells[4].Value.ToString() == "True")
                {
                    dgvFacultyMaster.Rows[i].DefaultCellStyle.BackColor = Color.Red;

                    dgvFacultyMaster.Rows[i].Cells["IsDeleted"].Value = "true";

                    chkIsDeleted.Checked = true;
                }
                else
                {
                    dgvFacultyMaster.Rows[i].DefaultCellStyle.BackColor = Color.White;

                    dgvFacultyMaster.Rows[i].Cells["IsDeleted"].Value = "false";

                    chkIsDeleted.Checked = false;
                }

                dgvFacultyMaster.Refresh();
            }
        }

        private void dgvFacultyMaster_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            e.Column.SortMode = DataGridViewColumnSortMode.Automatic;
        }

        private void dgvFacultyMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvFacultyMaster.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvFacultyMaster.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvFacultyMaster.RowHeadersWidth < (int)(size.Width + 20)) dgvFacultyMaster.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvFacultyMaster.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbFacultyName.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;

            if (dgvFacultyMaster.Rows.Count > 0)
            {
                dgvFacultyMaster.Rows[0].Selected = true;
            }
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbFacultyName.Items.Count > 1 && cmbFacultyName.SelectedIndex < cmbFacultyName.Items.Count - 1)
            {
                cmbFacultyName.SelectedIndex = cmbFacultyName.SelectedIndex + 1;
                if (cmbFacultyName.SelectedIndex == cmbFacultyName.Items.Count - 1)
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
            if (cmbFacultyName.Items.Count > 1 && cmbFacultyName.SelectedIndex > 0)
            {
                cmbFacultyName.SelectedIndex = cmbFacultyName.SelectedIndex - 1;
                if (cmbFacultyName.SelectedIndex == 0)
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
            cmbFacultyName.SelectedIndex = cmbFacultyName.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
        }

        private void cmdAddNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdAddNewRecord.Enabled == false)
            {
                // Set the background color to red
                cmdAddNewRecord.BackColor = System.Drawing.Color.MistyRose;

            }
            else
            {
                cmdCancelNewRecord.Enabled = true;

                // Set the background color to a default or different color when enabled
                cmdAddNewRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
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

        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdSelectRecord_Click(object sender, EventArgs e)
        {

        }
    }
}
