using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using static projStudentEnrollment.Student;

namespace projStudentEnrollment
{
    public partial class frmAddNewEnrollmentMaster : Form
    {
        ConnectionPooling objConn = new ConnectionPooling();

        EnrollmentMaster objEnrollment = new EnrollmentMaster();

        StudentMaster objStudent = new StudentMaster();

        SubjectCodeMaster objSubjectCode = new SubjectCodeMaster();

        SubjectFacultyMaster objSubjectFaculty = new SubjectFacultyMaster();

        OleDbConnection conn = new OleDbConnection();

        SqlConnection connSQL = new SqlConnection();

        bool PopGridFlag = false;

        Boolean EnrollmentComboPopulateFlag = false;

        DataSet dsEnrollmentIdgenerated = new DataSet();

        DataSet dsUniqueEnrollment = new DataSet();

        DataSet dsMaxAssignment = new DataSet();

        int MaxAssignment;

        DataSet dsAllEnrollment = new DataSet();

        public static int AddEnrollmentId;

        private Boolean ComboPopulateFlag = false;
        private Boolean IsDeleted = false;

        private int GlobalComboIndex;

        public DataSet dsEnrollmentMaster;
        public DataSet dsStudentMaster;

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
        public frmAddNewEnrollmentMaster()
        {
            InitializeComponent();
        }

        private void frmAddNewEnrollmentMaster_Load(object sender, EventArgs e)
        {
            txtNewEnrollment.Text = AddEnrollmentId.ToString();
            PopulateAllStudents();
            cmbStudentName_SelectedIndexChanged(sender, e);
            PopulateAllSubjects();
            PopulateAllFaculty();
            cmbStudentName.Enabled = true;
            cmbSubjectName.Enabled = true;
            cmbFacultyName.Enabled = true;
        }

