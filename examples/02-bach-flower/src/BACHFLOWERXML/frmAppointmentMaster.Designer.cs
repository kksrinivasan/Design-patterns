namespace BACHFLOWERXML
{
    partial class frmAppointmentMaster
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvAppointmentMaster = new System.Windows.Forms.DataGridView();
            this.cmdNextRecord = new System.Windows.Forms.Button();
            this.cmdLastRecord = new System.Windows.Forms.Button();
            this.cmdPrevRecord = new System.Windows.Forms.Button();
            this.cmdFirstRecord = new System.Windows.Forms.Button();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.cmdAddNewRecord = new System.Windows.Forms.Button();
            this.dtpAppointmentDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbMinute = new System.Windows.Forms.ComboBox();
            this.cmbHour = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.CmbPatientName = new System.Windows.Forms.ComboBox();
            this.chkIsDeleted = new System.Windows.Forms.CheckBox();
            this.cmdClose = new System.Windows.Forms.Button();
            this.txtSpecialization = new System.Windows.Forms.TextBox();
            this.txtDoctorsName = new System.Windows.Forms.TextBox();
            this.cmdDeleteAppointment = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDoctorFees = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentMaster)).BeginInit();
            this.pnlScroll.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAppointmentMaster
            // 
            this.dgvAppointmentMaster.AllowUserToAddRows = false;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAppointmentMaster.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAppointmentMaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvAppointmentMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAppointmentMaster.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvAppointmentMaster.Location = new System.Drawing.Point(30, 161);
            this.dgvAppointmentMaster.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAppointmentMaster.Name = "dgvAppointmentMaster";
            this.dgvAppointmentMaster.ReadOnly = true;
            this.dgvAppointmentMaster.RowHeadersWidth = 51;
            this.dgvAppointmentMaster.RowTemplate.Height = 24;
            this.dgvAppointmentMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointmentMaster.Size = new System.Drawing.Size(1168, 332);
            this.dgvAppointmentMaster.TabIndex = 340;
            this.dgvAppointmentMaster.ColumnHeadersBorderStyleChanged += new System.EventHandler(this.dgvAppointmentMaster_ColumnHeadersBorderStyleChanged);
            this.dgvAppointmentMaster.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvAppointmentMaster_ColumnHeaderMouseClick);
            this.dgvAppointmentMaster.ColumnHeaderMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvAppointmentMaster_ColumnHeaderMouseDoubleClick);
            // 
            // cmdNextRecord
            // 
            this.cmdNextRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdNextRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdNextRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdNextRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNextRecord.Location = new System.Drawing.Point(13, 54);
            this.cmdNextRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdNextRecord.Name = "cmdNextRecord";
            this.cmdNextRecord.Size = new System.Drawing.Size(189, 28);
            this.cmdNextRecord.TabIndex = 10;
            this.cmdNextRecord.Text = "Next Appointment";
            this.cmdNextRecord.UseVisualStyleBackColor = false;
            this.cmdNextRecord.Click += new System.EventHandler(this.cmdNextRecord_Click);
            // 
            // cmdLastRecord
            // 
            this.cmdLastRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdLastRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdLastRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdLastRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLastRecord.Location = new System.Drawing.Point(222, 54);
            this.cmdLastRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdLastRecord.Name = "cmdLastRecord";
            this.cmdLastRecord.Size = new System.Drawing.Size(189, 28);
            this.cmdLastRecord.TabIndex = 11;
            this.cmdLastRecord.Text = "Last Appointment";
            this.cmdLastRecord.UseVisualStyleBackColor = false;
            this.cmdLastRecord.Click += new System.EventHandler(this.cmdLastRecord_Click);
            // 
            // cmdPrevRecord
            // 
            this.cmdPrevRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdPrevRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdPrevRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdPrevRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrevRecord.Location = new System.Drawing.Point(221, 10);
            this.cmdPrevRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdPrevRecord.Name = "cmdPrevRecord";
            this.cmdPrevRecord.Size = new System.Drawing.Size(189, 28);
            this.cmdPrevRecord.TabIndex = 9;
            this.cmdPrevRecord.Text = "Prev Appointment";
            this.cmdPrevRecord.UseVisualStyleBackColor = false;
            this.cmdPrevRecord.Click += new System.EventHandler(this.cmdPrevRecord_Click);
            // 
            // cmdFirstRecord
            // 
            this.cmdFirstRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdFirstRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdFirstRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdFirstRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdFirstRecord.Location = new System.Drawing.Point(13, 7);
            this.cmdFirstRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdFirstRecord.Name = "cmdFirstRecord";
            this.cmdFirstRecord.Size = new System.Drawing.Size(189, 28);
            this.cmdFirstRecord.TabIndex = 8;
            this.cmdFirstRecord.Text = "First Appointment";
            this.cmdFirstRecord.UseVisualStyleBackColor = false;
            this.cmdFirstRecord.Click += new System.EventHandler(this.cmdFirstRecord_Click);
            // 
            // pnlScroll
            // 
            this.pnlScroll.BackColor = System.Drawing.SystemColors.Control;
            this.pnlScroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlScroll.Controls.Add(this.cmdNextRecord);
            this.pnlScroll.Controls.Add(this.cmdLastRecord);
            this.pnlScroll.Controls.Add(this.cmdPrevRecord);
            this.pnlScroll.Controls.Add(this.cmdFirstRecord);
            this.pnlScroll.Location = new System.Drawing.Point(567, 525);
            this.pnlScroll.Margin = new System.Windows.Forms.Padding(4);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(428, 104);
            this.pnlScroll.TabIndex = 339;
            this.pnlScroll.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlScroll_Paint);
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(169, 580);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(240, 39);
            this.cmdSaveNewRecord.TabIndex = 7;
            this.cmdSaveNewRecord.Text = "Save New Appointment";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.EnabledChanged += new System.EventHandler(this.cmdSaveNewRecord_EnabledChanged);
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // cmdAddNewRecord
            // 
            this.cmdAddNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddNewRecord.Location = new System.Drawing.Point(38, 525);
            this.cmdAddNewRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdAddNewRecord.Name = "cmdAddNewRecord";
            this.cmdAddNewRecord.Size = new System.Drawing.Size(240, 39);
            this.cmdAddNewRecord.TabIndex = 5;
            this.cmdAddNewRecord.Text = "Add New Appointment";
            this.cmdAddNewRecord.UseVisualStyleBackColor = false;
            this.cmdAddNewRecord.EnabledChanged += new System.EventHandler(this.cmdAddNewRecord_EnabledChanged);
            this.cmdAddNewRecord.Click += new System.EventHandler(this.cmdAddNewRecord_Click);
            // 
            // dtpAppointmentDate
            // 
            this.dtpAppointmentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAppointmentDate.Location = new System.Drawing.Point(703, 36);
            this.dtpAppointmentDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpAppointmentDate.Name = "dtpAppointmentDate";
            this.dtpAppointmentDate.Size = new System.Drawing.Size(238, 27);
            this.dtpAppointmentDate.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(515, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(158, 20);
            this.label4.TabIndex = 336;
            this.label4.Text = "Appointment Date";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(49, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 20);
            this.label1.TabIndex = 329;
            this.label1.Text = "Doctors Name";
            // 
            // cmbMinute
            // 
            this.cmbMinute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMinute.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMinute.FormattingEnabled = true;
            this.cmbMinute.Location = new System.Drawing.Point(830, 75);
            this.cmbMinute.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbMinute.Name = "cmbMinute";
            this.cmbMinute.Size = new System.Drawing.Size(111, 28);
            this.cmbMinute.TabIndex = 4;
            // 
            // cmbHour
            // 
            this.cmbHour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHour.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbHour.FormattingEnabled = true;
            this.cmbHour.Location = new System.Drawing.Point(704, 73);
            this.cmbHour.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbHour.Name = "cmbHour";
            this.cmbHour.Size = new System.Drawing.Size(112, 28);
            this.cmbHour.TabIndex = 3;
            this.cmbHour.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(461, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 20);
            this.label2.TabIndex = 345;
            this.label2.Text = "Appointment Hour/Minute";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(49, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 346;
            this.label3.Text = "Specialization";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(49, 121);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 20);
            this.label5.TabIndex = 348;
            this.label5.Text = "Patient Name";
            // 
            // CmbPatientName
            // 
            this.CmbPatientName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPatientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbPatientName.FormattingEnabled = true;
            this.CmbPatientName.Location = new System.Drawing.Point(199, 121);
            this.CmbPatientName.Name = "CmbPatientName";
            this.CmbPatientName.Size = new System.Drawing.Size(238, 28);
            this.CmbPatientName.TabIndex = 1;
            // 
            // chkIsDeleted
            // 
            this.chkIsDeleted.AutoSize = true;
            this.chkIsDeleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsDeleted.Location = new System.Drawing.Point(978, 129);
            this.chkIsDeleted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkIsDeleted.Name = "chkIsDeleted";
            this.chkIsDeleted.Size = new System.Drawing.Size(111, 24);
            this.chkIsDeleted.TabIndex = 350;
            this.chkIsDeleted.Text = "IsDeleted";
            this.chkIsDeleted.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            this.cmdClose.BackColor = System.Drawing.Color.RosyBrown;
            this.cmdClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(1033, 559);
            this.cmdClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(155, 49);
            this.cmdClose.TabIndex = 12;
            this.cmdClose.Text = "CLOSE";
            this.cmdClose.UseVisualStyleBackColor = false;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // txtSpecialization
            // 
            this.txtSpecialization.AcceptsReturn = true;
            this.txtSpecialization.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSpecialization.Location = new System.Drawing.Point(199, 40);
            this.txtSpecialization.Name = "txtSpecialization";
            this.txtSpecialization.ReadOnly = true;
            this.txtSpecialization.Size = new System.Drawing.Size(238, 27);
            this.txtSpecialization.TabIndex = 352;
            // 
            // txtDoctorsName
            // 
            this.txtDoctorsName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDoctorsName.Location = new System.Drawing.Point(199, 81);
            this.txtDoctorsName.Name = "txtDoctorsName";
            this.txtDoctorsName.ReadOnly = true;
            this.txtDoctorsName.Size = new System.Drawing.Size(238, 27);
            this.txtDoctorsName.TabIndex = 353;
            // 
            // cmdDeleteAppointment
            // 
            this.cmdDeleteAppointment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdDeleteAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdDeleteAppointment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDeleteAppointment.Location = new System.Drawing.Point(288, 529);
            this.cmdDeleteAppointment.Margin = new System.Windows.Forms.Padding(4);
            this.cmdDeleteAppointment.Name = "cmdDeleteAppointment";
            this.cmdDeleteAppointment.Size = new System.Drawing.Size(240, 37);
            this.cmdDeleteAppointment.TabIndex = 6;
            this.cmdDeleteAppointment.Text = "Delete Appointment";
            this.cmdDeleteAppointment.UseVisualStyleBackColor = false;
            this.cmdDeleteAppointment.EnabledChanged += new System.EventHandler(this.cmdDeleteAppointment_EnabledChanged);
            this.cmdDeleteAppointment.Click += new System.EventHandler(this.cmdDeleteAppointment_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(563, 132);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 20);
            this.label6.TabIndex = 355;
            this.label6.Text = "Doctor Fees";
            // 
            // txtDoctorFees
            // 
            this.txtDoctorFees.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDoctorFees.Location = new System.Drawing.Point(704, 129);
            this.txtDoctorFees.Name = "txtDoctorFees";
            this.txtDoctorFees.ReadOnly = true;
            this.txtDoctorFees.Size = new System.Drawing.Size(238, 27);
            this.txtDoctorFees.TabIndex = 356;
            // 
            // frmAppointmentMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1210, 639);
            this.Controls.Add(this.txtDoctorFees);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmdDeleteAppointment);
            this.Controls.Add(this.txtDoctorsName);
            this.Controls.Add(this.txtSpecialization);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.chkIsDeleted);
            this.Controls.Add(this.CmbPatientName);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbMinute);
            this.Controls.Add(this.cmbHour);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvAppointmentMaster);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.cmdAddNewRecord);
            this.Controls.Add(this.dtpAppointmentDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAppointmentMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Appointment Master";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmAppointmentMaster_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentMaster)).EndInit();
            this.pnlScroll.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvAppointmentMaster;
        private System.Windows.Forms.Button cmdNextRecord;
        private System.Windows.Forms.Button cmdLastRecord;
        private System.Windows.Forms.Button cmdPrevRecord;
        private System.Windows.Forms.Button cmdFirstRecord;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Button cmdAddNewRecord;
        private System.Windows.Forms.DateTimePicker dtpAppointmentDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbMinute;
        private System.Windows.Forms.ComboBox cmbHour;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox CmbPatientName;
        private System.Windows.Forms.CheckBox chkIsDeleted;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.TextBox txtSpecialization;
        private System.Windows.Forms.TextBox txtDoctorsName;
        private System.Windows.Forms.Button cmdDeleteAppointment;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDoctorFees;
    }
}