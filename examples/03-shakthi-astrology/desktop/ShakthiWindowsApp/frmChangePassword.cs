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
    public partial class frmChangePassword : Form
    {
        public string LoginPassword;
        public string LoginUserId;
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();

        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void cmdConfirmPasswordChange_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction;
            string sql = "Select LoginPassword from StaffMaster where LoginId = @LoginId";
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
                        LoginPassword = reader.GetString(0);
                    }

                    reader.NextResult();
                }
            }
            if (PasswordSecurity.VerifyPassword(txtLoginOldPassword.Text.Trim(), LoginPassword))
            {
                if (txtLoginNewPassword.Text == txtLoginOldPassword.Text)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show("The Old Password and New Password are Same.", "Validation");
                        return;
                    }
                }
                if (txtLoginNewPassword.Text.Trim() == "")
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show("The New Password Cannot be Blank.", "Validation");
                        return;
                    }
                }

                if (txtLoginNewPassword.Text.Length < 8)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show("The New Password should have atleast Eight Characters.", "Validation");
                        return;
                    }
                }
                if (txtLoginNewPassword.Text == txtLoginRetypeNewPassword.Text)
                {
                    sql = "Update StaffMaster set LoginPassword = @PasswordHash where LoginId = @LoginId";
                    conn = objConn.OpenConnection();
                    transaction = conn.BeginTransaction();
                    using (conn)
                    {
                        SqlCommand command = new SqlCommand(sql, conn, transaction);
                        command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 100).Value =
                            PasswordSecurity.HashPassword(txtLoginNewPassword.Text);
                        command.Parameters.Add("@LoginId", SqlDbType.VarChar, 50).Value = txtLoginId.Text.Trim();
                        command.ExecuteNonQuery();
                        transaction.Commit();
                        using (new BoldMessageBox(this))
                        {
                            MessageBox.Show("The Password for this Login Id is Changed Successfully.", "Validation");
                            this.Close();
                        }
                    }
                }
                else
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show("The New Password is not Retyped Correctly.", "Validation");
                        return;
                    }

                }
                 
            }
            else
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("The Old Password is not Typed Correctly.", "Validation");
                    return;
                }

            }
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            txtLoginId.Text = LoginUserId.ToString();
            txtLoginOldPassword.Select();
            this.AcceptButton = cmdConfirmPasswordChange;
            this.CancelButton = cmdCloseForm;
        }
    }
}
