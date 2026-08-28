using System;
using System.Xml;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    public partial class frmLoginDetails : Form
    {
        public DataSet dsLoggedInDetails;
        public bool LogonValidated;
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();
        public string LoginPassword;
        public string LoginStaffNo;
        public string LoginStaffName;

        public frmLoginDetails()
        {
            InitializeComponent();
        }

        public bool GetLoggedInStatus(string UserId)
        {
            dsLoggedInDetails = new DataSet();
            conn = objConn.OpenConnection();
            string IsLoggedIn = "";
            string sql;
            using (conn)
            {
                sql = "select IsLoggedIn from MultiUserLoginTracker where UserId = '" + UserId + "'";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("IsLoggedIn", IsLoggedIn);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        SqlCommand cmdAll = new SqlCommand(sql, conn);
                        SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                        adapterAll.Fill(dsLoggedInDetails, "MultiUserLoginTracker");
                        conn.Close();
                    }
                }

                if (dsLoggedInDetails.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToBoolean(dsLoggedInDetails.Tables[0].Rows[0]["IsLoggedIn"]) == true)
                    {
                        return true;
                    }
                }

            }

            return false;

        }

        private void UpdateLoginStatus(string strUserId)
        {
            SqlTransaction transaction;
            string UpdateSQL = "Update MultiUserLoginTracker Set IsLoggedIn = 1 where UserId = '" + strUserId + "'";

            conn = objConn.OpenConnection();
            transaction = conn.BeginTransaction();
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }
        }
        private void cmdLogin_Click(object sender, EventArgs e)
        {
            LoginPassword = "";
            if (txtLoginPassword.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Password is Empty.", "Login Form Validation");
                    //this.Close();
                }
                LogonValidated = false;
                return;
            }
            if (txtLoginId.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Login Id is Empty.", "Login Form Validation");
                    //this.Close();
                }
                LogonValidated = false;
                return;
            }

            const string sql = "Select StaffNo,LoginPassword,StaffName from StaffMaster where LoginId = @LoginId";
            conn = objConn.OpenConnection();

            using (conn)
            {
                SqlCommand command = new SqlCommand(sql,conn);
                command.Parameters.Add("@LoginId", SqlDbType.VarChar, 50).Value = txtLoginId.Text.Trim();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        LoginStaffNo = reader.GetString(0);
                        LoginPassword = reader.GetString(1);
                        LoginStaffName = reader.GetString(2);
                    }

                    reader.NextResult();
                }
            }

            if (LoginPassword == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Login Id is Invalid.", "Login Form Validation");
                    //this.Close();
                }
                LogonValidated = false;
                return;
            }

            //bool Result = GetLoggedInStatus(LoginStaffNo);

            //if (Result == true)
            //{
            //    using (new BoldMessageBox(this))
            //    {
            //        MessageBox.Show("This User is already Logged in another Instance.", "Login Form Validation");
            //        //this.Close();
            //    }
            //    LogonValidated = false;
            //    return;
            //}

            if (PasswordSecurity.VerifyPassword(txtLoginPassword.Text, LoginPassword))
            {
                LogonValidated = true;
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(LoginStaffName + ". You are Welcome!", "Login Form Validation");                    
                }

                //UpdateLoginStatus(LoginStaffNo);

                this.Close();
            }
            else
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Password for this Login Id is Incorrect.", "Login Form Validation");
                    //this.Close();
                }
                LogonValidated = false;
            }
            
        }
        private void frmLoginDetails_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        private void cmdChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.LoginUserId = txtLoginId.Text.ToString();
            frm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void frmLoginDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == (char)Keys.Return)
            //{
            //    e.Handled = true;
            //}
        }

        private void frmLoginDetails_Load(object sender, EventArgs e)
        {
            this.AcceptButton = cmdLogin;
            this.CancelButton = cmdCloseForm;
        }
    }
}
