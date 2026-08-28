using System;
using System.Web;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.IO.Ports;
using System.Net;
using System.Collections.Specialized;

namespace ShakthiWindowsApp
{
    public partial class frmSendSMS : Form
    {
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();

        public bool CopyPasteAllowed;
        public bool rtbMessageFlag;
        public bool CustomerComboPopulateFlag;
        public string CustomerId;
        public string MobileNo;
        public string Message;
        DataSet dsSMSMaster;
        DataSet dsCustomerMaster;
        DataSet dsSMSIdgenerated;

        public frmSendSMS()
        {
            InitializeComponent();
        }

        private void frmSendSMS_Load(object sender, EventArgs e)
        {
            rtbMessageFlag = true;
            txtMobileNumber.Text = MobileNo;
            rtbSMSMessage.Text = Message;
            if (txtMobileNumber.Text.Trim() != "")
            {
                rtbSMSMessage.Select();
                rtbSMSMessage.Focus();
            }
            else
            {
                txtMobileNumber.Select();
                txtMobileNumber.Focus();
            }
            GetCustomer();
            if (dsCustomerMaster.Tables[0].Rows.Count > 0)
            {
                CustomerComboPopulateFlag = true;
                cmbCustomerName.DataSource = dsCustomerMaster;
                PopulateCustomerCombo();
                CustomerComboPopulateFlag = false;
                if (CustomerId != null)
                {
                    cmbCustomerName.SelectedValue = CustomerId;
                }
                else
                {
                    cmbCustomerName.SelectedIndex = 0;
                }
            }
            rtbMessageFlag = false;
        }

        private void PopulateCustomerCombo()
        {
            cmbCustomerName.DisplayMember = "CustomerMaster.CustomerName";
            cmbCustomerName.ValueMember = "CustomerMaster.CustomerId";
            cmbCustomerName.SelectedValue = "CustomerMaster.CustomerId";
        }

