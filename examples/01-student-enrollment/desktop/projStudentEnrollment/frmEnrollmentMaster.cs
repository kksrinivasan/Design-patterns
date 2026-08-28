using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;
using static projStudentEnrollment.Student;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace projStudentEnrollment
{
    public partial class frmEnrollmentMaster : Form
    {
        ConnectionPooling objConn = new ConnectionPooling();

        EnrollmentMaster objEnrollment = new EnrollmentMaster();

        StudentMaster objStudent = new StudentMaster();

        SubjectCodeMaster objSubjectCode = new SubjectCodeMaster();

        SubjectFacultyMaster objSubjectFaculty = new SubjectFacultyMaster();

        SqlConnection connSQL = new SqlConnection();

        bool PopGridFlag = false;

        Boolean EnrollmentComboPopulateFlag = false;

        DataSet dsEnrollmentIdgenerated = new DataSet();

        DataSet dsUniqueEnrollment = new DataSet();

        DataSet dsMaxAssignment = new DataSet();

        int MaxAssignment;

        DataSet dsAllEnrollment = new DataSet();

        private Boolean ComboPopulateFlag = false;
        private Boolean IsDeleted = false;

        private int GlobalComboIndex;

        public DataSet dsEnrollmentMaster;
        public DataSet dsStudentMaster;
        public DataSet dsManipulateXML;

        public DataSet dsPopulateAllSubjects;
        public DataSet dsEnrollmentIdGenerated;
        public string strEnrollmentMaster;
        public DataRow drStudentMaster;
        public DataSet dsPopulateGrid;
        public DataSet dsPopulateGrid2;
        public DataSet dsFacultyMaster;

        private bool SaveReleaseFlag;
        private bool RepopulateFlag;
        private bool OldPrevButtonState;
        private bool OldNextButtonState;

        public Boolean AddToExisitngEnrollment;

        public object Lakshmanan { get; private set; }

        public frmEnrollmentMaster()
        {
            InitializeComponent();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

            using (connSQL)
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
                                //pnlScroll.Enabled = false;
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

                        }
                    }
                    return dt.Rows[0];
                }

            }

        }
        public DataTable GetEnrollment(int EnrollmentId)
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

            string sql1 = "select * from EnrollmentMaster where EnrollmentId = " + EnrollmentId + " order by  EnrollmentId,StudentId,SubjectCode,FacultyId";

            string sql2 = "select * from EnrollmentMaster order by EnrollmentId";

            string sql3 = "select Max(EnrollmentId) as MaxAssignment from EnrollmentMaster";


            SqlTransaction transaction = connSQL.BeginTransaction();

            dsUniqueEnrollment.Tables.Clear();

            dsAllEnrollment.Tables.Clear();

            dsMaxAssignment.Tables.Clear();

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql1, connSQL))
            {
                cmd.Parameters.AddWithValue("EnrollmentId", EnrollmentId);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Transaction = transaction;

                    adapter.Fill(dsUniqueEnrollment);

                }
            }
            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql2, connSQL))
            {
                using (SqlDataAdapter adapterAll = new SqlDataAdapter(cmd))
                {
                    cmd.Transaction = transaction;

                    adapterAll.Fill(dsAllEnrollment, "EnrollmentMaster");
                }

            }
            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql3, connSQL))
            {
                using (SqlDataAdapter adapterAll = new SqlDataAdapter(cmd))
                {
                    cmd.Transaction = transaction;

                    adapterAll.Fill(dsMaxAssignment, "EnrollmentMaster");
                }

            }

            transaction.Commit();

            if (dsUniqueEnrollment.Tables[0].Rows.Count == 0)
            {
                return null;
            }

            MaxAssignment = Convert.ToInt32(dsMaxAssignment.Tables[0].Rows[0]["MaxAssignment"].ToString()) + 1;

            return dsUniqueEnrollment.Tables[0];

        }

        private void AssignNewValuesToAllControls()
        {
            //ComboPopulateFlag = true;

            dgvEnrollmentMaster.AllowUserToAddRows = false;
            dgvEnrollmentMaster.MultiSelect = false;
            dgvEnrollmentMaster.DataSource = null;

            dgvEnrollmentMaster.Rows.Clear();

            dgvEnrollmentMaster.AutoGenerateColumns = false;

            string sql = "SELECT distinct(EnrollmentId) FROM EnrollmentMaster order by EnrollmentId";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "EnrollmentDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (dsPopulateGrid.Tables[0].Rows.Count >= 1)
            {

                //ComboPopulateFlag = true;

                //cmbEnrollment.DataSource = dsPopulateGrid.Tables["EnrollmentDetails"];
                //cmbEnrollment.DisplayMember = "EnrollmentId";
                //cmbEnrollment.ValueMember = "EnrollmentId";

                //cmbEnrollment.SelectedIndex = 0;

                //cmdAddNewRecord.Enabled = true;

                //ComboPopulateFlag = false;

                int selectedKey = Convert.ToInt32(cmbEnrollment.SelectedValue.ToString());

                DataTable dtEnrollment = new DataTable();

                dtEnrollment = GetEnrollment(selectedKey);

                dgvEnrollmentMaster.Columns.Clear();
                dgvEnrollmentMaster.Rows.Clear();

                dgvEnrollmentMaster.Columns.Add("EnrollmentId", "EnrollmentId");
                dgvEnrollmentMaster.Columns.Add("StudentId", "StudentId");
                dgvEnrollmentMaster.Columns.Add("StudentName", "StudentName");
                dgvEnrollmentMaster.Columns.Add("SubjectCode", "SubjectCode");
                dgvEnrollmentMaster.Columns.Add("SubjectName", "SubjectName");
                dgvEnrollmentMaster.Columns.Add("FacultyId", "FacultyId");
                dgvEnrollmentMaster.Columns.Add("FacultyName", "FacultyName");
                dgvEnrollmentMaster.Columns.Add("MaximumMarks", "MaximumMarks");
                dgvEnrollmentMaster.Columns.Add("SecuredMarks", "SecuredMarks");

                //int StudentNameSelectedValue = 0;

                //int SubjectNameSelectedValue = 0;

                //int cmbFacultyNameSelectedValue = 0;

                for (int m = 0; m < dtEnrollment.Rows.Count; m++)
                {
                    string strEnrollmentMaster = "";

                    strEnrollmentMaster = dtEnrollment.Rows[m]["EnrollmentIdDet"].ToString();

                    var serializer = new XmlSerializer(typeof(Student));

                    using (var reader = new StringReader(strEnrollmentMaster))
                    {
                        var student = (Student)serializer.Deserialize(reader);

                        ComboPopulateFlag = true;

                        for (int i = 0; i < student.objStudentEnrollment.Count; i++)
                        {
                            dgvEnrollmentMaster.Rows.Add();
                            dgvEnrollmentMaster.Rows[m].Cells["EnrollmentId"].Value = student.objStudentEnrollment[i].EnrollmentId;
                            dgvEnrollmentMaster.Rows[m].Cells["StudentId"].Value = student.objStudentEnrollment[i].StudentId;
                            dgvEnrollmentMaster.Rows[m].Cells["StudentName"].Value = student.objStudentEnrollment[i].StudentName;

                            for (int j = 0; j < student.objStudentEnrollment[i].objSubCode.Count; j++)
                            {
                                dgvEnrollmentMaster.Rows[m].Cells["SubjectCode"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectCode;
                                dgvEnrollmentMaster.Rows[m].Cells["SubjectName"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectName;

                                for (int k = 0; k < student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty.Count; k++)
                                {
                                    dgvEnrollmentMaster.Rows[m].Cells["FacultyId"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyId;
                                    dgvEnrollmentMaster.Rows[m].Cells["FacultyName"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyName;
                                }

                                dgvEnrollmentMaster.Rows[m].Cells["MaximumMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].MaxMarks;
                                dgvEnrollmentMaster.Rows[m].Cells["SecuredMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].SecuredMarks;

                                txtMaximumMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["MaximumMarks"].Value.ToString();
                                txtSecuredMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["SecuredMarks"].Value.ToString();

                            }

                        }

                        dgvEnrollmentMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        dgvEnrollmentMaster.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

                    }
                }

                if (cmdAddExisitingEnrollment.Enabled == true)
                {
                    cmbStudentName.Enabled = false;
                    cmbSubjectName.Enabled = false;
                    cmbFacultyName.Enabled = false;
                }

                if (cmdAddNewRecord.Enabled == true)
                {
                    cmbStudentName.Enabled = false;
                    cmbSubjectName.Enabled = false;
                    cmbFacultyName.Enabled = false;
                }

                ComboPopulateFlag = true;

                PopulateStudent();

                cmbStudentName.Enabled = true;

                PopulateSubject();

                cmbSubjectName.Enabled = true;
                
                PopulateFaculty();

                cmbFacultyName.Enabled = true;

                txtSubjectCodeId.Text = dgvEnrollmentMaster.Rows[0].Cells["SubjectCode"].Value.ToString();

                txtStudentId.Text = dgvEnrollmentMaster.Rows[0].Cells["StudentId"].Value.ToString();

                txtFacultyId.Text = dgvEnrollmentMaster.Rows[0].Cells["FacultyId"].Value.ToString();

                cmbStudentName.SelectedValue = txtStudentId.Text;

                cmbFacultyName.SelectedValue = txtFacultyId.Text;

                cmbSubjectName.SelectedValue = txtSubjectCodeId.Text;

                ComboPopulateFlag = false;

                //cmdSaveNewRecord.Enabled = true;

            }
            else
            {
                cmdSaveNewRecord.Enabled = true;
                cmdDeleteRecord.Enabled = false;
            }
        }
        private void frmEnrollmentMaster_Load(object sender, EventArgs e)
        {
            ComboPopulateFlag = true;

            string sql = "SELECT distinct(EnrollmentId) FROM EnrollmentMaster order by EnrollmentId";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "EnrollmentDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (dsPopulateGrid.Tables[0].Rows.Count > 0)
            {

                cmbEnrollment.DataSource = dsPopulateGrid.Tables["EnrollmentDetails"];
                cmbEnrollment.DisplayMember = "EnrollmentId";
                cmbEnrollment.ValueMember = "EnrollmentId";

                cmbEnrollment.SelectedIndex = 0;

                cmdAddNewRecord.Enabled = true;

                ComboPopulateFlag = false;

                AssignNewValuesToAllControls();
            }
            else
            {
                cmbStudentName.Enabled = false;
                cmbFacultyName.Enabled = false;
                cmbSubjectName.Enabled = false;
                cmdDeleteRecord.Enabled = false;
                cmdAddExisitingEnrollment.Enabled = false;
            }
            //cmbEnrollment_SelectedIndexChanged(sender, e);
        }

        private void PopulateFaculty()
        {
            string sql = "";

            if (cmbSubjectName.SelectedValue == null)
            {
                return;
            }
            if (cmbEnrollment.SelectedValue == null)
            {
                return;
            }

            if (cmdAddExisitingEnrollment.Enabled == true)
            {
                sql = "SELECT distinct FacultyId,FacultyName FROM SubjectCodeMaster where SubjectCode = " + Convert.ToInt32(cmbSubjectName.SelectedValue) + ""; ; 
            }
            else if (cmdAddExisitingEnrollment.Enabled == false)
            {
                sql = "SELECT distinct FacultyId,FacultyName FROM EnrollmentMaster where EnrollmentId = " + cmbEnrollment.SelectedValue + "";
            }

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "FacultyDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            ComboPopulateFlag = true;
            cmbFacultyName.DataSource = dsPopulateGrid.Tables["FacultyDetails"];
            cmbFacultyName.DisplayMember = "FacultyName";
            cmbFacultyName.ValueMember = "FacultyId";
            ComboPopulateFlag = false;

            if (cmbFacultyName.Items.Count > 0)
            {
                cmbFacultyName.SelectedIndex = 0;

                txtFacultyId.Text = cmbFacultyName.SelectedValue.ToString();
            }

        }

        private void PopulateAllFaculty()
        {
            string sql = "";

            if (cmbFacultyName.Items.Count > 0)
            {
                return;
            }

            if (cmbEnrollment.SelectedValue == null)
            {
                sql = "SELECT SubjectFacultyMaster.FacultyId,SubjectFacultyMaster.FacultyName FROM SubjectFacultyMaster,EnrollmentMaster where SubjectFacultyMaster.FacultyId = EnrollmentMaster.FacultyId";
            }
            else
            {
                sql = "SELECT SubjectFacultyMaster.FacultyId,SubjectFacultyMaster.FacultyName FROM SubjectFacultyMaster,EnrollmentMaster where SubjectFacultyMaster.FacultyId = EnrollmentMaster.FacultyId and EnrollmentId = " + cmbEnrollment.SelectedValue + "";
            }

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "FacultyDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            ComboPopulateFlag = true;
            cmbFacultyName.DataSource = dsPopulateGrid.Tables["FacultyDetails"];
            cmbFacultyName.DisplayMember = "FacultyName";
            cmbFacultyName.ValueMember = "FacultyId";
            ComboPopulateFlag = false;

            if (dsPopulateGrid.Tables["FacultyDetails"].Rows.Count > 0)
            {
                cmbFacultyName.SelectedIndex = 0;

                txtFacultyId.Text = cmbFacultyName.SelectedValue.ToString();
            }

        }
        private void PopulateStudent()
        {
            string sql = "";

            //if (cmdAddExisitingEnrollment.Enabled == true)
            //{
            //    sql = "SELECT distinct StudentId,StudentName from StudentMaster order by StudentName";
            //}
            //else
            {
                if (cmbEnrollment.Text == "")
                {
                    return;

                }

                sql = "SELECT distinct StudentId,StudentName FROM EnrollmentMaster where EnrollmentId = " + Convert.ToInt32(cmbEnrollment.Text.ToString()) + " order by StudentId";
            }

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "StudentDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            ComboPopulateFlag = true;
            cmbStudentName.DataSource = dsPopulateGrid.Tables["StudentDetails"];
            cmbStudentName.DisplayMember = "StudentName";
            cmbStudentName.ValueMember = "StudentId";
            ComboPopulateFlag = false;

            //cmbStudentName.SelectedIndex = 0;

            if (cmbStudentName.Items.Count > 0)
            {
                //cmbStudentName.SelectedIndex = 0;

                //txtStudentId.Text = cmbStudentName.SelectedValue.ToString();
            }

        }
        private void PopulateAllSubjects()
        {

            string sql = "Select distinct * from SubjectCodeMaster";

            dsPopulateAllSubjects = new DataSet();

            if (dsPopulateAllSubjects.Tables.Count > 0)
            {
                dsPopulateAllSubjects.Tables[0].Rows.Clear();
            }

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateAllSubjects, "SubjectDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            ComboPopulateFlag = true;

            cmbSubjectName.ValueMember = "SubjectCode";
            cmbSubjectName.DisplayMember = "SubjectName";
            cmbSubjectName.DataSource = dsPopulateAllSubjects.Tables["SubjectDetails"];

            ComboPopulateFlag = false;

            if (dsPopulateAllSubjects.Tables["SubjectDetails"].Rows.Count > 0)
            {
                cmbSubjectName.SelectedIndex = 0;
            }

            //cmbSubjectName_SelectedIndexChanged(sender, e);

        }
        private void PopulateSubject()
        {
            if (cmbEnrollment.Text == "") // || cmdAddNewRecord.Enabled == false)
            {
                return;
            }

            objEnrollment.EnrollmentId = Convert.ToInt32(cmbEnrollment.Text.ToString());

            string sql = "";
                
            sql = "Select distinct SubjectName,SubjectCode from SubjectCodeMaster order by SubjectCode,SubjectName";
            
            //sql = "Select distinct SubjectName,SubjectCode from EnrollmentMaster where EnrollmentId = " + objEnrollment.EnrollmentId + " and StudentId = " + cmbStudentName.SelectedValue + " order by SubjectCode,SubjectName";
            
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

            dadapter.Fill(dsPopulateGrid2, "SubjectDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            ComboPopulateFlag = true;
            cmbSubjectName.DataSource = dsPopulateGrid2.Tables["SubjectDetails"];
            cmbSubjectName.DisplayMember = "SubjectName";
            cmbSubjectName.ValueMember = "SubjectCode";
            ComboPopulateFlag = false;

            //cmbStudentName.SelectedIndex = 0;

            if (cmbSubjectName.Items.Count > 0)
            {
                cmbSubjectName.SelectedIndex = 0;

                txtSubjectCodeId.Text = cmbSubjectName.SelectedValue.ToString();
            }

        }
        private void cmbEnrollment_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (GlobalComboIndex == 0)
            //{
            //    cmdPrevRecord.Enabled = false;
            //    cmdNextRecord.Enabled = true;
            //}

            if (ComboPopulateFlag == true)
            {
                cmdAddNewRecord.Enabled = true;
                cmdAddExisitingEnrollment.Enabled = true;
                return;
            }
            AssignNewValuesToAllControls();

        }

        private void PopulateBoyceCoddNormalForm()
        {
            if (cmbEnrollment.SelectedValue != null)
            {
                string sql = "Select EnrollmentIdDet from EnrollmentMaster where EnrollmentId = " + cmbEnrollment.SelectedValue + " and SubjectCode = " + cmbSubjectName.SelectedValue + " and ";
                sql = sql + "StudentId = " + cmbStudentName.SelectedValue + " and FacultyId = " + Convert.ToInt32(txtFacultyId.Text) + "";

                DataSet dsPopulateMarks = new DataSet();

                if (dsPopulateMarks.Tables.Count > 0)
                {
                    dsPopulateMarks.Tables[0].Rows.Clear();
                }

                connSQL.Close();

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (connSQL)
                {

                    //SqlTransaction transaction = connSQL.BeginTransaction();

                    SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

                    dadapter.Fill(dsPopulateMarks, "EnrollmentDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                    if (dsPopulateMarks.Tables[0].Rows.Count == 0)
                    {
                        return;
                    }

                    string strEnrollmentDet = dsPopulateMarks.Tables["EnrollmentDetails"].Rows[0]["EnrollmentIdDet"].ToString();

                    var serializer = new XmlSerializer(typeof(Student));

                    using (var reader = new StringReader(strEnrollmentDet))
                    {
                        var student = (Student)serializer.Deserialize(reader);

                        ComboPopulateFlag = true;

                        for (int j = 0; j < dgvEnrollmentMaster.Rows.Count; j++)
                        {
                            for (int i = 0; i < student.objStudentEnrollment.Count; i++)
                            {
                                if (dgvEnrollmentMaster.Rows[j].Cells["StudentName"].Value.ToString() == student.objStudentEnrollment[i].StudentName && dgvEnrollmentMaster.Rows[j].Cells["FacultyName"].Value.ToString() == student.objStudentEnrollment[i].objSubCode[0].objSubjectFaculty[0].FacultyName && dgvEnrollmentMaster.Rows[j].Cells["SubjectName"].Value.ToString() == student.objStudentEnrollment[i].objSubCode[0].SubjectName.ToString())
                                {
                                    PopGridFlag = false;

                                    dgvEnrollmentMaster.Rows[j].Selected = true;

                                    PopGridFlag = false;

                                    break;
                                }
                            }
                        }

                    }

                }
            }
        }

        private void cmbSubjectName_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSubjectCodeId.Text = cmbSubjectName.SelectedValue.ToString();

            if (ComboPopulateFlag == true)
            {
                return;
            }

            //PopulateStudent();

            PopulateFaculty();

            //PopulateBoyceCoddNormalForm();

        }

        private void cmbStudentName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (ComboPopulateFlag == true)
            {
                txtStudentId.Text = cmbStudentName.SelectedValue.ToString();

                return;
            }
            //else
            //{
                //txtStudentId.Text = cmbStudentName.SelectedValue.ToString();

            //}

            PopulateSubject();

            if (cmdAddExisitingEnrollment.Enabled == true)
            {
                if (cmbSubjectName.Items.Count > 0)
                {
                    cmbSubjectName.SelectedIndex = 0;

                    cmbSubjectName_SelectedIndexChanged(sender, e);

                    PopulateFaculty();

                    PopulateBoyceCoddNormalForm();
                }
            }

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            if (cmbEnrollment.Items.Count > 0)
            {
                cmbEnrollment.SelectedIndex = 0;
                cmdPrevRecord.Enabled = false;
                cmdNextRecord.Enabled = true;

                if (dgvEnrollmentMaster.Rows.Count > 0)
                {
                    dgvEnrollmentMaster.Rows[0].Selected = true;
                }
            }
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbEnrollment.Items.Count > 1 && cmbEnrollment.SelectedIndex < cmbEnrollment.Items.Count - 1)
            {
                cmbEnrollment.SelectedIndex = cmbEnrollment.SelectedIndex + 1;
                if (cmbEnrollment.SelectedIndex == cmbEnrollment.Items.Count - 1)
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
            if (cmbEnrollment.Items.Count > 1 && cmbEnrollment.SelectedIndex > 0)
            {
                cmbEnrollment.SelectedIndex = cmbEnrollment.SelectedIndex - 1;
                if (cmbEnrollment.SelectedIndex == 0)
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
            cmbEnrollment.SelectedIndex = cmbEnrollment.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            //cmdAddNewRecord.Enabled = false;
            //cmdCancelNewRecord.Enabled = true;
            //cmbEnrollment.Enabled = false;
            //PopulateAllStudents();
            //cmbStudentName_SelectedIndexChanged(sender, e);
            //PopulateAllSubjects();
            //PopulateAllFaculty();
            //cmbStudentName.Enabled = true;
            //cmbSubjectName.Enabled = true;
            //cmbFacultyName.Enabled = true;

            int ShareStudentId = FetchMaxStudentIdGenerated();

            frmAddNewEnrollmentMaster.AddEnrollmentId = ShareStudentId;

            frmAddNewEnrollmentMaster frm = new frmAddNewEnrollmentMaster();

            frm.ShowDialog();

            RepopulateSavedValues();
        }
        private void PopulateAllStudents()
        {
            string sql = "SELECT StudentMaster.StudentId,StudentMaster.StudentName FROM StudentMaster order by StudentId";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "StudentDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            ComboPopulateFlag = true;
            cmbStudentName.DataSource = dsPopulateGrid.Tables["StudentDetails"];
            cmbStudentName.DisplayMember = "StudentName";
            cmbStudentName.ValueMember = "StudentId";
            ComboPopulateFlag = false;

            cmbStudentName.SelectedIndex = 0;

        }
        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction;

            string sql = "";

            sql = "Delete from EnrollmentMaster where EnrollmentId = " + cmbEnrollment.SelectedValue + " and SubjectCode = " + dgvEnrollmentMaster.Rows[dgvEnrollmentMaster.CurrentRow.Index].Cells["SubjectCode"].Value.ToString() + " and StudentId = " + dgvEnrollmentMaster.Rows[dgvEnrollmentMaster.CurrentRow.Index].Cells["StudentId"].Value.ToString() + " and FacultyId = " + dgvEnrollmentMaster.Rows[dgvEnrollmentMaster.CurrentRow.Index].Cells["FacultyId"].Value.ToString(); ;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            transaction = connSQL.BeginTransaction();
            using (connSQL)
            {
                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    connSQL.Close();
                }
            }

            RepopulateSavedValues();

            using (new BoldMessageBox(this))
            {
                MessageBox.Show(this, "This Record is Deleted successfully.", "Application No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaximumMarks.Focus();
            }
        }
        private void RepopulateSavedValues()
        {

            ComboPopulateFlag = true;

            string sql = "SELECT distinct(EnrollmentId) FROM EnrollmentMaster order by EnrollmentId";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "EnrollmentDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbEnrollment.DataSource = dsPopulateGrid.Tables["EnrollmentDetails"];
            cmbEnrollment.DisplayMember = "EnrollmentId";
            cmbEnrollment.ValueMember = "EnrollmentId";

            //cmbEnrollment.SelectedIndex = 0;

            PopulateStudent();

            PopulateSubject();

            PopulateFaculty();

            if (cmbEnrollment.Items.Count > 0)
            {
                cmbEnrollment.SelectedIndex = 0;

                ComboPopulateFlag = false;

                AssignNewValuesToAllControls();
            }            

        }

        private void ClearControls()
        {
            txtStudentId.Text = "";
            txtSubjectCodeId.Text = "";
            txtMaximumMarks.Text = "";
            txtSecuredMarks.Text = "";
        }
        private bool ValidateEnrollmentDetails()
        {
            if (txtMaximumMarks.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Maximum Marks cannot be Empty.", "Application No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaximumMarks.Focus();
                    return false;
                }
            }
            else if (txtSecuredMarks.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Secured Marks cannot be Empty.", "Customer Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSecuredMarks.Focus();
                    return false;
                }
            }

            return true;

        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateEnrollmentDetails() == true)
            {
                if (AddToExisitngEnrollment == true)
                {
                    SaveEnrollmentDetails(true);
                }
                else
                {
                    SaveEnrollmentDetails(false);
                }
                RepopulateFlag = true;
                EnrollmentComboPopulateFlag = true;
                RepopulateSavedValues();
                //AssignValuesToAllControls();
                RepopulateFlag = false;
                cmdAddNewRecord.Enabled = true;
                cmdCancelNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Enrollment Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtStudentId.Focus();
                }

                AddToExisitngEnrollment = false;
                cmbEnrollment.Enabled = true;
                cmbStudentName.Visible = true;
            }
        }

        private int FetchMaxStudentIdGenerated()
        {
            dsEnrollmentIdgenerated = new DataSet();
            string sql = "Select Max(EnrollmentId) from EnrollmentMaster";

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dsEnrollmentIdgenerated, "EnrollmentMaster");
                }
            }
            if (dsEnrollmentIdgenerated.Tables[0].Rows.Count > 0)
            {
                if (dsEnrollmentIdgenerated.Tables[0].Rows[0][0].ToString() != "")
                {
                    return Convert.ToInt32(dsEnrollmentIdgenerated.Tables[0].Rows[0][0].ToString()) + 1;
                }
                else
                {
                    return 1;
                }
            }
            return 1;
        }
        private void SaveEnrollmentDetails(bool IsNewRecord)
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";

            SqlTransaction sqlTransaction;

            int EnrollmentIdGenerated;

            if (AddToExisitngEnrollment == false)
            {
                EnrollmentIdGenerated = FetchMaxStudentIdGenerated();

            }
            else if (AddToExisitngEnrollment == true)
            {
                if (cmbEnrollment.Text.ToString() == null)
                {
                    EnrollmentIdGenerated = 1;
                }
                else
                {
                    EnrollmentIdGenerated = Convert.ToInt32(cmbEnrollment.Text.ToString());
                }
            }

            Student objNestedStudent = new Student();

            Enrollment objEnrollment = new Enrollment();

            Enrollment.SubjectCodeMaster objEnrollmentSubjectCode = new Enrollment.SubjectCodeMaster();

            Enrollment.SubjectCodeMaster.SubjectFacultyMaster objEnrollmentSubjectFacultyMaster = new Enrollment.SubjectCodeMaster.SubjectFacultyMaster();

            objEnrollmentSubjectCode.SubjectCode = Convert.ToInt32(cmbSubjectName.SelectedValue.ToString());

            objEnrollmentSubjectCode.SubjectName = cmbSubjectName.Text.ToString();

            objNestedStudent.StudentId = Convert.ToInt32(cmbStudentName.SelectedValue);

            objNestedStudent.StudentName = cmbStudentName.Text.ToString();

            objEnrollmentSubjectCode.SubjectName = cmbSubjectName.Text.ToString();

            objEnrollmentSubjectCode.MaxMarks = Convert.ToInt32(txtMaximumMarks.Text.ToString());

            objEnrollmentSubjectCode.SecuredMarks = Convert.ToInt32(txtSecuredMarks.Text.ToString());

            objEnrollment.EnrollmentId = Convert.ToInt32(cmbEnrollment.Text.ToString());

            objEnrollment.StudentId = Convert.ToInt32(cmbStudentName.SelectedValue.ToString());

            objEnrollment.StudentName = cmbStudentName.Text.ToString();

            objEnrollment.objSubCode = new List<Enrollment.SubjectCodeMaster>();

            objEnrollment.objSubCode.Add(objEnrollmentSubjectCode);

            objEnrollmentSubjectFacultyMaster.FacultyId = Convert.ToInt32(cmbFacultyName.SelectedValue);

            objEnrollmentSubjectFacultyMaster.FacultyName = cmbFacultyName.Text.ToString();

            objEnrollment.objSubCode[0].objSubjectFaculty = new List<Enrollment.SubjectCodeMaster.SubjectFacultyMaster>();

            objEnrollment.objSubCode[0].objSubjectFaculty.Add(objEnrollmentSubjectFacultyMaster);

            objNestedStudent.objStudentEnrollment = new List<Enrollment>();

            objNestedStudent.objStudentEnrollment.Add(objEnrollment);

            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

            var settings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
            };

            string xml;
            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializerOld = new XmlSerializer(objNestedStudent.GetType());
                serializerOld.Serialize(writer, objNestedStudent, emptyNamespaces);
                xml = stream.ToString();
            }

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            sqlTransaction = connSQL.BeginTransaction();

            if (IsNewRecord == true)
            {
                InsertSQL = "Insert into EnrollmentMaster (EnrollmentId,StudentId,StudentName,SubjectCode,SubjectName,FacultyId,FacultyName,TotalMarks,SecuredMarks,EnrollmentIdDet) values (" + objNestedStudent.objStudentEnrollment[0].EnrollmentId + "," + Convert.ToInt32(txtStudentId.Text.ToString()) + ",'" + cmbStudentName.Text.ToString() + "'," + Convert.ToInt32(txtSubjectCodeId.Text.ToString()) + ",'" + cmbSubjectName.Text.ToString() + "'," + Convert.ToInt32(txtFacultyId.Text.ToString()) + ",'" + cmbFacultyName.Text.ToString() + "'," + Convert.ToSingle(txtMaximumMarks.Text) + "," + Convert.ToSingle(txtSecuredMarks.Text) + ",'" + xml + "')";

                using (connSQL)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL, sqlTransaction))
                    {
                        cmd.ExecuteNonQuery();
                        sqlTransaction.Commit();
                        connSQL.Close();
                    }
                }
            }
            else if (IsNewRecord == false)
            {
                UpdateSQL = "Update EnrollmentMaster set TotalMarks = " + Convert.ToInt32(txtMaximumMarks.Text) + ",SecuredMarks = " + Convert.ToInt32(txtSecuredMarks.Text) + ", EnrollmentIdDet = '" + xml + "',StudentName = '" + cmbStudentName.Text + "',SubjectName = '" +cmbSubjectName.Text + "',FacultyName = '" + cmbFacultyName.Text + "' where StudentId = " + Convert.ToInt32(txtStudentId.Text.ToString()) + " and SubjectCode = " + Convert.ToInt32(txtSubjectCodeId.Text.ToString()) + " and FacultyId = " + Convert.ToInt32(txtFacultyId.Text.ToString()) + "";
                UpdateSQL = UpdateSQL + " and EnrollmentId = " + Convert.ToInt32(cmbEnrollment.SelectedValue.ToString()) + "";

                using (connSQL)
                {
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(UpdateSQL, connSQL, sqlTransaction))
                    {
                        cmd.ExecuteNonQuery();
                        sqlTransaction.Commit();
                        connSQL.Close();
                    }
                }
            }

        }

        private void cmbFacultyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFacultyName.SelectedValue != null)
            {
                txtFacultyId.Text = cmbFacultyName.SelectedValue.ToString();
            }
            if (ComboPopulateFlag == true)
            {
                return;
            }

            //PopulateStudent();

            //PopulateSubject();

            PopulateBoyceCoddNormalForm();

        }

        private void dgvEnrollmentMaster_AllowUserToAddRowsChanged(object sender, EventArgs e)
        {

        }

        private void dgvEnrollmentMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //AssignValuesToAllControls();

            if (dgvEnrollmentMaster.CurrentRow == null)
            {
                return;
            }

        }

        private void dgvEnrollmentMaster_SelectionChanged(object sender, EventArgs e)
        {
            if (ComboPopulateFlag == true || dgvEnrollmentMaster.CurrentRow == null)
            {
                return;
            }

            //ComboPopulateFlag = true;

            int i = dgvEnrollmentMaster.CurrentRow.Index;

            //cmbEnrollment.SelectedValue = dgvEnrollmentMaster.Rows[i].Cells["EnrollmentId"].Value.ToString();

            //cmbEnrollment.Refresh();

            cmbStudentName.SelectedValue = dgvEnrollmentMaster.Rows[i].Cells["StudentId"].Value.ToString();

            cmbStudentName.Refresh();

            //cmbSubjectName.SelectedValue = dgvEnrollmentMaster.Rows[i].Cells["SubjectCode"].Value.ToString();

            //cmbSubjectName.Refresh();

            //cmbFacultyName.SelectedValue = dgvEnrollmentMaster.Rows[i].Cells["FacultyId"].Value.ToString();

            //cmbFacultyName.Refresh();

            //cmbFacultyName_SelectedIndexChanged(sender, e);

            txtSubjectCodeId.Text = dgvEnrollmentMaster.Rows[i].Cells["SubjectCode"].Value.ToString();

            txtStudentId.Text = dgvEnrollmentMaster.Rows[i].Cells["StudentId"].Value.ToString();

            txtFacultyId.Text = dgvEnrollmentMaster.Rows[i].Cells["FacultyId"].Value.ToString();

            txtMaximumMarks.Text = dgvEnrollmentMaster.Rows[i].Cells["MaximumMarks"].Value.ToString();

            txtSecuredMarks.Text = dgvEnrollmentMaster.Rows[i].Cells["SecuredMarks"].Value.ToString();

            ComboPopulateFlag = false;
        }

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmbEnrollment.SelectedIndex = 0;

            cmbEnrollment_SelectedIndexChanged(sender, e);

            cmdAddNewRecord.Enabled = true;
        }

        private void cmdAddExisitingEnrollment_Click(object sender, EventArgs e)
        {
            AddToExisitngEnrollment = true;
            cmdAddNewRecord.Enabled = false;
            cmdCancelNewRecord.Enabled = true;
            cmbEnrollment.Enabled = false;
            PopulateAllStudents();
            //cmbStudentName_SelectedIndexChanged(sender, e);
            PopulateAllSubjects();
            PopulateAllFaculty();
            cmbStudentName.Enabled = true;
            cmbSubjectName.Enabled = true;
            cmbFacultyName.Enabled = true;
        }

        private void cmdExport_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            //    excel.Visible = true;
            //    Microsoft.Office.Interop.Excel.Workbook workbook = excel.Workbooks.Add(System.Reflection.Missing.Value);
            //    Microsoft.Office.Interop.Excel.Worksheet sheet1 = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets[1];
            //    int StartCol = 1;
            //    int StartRow = 1;
            //    int j = 0, i = 0;

            //    //Write Headers
            //    for (j = 0; j < dgvEnrollmentMaster.Columns.Count; j++)
            //    {
            //        Microsoft.Office.Interop.Excel.Range myRange = (Microsoft.Office.Interop.Excel.Range)sheet1.Cells[StartRow, StartCol + j];
            //        myRange.Value2 = dgvEnrollmentMaster.Columns[j].HeaderText;
            //    }

            //    StartRow++;

            //    //Write datagridview content
            //    for (i = 0; i < dgvEnrollmentMaster.Rows.Count; i++)
            //    {
            //        for (j = 0; j < dgvEnrollmentMaster.Columns.Count; j++)
            //        {
            //            try
            //            {
            //                Microsoft.Office.Interop.Excel.Range myRange = (Microsoft.Office.Interop.Excel.Range)sheet1.Cells[StartRow + i, StartCol + j];
            //                myRange.Value2 = dgvEnrollmentMaster[j, i].Value == null ? "" : dgvEnrollmentMaster[j, i].Value;
            //            }
            //            catch
            //            {
            //                ;
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}

            ExportToPDF(
                dgvEnrollmentMaster,
                CompanionPaths.GetOutputFile("StudentEnrollment", "Enrollment.pdf"));
           
        }

        // Example method to export DataGridView to PDF
        public void ExportToPDF(DataGridView dgv, string filePath)
        {
            PdfPTable pdfTable = new PdfPTable(dgv.Columns.Count);
            // Add header cells
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                pdfTable.AddCell(new Phrase(column.HeaderText));
            }
            // Add data rows
            foreach (DataGridViewRow row in dgv.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    pdfTable.AddCell(cell.Value?.ToString() ?? "");
                }
            }
            // Save to PDF
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                Document pdfDoc = new Document();
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();
                pdfDoc.Add(pdfTable);
                pdfDoc.Close();
            }


        }

        private void cmdExportPDF_Click(object sender, EventArgs e)
        {
            if (dgvEnrollmentMaster.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "Output.pdf";
                bool fileError = false;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (System.IO.File.Exists(sfd.FileName))
                    {
                        try
                        {
                            System.IO.File.Delete(sfd.FileName);
                        }
                        catch (IOException ex)
                        {
                            fileError = true;
                            MessageBox.Show("It wasn't possible to write the data to the disk." + ex.Message);
                        }
                    }
                    if (!fileError)
                    {
                        try
                        {
                            PdfPTable pdfTable = new PdfPTable(dgvEnrollmentMaster.Columns.Count);
                            pdfTable.DefaultCell.Padding = 3;
                            pdfTable.WidthPercentage = 100;
                            pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                            foreach (DataGridViewColumn column in dgvEnrollmentMaster.Columns)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                                pdfTable.AddCell(cell);
                            }

                            foreach (DataGridViewRow row in dgvEnrollmentMaster.Rows)
                            {
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    pdfTable.AddCell(cell.Value.ToString());
                                }
                            }

                            using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                            {
                                Document pdfDoc = new Document(PageSize.A3, 10f, 20f, 20f, 10f);
                                PdfWriter.GetInstance(pdfDoc, stream);
                                pdfDoc.Open();
                                pdfDoc.Add(pdfTable);
                                pdfDoc.Close();
                                stream.Close();
                            }

                            MessageBox.Show("Data Exported Successfully !!!", "Info");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error :" + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No Record To Export !!!", "Info");
            }
        }

        private void cmdManipulateXML_Click(object sender, EventArgs e)
        {

            string sql1 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') like 'Gupta'";

            string sql2 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/SubjectName)[1]', 'varchar(max)') like 'Statistical Mechanics'";

            DataSet dsManipulateXML1 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter1 = new SqlDataAdapter(sql1, connSQL);

            dadapter1.Fill(dsManipulateXML1, "EnrollmentDetails");

            DataSet dsManipulateXML2 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql2, connSQL);

            dadapter.Fill(dsManipulateXML2, "EnrollmentDetails");

            dsManipulateXML1.Merge(dsManipulateXML2);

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
    }
}
