using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

namespace projStudentEnrollmentASP
{
    public partial class FacultyEnrollmentReport : System.Web.UI.Page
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

                PopulateAllFaculty();

            }
            //dgvStudentReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgvStudentReport.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);
        }

        private void PopulateAllFaculty()
        {
            string sql = "SELECT SubjectFacultyMaster.FacultyId,SubjectFacultyMaster.FacultyName FROM SubjectFacultyMaster order by FacultyName";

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
            cmbFacultyName.DataTextField = "FacultyName";
            cmbFacultyName.DataValueField = "FacultyId";
            ComboPopulateFlag = false;

            cmbFacultyName.DataBind();

            cmbFacultyName.SelectedIndex = 0;

        }
        private void ManipulateXML()
        {
            string sql1 = "";

            string sql2 = "";

            string sql3 = "";

            if (chkAllEnrollment.Checked == true)
            {
                sql3 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') like '" + cmbFacultyName.SelectedItem.Text.ToString() + "'";
            }
            else
            {
                sql3 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') like '" + cmbFacultyName.SelectedItem.Text.ToString() + "'";

                sql3 = sql3 + " and EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.Text.ToString() + "'";

            }

            DataTable dt = new DataTable();

            dgvFaculty.Columns.Clear();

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

            SqlDataAdapter dadapter1 = new SqlDataAdapter(sql3, connSQL);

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
                    var Student = (Student)serializer.Deserialize(reader);

                    ComboPopulateFlag = true;

                    for (int i = 0; i < Student.objStudentEnrollment.Count; i++)
                    {
                        dt.Rows.Add();
                        dt.Rows[m]["EnrollmentId"] = Student.objStudentEnrollment[i].EnrollmentId;
                        dt.Rows[m]["StudentId"] = Student.objStudentEnrollment[i].StudentId;
                        dt.Rows[m]["StudentName"] = Student.objStudentEnrollment[i].StudentName;
                        for (int j = 0; j < Student.objStudentEnrollment[i].objSubCode.Count; j++)
                        {
                            dt.Rows[m]["SubjectCode"] = Student.objStudentEnrollment[i].objSubCode[j].SubjectCode;
                            dt.Rows[m]["SubjectName"] = Student.objStudentEnrollment[i].objSubCode[j].SubjectName;

                            for (int k = 0; k < Student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty.Count; k++)
                            {
                                dt.Rows[m]["FacultyId"] = Student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyId;
                                dt.Rows[m]["FacultyName"] = Student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyName;
                            }

                            dt.Rows[m]["MaximumMarks"] = Student.objStudentEnrollment[i].objSubCode[j].MaxMarks;
                            dt.Rows[m]["SecuredMarks"] = Student.objStudentEnrollment[i].objSubCode[j].SecuredMarks;

                            //txtMaximumMarks.Text = dgvEnrollmentMaster.Rows[0]["MaximumMarks"].ToString();
                            //txtSecuredMarks.Text = dgvEnrollmentMaster.Rows[0]["SecuredMarks"].ToString();

                        }

                    }

                }
            }

            DataView dv = dt.DefaultView;

            // Force initial layout sort order by CustomerID
            dv.Sort = "EnrollmentId,FacultyId ASC";

            dgvFaculty.DataSource = dv;
            dgvFaculty.DataBind();

        }

        protected void Manipulate_Click(object sender, EventArgs e)
        {
            ManipulateXML();
        }
    }
}
 