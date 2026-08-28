using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projStudentEnrollment
{
    public partial class MDIParent : Form
    {
        private int childFormNumber = 0;

        public MDIParent()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void studentDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStudentMaster frm = new frmStudentMaster();

            frm.ShowDialog(this);
        }

        private void subjectFacultyNMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSubjectFacultyMaster frm = new frmSubjectFacultyMaster();

            frm.ShowDialog();
        }
        private void mnuSubjectCodeMaster_Click(object sender, EventArgs e)
        {
            frmSubjectCodeMaster frm = new frmSubjectCodeMaster();

            frm.ShowDialog();
        }

        private void mnuEnrollmentMaster_Click(object sender, EventArgs e)
        {
            frmEnrollmentMaster frm = new frmEnrollmentMaster();

            frm.ShowDialog();
        }

        private void mnuEnrollmentReport_Click(object sender, EventArgs e)
        {
            frmEnrollmentReport frm = new frmEnrollmentReport();

            frm.ShowDialog();
        }

        private void studentEnrollmentReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEnrollmentStudentReport frm = new frmEnrollmentStudentReport();

            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmEnrollmentSubjectReport frm = new frmEnrollmentSubjectReport();

            frm.ShowDialog();
        }

        private void facultyEnrollmentReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEnrollmentFacultyReports frm = new frmEnrollmentFacultyReports();

            frm.ShowDialog();
        }
    }
}
