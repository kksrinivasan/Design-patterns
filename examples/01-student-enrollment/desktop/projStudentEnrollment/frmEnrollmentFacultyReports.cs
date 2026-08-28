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
    public partial class frmEnrollmentFacultyReports : Form
    {
        Boolean ComboPopulateFlag;

        DataSet dsManipulateXML3 = new DataSet();

        DataSet dsPopulateGrid = new DataSet();

        SqlConnection connSQL = new SqlConnection();

        ConnectionPooling objConn = new ConnectionPooling();
        public frmEnrollmentFacultyReports()
        {
            InitializeComponent();
        }

        private void PopulateAllFaculty()
        {
            string sql = "";

            if (cmbFacultyName.Items.Count > 0)
            {
                return;
            }

            if (chkEnrollment.Checked == true)
            {
                sql = "SELECT DISTINCT SubjectFacultyMaster.FacultyId,SubjectFacultyMaster.FacultyName FROM SubjectFacultyMaster,EnrollmentMaster where SubjectFacultyMaster.FacultyId = EnrollmentMaster.FacultyId";
            }
            else
            {
                sql = "SELECT DISTINCT SubjectFacultyMaster.FacultyId,SubjectFacultyMaster.FacultyName FROM SubjectFacultyMaster,EnrollmentMaster where SubjectFacultyMaster.FacultyId = EnrollmentMaster.FacultyId and EnrollmentId = " + cmbEnrollment.SelectedValue + "";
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
        private void frmEnrollmentFacultyReports_Load(object sender, EventArgs e)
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
                 cmbFacultyName.Enabled = false;

            }

            PopulateAllFaculty();

            dgvFaculty.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvFaculty.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

            //cmbEnrollment_SelectedIndexChanged(sender, e);
        }

        private void cmdManipulateXML_Click(object sender, EventArgs e)
        {
            ManipulateXML();
                        
        }

        private void ManipulateXML()
        {
            string sql1 = "";

            string sql2 = "";

            string sql3 = "";

            if (chkEnrollment.Checked == true)
            {
                sql3 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') like '" + cmbFacultyName.Text.ToString() + "'";
            }
            else
            {
                sql3 = "select EnrollmentIdDet from EnrollmentMaster where EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') like '" + cmbFacultyName.Text.ToString() + "'";

                sql3 = sql3 + " and EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/EnrollmentId)[1]', 'varchar(max)') like '" + cmbEnrollment.Text.ToString() + "'";

            }

            DataSet dsManipulateXML3 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter3 = new SqlDataAdapter(sql3, connSQL);

            dadapter3.Fill(dsManipulateXML3, "EnrollmentDetails");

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
            if (dgvFaculty.Rows.Count > 0)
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
                            PdfPTable pdfTable = new PdfPTable(dgvFaculty.Columns.Count);
                            pdfTable.DefaultCell.Padding = 3;
                            pdfTable.WidthPercentage = 100;
                            pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                            foreach (DataGridViewColumn column in dgvFaculty.Columns)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                                pdfTable.AddCell(cell);
                            }

                            foreach (DataGridViewRow row in dgvFaculty.Rows)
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
    }

}