        private void GetCustomer()
        {
            dsCustomerMaster = new DataSet();
            conn = objConn.OpenConnection();
            string sql = "select * from CustomerMaster order by CustomerId";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    SqlCommand cmdAll = new SqlCommand(sql, conn);
                    SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                    adapterAll.Fill(dsCustomerMaster, "CustomerMaster");
                }
            }
        }

        public static bool IsPhoneNumber(string number)
        {
            if (number.Length == 11 && number.StartsWith("0") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void cmdSMS_Click(object sender, EventArgs e)
        {
            if (txtMobileNumber.Text.Trim() == "" || IsPhoneNumber(txtMobileNumber.Text.Trim()) == false)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Please Enter a Valid Mobile Number.", "Mobile No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMobileNumber.Focus();
                    return;
                }
            }
            else if (rtbSMSMessage.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The SMS Message cannot be Empty.", "SMS Message Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    rtbSMSMessage.Focus();
                    return;
                }
            }
            //string result = sendMessage();
            //if (result.Contains("success"))
            //{
            //    MessageBox.Show("Sms sent successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //else
            //{
            //    MessageBox.Show("Some issue delivering", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

            SqlTransaction transaction;
            long SMSIdGenerated = FetchMaxSMSIdGenerated();
            string SMSIdInsert = "SMS" + SMSIdGenerated.ToString();

            string InsertSQL = "Insert into SMSMessageMaster (SMSId,SMSIdGenerated,CustomerId,MobileNo,SMSMessage) values ";

            string ValueSQL = "( '" + SMSIdInsert + "','" + SMSIdGenerated + "','" + CustomerId + "','" + txtMobileNumber.Text.Trim() + "','" + rtbSMSMessage.Text.Trim() + "')";
            InsertSQL = InsertSQL + ValueSQL;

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

            cmbCustomerName_SelectedIndexChanged(sender, e);
        }

        private long FetchMaxSMSIdGenerated()
        {
            dsSMSIdgenerated = new DataSet();
            string sql = "Select Max(SMSIdGenerated) from SMSMessageMaster";
            conn = objConn.OpenConnection();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dsSMSIdgenerated, "SMSMessageMaster");
                }
            }
            if (dsSMSIdgenerated.Tables[0].Rows.Count > 0)
            {
                if (dsSMSIdgenerated.Tables[0].Rows[0][0].ToString() != "")
                {
                    return Convert.ToInt64(dsSMSIdgenerated.Tables[0].Rows[0][0].ToString()) + 1;
                }
                else
                {
                    return 1;
                }
            }
            return 1;
        }

        public string sendMessage()
        {
            String message = HttpUtility.UrlEncode(rtbSMSMessage.Text.Trim());
            string apiKey = CompanionConfiguration.GetRequiredEnvironmentVariable(
                "COMPANION_SHAKTHI_SMS_API_KEY");
            using (var wb = new WebClient())
            {
                byte[] response = wb.UploadValues("https://api.textlocal.in/send/", new NameValueCollection()
                {
                {"apikey" , apiKey},
                {"numbers" , txtMobileNumber.Text.Trim()},
                {"message" , message},
                {"sender" , "TXTLCL"}
                });
                string result = System.Text.Encoding.UTF8.GetString(response);
                return result;
            }


        }

        private void txtMobileNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (CopyPasteAllowed == false)
            {
                if (!char.IsDigit(e.KeyChar)) e.Handled = true; //Just Digits
                if (e.KeyChar == (char)8) e.Handled = false;    //Allow Backspace
                if (e.KeyChar == (char)13) e.Handled = false;   //Allow Enter     
            }
        }

        private void cmbCustomerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string SMSId = "";
            dsSMSMaster = new DataSet();
            DataTable dt = new DataTable();
            if (CustomerComboPopulateFlag == false)
            {
                conn = objConn.OpenConnection();
                string sql = "select SMSId,MobileNo,SMSMessage from SMSMessageMaster where CustomerId = '" + cmbCustomerName.SelectedValue.ToString() + "'";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("SMSId", SMSId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        SqlCommand cmdAll = new SqlCommand(sql, conn);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                        adapter.Fill(dt);
                        adapterAll.Fill(dsSMSMaster, "SMSMessageMaster");
                    }
                }

                dgvSendSMS.AutoGenerateColumns = true;
                dgvSendSMS.DataSource = dsSMSMaster;
                dgvSendSMS.DataMember = "SMSMessageMaster";
                dgvSendSMS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

                if (dsSMSMaster.Tables[0].Rows.Count == 0)
                {
                    dgvSendSMS.DataSource = null;
                    dgvSendSMS.Rows.Clear();
                }

                DataRow[] foundRows = dsCustomerMaster.Tables[0].Select("CustomerId = '" + cmbCustomerName.SelectedValue.ToString() + "'");
                if (foundRows.Count() > 0)
                {
                    txtMobileNumber.Text = foundRows[0]["MobileNo"].ToString();
                }
                if (rtbMessageFlag == false)
                {
                    rtbSMSMessage.Text = "";
                }
                CustomerId = cmbCustomerName.SelectedValue.ToString();
            }
        }

        private void cmdDeleteSMS_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction;

            if (dgvSendSMS.Rows.Count > 0)
            {
                string DeleteSQL = "Delete from SMSMessageMaster where SMSId = '" + dgvSendSMS.Rows[dgvSendSMS.CurrentRow.Index].Cells[0].Value.ToString() + "'";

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

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The selected SMS Message Details is Deleted Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cmbCustomerName.Focus();
                }

                cmbCustomerName_SelectedIndexChanged(sender, e);

            }
        }

        private void txtMobileNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                CopyPasteAllowed = true;
            }
            else if (e.Control && e.KeyCode == Keys.C)
            {
                CopyPasteAllowed = true;
            }
            else if (e.Control && e.KeyCode == Keys.X)
            {
                CopyPasteAllowed = true;
            }
            else
            {
                CopyPasteAllowed = false;
            }
        }
    }
}
