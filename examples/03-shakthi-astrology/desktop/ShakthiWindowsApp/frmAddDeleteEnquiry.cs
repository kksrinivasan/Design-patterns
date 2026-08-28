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
    public partial class frmAddDeleteEnquiry : Form
    {
        private DataSet dsCustomerEnquiryMaster;
        private DataSet dsCustomerEnquiryClassificationMaster;
        clsConnectionPooling objConn = new clsConnectionPooling();
        SqlTransaction transaction;
        public SqlConnection conn = new SqlConnection();

        public frmAddDeleteEnquiry()
        {
            InitializeComponent();
        }

        private void frmAddDeleteEnquiry_Load(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void PopulateGrid()
        {
            string CustomerEnquiryClassification = "";
            dsCustomerEnquiryMaster = new DataSet();
            conn = objConn.OpenConnection();
            string sql = "select CustomerEnquiryClassification from CustomerEnquiryComboMaster";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerEnquiryClassification", CustomerEnquiryClassification);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    //conn.Open();
                    SqlCommand cmdAll = new SqlCommand(sql, conn);
                    SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                    adapterAll.Fill(dsCustomerEnquiryMaster, "CustomerEnquiryComboMaster");
                    conn.Close();
                }
            }

            dgvEnquiryDetails.AutoGenerateColumns = true;
            dgvEnquiryDetails.DataSource = dsCustomerEnquiryMaster; // dataset
            dgvEnquiryDetails.DataMember = "CustomerEnquiryComboMaster"; // table name you need to show
        }

        private void cmdAddEnquiry_Click(object sender, EventArgs e)
        {
            if (txtEnquiryClassification.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Enquiry Classification cannot be Empty.", "Enquiry Classification Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEnquiryClassification.Focus();
                    return;
                }
            }
            string InsertSQL = "Insert into CustomerEnquiryComboMaster (CustomerEnquiryClassification) values ('" + txtEnquiryClassification.Text.Trim() + "')";
            conn = objConn.OpenConnection();
            transaction = conn.BeginTransaction();
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }

            PopulateGrid();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdDeleteEnquiry_Click(object sender, EventArgs e)
        {
            string CustomerId = "";
            dsCustomerEnquiryClassificationMaster = new DataSet();
            txtEnquiryClassification.Text = "";
            if (dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[0].Value.ToString() != "" && dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[0].Value != null)
            {
                string sql = "Select * from CustomerEnquiryMaster where EnquiryClassification = '" + dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[0].Value.ToString().Trim() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        //conn.Open();
                        SqlCommand cmdAll = new SqlCommand(sql, conn);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                        adapterAll.Fill(dsCustomerEnquiryClassificationMaster, "CustomerEnquiryMaster");
                        conn.Close();
                    }
                }

                if (dsCustomerEnquiryClassificationMaster.Tables[0].Rows.Count > 0)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "Unable to Delete this record as relational records for this Enquiry classification is available in Customer Enquiry Master.", "Enquiry Classification Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }


                string DeleteSQL = "Delete from CustomerEnquiryComboMaster where CustomerEnquiryClassification = '" + dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[0].Value.ToString() + "'";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                PopulateGrid();

            }
        }
    }
}
