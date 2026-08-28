using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    public partial class frmCustomerSearch : Form
    {
        private DataSet dsCustomerMaster;
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();

        public frmCustomerSearch()
        {
            InitializeComponent();
        }

        private void cmdSearchCustomer_Click(object sender, EventArgs e)
        {
            string CustomerId = "";
            dsCustomerMaster = new DataSet();
            DataTable dt = new DataTable();
            conn = objConn.OpenConnection();
            string sql = "select CustomerId,CustomerName,Address from CustomerMaster where CustomerName like '%" + txtCustomerName.Text.Trim() + "%' and Address like '%" + txtAddress.Text.Trim() + "%' order by CustomerId";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    //conn.Open();
                    SqlCommand cmdAll = new SqlCommand(sql, conn);
                    SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                    adapter.Fill(dt);
                    adapterAll.Fill(dsCustomerMaster, "CustomerMaster");
                }
            }

            dgvCustomerDetails.AutoGenerateColumns = true;
            dgvCustomerDetails.DataSource = dsCustomerMaster;
            dgvCustomerDetails.DataMember = "CustomerMaster";
            dgvCustomerDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            if (dsCustomerMaster.Tables[0].Rows.Count == 0)
            {
                dgvCustomerDetails.DataSource = null;
                dgvCustomerDetails.Rows.Clear();
            }
        }

        private void frmCustomerSearch_Load(object sender, EventArgs e)
        {

        }

        private void dgvCustomerDetails_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCustomerDetails.Rows.Count == 0)
            {
                frmCustomerMaster.PassedCustomerId = "";
            }
            else
            {
                frmCustomerMaster.PassedCustomerId = dgvCustomerDetails.Rows[dgvCustomerDetails.CurrentRow.Index].Cells[0].Value.ToString();
            }
            this.Close();
        }

        private void cmdSelect_Click(object sender, EventArgs e)
        {
            if (dgvCustomerDetails.Rows.Count == 0)
            {
                frmCustomerMaster.PassedCustomerId = "";
            }
            else if (dgvCustomerDetails.Rows[dgvCustomerDetails.CurrentRow.Index].Cells[0].Value != null)
            {
                frmCustomerMaster.PassedCustomerId = dgvCustomerDetails.Rows[dgvCustomerDetails.CurrentRow.Index].Cells[0].Value.ToString();
            }
            this.Close();
        }

    }
}
