using AjaxControlToolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

namespace projStudentEnrollmentASP
{
    public partial class StudentEnrollmentReport : System.Web.UI.Page
    {
        DataSet dsPopulateGrid;
        ConnectionPooling objConn = new ConnectionPooling();
        SqlConnection connSQL = new SqlConnection();
        Boolean ComboPopulateFlag;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ComboPopulateFlag = true;

                chkAllEnrollment.Checked = true;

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
                    cmbEnrollment.DataTextField = "EnrollmentId";
                    cmbEnrollment.DataValueField = "EnrollmentId";

                    cmbEnrollment.DataBind();

                    cmbEnrollment.SelectedIndex = 0;

                    ComboPopulateFlag = false;

                }

                PopulateAllStudents();

            }
            //dgvStudentReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgvStudentReport.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);
        }

        private void PopulateAllStudents()
        {
            string sql = "SELECT StudentMaster.StudentId,StudentMaster.StudentName FROM StudentMaster order by StudentName";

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
            cmbStudentName.DataTextField = "StudentName";
            cmbStudentName.DataValueField = "StudentId";
            ComboPopulateFlag = false;

            cmbStudentName.DataBind();

            cmbStudentName.SelectedIndex = 0;

        }
        private void ManipulateXML()
        {
            string sql1 = "";

            string sql2 = "";

            string sql3 = "";

            if (chkAllEnrollment.Checked == true)
            {
                sql1 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/StudentName)[1]', 'varchar(max)') like '" + cmbStudentName.SelectedItem.Text.ToString() + "'";

            }
            else
            {
                sql1 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/StudentName)[1]', 'varchar(max)') like '" + cmbStudentName.SelectedItem.Text.ToString() + "'";

                sql1 = sql1 + " and EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.SelectedItem.Text.ToString() + "'";

            }

            DataTable dt = new DataTable();

            dgvStudent.Columns.Clear();

            dt.Columns.Add("EnrollmentId", typeof(int));
            dt.Columns.Add("StudentId", typeof(int));
            dt.Columns.Add("StudentName", typeof(string));
            dt.Columns.Add("SubjectCode", typeof(int));
            dt.Columns.Add("SubjectName", typeof(string));
            dt.Columns.Add("FacultyId", typeof(int));
            dt.Columns.Add("FacultyName", typeof(string));
            dt.Columns.Add("MaximumMarks", typeof(int));
            dt.Columns.Add("SecuredMarks", typeof(int));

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

            for (int m = 0; m < dsManipulateXML1.Tables[0].Rows.Count; m++)
            {
                string strEnrollmentMaster = "";

                strEnrollmentMaster = dsManipulateXML1.Tables[0].Rows[m]["EnrollmentIdDet"].ToString();

                var serializer = new XmlSerializer(typeof(Student));

                using (var reader = new StringReader(strEnrollmentMaster))
                {
                    var student = (Student)serializer.Deserialize(reader);

                    ComboPopulateFlag = true;

                    for (int i = 0; i < student.objStudentEnrollment.Count; i++)
                    {
                        dt.Rows.Add();
                        dt.Rows[m]["EnrollmentId"] = student.objStudentEnrollment[i].EnrollmentId;
                        dt.Rows[m]["StudentId"] = student.objStudentEnrollment[i].StudentId;
                        dt.Rows[m]["StudentName"] = student.objStudentEnrollment[i].StudentName;
                        for (int j = 0; j < student.objStudentEnrollment[i].objSubCode.Count; j++)
                        {
                            dt.Rows[m]["SubjectCode"] = student.objStudentEnrollment[i].objSubCode[j].SubjectCode;
                            dt.Rows[m]["SubjectName"] = student.objStudentEnrollment[i].objSubCode[j].SubjectName;

                            for (int k = 0; k < student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty.Count; k++)
                            {
                                dt.Rows[m]["FacultyId"] = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyId;
                                dt.Rows[m]["FacultyName"] = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyName;
                            }

                            dt.Rows[m]["MaximumMarks"] = student.objStudentEnrollment[i].objSubCode[j].MaxMarks;
                            dt.Rows[m]["SecuredMarks"] = student.objStudentEnrollment[i].objSubCode[j].SecuredMarks;

                            //txtMaximumMarks.Text = dgvEnrollmentMaster.Rows[0]["MaximumMarks"].ToString();
                            //txtSecuredMarks.Text = dgvEnrollmentMaster.Rows[0]["SecuredMarks"].ToString();

                        }

                    }

                }
            }

            dgvStudent.DataSource = dt;
            dgvStudent.DataBind();

        }

        protected void Manipulate_Click(object sender, EventArgs e)
        {
            ManipulateXML();
        }
    }
}