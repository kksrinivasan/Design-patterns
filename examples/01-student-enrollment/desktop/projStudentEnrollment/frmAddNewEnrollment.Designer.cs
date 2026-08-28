namespace projStudentEnrollment
{
    partial class frmAddNewEnrollmentMaster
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbFacultyName = new System.Windows.Forms.ComboBox();
            this.txtFacultyId = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dgvEnrollmentMaster = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpEnrolledDate = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSecuredMarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaximumMarks = new System.Windows.Forms.TextBox();
            this.cmbStudentName = new System.Windows.Forms.ComboBox();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.txtSubjectCodeId = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmdClose = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbSubjectName = new System.Windows.Forms.ComboBox();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.txtNewEnrollment = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollmentMaster)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbFacultyName
            // 
            this.cmbFacultyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFacultyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFacultyName.FormattingEnabled = true;
            this.cmbFacultyName.Location = new System.Drawing.Point(202, 195);
            this.cmbFacultyName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbFacultyName.Name = "cmbFacultyName";
            this.cmbFacultyName.Size = new System.Drawing.Size(207, 28);
            this.cmbFacultyName.TabIndex = 210;
            // 
            // txtFacultyId
            // 
            this.txtFacultyId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacultyId.Location = new System.Drawing.Point(692, 197);
            this.txtFacultyId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFacultyId.Name = "txtFacultyId";
            this.txtFacultyId.ReadOnly = true;
            this.txtFacultyId.Size = new System.Drawing.Size(207, 26);
            this.txtFacultyId.TabIndex = 209;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(43, 198);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(124, 20);
            this.label11.TabIndex = 208;
            this.label11.Text = "Faculty Name";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(574, 200);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(91, 20);
            this.label12.TabIndex = 207;
            this.label12.Text = "Faculty Id";
            // 
            // dgvEnrollmentMaster
            // 
            this.dgvEnrollmentMaster.AllowUserToAddRows = false;
            this.dgvEnrollmentMaster.AllowUserToDeleteRows = false;
            this.dgvEnrollmentMaster.AllowUserToResizeColumns = false;
            this.dgvEnrollmentMaster.AllowUserToResizeRows = false;
            this.dgvEnrollmentMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnrollmentMaster.Location = new System.Drawing.Point(13, 300);
            this.dgvEnrollmentMaster.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.dgvEnrollmentMaster.MultiSelect = false;
            this.dgvEnrollmentMaster.Name = "dgvEnrollmentMaster";
            this.dgvEnrollmentMaster.ReadOnly = true;
            this.dgvEnrollmentMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEnrollmentMaster.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEnrollmentMaster.RowTemplate.Height = 24;
            this.dgvEnrollmentMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnrollmentMaster.Size = new System.Drawing.Size(1179, 315);
            this.dgvEnrollmentMaster.TabIndex = 206;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(51, 76);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(120, 20);
            this.label10.TabIndex = 204;
            this.label10.Text = "Enrollment Id";
            // 
            // dtpEnrolledDate
            // 
            this.dtpEnrolledDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEnrolledDate.Location = new System.Drawing.Point(692, 72);
            this.dtpEnrolledDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpEnrolledDate.Name = "dtpEnrolledDate";
            this.dtpEnrolledDate.Size = new System.Drawing.Size(327, 26);
            this.dtpEnrolledDate.TabIndex = 201;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(544, 75);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(124, 20);
            this.label8.TabIndex = 200;
            this.label8.Text = "Enrolled Date";
            // 
            // txtSecuredMarks
            // 
            this.txtSecuredMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSecuredMarks.Location = new System.Drawing.Point(692, 237);
            this.txtSecuredMarks.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSecuredMarks.Name = "txtSecuredMarks";
            this.txtSecuredMarks.Size = new System.Drawing.Size(207, 26);
            this.txtSecuredMarks.TabIndex = 199;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(533, 239);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 20);
            this.label4.TabIndex = 198;
            this.label4.Text = "Secured Marks";
            // 
            // txtMaximumMarks
            // 
            this.txtMaximumMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaximumMarks.Location = new System.Drawing.Point(203, 238);
            this.txtMaximumMarks.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaximumMarks.Name = "txtMaximumMarks";
            this.txtMaximumMarks.Size = new System.Drawing.Size(207, 26);
            this.txtMaximumMarks.TabIndex = 197;
            // 
            // cmbStudentName
            // 
            this.cmbStudentName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStudentName.FormattingEnabled = true;
            this.cmbStudentName.Location = new System.Drawing.Point(202, 111);
            this.cmbStudentName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbStudentName.Name = "cmbStudentName";
            this.cmbStudentName.Size = new System.Drawing.Size(207, 28);
            this.cmbStudentName.TabIndex = 196;
            this.cmbStudentName.SelectedIndexChanged += new System.EventHandler(this.cmbStudentName_SelectedIndexChanged);
            // 
            // txtStudentId
            // 
            this.txtStudentId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentId.Location = new System.Drawing.Point(692, 112);
            this.txtStudentId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.ReadOnly = true;
            this.txtStudentId.Size = new System.Drawing.Size(207, 26);
            this.txtStudentId.TabIndex = 195;
            // 
            // txtSubjectCodeId
            // 
            this.txtSubjectCodeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubjectCodeId.Location = new System.Drawing.Point(692, 153);
            this.txtSubjectCodeId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSubjectCodeId.Name = "txtSubjectCodeId";
            this.txtSubjectCodeId.ReadOnly = true;
            this.txtSubjectCodeId.Size = new System.Drawing.Size(207, 26);
            this.txtSubjectCodeId.TabIndex = 184;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(53, 240);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(108, 20);
            this.label6.TabIndex = 183;
            this.label6.Text = "Total Marks";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(46, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 20);
            this.label2.TabIndex = 182;
            this.label2.Text = "Subject Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(526, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 20);
            this.label1.TabIndex = 181;
            this.label1.Text = "Subject Code Id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(43, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 194;
            this.label3.Text = "Student Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(574, 116);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 20);
            this.label5.TabIndex = 193;
            this.label5.Text = "Student Id";
            // 
            // cmdClose
            // 
            this.cmdClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(630, 635);
            this.cmdClose.Margin = new System.Windows.Forms.Padding(5);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(128, 34);
            this.cmdClose.TabIndex = 192;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = false;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(366, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(302, 20);
            this.label7.TabIndex = 191;
            this.label7.Text = "Student Subject Enrollment Master";
            // 
            // cmbSubjectName
            // 
            this.cmbSubjectName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubjectName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubjectName.FormattingEnabled = true;
            this.cmbSubjectName.Location = new System.Drawing.Point(202, 152);
            this.cmbSubjectName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSubjectName.Name = "cmbSubjectName";
            this.cmbSubjectName.Size = new System.Drawing.Size(207, 28);
            this.cmbSubjectName.TabIndex = 190;
            this.cmbSubjectName.SelectedIndexChanged += new System.EventHandler(this.cmbSubjectName_SelectedIndexChanged);
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(432, 635);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(160, 34);
            this.cmdSaveNewRecord.TabIndex = 188;
            this.cmdSaveNewRecord.Text = "Save Record";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // txtNewEnrollment
            // 
            this.txtNewEnrollment.Enabled = false;
            this.txtNewEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewEnrollment.Location = new System.Drawing.Point(203, 73);
            this.txtNewEnrollment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNewEnrollment.Name = "txtNewEnrollment";
            this.txtNewEnrollment.Size = new System.Drawing.Size(207, 26);
            this.txtNewEnrollment.TabIndex = 211;
            // 
            // frmAddNewEnrollmentMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1219, 682);
            this.Controls.Add(this.txtNewEnrollment);
            this.Controls.Add(this.cmbFacultyName);
            this.Controls.Add(this.txtFacultyId);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.dgvEnrollmentMaster);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dtpEnrolledDate);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSecuredMarks);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMaximumMarks);
            this.Controls.Add(this.cmbStudentName);
            this.Controls.Add(this.txtStudentId);
            this.Controls.Add(this.txtSubjectCodeId);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbSubjectName);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddNewEnrollmentMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddNewEnrollmentMaster";
            this.Load += new System.EventHandler(this.frmAddNewEnrollmentMaster_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollmentMaster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbFacultyName;
        private System.Windows.Forms.TextBox txtFacultyId;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridView dgvEnrollmentMaster;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpEnrolledDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSecuredMarks;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMaximumMarks;
        private System.Windows.Forms.ComboBox cmbStudentName;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.TextBox txtSubjectCodeId;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbSubjectName;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.TextBox txtNewEnrollment;
    }
}