        private void PopulateAllFaculty()
        {
            string sql = "";

            if (cmbFacultyName.Items.Count > 0)
            {
                return;
            }

            sql = "SELECT SubjectFacultyMaster.FacultyId,SubjectFacultyMaster.FacultyName FROM SubjectFacultyMaster,EnrollmentMaster where SubjectFacultyMaster.FacultyId = EnrollmentMaster.FacultyId order by SubjectFacultyMaster.FacultyName";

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

        private void PopulateAllSubjects()
        {

            string sql = "Select distinct * from SubjectCodeMaster order by SubjectName";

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

        private void PopulateAllStudents()
        {
            string sql = "SELECT StudentMaster.StudentId,StudentMaster.StudentName FROM StudentMaster order by StudentMaster.StudentName";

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

            if (cmbStudentName.Items.Count > 0)
            {
                cmbStudentName.SelectedIndex = 0;
            }

        }

        private void cmbStudentName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboPopulateFlag == true)
            {
                txtStudentId.Text = cmbStudentName.SelectedValue.ToString();

                return;
            }
            else
            {
                if (cmbStudentName.SelectedValue == null)
                {
                    return;
                }
                txtStudentId.Text = cmbStudentName.SelectedValue.ToString();

            }

            PopulateSubject();

            if (cmbSubjectName.Items.Count > 0)
            {
                cmbSubjectName.SelectedIndex = 0;

                cmbSubjectName_SelectedIndexChanged(sender, e);

                PopulateFaculty();

                //PopulateBoyceCoddNormalForm();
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

        private void PopulateFaculty()
        {
            string sql = "";

            sql = "SELECT distinct FacultyId,FacultyName FROM SubjectCodeMaster where SubjectCode = " + cmbSubjectName.SelectedValue + " order by FacultyName";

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
        //private void PopulateBoyceCoddNormalForm()
        //{
        //    string sql = "Select StudentName,FacultyName,MaximumMarks,SecuredMarks,SubjectName from EnrollmentMaster where EnrollmentId = " + Convert.ToInt32(txtNewEnrollment.Text.ToString()) + " and SubjectCode = " + cmbSubjectName.SelectedValue + " and ";
        //    sql = sql + "StudentId = " + cmbStudentName.SelectedValue + " and FacultyId = " + Convert.ToInt32(txtFacultyId.Text) + "";

        //    DataSet dsPopulateMarks = new DataSet();

        //    if (dsPopulateMarks.Tables.Count > 0)
        //    {
        //        dsPopulateMarks.Tables[0].Rows.Clear();
        //    }

        //    if (conn.State == ConnectionState.Closed)
        //    {
        //        conn = objConn.ConnectDB();
        //        conn.Open();
        //    }

        //    SqlDataAdapter dadapter = new SqlDataAdapter(sql, conn);

        //    dadapter.Fill(dsPopulateMarks, "EnrollmentDetails");

        //    for (int j = 0; j < dgvEnrollmentMaster.Rows.Count; j++)
        //    {
        //        if (dgvEnrollmentMaster.Rows[j].Cells["StudentName"].Value.ToString() == dsPopulateMarks.Tables[0].Rows[0]["StudentName"].ToString() && dgvEnrollmentMaster.Rows[j].Cells["FacultyName"].Value.ToString() == dsPopulateMarks.Tables[0].Rows[0]["FacultyName"].ToString() && dgvEnrollmentMaster.Rows[j].Cells["SubjectName"].Value.ToString() == dsPopulateMarks.Tables[0].Rows[0]["SubjectName"].ToString())
        //        {
        //            PopGridFlag = false;

        //            dgvEnrollmentMaster.Rows[j].Selected = true;

        //            PopGridFlag = false;

        //            break;
        //        }

        //    }

        //}

        private void PopulateSubject()
        {

            //objEnrollment.EnrollmentId = Convert.ToInt32(txtNewEnrollment.Text.ToString());

            string sql = "";

            sql = "Select distinct SubjectName,SubjectCode from SubjectCodeMaster order by SubjectCode,SubjectName";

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

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private bool SaveEnrollmentDetails()
        {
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

            objEnrollment.EnrollmentId = Convert.ToInt32(txtNewEnrollment.Text.ToString());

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
            {
                using (var writer = XmlWriter.Create(stream, settings))
                {
                    var serializer = new XmlSerializer(typeof(Student));
                    serializer.Serialize(writer, objNestedStudent, emptyNamespaces);
                }
                xml = stream.ToString();
            }

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            const string insertSql = @"INSERT INTO EnrollmentMaster
                (EnrollmentId, StudentId, StudentName, SubjectCode, SubjectName, FacultyId, FacultyName,
                 TotalMarks, SecuredMarks, EnrollmentIdDet)
                SELECT @EnrollmentId, @StudentId, @StudentName, @SubjectCode, @SubjectName, @FacultyId, @FacultyName,
                       @TotalMarks, @SecuredMarks, @EnrollmentIdDet
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM EnrollmentMaster WITH (UPDLOCK, HOLDLOCK)
                    WHERE EnrollmentId = @EnrollmentId
                )";

            using (connSQL)
            using (var command = new SqlCommand(insertSql, connSQL))
            {
                command.Parameters.Add("@EnrollmentId", SqlDbType.Int).Value = objEnrollment.EnrollmentId;
                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = objEnrollment.StudentId;
                command.Parameters.Add("@StudentName", SqlDbType.VarChar, 255).Value = objEnrollment.StudentName;
                command.Parameters.Add("@SubjectCode", SqlDbType.Int).Value = objEnrollmentSubjectCode.SubjectCode;
                command.Parameters.Add("@SubjectName", SqlDbType.VarChar, 255).Value = objEnrollmentSubjectCode.SubjectName;
                command.Parameters.Add("@FacultyId", SqlDbType.Int).Value = objEnrollmentSubjectFacultyMaster.FacultyId;
                command.Parameters.Add("@FacultyName", SqlDbType.VarChar, 255).Value = objEnrollmentSubjectFacultyMaster.FacultyName;
                command.Parameters.Add("@TotalMarks", SqlDbType.Int).Value = objEnrollmentSubjectCode.MaxMarks;
                command.Parameters.Add("@SecuredMarks", SqlDbType.Int).Value = objEnrollmentSubjectCode.SecuredMarks;
                command.Parameters.Add("@EnrollmentIdDet", SqlDbType.Xml).Value = xml;
                return command.ExecuteNonQuery() == 1;
            }
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateEnrollmentDetails() == true)
            {
                if (!SaveEnrollmentDetails())
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "That enrollment number is already in use. Close this form and open Add New Enrollment again.",
                            "Enrollment number in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                RepopulateFlag = true;
                EnrollmentComboPopulateFlag = true;

                //RepopulateSavedValues();

                RepopulateFlag = false;

                cmdSaveNewRecord.Enabled = true;

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Enrollment Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtStudentId.Focus();
                }

                cmbStudentName.Visible = true;
            }
        }

        
    }
}
