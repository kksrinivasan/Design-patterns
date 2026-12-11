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

namespace projStudentEnrollment
{
    public partial class frmEnrollmentSubjectReport : Form
    {
        DataSet dsPopulateGrid;

        DataSet dsPopulateAllSubjects;

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();

        Boolean ComboPopulateFlag;
        public frmEnrollmentSubjectReport()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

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
        private void frmEnrollmentSubjectReport_Load(object sender, EventArgs e)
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

            PopulateAllSubjects();

            dgvSubject.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvSubject.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);
        }

        private void cmdManipulateXML_Click(object sender, EventArgs e)
        {
            DataSet dsManipulateXML2 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            string sql2 = "";

            if (chkEnrollment.Checked == true)
            {
                sql2 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/SubjectName)[1]', 'varchar(max)') like '" + cmbSubjectName.Text.ToString() + "'";

            }
            else
            {
                sql2 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/SubjectName)[1]', 'varchar(max)') like '" + cmbSubjectName.Text.ToString() + "'";

                sql2 = sql2 + " and EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.Text.ToString() + "'";
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql2, connSQL);

            dadapter.Fill(dsManipulateXML2, "EnrollmentDetails");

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
        }

        private void cmbStudentName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmdExportPDF_Click(object sender, EventArgs e)
        {
            if (dgvSubject.Rows.Count > 0)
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
                            PdfPTable pdfTable = new PdfPTable(dgvSubject.Columns.Count);
                            pdfTable.DefaultCell.Padding = 3;
                            pdfTable.WidthPercentage = 100;
                            pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                            foreach (DataGridViewColumn column in dgvSubject.Columns)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                                pdfTable.AddCell(cell);
                            }

                            foreach (DataGridViewRow row in dgvSubject.Rows)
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
        }
    }
}
