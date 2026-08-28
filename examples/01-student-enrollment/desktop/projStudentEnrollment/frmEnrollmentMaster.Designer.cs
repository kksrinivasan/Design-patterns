namespace projStudentEnrollment
{
    partial class frmEnrollmentMaster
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtSubjectCodeId = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmdNextRecord = new System.Windows.Forms.Button();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.cmdLastRecord = new System.Windows.Forms.Button();
            this.cmdPrevRecord = new System.Windows.Forms.Button();
            this.cmdFirstRecord = new System.Windows.Forms.Button();
            this.cmdClose = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbSubjectName = new System.Windows.Forms.ComboBox();
            this.cmdCancelNewRecord = new System.Windows.Forms.Button();
            this.cmdDeleteRecord = new System.Windows.Forms.Button();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.cmdAddNewRecord = new System.Windows.Forms.Button();
            this.cmbStudentName = new System.Windows.Forms.ComboBox();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMaximumMarks = new System.Windows.Forms.TextBox();
            this.txtSecuredMarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpEnrolledDate = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSemester = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbEnrollment = new System.Windows.Forms.ComboBox();
            this.dgvEnrollmentMaster = new System.Windows.Forms.DataGridView();
            this.cmbFacultyName = new System.Windows.Forms.ComboBox();
            this.txtFacultyId = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cmdAddExisitingEnrollment = new System.Windows.Forms.Button();
            this.cmdExport = new System.Windows.Forms.Button();
            this.pnlScroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollmentMaster)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSubjectCodeId
            // 
            this.txtSubjectCodeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubjectCodeId.Location = new System.Drawing.Point(685, 143);
            this.txtSubjectCodeId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSubjectCodeId.Name = "txtSubjectCodeId";
            this.txtSubjectCodeId.ReadOnly = true;
            this.txtSubjectCodeId.Size = new System.Drawing.Size(207, 26);
            this.txtSubjectCodeId.TabIndex = 149;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 230);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(145, 20);
            this.label6.TabIndex = 148;
            this.label6.Text = "Maximum Marks";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(39, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 20);
            this.label2.TabIndex = 144;
            this.label2.Text = "Subject Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(519, 145);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 20);
            this.label1.TabIndex = 143;
            this.label1.Text = "Subject Code Id";
            // 
            // cmdNextRecord
            // 
            this.cmdNextRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdNextRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdNextRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdNextRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNextRecord.Location = new System.Drawing.Point(203, 17);
            this.cmdNextRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdNextRecord.Name = "cmdNextRecord";
            this.cmdNextRecord.Size = new System.Drawing.Size(187, 34);
            this.cmdNextRecord.TabIndex = 37;
            this.cmdNextRecord.Text = "Next Enrollment";
            this.cmdNextRecord.UseVisualStyleBackColor = false;
            this.cmdNextRecord.EnabledChanged += new System.EventHandler(this.cmdNextRecord_EnabledChanged);
            this.cmdNextRecord.Click += new System.EventHandler(this.cmdNextRecord_Click);
            // 
            // pnlScroll
            // 
            this.pnlScroll.BackColor = System.Drawing.SystemColors.Control;
            this.pnlScroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlScroll.Controls.Add(this.cmdNextRecord);
            this.pnlScroll.Controls.Add(this.cmdLastRecord);
            this.pnlScroll.Controls.Add(this.cmdPrevRecord);
            this.pnlScroll.Controls.Add(this.cmdFirstRecord);
            this.pnlScroll.Location = new System.Drawing.Point(13, 672);
            this.pnlScroll.Margin = new System.Windows.Forms.Padding(5);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(823, 60);
            this.pnlScroll.TabIndex = 156;
            // 
            // cmdLastRecord
            // 
            this.cmdLastRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdLastRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdLastRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdLastRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLastRecord.Location = new System.Drawing.Point(604, 17);
            this.cmdLastRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdLastRecord.Name = "cmdLastRecord";
            this.cmdLastRecord.Size = new System.Drawing.Size(195, 34);
            this.cmdLastRecord.TabIndex = 39;
            this.cmdLastRecord.Text = "Last Enrollment";
            this.cmdLastRecord.UseVisualStyleBackColor = false;
            this.cmdLastRecord.Click += new System.EventHandler(this.cmdLastRecord_Click);
            // 
            // cmdPrevRecord
            // 
            this.cmdPrevRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdPrevRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdPrevRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdPrevRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrevRecord.Location = new System.Drawing.Point(400, 17);
            this.cmdPrevRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdPrevRecord.Name = "cmdPrevRecord";
            this.cmdPrevRecord.Size = new System.Drawing.Size(193, 34);
            this.cmdPrevRecord.TabIndex = 38;
            this.cmdPrevRecord.Text = "Prev Enrollment";
            this.cmdPrevRecord.UseVisualStyleBackColor = false;
            this.cmdPrevRecord.EnabledChanged += new System.EventHandler(this.cmdPrevRecord_EnabledChanged);
            this.cmdPrevRecord.Click += new System.EventHandler(this.cmdPrevRecord_Click);
            // 
            // cmdFirstRecord
            // 
            this.cmdFirstRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdFirstRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdFirstRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdFirstRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdFirstRecord.Location = new System.Drawing.Point(16, 17);
            this.cmdFirstRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdFirstRecord.Name = "cmdFirstRecord";
            this.cmdFirstRecord.Size = new System.Drawing.Size(176, 34);
            this.cmdFirstRecord.TabIndex = 36;
            this.cmdFirstRecord.Text = "First Enrollment";
            this.cmdFirstRecord.UseVisualStyleBackColor = false;
            this.cmdFirstRecord.Click += new System.EventHandler(this.cmdFirstRecord_Click);
            // 
            // cmdClose
            // 
            this.cmdClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(872, 690);
            this.cmdClose.Margin = new System.Windows.Forms.Padding(5);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(128, 34);
            this.cmdClose.TabIndex = 160;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = false;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(284, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(302, 20);
            this.label7.TabIndex = 158;
            this.label7.Text = "Student Subject Enrollment Master";
            // 
            // cmbSubjectName
            // 
            this.cmbSubjectName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubjectName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubjectName.FormattingEnabled = true;
            this.cmbSubjectName.Location = new System.Drawing.Point(195, 142);
            this.cmbSubjectName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSubjectName.Name = "cmbSubjectName";
            this.cmbSubjectName.Size = new System.Drawing.Size(207, 28);
            this.cmbSubjectName.TabIndex = 157;
            this.cmbSubjectName.SelectedIndexChanged += new System.EventHandler(this.cmbSubjectName_SelectedIndexChanged);
            // 
            // cmdCancelNewRecord
            // 
            this.cmdCancelNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdCancelNewRecord.Enabled = false;
            this.cmdCancelNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCancelNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancelNewRecord.Location = new System.Drawing.Point(572, 609);
            this.cmdCancelNewRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdCancelNewRecord.Name = "cmdCancelNewRecord";
            this.cmdCancelNewRecord.Size = new System.Drawing.Size(207, 34);
            this.cmdCancelNewRecord.TabIndex = 153;
            this.cmdCancelNewRecord.Text = "Cancel New Record";
            this.cmdCancelNewRecord.UseVisualStyleBackColor = false;
            this.cmdCancelNewRecord.Click += new System.EventHandler(this.cmdCancelNewRecord_Click);
            // 
            // cmdDeleteRecord
            // 
            this.cmdDeleteRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdDeleteRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdDeleteRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDeleteRecord.Location = new System.Drawing.Point(803, 609);
            this.cmdDeleteRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdDeleteRecord.Name = "cmdDeleteRecord";
            this.cmdDeleteRecord.Size = new System.Drawing.Size(160, 34);
            this.cmdDeleteRecord.TabIndex = 154;
            this.cmdDeleteRecord.Text = "Delete Record";
            this.cmdDeleteRecord.UseVisualStyleBackColor = false;
            this.cmdDeleteRecord.Click += new System.EventHandler(this.cmdDeleteRecord_Click);
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(987, 609);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(196, 34);
            this.cmdSaveNewRecord.TabIndex = 155;
            this.cmdSaveNewRecord.Text = "Save Record";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // cmdAddNewRecord
            // 
            this.cmdAddNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddNewRecord.Location = new System.Drawing.Point(12, 609);
            this.cmdAddNewRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdAddNewRecord.Name = "cmdAddNewRecord";
            this.cmdAddNewRecord.Size = new System.Drawing.Size(212, 34);
            this.cmdAddNewRecord.TabIndex = 152;
            this.cmdAddNewRecord.Text = "Add New Enrollment";
            this.cmdAddNewRecord.UseVisualStyleBackColor = false;
            this.cmdAddNewRecord.Click += new System.EventHandler(this.cmdAddNewRecord_Click);
            // 
            // cmbStudentName
            // 
            this.cmbStudentName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStudentName.FormattingEnabled = true;
            this.cmbStudentName.Location = new System.Drawing.Point(195, 101);
            this.cmbStudentName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbStudentName.Name = "cmbStudentName";
            this.cmbStudentName.Size = new System.Drawing.Size(207, 28);
            this.cmbStudentName.TabIndex = 165;
            this.cmbStudentName.SelectedIndexChanged += new System.EventHandler(this.cmbStudentName_SelectedIndexChanged);
            // 
            // txtStudentId
            // 
            this.txtStudentId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentId.Location = new System.Drawing.Point(685, 102);
            this.txtStudentId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.ReadOnly = true;
            this.txtStudentId.Size = new System.Drawing.Size(207, 26);
            this.txtStudentId.TabIndex = 164;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(36, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 163;
            this.label3.Text = "Student Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(567, 106);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 20);
            this.label5.TabIndex = 162;
            this.label5.Text = "Student Id";
            // 
            // txtMaximumMarks
            // 
            this.txtMaximumMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaximumMarks.Location = new System.Drawing.Point(196, 228);
            this.txtMaximumMarks.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMaximumMarks.Name = "txtMaximumMarks";
            this.txtMaximumMarks.Size = new System.Drawing.Size(207, 26);
            this.txtMaximumMarks.TabIndex = 166;
            // 
            // txtSecuredMarks
            // 
            this.txtSecuredMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSecuredMarks.Location = new System.Drawing.Point(685, 227);
            this.txtSecuredMarks.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSecuredMarks.Name = "txtSecuredMarks";
            this.txtSecuredMarks.Size = new System.Drawing.Size(207, 26);
            this.txtSecuredMarks.TabIndex = 168;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(526, 229);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 20);
            this.label4.TabIndex = 167;
            this.label4.Text = "Secured Marks";
            // 
            // dtpEnrolledDate
            // 
            this.dtpEnrolledDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEnrolledDate.Location = new System.Drawing.Point(685, 62);
            this.dtpEnrolledDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpEnrolledDate.Name = "dtpEnrolledDate";
            this.dtpEnrolledDate.Size = new System.Drawing.Size(327, 26);
            this.dtpEnrolledDate.TabIndex = 170;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(537, 65);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(124, 20);
            this.label8.TabIndex = 169;
            this.label8.Text = "Enrolled Date";
            // 
            // txtSemester
            // 
            this.txtSemester.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSemester.Location = new System.Drawing.Point(187, 267);
            this.txtSemester.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSemester.Name = "txtSemester";
            this.txtSemester.Size = new System.Drawing.Size(207, 26);
            this.txtSemester.TabIndex = 172;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(71, 267);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(89, 20);
            this.label9.TabIndex = 171;
            this.label9.Text = "Semester";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(44, 66);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(120, 20);
            this.label10.TabIndex = 173;
            this.label10.Text = "Enrollment Id";
            // 
            // cmbEnrollment
            // 
            this.cmbEnrollment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEnrollment.FormattingEnabled = true;
            this.cmbEnrollment.Location = new System.Drawing.Point(196, 62);
            this.cmbEnrollment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbEnrollment.Name = "cmbEnrollment";
            this.cmbEnrollment.Size = new System.Drawing.Size(207, 28);
            this.cmbEnrollment.TabIndex = 174;
            this.cmbEnrollment.SelectedIndexChanged += new System.EventHandler(this.cmbEnrollment_SelectedIndexChanged);
            // 
            // dgvEnrollmentMaster
            // 
            this.dgvEnrollmentMaster.AllowUserToAddRows = false;
            this.dgvEnrollmentMaster.AllowUserToDeleteRows = false;
            this.dgvEnrollmentMaster.AllowUserToResizeColumns = false;
            this.dgvEnrollmentMaster.AllowUserToResizeRows = false;
            this.dgvEnrollmentMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnrollmentMaster.Location = new System.Drawing.Point(15, 273);
            this.dgvEnrollmentMaster.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.dgvEnrollmentMaster.MultiSelect = false;
            this.dgvEnrollmentMaster.Name = "dgvEnrollmentMaster";
            this.dgvEnrollmentMaster.ReadOnly = true;
            this.dgvEnrollmentMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEnrollmentMaster.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEnrollmentMaster.RowTemplate.Height = 24;
            this.dgvEnrollmentMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnrollmentMaster.Size = new System.Drawing.Size(1535, 315);
            this.dgvEnrollmentMaster.TabIndex = 175;
            this.dgvEnrollmentMaster.AllowUserToAddRowsChanged += new System.EventHandler(this.dgvEnrollmentMaster_AllowUserToAddRowsChanged);
            this.dgvEnrollmentMaster.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEnrollmentMaster_RowEnter);
            this.dgvEnrollmentMaster.SelectionChanged += new System.EventHandler(this.dgvEnrollmentMaster_SelectionChanged);
            // 
            // cmbFacultyName
            // 
            this.cmbFacultyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFacultyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFacultyName.FormattingEnabled = true;
            this.cmbFacultyName.Location = new System.Drawing.Point(195, 185);
            this.cmbFacultyName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbFacultyName.Name = "cmbFacultyName";
            this.cmbFacultyName.Size = new System.Drawing.Size(207, 28);
            this.cmbFacultyName.TabIndex = 179;
            this.cmbFacultyName.SelectedIndexChanged += new System.EventHandler(this.cmbFacultyName_SelectedIndexChanged);
            // 
            // txtFacultyId
            // 
            this.txtFacultyId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacultyId.Location = new System.Drawing.Point(685, 187);
            this.txtFacultyId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFacultyId.Name = "txtFacultyId";
            this.txtFacultyId.ReadOnly = true;
            this.txtFacultyId.Size = new System.Drawing.Size(207, 26);
            this.txtFacultyId.TabIndex = 178;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(36, 188);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(124, 20);
            this.label11.TabIndex = 177;
            this.label11.Text = "Faculty Name";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(567, 190);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(91, 20);
            this.label12.TabIndex = 176;
            this.label12.Text = "Faculty Id";
            // 
            // cmdAddExisitingEnrollment
            // 
            this.cmdAddExisitingEnrollment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddExisitingEnrollment.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddExisitingEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddExisitingEnrollment.Location = new System.Drawing.Point(249, 609);
            this.cmdAddExisitingEnrollment.Margin = new System.Windows.Forms.Padding(5);
            this.cmdAddExisitingEnrollment.Name = "cmdAddExisitingEnrollment";
            this.cmdAddExisitingEnrollment.Size = new System.Drawing.Size(296, 34);
            this.cmdAddExisitingEnrollment.TabIndex = 180;
            this.cmdAddExisitingEnrollment.Text = "Add To Existing Enrollment";
            this.cmdAddExisitingEnrollment.UseVisualStyleBackColor = false;
            this.cmdAddExisitingEnrollment.Click += new System.EventHandler(this.cmdAddExisitingEnrollment_Click);
            // 
            // cmdExport
            // 
            this.cmdExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExport.Location = new System.Drawing.Point(1019, 690);
            this.cmdExport.Margin = new System.Windows.Forms.Padding(5);
            this.cmdExport.Name = "cmdExport";
            this.cmdExport.Size = new System.Drawing.Size(164, 34);
            this.cmdExport.TabIndex = 181;
            this.cmdExport.Text = "Export To Excel";
            this.cmdExport.UseVisualStyleBackColor = false;
            this.cmdExport.Click += new System.EventHandler(this.cmdExport_Click);
            // 
            // frmEnrollmentMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1582, 745);
            this.Controls.Add(this.cmdExport);
            this.Controls.Add(this.cmdAddExisitingEnrollment);
            this.Controls.Add(this.cmbFacultyName);
            this.Controls.Add(this.txtFacultyId);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.dgvEnrollmentMaster);
            this.Controls.Add(this.cmbEnrollment);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtSemester);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dtpEnrolledDate);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSecuredMarks);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMaximumMarks);
            this.Controls.Add(this.cmbStudentName);
            this.Controls.Add(this.txtStudentId);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtSubjectCodeId);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbSubjectName);
            this.Controls.Add(this.cmdCancelNewRecord);
            this.Controls.Add(this.cmdDeleteRecord);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.cmdAddNewRecord);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEnrollmentMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Enrollment Master";
            this.Load += new System.EventHandler(this.frmEnrollmentMaster_Load);
            this.pnlScroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollmentMaster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSubjectCodeId;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button cmdNextRecord;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Button cmdLastRecord;
        private System.Windows.Forms.Button cmdPrevRecord;
        private System.Windows.Forms.Button cmdFirstRecord;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbSubjectName;
        private System.Windows.Forms.Button cmdCancelNewRecord;
        private System.Windows.Forms.Button cmdDeleteRecord;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Button cmdAddNewRecord;
        private System.Windows.Forms.ComboBox cmbStudentName;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMaximumMarks;
        private System.Windows.Forms.TextBox txtSecuredMarks;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpEnrolledDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSemester;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbEnrollment;
        private System.Windows.Forms.DataGridView dgvEnrollmentMaster;
        private System.Windows.Forms.ComboBox cmbFacultyName;
        private System.Windows.Forms.TextBox txtFacultyId;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button cmdAddExisitingEnrollment;
        private System.Windows.Forms.Button cmdExport;
    }
}