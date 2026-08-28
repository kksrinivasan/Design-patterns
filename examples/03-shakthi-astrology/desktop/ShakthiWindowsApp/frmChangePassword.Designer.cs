namespace ShakthiWindowsApp
{
    partial class frmChangePassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmdConfirmPasswordChange = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtLoginOldPassword = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtLoginId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLoginNewPassword = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLoginRetypeNewPassword = new System.Windows.Forms.TextBox();
            this.cmdCloseForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmdConfirmPasswordChange
            // 
            this.cmdConfirmPasswordChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdConfirmPasswordChange.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdConfirmPasswordChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdConfirmPasswordChange.Location = new System.Drawing.Point(43, 169);
            this.cmdConfirmPasswordChange.Name = "cmdConfirmPasswordChange";
            this.cmdConfirmPasswordChange.Size = new System.Drawing.Size(167, 23);
            this.cmdConfirmPasswordChange.TabIndex = 5;
            this.cmdConfirmPasswordChange.Text = "Confirm Password Change";
            this.cmdConfirmPasswordChange.UseVisualStyleBackColor = false;
            this.cmdConfirmPasswordChange.Click += new System.EventHandler(this.cmdConfirmPasswordChange_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(52, 61);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 13);
            this.label9.TabIndex = 286;
            this.label9.Text = "Old Password";
            // 
            // txtLoginOldPassword
            // 
            this.txtLoginOldPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoginOldPassword.Location = new System.Drawing.Point(149, 58);
            this.txtLoginOldPassword.Name = "txtLoginOldPassword";
            this.txtLoginOldPassword.PasswordChar = '*';
            this.txtLoginOldPassword.Size = new System.Drawing.Size(225, 20);
            this.txtLoginOldPassword.TabIndex = 2;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(83, 33);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 13);
            this.label10.TabIndex = 285;
            this.label10.Text = "Login Id";
            // 
            // txtLoginId
            // 
            this.txtLoginId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoginId.Location = new System.Drawing.Point(149, 26);
            this.txtLoginId.Name = "txtLoginId";
            this.txtLoginId.Size = new System.Drawing.Size(225, 20);
            this.txtLoginId.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 290;
            this.label1.Text = "New Password";
            // 
            // txtLoginNewPassword
            // 
            this.txtLoginNewPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoginNewPassword.Location = new System.Drawing.Point(149, 94);
            this.txtLoginNewPassword.Name = "txtLoginNewPassword";
            this.txtLoginNewPassword.PasswordChar = '*';
            this.txtLoginNewPassword.Size = new System.Drawing.Size(225, 20);
            this.txtLoginNewPassword.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(2, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 13);
            this.label2.TabIndex = 292;
            this.label2.Text = "Retype New Password";
            // 
            // txtLoginRetypeNewPassword
            // 
            this.txtLoginRetypeNewPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoginRetypeNewPassword.Location = new System.Drawing.Point(150, 129);
            this.txtLoginRetypeNewPassword.Name = "txtLoginRetypeNewPassword";
            this.txtLoginRetypeNewPassword.PasswordChar = '*';
            this.txtLoginRetypeNewPassword.Size = new System.Drawing.Size(225, 20);
            this.txtLoginRetypeNewPassword.TabIndex = 4;
            // 
            // cmdCloseForm
            // 
            this.cmdCloseForm.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.cmdCloseForm.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCloseForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCloseForm.Location = new System.Drawing.Point(240, 166);
            this.cmdCloseForm.Name = "cmdCloseForm";
            this.cmdCloseForm.Size = new System.Drawing.Size(97, 26);
            this.cmdCloseForm.TabIndex = 6;
            this.cmdCloseForm.Text = "CLOSE";
            this.cmdCloseForm.UseVisualStyleBackColor = false;
            // 
            // frmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(387, 218);
            this.Controls.Add(this.cmdCloseForm);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtLoginRetypeNewPassword);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtLoginNewPassword);
            this.Controls.Add(this.cmdConfirmPasswordChange);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtLoginOldPassword);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtLoginId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmChangePassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CHANGE PASSWORD";
            this.Load += new System.EventHandler(this.frmChangePassword_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdConfirmPasswordChange;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtLoginOldPassword;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtLoginId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLoginNewPassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLoginRetypeNewPassword;
        private System.Windows.Forms.Button cmdCloseForm;
    }
}