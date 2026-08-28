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
    public partial class frmEnrollmentStudentReport : Form
    {
        DataSet dsPopulateGrid;

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();

        Boolean ComboPopulateFlag;
        public frmEnrollmentStudentReport()
        {
            InitializeComponent();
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
        }
        private void cmdManipulateXML_Click(object sender, EventArgs e)
        {
            ManipulateXML();
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void frmEnrollmentStudentReport_Load(object sender, EventArgs e)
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

            PopulateAllStudents();

            dgvStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvStudent.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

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

        private void ManipulateXML()
        {
            string sql1 = "";

            string sql2 = "";

            string sql3 = "";

            if (chkEnrollment.Checked == true)
            {
                sql1 = "select  EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/StudentName)[1]', 'varchar(max)') like '" + cmbStudentName.Text.ToString() + "'";

            }
            else
            {
                sql1 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/StudentName)[1]', 'varchar(max)') like '" + cmbStudentName.Text.ToString() + "'";

                sql1 = sql1 + " and EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.Text.ToString() + "'";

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


        }
    }
}
