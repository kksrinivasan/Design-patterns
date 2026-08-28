using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace projStudentEnrollment
{
    public partial class frmStudentMaster : Form
    {
        ConnectionPooling objConn = new ConnectionPooling();

        StudentMaster objStudent = new StudentMaster();

        OleDbConnection conn = new OleDbConnection();

        SqlConnection connSQL = new SqlConnection();

        Boolean StudentComboPopulateFlag = false;

        DataSet dsEnrollmentMaster = new DataSet();

        private Boolean ComboPopulateFlag = false;
        private Boolean IsDeleted = false;

        private int GlobalComboIndex;

        private DateTime answer1;

        public DataSet dsStudentMaster;
        public DataSet dsSubjectCode;
        public DataSet dsStudentIdgenerated;
        public DataRow drStudentMaster;
        public DataSet dsPopulateGrid;

        private bool SaveReleaseFlag;
        private bool RepopulateFlag;

        int StudentIdGenerated;
        //private bool OldPrevButtonState;
        //private bool OldNextButtonState;
        public frmStudentMaster()
        {
            InitializeComponent();
        }

        private void PopulateStudentCombo()
        {

            string sql = "SELECT StudentId,StudentName FROM StudentMaster";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "StudentDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbStudentName.DataSource = dsPopulateGrid.Tables["StudentDetails"];
            cmbStudentName.DisplayMember = "StudentName";
            cmbStudentName.ValueMember = "StudentMaster.StudentId";

            cmbStudentName.SelectedIndex = 0;

            if (dsStudentMaster.Tables.Count > 0)
            {
                dgvStudentMaster.AutoGenerateColumns = true;
                dgvStudentMaster.DataSource = dsStudentMaster;
                dgvStudentMaster.DataMember = dsStudentMaster.Tables["StudentMaster"].ToString();
                dgvStudentMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvStudentMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

                for (int i = 0; i < dgvStudentMaster.Rows.Count; i++)
                {
                    if (dgvStudentMaster.Rows[i].Cells["IsDeleted"].Value.ToString() == "True")
                    {
                        dgvStudentMaster.Rows[i].DefaultCellStyle.BackColor = Color.Red;

                        dgvStudentMaster.Rows[i].Cells["IsDeleted"].Value = "true";

                    }
                    else
                    {
                        dgvStudentMaster.Rows[i].DefaultCellStyle.BackColor = Color.White;

                        dgvStudentMaster.Rows[i].Cells["IsDeleted"].Value = "false";

                    }
                }

                dgvStudentMaster.Refresh();
            }
            else
            {
                dgvStudentMaster.Rows.Clear();
                dgvStudentMaster.Refresh();
            }
        }

        public DataRow GetStudent(bool GetAllRecord, int StudentId, string RecordIndex)
        {
            dsStudentMaster = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtFirst = new DataTable();
            DataTable dtLast = new DataTable();

            string sql;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (conn)
            {
                if (GetAllRecord == false)
                {
                    sql = "select * from StudentMaster where StudentId = " + StudentId + " order by StudentId";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                    {
                        cmd.Parameters.AddWithValue("StudentId", StudentId);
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
                            dc[0] = dt.Rows[0].Table.Columns["StudentId"];
                            dt.PrimaryKey = dc;
                            conn.Close();
                        }
                    }
                    return dt.Rows[0];
                }
                else
                {
                    sql = "select * from StudentMaster order by StudentId";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
                    {
                        cmd.Parameters.AddWithValue("StudentId", StudentId);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            //conn.Open();
                            System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
                            SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                            adapter.Fill(dt);
                            adapterAll.Fill(dsStudentMaster, "StudentMaster");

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
                            dc[0] = dt.Rows[0].Table.Columns["StudentId"];
                            dt.PrimaryKey = dc;
                            conn.Close();
                        }
                    }
                    return dt.Rows[0];
                }

            }

        }
        private void frmStudentMaster_Load(object sender, EventArgs e)
        {
            dgvStudentMaster.AllowUserToAddRows = false;
            dgvStudentMaster.MultiSelect = false;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");

            drStudentMaster = GetStudent(true, 0, "All");
            if (drStudentMaster != null)
            {
                StudentComboPopulateFlag = true;

                //cmbStudentName.DataSource = dsStudentMaster;

                PopulateStudentCombo();

                cmbStudentName.SelectedIndex = 0;

                cmbStudentName_SelectedIndexChanged(sender, e);

                objStudent.CourseEnrolled = drStudentMaster.Table.Rows[0]["CourseEnrolled"].ToString();

                objStudent.Gender = drStudentMaster.Table.Rows[0]["Gender"].ToString();

                txtCourseEnrolled.Text = objStudent.CourseEnrolled.ToString();

                txtStudentName.Text = drStudentMaster.Table.Rows[0]["StudentName"].ToString();

                cmdSaveNewRecord.Enabled = true;

                //cmdSearchCustomer.Enabled = true;
                txtStudentName.Enabled = true;
                txtCourseEnrolled.Enabled = true;
                txtStudentName.Focus();
            }
            else
            {
                cmdAddNewRecord_Click(sender, e);
                cmdSaveNewRecord.Enabled = true;
                //cmdSearchCustomer.Enabled = false;
            }
        }

        private void cmdSubjectCode_Click(object sender, EventArgs e)
        {
            frmSubjectCodeMaster frm = new frmSubjectCodeMaster();
            frm.ShowDialog();
        }

        private void cmdEnrollment_Click(object sender, EventArgs e)
        {
            frmEnrollmentMaster frm = new frmEnrollmentMaster();
            frm.ShowDialog();
        }

        private void cmdStudentMaster_Click(object sender, EventArgs e)
        {
            frmStudentMaster frm = new frmStudentMaster();
            frm.ShowDialog();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateStudentDetails()
        {
            if (txtStudentName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Student Name cannot be Empty.", "Application No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStudentName.Focus();
                    return false;
                }
            }
            else if (txtAge.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Age cannot be Empty.", "Customer Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return false;
                }
            }
            else if (txtCourseEnrolled.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Course Enrolled cannot be Empty.", "Customer Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCourseEnrolled.Focus();
                    return false;
                }
            }
            return true;

        }

        private void AssignValuesToAllControls()
        {
            ClearControls();

            objStudent.StudentId = Convert.ToInt32(drStudentMaster["StudentId"].ToString());
            objStudent.StudentName = drStudentMaster["StudentName"].ToString();
            objStudent.StudentAge = Convert.ToInt32(drStudentMaster["StudentAge"].ToString());
            objStudent.CourseEnrolled = drStudentMaster["CourseEnrolled"].ToString();
            objStudent.DateOfBirth = drStudentMaster["DateOfBirth"].ToString();
            objStudent.Gender = drStudentMaster["Gender"].ToString();
            IsDeleted = Convert.ToBoolean(drStudentMaster["IsDeleted"].ToString());

            txtStudentName.Text = objStudent.StudentName;
            txtStudentName.Visible = true;
            txtCourseEnrolled.Text = objStudent.CourseEnrolled;
            txtCourseEnrolled.Visible = true;
            cmbGender.Text = objStudent.Gender;

            DateTime FormatDate1 = Convert.ToDateTime(objStudent.DateOfBirth.ToString());

            //string SubDate1 = FormatDate1.Year.ToString() + "-" + FormatDate1.Month.ToString() + "-" + FormatDate1.Day.ToString();

            dtpDateOfBirth.Text = FormatDate1.ToShortDateString(); //drStudentMaster["DateOfBirth"].ToString(); //objStudent.DateOfBirth.Day.ToString() + "-" + objStudent.DateOfBirth.Month.ToString() + "-" + objStudent.DateOfBirth.Year.ToString(); 

            txtAge.Text = objStudent.StudentAge.ToString();

            if (IsDeleted == false)
            {
                chkIsDeleted.Checked = false;
            }
            else
            {
                chkIsDeleted.Checked = true;
            }


            //int rowIndex = objStudent.StudentId - 1; // Example: Third row

            //dgvStudentMaster.MultiSelect = false;

            //dgvStudentMaster.Rows[rowIndex].Selected = true;


        }
        private void cmbStudentName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (StudentComboPopulateFlag == false && SaveReleaseFlag == false && RepopulateFlag == false)
            {
                if (cmbStudentName.SelectedValue != null)
                {
                    drStudentMaster = GetStudent(false, Convert.ToInt32(cmbStudentName.SelectedValue.ToString()), "None");
                    if (drStudentMaster != null)
                    {
                        AssignValuesToAllControls();

                        int rowIndex = objStudent.StudentId - 1; // Example: Third row

                        dgvStudentMaster.MultiSelect = false;

                        dgvStudentMaster.Rows[rowIndex].Selected = true;

                        //dgvStudentMaster.CurrentCell = dgvStudentMaster.Rows[rowIndex].Cells[0];

                        PopulateEnrollment();

                    }
                    if (cmbStudentName.Visible == true)
                    {
                        GlobalComboIndex = cmbStudentName.SelectedIndex;
                        if (GlobalComboIndex == 0)
                        {
                            cmdPrevRecord.Enabled = false;
                            cmdNextRecord.Enabled = true;
                        }
                        else if (GlobalComboIndex == cmbStudentName.Items.Count - 1)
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

        private void ClearControls()
        {
            txtStudentName.Text = "";
            txtCourseEnrolled.Text = "";
            txtAge.Text = "";

        }
        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmbStudentName.Visible = false;
            cmdCancelNewRecord.Enabled = true;

            cmdAddNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            ClearControls();
            txtStudentName.Select();
            txtStudentName.Focus();
        }

        private void cmdSearchCustomer_Click(object sender, EventArgs e)
        {

        }

        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {

        }

        private void PopulateEnrollmentDetails()
        {

        }

        public DataRow GetEnrollment(int StudentId)
        {
            dsEnrollmentMaster = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtFirst = new DataTable();
            DataTable dtLast = new DataTable();

            string sql;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (conn)
            {

                string sql1 = "select * from EnrollmentMaster where StudentId = " + StudentId + " order by EnrollmentId";

                string sql2 = "select * from EnrollmentMaster order by StudentId";

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql1, connSQL))
                {
                    cmd.Parameters.AddWithValue("StudentId", StudentId);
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
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql1, connSQL))
                {
                    cmd.Parameters.AddWithValue("StudentId", StudentId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql1, connSQL);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);

                        adapterAll.Fill(dsEnrollmentMaster, "EnrollmentMaster");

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

        public DataRow GetSubjectCodeDetails(int EnrollmentId)
        {
            dsSubjectCode = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtFirst = new DataTable();
            DataTable dtLast = new DataTable();

            string sql;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (conn)
            {

                string sql1 = "select SubjectCodeMaster.* from EnrollmentMaster,SubjectCodeMaster where EnrollmentMaster.SubjectCode = SubjectCodeMaster.SubjectCode and EnrollmentId = " + EnrollmentId + " order by SubjectCodeMaster.SubjectCode";

                //string sql2 = "select * from EnrollmentMaster order by SubjectCode";

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql1, connSQL))
                {
                    cmd.Parameters.AddWithValue("SubjectCode", EnrollmentId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        //conn.Open();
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
                        conn.Close();
                    }
                }
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql1, connSQL))
                {
                    cmd.Parameters.AddWithValue("SubjectCode", EnrollmentId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql1, connSQL);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);

                        adapterAll.Fill(dsSubjectCode, "SubjectCode");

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

        private void PopulateEnrollment()
        {
            try
            {
                dgvEnrollmentMaster.DataSource = null;

                dgvSubjectCodeDetails.DataSource = null;

                dgvEnrollmentMaster.Rows.Clear();

                dgvSubjectCodeDetails.Rows.Clear();

                StudentComboPopulateFlag = false;

                //cmbStudentName.SelectedValue = dgvStudentMaster.CurrentCell.RowIndex; 

                //Application.DoEvents();

                cmbStudentName.SelectedIndex = dgvStudentMaster.SelectedRows[0].Index;

                GetEnrollment(Convert.ToInt32(cmbStudentName.SelectedValue.ToString()));

                if (dsEnrollmentMaster.Tables.Count > 0)
                {
                    dgvEnrollmentMaster.AutoGenerateColumns = true;
                    dgvEnrollmentMaster.DataSource = dsEnrollmentMaster;
                    dgvEnrollmentMaster.DataMember = dsEnrollmentMaster.Tables["EnrollmentMaster"].ToString();
                    dgvEnrollmentMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvEnrollmentMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

                    dgvEnrollmentMaster.Refresh();
                }

                //int rowIndex = objStudent.StudentId; 

                //dgvStudentMaster.MultiSelect = false;

                //dgvStudentMaster.Rows[rowIndex].Selected = true;

            }
            catch (Exception ex)
            {
                GC.Collect();

            }
        }
        private void dgvStudentMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //Application.DoEvents();

            dgvStudentMaster.Rows[e.RowIndex].Selected = true;

            //dgvStudentMaster.CurrentRow.Index = e.RowIndex;

            //dgvStudentMaster.SelectedRows[e.RowIndex - 1].Selected = true;

            //dgvStudentMaster.CurrentRow.Selected = true;

            //PopulateEnrollment();
        }

        private void RepopulateSavedValues()
        {

            drStudentMaster = GetStudent(true, Convert.ToInt32(StudentIdGenerated), "");
            PopulateStudentCombo();
        }



        private int FetchMaxStudentIdGenerated()
        {
            dsStudentIdgenerated = new DataSet();
 
            string sql = "Select Max(StudentId) as MaxId from StudentMaster";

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

        private void SaveStudentDetails(bool IsNewRecord)
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";
            SqlTransaction transaction;

            //transaction = connSQL.BeginTransaction();

            if (IsNewRecord == true)
            {
                StudentIdGenerated = FetchMaxStudentIdGenerated();
                InsertSQL = "Insert into StudentMaster (StudentId,IsDeleted,StudentName,StudentAge,Gender,CourseEnrolled,DateOfBirth) values (";
                if (chkIsDeleted.Checked == false)
                {
                    ValueSQL = ValueSQL + StudentIdGenerated + "," + 0 + ",'" + txtStudentName.Text.ToString() + "'," + txtAge.Text.ToString() + ",'" + cmbGender.Text.ToString() + "','" + txtCourseEnrolled.Text + "','" + dtpDateOfBirth.Value.ToShortDateString() + "')";
                    InsertSQL = InsertSQL + ValueSQL;
                }
                else
                {
                    ValueSQL = ValueSQL + StudentIdGenerated + "," + 1 + ",'" + txtStudentName.Text.ToString() + "'," + txtAge.Text.ToString() + ",'" + cmbGender.Text.ToString() + "','" + txtCourseEnrolled.Text + "','" + dtpDateOfBirth.Value.ToShortDateString() + "')";
                    InsertSQL = InsertSQL + ValueSQL;
                }

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (conn)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL))
                    {
                        cmd.ExecuteNonQuery();
                        //transaction.Commit();
                        conn.Close();
                    }
                }

            }
            else if (IsNewRecord == false)
            {
                if (chkIsDeleted.Checked == true)
                {
                    UpdateSQL = "Update StudentMaster set StudentName = '" + txtStudentName.Text.ToString() + "',IsDeleted = " + 1 + ",";
                    UpdateSQL = UpdateSQL + "StudentAge = " + txtAge.Text.ToString() + ",Gender = '" + cmbGender.Text.ToString() + "', CourseEnrolled = '" + txtCourseEnrolled.Text + "', DateOfBirth = '" + dtpDateOfBirth.Value.ToShortDateString() + "' where StudentId = " + cmbStudentName.SelectedValue;
                }
                else
                {
                    UpdateSQL = "Update StudentMaster set StudentName = '" + txtStudentName.Text.ToString() + "',IsDeleted = " + 0 + ",";
                    UpdateSQL = UpdateSQL + "StudentAge = " + txtAge.Text.ToString() + ",Gender = '" + cmbGender.Text.ToString() + "', CourseEnrolled = '" + txtCourseEnrolled.Text + "', DateOfBirth = '" + dtpDateOfBirth.Value.ToShortDateString() + "' where StudentId = " + cmbStudentName.SelectedValue;
                }
                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (conn)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(UpdateSQL, connSQL))
                    {
                        cmd.ExecuteNonQuery();
                        //transaction.Commit();
                        conn.Close();
                    }
                }

            }

        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateStudentDetails() == true)
            {
                if (cmdAddNewRecord.Enabled == true)
                {
                    SaveStudentDetails(false);
                }
                else
                {
                    SaveStudentDetails(true);
                }
                RepopulateFlag = true;
                StudentComboPopulateFlag = true;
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
                    MessageBox.Show(this, "The Student Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtStudentName.Focus();
                }

                cmbStudentName.Visible = true;
            }
        }

        private void cmdFacultyMaster_Click(object sender, EventArgs e)
        {
            frmSubjectFacultyMaster frm = new frmSubjectFacultyMaster();

            frm.ShowDialog();
        }

        private void frmStudentMaster_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }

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

        private void cmdAddNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdAddNewRecord.Enabled == false)
            {
                // Set the background color to red
                cmdAddNewRecord.BackColor = System.Drawing.Color.MistyRose;

            }
            else
            {
                cmdNextRecord.Enabled = true;
                cmdNextRecord_EnabledChanged(sender, e);
                cmdCancelNewRecord.Enabled = true;

                // Set the background color to a default or different color when enabled
                cmdAddNewRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdFirstRecord_EnabledChanged(object sender, EventArgs e)
        {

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

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmbStudentName.Enabled = true;
            cmbStudentName.Visible = true;
            cmdCancelNewRecord.Enabled = false;
            cmdAddNewRecord.Enabled = true;
            StudentComboPopulateFlag = false;
            txtStudentName.Text = "";

            if (cmbStudentName.Items.Count > 0)
            {
                cmbStudentName_SelectedIndexChanged(sender, e);
                cmdSaveNewRecord.Enabled = true;
            }
            else
            {
                cmdSaveNewRecord.Enabled = false;
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
            //cmdPrevRecord.Enabled = OldPrevButtonState;
            //cmdNextRecord.Enabled = OldNextButtonState;
            cmdFirstRecord.Focus();
        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {
            if (cmbStudentName.Items.Count > 1 && cmbStudentName.SelectedIndex > 0)
            {
                cmbStudentName.SelectedIndex = cmbStudentName.SelectedIndex - 1;
                if (cmbStudentName.SelectedIndex == 0)
                {
                    cmdPrevRecord.Enabled = false;
                    cmdNextRecord.Enabled = true;

                }
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;

            PopulateEnrollment();
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbStudentName.Items.Count > 1 && cmbStudentName.SelectedIndex < cmbStudentName.Items.Count - 1)
            {
                cmbStudentName.SelectedIndex = cmbStudentName.SelectedIndex + 1;
                if (cmbStudentName.SelectedIndex == cmbStudentName.Items.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                    cmdPrevRecord.Enabled = true;

                }

            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;

            PopulateEnrollment();

            //cmbStudentName_SelectedIndexChanged(sender, e);
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbStudentName.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;

            PopulateEnrollment();

            //cmbStudentName_SelectedIndexChanged(sender, e);
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbStudentName.SelectedIndex = cmbStudentName.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;

            int rowIndex = objStudent.StudentId - 1; // Example: Third row

            dgvStudentMaster.MultiSelect = false;

            PopulateEnrollment();

            //cmbStudentName_SelectedIndexChanged(sender, e); 
        }

        private void dgvStudentMaster_RowErrorTextChanged(object sender, DataGridViewRowEventArgs e)
        {

        }

        private void dgvEnrollmentMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (StudentComboPopulateFlag == true)
                {
                    return;
                }

                dgvSubjectCodeDetails.DataSource = null;

                dgvSubjectCodeDetails.Rows.Clear();

                //StudentComboPopulateFlag = true;

                GetSubjectCodeDetails(Convert.ToInt32(dgvEnrollmentMaster.Rows[e.RowIndex].Cells[0].Value.ToString()));

                if (dsSubjectCode.Tables.Count > 0)
                {
                    dgvSubjectCodeDetails.AutoGenerateColumns = true;
                    dgvSubjectCodeDetails.DataSource = dsSubjectCode;
                    dgvSubjectCodeDetails.DataMember = dsSubjectCode.Tables["SubjectCode"].ToString();
                    dgvSubjectCodeDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvSubjectCodeDetails.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

                    dgvSubjectCodeDetails.Refresh();
                }


                //cmbStudentName_SelectedIndexChanged(sender, e);
            }
            catch (Exception ex)
            {
                GC.Collect();

            }

        }

        private void cmdSubjectCodeMaster_Click(object sender, EventArgs e)
        {
            frmSubjectCodeMaster frm = new frmSubjectCodeMaster();

            frm.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlScroll_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvStudentMaster_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void dgvStudentMaster_SelectionChanged(object sender, EventArgs e)
        {
            //int rowIndex = objStudent.StudentId; 

            //dgvStudentMaster.MultiSelect = false;

            //dgvStudentMaster.Rows[rowIndex].Selected = true;

            StudentComboPopulateFlag = false;

            PopulateEnrollment();
        }
    }
}
