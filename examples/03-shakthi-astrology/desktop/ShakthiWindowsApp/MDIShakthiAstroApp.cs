using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    public partial class MDIShakthiWindowsApp : Form
    {
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();

        public MDIShakthiWindowsApp()
        {
            InitializeComponent();
        }

        private void MDIShakthiWindowsApp_Load(object sender, EventArgs e)
        {
            frmLoginDetails frm = new frmLoginDetails();

            frm.ShowDialog();

            if (frm.LogonValidated == false)
            {
                this.Close();
            }
            else
            {
                lblStaffNo.Text = frm.LoginStaffName.ToString();

                objConn.SetStaffNo(frm.LoginStaffNo.ToString());
                objConn.SetStaffName(frm.LoginStaffName.ToString());
            }
        }

        private void customerMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void sendSMSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSendSMS frm = new frmSendSMS();

            frm.ShowDialog();
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShakthiLogin frm = new frmShakthiLogin();

            frm.ShowDialog();
        }

        private void closeFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void customerMasterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmCustomerMaster frm = new frmCustomerMaster();

            frm.ShowDialog();
        }

        private void staffMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStaffMaster frm = new frmStaffMaster();

            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmBirthDayWeddingDay frm = new frmBirthDayWeddingDay();

            frm.ShowDialog();
        }
    }
}
