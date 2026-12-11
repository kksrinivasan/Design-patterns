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
    public partial class frmBirthDayWeddingDay : Form
    {
        DataSet dsCustomerMarriageDay;
        DataSet dsCustomerDateOfBirth;
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();

        public frmBirthDayWeddingDay()
        {
            InitializeComponent();
        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void dtpDateOfMarriage_ValueChanged(object sender, EventArgs e)
        {

        }

        private void PopulateMarriageDateDetails()
        {
            const string sql = "select CustomerName,MobileNo,CustomerId from CustomerMaster where DAY(MarriageDate) = @Day AND MONTH(MarriageDate) = @Month";
            dsCustomerMarriageDay = LoadMatchingCustomers(sql, dtpDateOfMarriage.Value);

            if (dsCustomerMarriageDay.Tables[0].Rows.Count > 0)
            {
                dgvDateOfMarriage.AutoGenerateColumns = true;
                dgvDateOfMarriage.DataSource = dsCustomerMarriageDay; // dataset
                dgvDateOfMarriage.DataMember = "CustomerMaster"; // table name you need to show
            }
            else
            {
                dgvDateOfMarriage.AutoGenerateColumns = true;
                dgvDateOfMarriage.DataSource = null; // dataset
                //dgvDateOfMarriage.DataMember = "CustomerMaster"; // table name you need to show
            }
        }

        private void PopulateDateOfBirthDetails()
        {
            const string sql = "select CustomerName,MobileNo,CustomerId from CustomerMaster where DAY(BirthDate) = @Day AND MONTH(BirthDate) = @Month";
            dsCustomerDateOfBirth = LoadMatchingCustomers(sql, dtpDateOfBirth.Value);

            if (dsCustomerDateOfBirth.Tables[0].Rows.Count > 0)
            {
                dgvDateOfBirth.AutoGenerateColumns = true;
                dgvDateOfBirth.DataSource = dsCustomerDateOfBirth; // dataset
                dgvDateOfBirth.DataMember = "CustomerMaster"; // table name you need to show
            }
            else
            {
                dgvDateOfBirth.AutoGenerateColumns = true;
                dgvDateOfBirth.DataSource = null; // dataset
                //dgvDateOfBirth.DataMember = "CustomerMaster"; // table name you need to show
            }
        }

        private DataSet LoadMatchingCustomers(string sql, DateTime date)
        {
            DataSet customers = new DataSet();
            conn = objConn.OpenConnection();
            try
            {
                using (SqlCommand command = new SqlCommand(sql, conn))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@Day", SqlDbType.Int).Value = date.Day;
                    command.Parameters.Add("@Month", SqlDbType.Int).Value = date.Month;
                    adapter.Fill(customers, "CustomerMaster");
                }
            }
            finally
            {
                conn.Close();
            }

            return customers;
        }

        private void cmdDateOfBirthSearch_Click(object sender, EventArgs e)
        {
            PopulateDateOfBirthDetails();
        }

        private void cmdMarriageDaySearch_Click(object sender, EventArgs e)
        {
            PopulateMarriageDateDetails();
        }
        public static bool IsPhoneNumber(string number)
        {
            if (number.Length == 11)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void cmdSelectBirthDay_Click(object sender, EventArgs e)
        {
            if (dgvDateOfBirth.Rows.Count > 0)
            {
                string MobileNo = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[1].Value.ToString();
                if (MobileNo.Trim() == "" || IsPhoneNumber(MobileNo) == false)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "Kindly enter a valid mobile number for sending SMS.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                frmSendSMS frm = new frmSendSMS();
                frm.CustomerId = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[2].Value.ToString();
                frm.MobileNo = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[1].Value.ToString();
                frm.Message = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[0].Value.ToString() + " Happy BirthDay Wishes.";
                frm.ShowDialog();
            }
        }

        private void cmdSelectMarriageDay_Click(object sender, EventArgs e)
        {
            if (dgvDateOfMarriage.Rows.Count > 0)
            {
                string MobileNo = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[1].Value.ToString();
                if (MobileNo.Trim() == "" || IsPhoneNumber(MobileNo) == false)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "Kindly enter a valid mobile number for sending SMS.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                frmSendSMS frm = new frmSendSMS();
                frm.CustomerId = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[2].Value.ToString();
                frm.MobileNo = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[1].Value.ToString();
                frm.Message = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[0].Value.ToString() + " Happy Marriage Day Wishes.";
                frm.ShowDialog();
            }
        }

        private void dgvDateOfBirth_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDateOfBirth.Rows.Count > 0)
            {
                string MobileNo = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[1].Value.ToString();
                if (MobileNo.Trim() == "" || IsPhoneNumber(MobileNo) == false)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "Kindly enter a valid mobile number for sending SMS.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                frmSendSMS frm = new frmSendSMS();
                frm.CustomerId = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[2].Value.ToString();
                frm.MobileNo = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[1].Value.ToString();
                frm.Message = dgvDateOfBirth.Rows[dgvDateOfBirth.CurrentRow.Index].Cells[0].Value.ToString() + " Happy BirthDay Wishes.";
                frm.ShowDialog();
            }
        }

        private void dgvDateOfMarriage_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDateOfMarriage.Rows.Count > 0)
            {
                string MobileNo = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[1].Value.ToString();
                if (MobileNo.Trim() == "" || IsPhoneNumber(MobileNo) == false)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "Kindly enter a valid mobile number for sending SMS.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                frmSendSMS frm = new frmSendSMS();
                frm.CustomerId = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[2].Value.ToString();
                frm.MobileNo = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[1].Value.ToString();
                frm.Message = dgvDateOfMarriage.Rows[dgvDateOfMarriage.CurrentRow.Index].Cells[0].Value.ToString() + " Happy Marriage Day Wishes.";
                frm.ShowDialog();
                
            }
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmBirthDayWeddingDay_Load(object sender, EventArgs e)
        {
            PopulateDateOfBirthDetails();
            PopulateMarriageDateDetails();
        }
    }
}
