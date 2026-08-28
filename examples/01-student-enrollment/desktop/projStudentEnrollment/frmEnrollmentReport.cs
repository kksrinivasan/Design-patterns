using iTextSharp.text;
using iTextSharp.text.pdf;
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
using System.Xml.Serialization;
using static projStudentEnrollment.Student;

namespace projStudentEnrollment
{
    public partial class frmEnrollmentReport : Form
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
        public frmEnrollmentReport()
        {
            InitializeComponent();
        }

        private void cmdManipulateXML_Click(object sender, EventArgs e)
        {
            string sql1 = "";

            string sql2 = "";

            string sql3 = "";

            if (chkEnrollment.Checked == true)
            {
                sql1 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/StudentName)[1]', 'varchar(max)') like '" + cmbStudentName.Text.ToString() + "'";

                sql2 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/SubjectName)[1]', 'varchar(max)') like '" + cmbSubjectName.Text.ToString() + "'";

                sql3 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') like '" + cmbFacultyName.Text.ToString() + "'";
            }
            else
            {
                sql1 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/StudentName)[1]', 'varchar(max)') like '" + cmbStudentName.Text.ToString() + "'";

                sql1 = sql1 + " and EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.Text.ToString() + "'";

                sql2 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/SubjectName)[1]', 'varchar(max)') like '" + cmbSubjectName.Text.ToString() + "'";

                sql2 = sql2 + " and EnrollmentIdDet.value('(/Student/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.Text.ToString() + "'";

                sql3 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') like '" + cmbFacultyName.Text.ToString() + "'";

                sql3 = sql3 + " and EnrollmentIdDet.value('(/Student/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.Text.ToString() + "'";

            }

            dgvStudent.Columns.Clear();
            dgvStudent.Rows.Clear();

            dgvStudent.Columns.Add("EnrollmentId", "EnrollmentId");
            dgvStudent.Columns.Add("StudentId", "StudentId");
            dgvStudent.Columns.Add("StudentName", "StudentName");
            dgvStudent.Columns.Add("SubjectCode", "SubjectCode");
            dgvStudent.Columns.Add("SubjectName", "SubjectName");
            dgvStudent.Columns.Add("FacultyId", "FacultyId");
            dgvStudent.Columns.Add("FacultyName", "FacultyName");
            dgvStudent.Columns.Add("MaximumMarks", "MaximumMarks");
            dgvStudent.Columns.Add("SecuredMarks", "SecuredMarks");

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

            DataSet dsManipulateXML3 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter3 = new SqlDataAdapter(sql3, connSQL);

            dadapter3.Fill(dsManipulateXML3, "EnrollmentDetails");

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
                        dgvStudent.Rows.Add();
                        dgvStudent.Rows[m].Cells["EnrollmentId"].Value = student.objStudentEnrollment[i].EnrollmentId;
                        dgvStudent.Rows[m].Cells["StudentId"].Value = student.objStudentEnrollment[i].StudentId;
                        dgvStudent.Rows[m].Cells["StudentName"].Value = student.objStudentEnrollment[i].StudentName;
                        for (int j = 0; j < student.objStudentEnrollment[i].objSubCode.Count; j++)
                        {
                            dgvStudent.Rows[m].Cells["SubjectCode"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectCode;
                            dgvStudent.Rows[m].Cells["SubjectName"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectName;

                            for (int k = 0; k < student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty.Count; k++)
                            {
                                dgvStudent.Rows[m].Cells["FacultyId"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyId;
                                dgvStudent.Rows[m].Cells["FacultyName"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyName;
                            }

                            dgvStudent.Rows[m].Cells["MaximumMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].MaxMarks;
                            dgvStudent.Rows[m].Cells["SecuredMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].SecuredMarks;

                            //txtMaximumMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["MaximumMarks"].Value.ToString();
                            //txtSecuredMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["SecuredMarks"].Value.ToString();

                        }

                    }

                    dgvStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvStudent.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

                }
            }

            dgvSubject.Columns.Clear();
            dgvSubject.Rows.Clear();

            dgvSubject.Columns.Add("EnrollmentId", "EnrollmentId");
            dgvSubject.Columns.Add("StudentId", "StudentId");
            dgvSubject.Columns.Add("StudentName", "StudentName");
            dgvSubject.Columns.Add("SubjectCode", "SubjectCode");
            dgvSubject.Columns.Add("SubjectName", "SubjectName");
            dgvSubject.Columns.Add("FacultyId", "FacultyId");
            dgvSubject.Columns.Add("FacultyName", "FacultyName");
            dgvSubject.Columns.Add("MaximumMarks", "MaximumMarks");
            dgvSubject.Columns.Add("SecuredMarks", "SecuredMarks");

            for (int m = 0; m < dsManipulateXML2.Tables[0].Rows.Count; m++)
            {
                string strEnrollmentMaster = "";

                strEnrollmentMaster = dsManipulateXML2.Tables[0].Rows[m]["EnrollmentIdDet"].ToString();

                var serializer = new XmlSerializer(typeof(Student));

                using (var reader = new StringReader(strEnrollmentMaster))
                {
                    var student = (Student)serializer.Deserialize(reader);

                    ComboPopulateFlag = true;

                    for (int i = 0; i < student.objStudentEnrollment.Count; i++)
                    {
                        dgvSubject.Rows.Add();
                        dgvSubject.Rows[m].Cells["EnrollmentId"].Value = student.objStudentEnrollment[i].EnrollmentId;
                        dgvSubject.Rows[m].Cells["StudentId"].Value = student.objStudentEnrollment[i].StudentId;
                        dgvSubject.Rows[m].Cells["StudentName"].Value = student.objStudentEnrollment[i].StudentName;
                        for (int j = 0; j < student.objStudentEnrollment[i].objSubCode.Count; j++)
                        {
                            dgvSubject.Rows[m].Cells["SubjectCode"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectCode;
                            dgvSubject.Rows[m].Cells["SubjectName"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectName;

                            for (int k = 0; k < student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty.Count; k++)
                            {
                                dgvSubject.Rows[m].Cells["FacultyId"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyId;
                                dgvSubject.Rows[m].Cells["FacultyName"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyName;
                            }

                            dgvSubject.Rows[m].Cells["MaximumMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].MaxMarks;
                            dgvSubject.Rows[m].Cells["SecuredMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].SecuredMarks;

                            //txtMaximumMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["MaximumMarks"].Value.ToString();
                            //txtSecuredMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["SecuredMarks"].Value.ToString();

                        }

                    }

                    dgvSubject.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvSubject.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

                }
            }

            dgvFaculty.Columns.Clear();
            dgvFaculty.Rows.Clear();

            dgvFaculty.Columns.Add("EnrollmentId", "EnrollmentId");
            dgvFaculty.Columns.Add("StudentId", "StudentId");
            dgvFaculty.Columns.Add("StudentName", "StudentName");
            dgvFaculty.Columns.Add("SubjectCode", "SubjectCode");
            dgvFaculty.Columns.Add("SubjectName", "SubjectName");
            dgvFaculty.Columns.Add("FacultyId", "FacultyId");
            dgvFaculty.Columns.Add("FacultyName", "FacultyName");
            dgvFaculty.Columns.Add("MaximumMarks", "MaximumMarks");
            dgvFaculty.Columns.Add("SecuredMarks", "SecuredMarks");

            for (int m = 0; m < dsManipulateXML3.Tables[0].Rows.Count; m++)
            {
                string strEnrollmentMaster = "";

                strEnrollmentMaster = dsManipulateXML3.Tables[0].Rows[m]["EnrollmentIdDet"].ToString();

                var serializer = new XmlSerializer(typeof(Student));

                using (var reader = new StringReader(strEnrollmentMaster))
                {
                    var student = (Student)serializer.Deserialize(reader);

                    ComboPopulateFlag = true;

                    for (int i = 0; i < student.objStudentEnrollment.Count; i++)
                    {
                        dgvFaculty.Rows.Add();
                        dgvFaculty.Rows[m].Cells["EnrollmentId"].Value = student.objStudentEnrollment[i].EnrollmentId;
                        dgvFaculty.Rows[m].Cells["StudentId"].Value = student.objStudentEnrollment[i].StudentId;
                        dgvFaculty.Rows[m].Cells["StudentName"].Value = student.objStudentEnrollment[i].StudentName;
                        for (int j = 0; j < student.objStudentEnrollment[i].objSubCode.Count; j++)
                        {
                            dgvFaculty.Rows[m].Cells["SubjectCode"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectCode;
                            dgvFaculty.Rows[m].Cells["SubjectName"].Value = student.objStudentEnrollment[i].objSubCode[j].SubjectName;

                            for (int k = 0; k < student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty.Count; k++)
                            {
                                dgvFaculty.Rows[m].Cells["FacultyId"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyId;
                                dgvFaculty.Rows[m].Cells["FacultyName"].Value = student.objStudentEnrollment[i].objSubCode[j].objSubjectFaculty[k].FacultyName;
                            }

                            dgvFaculty.Rows[m].Cells["MaximumMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].MaxMarks;
                            dgvFaculty.Rows[m].Cells["SecuredMarks"].Value = student.objStudentEnrollment[i].objSubCode[j].SecuredMarks;

                            //txtMaximumMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["MaximumMarks"].Value.ToString();
                            //txtSecuredMarks.Text = dgvEnrollmentMaster.Rows[0].Cells["SecuredMarks"].Value.ToString();

                        }

                    }

                    dgvFaculty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvFaculty.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

                }
            }

        }

        private void cmdExportPDF_Click(object sender, EventArgs e)
        {
            if (dgvStudent.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "output.pdf";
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
                            PdfPTable pdfTable = new PdfPTable(dgvStudent.Columns.Count);
                            pdfTable.DefaultCell.Padding = 3;
                            pdfTable.WidthPercentage = 100;
                            pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                            foreach (DataGridViewColumn column in dgvStudent.Columns)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                                pdfTable.AddCell(cell);
                            }

                            foreach (DataGridViewRow row in dgvStudent.Rows)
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

                            CompanionPaths.OpenFile(sfd.FileName);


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
            cmbStudentName.DisplayMember = "StudentName";
            cmbStudentName.ValueMember = "StudentId";
            ComboPopulateFlag = false;

            cmbStudentName.SelectedIndex = 0;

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

                //txtFacultyId.Text = cmbFacultyName.SelectedValue.ToString();
            }

        }
        private void frmEnrollmentReport_Load(object sender, EventArgs e)
        {
            ComboPopulateFlag = true;

            chkEnrollment.Checked = true;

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

                ComboPopulateFlag = false;

           }
            else
            {
                cmbStudentName.Enabled = false;
                cmbFacultyName.Enabled = false;
                cmbSubjectName.Enabled = false;

            }

            PopulateAllStudents();
            PopulateAllSubjects();
            PopulateAllFaculty();

            dgvSubject.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvSubject.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);
            //cmbEnrollment_SelectedIndexChanged(sender, e);
        }

        private void cmbEnrollment_SelectedIndexChanged(object sender, EventArgs e)
        {
            //AssignNewValuesToAllControls();

        }
    }
}
