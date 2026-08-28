namespace BACHFLOWERXML
{
    partial class frmPatientMaster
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmdPrevRecord = new System.Windows.Forms.Button();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.cmdNextRecord = new System.Windows.Forms.Button();
            this.cmdLastRecord = new System.Windows.Forms.Button();
            this.cmdFirstRecord = new System.Windows.Forms.Button();
            this.cmbMinute = new System.Windows.Forms.ComboBox();
            this.cmbHour = new System.Windows.Forms.ComboBox();
            this.cmdAddNewConsultation = new System.Windows.Forms.Button();
            this.chkIsDeleted = new System.Windows.Forms.CheckBox();
            this.cmdDeleteEntries2 = new System.Windows.Forms.Button();
            this.cmdSelect2 = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.cmdSelect1 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.cmdDeleteEntries1 = new System.Windows.Forms.Button();
            this.txtSymptoms = new System.Windows.Forms.TextBox();
            this.lblConsultationDate = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lstSuggestedMedicine = new System.Windows.Forms.ListBox();
            this.cmdAddSuggestedName = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pbBachFlowers = new System.Windows.Forms.PictureBox();
            this.cmdCloseForm = new System.Windows.Forms.Button();
            this.cmdCancelNewConsultation = new System.Windows.Forms.Button();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.cmdAddNewRecord = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbDoctorsName = new System.Windows.Forms.ComboBox();
            this.dtpConsultingDate1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rtbDiagnosis = new System.Windows.Forms.RichTextBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.CmbPatientName = new System.Windows.Forms.ComboBox();
            this.cmdCancelPatient = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.dtpConsultingDate2 = new System.Windows.Forms.DateTimePicker();
            this.cmdGeneratePrescription = new System.Windows.Forms.Button();
            this.cmdFlowers = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlScroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBachFlowers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdPrevRecord
            // 
            this.cmdPrevRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdPrevRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdPrevRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdPrevRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrevRecord.Location = new System.Drawing.Point(13, 63);
            this.cmdPrevRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdPrevRecord.Name = "cmdPrevRecord";
            this.cmdPrevRecord.Size = new System.Drawing.Size(189, 28);
            this.cmdPrevRecord.TabIndex = 26;
            this.cmdPrevRecord.Text = "Prev Patient";
            this.cmdPrevRecord.UseVisualStyleBackColor = false;
            this.cmdPrevRecord.EnabledChanged += new System.EventHandler(this.cmdPrevRecord_EnabledChanged);
            this.cmdPrevRecord.Click += new System.EventHandler(this.cmdPrevRecord_Click);
            // 
            // pnlScroll
            // 
            this.pnlScroll.BackColor = System.Drawing.SystemColors.Control;
            this.pnlScroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlScroll.Controls.Add(this.cmdNextRecord);
            this.pnlScroll.Controls.Add(this.cmdLastRecord);
            this.pnlScroll.Controls.Add(this.cmdPrevRecord);
            this.pnlScroll.Controls.Add(this.cmdFirstRecord);
            this.pnlScroll.Location = new System.Drawing.Point(1112, 787);
            this.pnlScroll.Margin = new System.Windows.Forms.Padding(4);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(413, 111);
            this.pnlScroll.TabIndex = 320;
            // 
            // cmdNextRecord
            // 
            this.cmdNextRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdNextRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdNextRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdNextRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNextRecord.Location = new System.Drawing.Point(210, 7);
            this.cmdNextRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdNextRecord.Name = "cmdNextRecord";
            this.cmdNextRecord.Size = new System.Drawing.Size(189, 28);
            this.cmdNextRecord.TabIndex = 25;
            this.cmdNextRecord.Text = "Next Patient";
            this.cmdNextRecord.UseVisualStyleBackColor = false;
            this.cmdNextRecord.EnabledChanged += new System.EventHandler(this.cmdNextRecord_EnabledChanged);
            this.cmdNextRecord.Click += new System.EventHandler(this.cmdNextRecord_Click);
            // 
            // cmdLastRecord
            // 
            this.cmdLastRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdLastRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdLastRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdLastRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLastRecord.Location = new System.Drawing.Point(210, 63);
            this.cmdLastRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdLastRecord.Name = "cmdLastRecord";
            this.cmdLastRecord.Size = new System.Drawing.Size(189, 28);
            this.cmdLastRecord.TabIndex = 27;
            this.cmdLastRecord.Text = "Last Patient";
            this.cmdLastRecord.UseVisualStyleBackColor = false;
            this.cmdLastRecord.EnabledChanged += new System.EventHandler(this.cmdLastRecord_EnabledChanged);
            this.cmdLastRecord.Click += new System.EventHandler(this.cmdLastRecord_Click);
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
            this.cmdFirstRecord.TabIndex = 24;
            this.cmdFirstRecord.Text = "First Patient";
            this.cmdFirstRecord.UseVisualStyleBackColor = false;
            this.cmdFirstRecord.EnabledChanged += new System.EventHandler(this.cmdFirstRecord_EnabledChanged);
            this.cmdFirstRecord.Click += new System.EventHandler(this.cmdFirstRecord_Click);
            // 
            // cmbMinute
            // 
            this.cmbMinute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMinute.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMinute.FormattingEnabled = true;
            this.cmbMinute.Location = new System.Drawing.Point(430, 178);
            this.cmbMinute.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbMinute.Name = "cmbMinute";
            this.cmbMinute.Size = new System.Drawing.Size(112, 28);
            this.cmbMinute.TabIndex = 6;
            // 
            // cmbHour
            // 
            this.cmbHour.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHour.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbHour.FormattingEnabled = true;
            this.cmbHour.Location = new System.Drawing.Point(302, 177);
            this.cmbHour.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbHour.Name = "cmbHour";
            this.cmbHour.Size = new System.Drawing.Size(112, 28);
            this.cmbHour.TabIndex = 5;
            // 
            // cmdAddNewConsultation
            // 
            this.cmdAddNewConsultation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddNewConsultation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddNewConsultation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddNewConsultation.Location = new System.Drawing.Point(39, 807);
            this.cmdAddNewConsultation.Margin = new System.Windows.Forms.Padding(4);
            this.cmdAddNewConsultation.Name = "cmdAddNewConsultation";
            this.cmdAddNewConsultation.Size = new System.Drawing.Size(157, 49);
            this.cmdAddNewConsultation.TabIndex = 19;
            this.cmdAddNewConsultation.Text = "Add New Consultation";
            this.cmdAddNewConsultation.UseVisualStyleBackColor = false;
            this.cmdAddNewConsultation.EnabledChanged += new System.EventHandler(this.cmdAddNewConsultation_EnabledChanged);
            this.cmdAddNewConsultation.Click += new System.EventHandler(this.cmdAddNewConsultation_Click);
            // 
            // chkIsDeleted
            // 
            this.chkIsDeleted.AutoSize = true;
            this.chkIsDeleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsDeleted.Location = new System.Drawing.Point(161, 290);
            this.chkIsDeleted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkIsDeleted.Name = "chkIsDeleted";
            this.chkIsDeleted.Size = new System.Drawing.Size(111, 24);
            this.chkIsDeleted.TabIndex = 11;
            this.chkIsDeleted.Text = "IsDeleted";
            this.chkIsDeleted.UseVisualStyleBackColor = true;
            // 
            // cmdDeleteEntries2
            // 
            this.cmdDeleteEntries2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDeleteEntries2.Location = new System.Drawing.Point(1620, 252);
            this.cmdDeleteEntries2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdDeleteEntries2.Name = "cmdDeleteEntries2";
            this.cmdDeleteEntries2.Size = new System.Drawing.Size(278, 34);
            this.cmdDeleteEntries2.TabIndex = 16;
            this.cmdDeleteEntries2.Text = "Delete Column 2 Entries";
            this.cmdDeleteEntries2.UseVisualStyleBackColor = true;
            this.cmdDeleteEntries2.Click += new System.EventHandler(this.cmdDeleteEntries2_Click);
            // 
            // cmdSelect2
            // 
            this.cmdSelect2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelect2.Location = new System.Drawing.Point(393, 212);
            this.cmdSelect2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdSelect2.Name = "cmdSelect2";
            this.cmdSelect2.Size = new System.Drawing.Size(153, 32);
            this.cmdSelect2.TabIndex = 8;
            this.cmdSelect2.Text = "SELECT 2";
            this.cmdSelect2.UseVisualStyleBackColor = true;
            this.cmdSelect2.EnabledChanged += new System.EventHandler(this.cmdSelect2_EnabledChanged);
            this.cmdSelect2.Click += new System.EventHandler(this.cmdSelect2_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Maroon;
            this.label10.Location = new System.Drawing.Point(31, 561);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(139, 20);
            this.label10.TabIndex = 317;
            this.label10.Text = "Consulted Date";
            // 
            // txtPatientName
            // 
            this.txtPatientName.BackColor = System.Drawing.Color.White;
            this.txtPatientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtPatientName.Location = new System.Drawing.Point(241, 64);
            this.txtPatientName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(305, 26);
            this.txtPatientName.TabIndex = 2;
            // 
            // cmdSelect1
            // 
            this.cmdSelect1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelect1.Location = new System.Drawing.Point(233, 212);
            this.cmdSelect1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdSelect1.Name = "cmdSelect1";
            this.cmdSelect1.Size = new System.Drawing.Size(155, 32);
            this.cmdSelect1.TabIndex = 7;
            this.cmdSelect1.Text = "SELECT 1";
            this.cmdSelect1.UseVisualStyleBackColor = true;
            this.cmdSelect1.EnabledChanged += new System.EventHandler(this.cmdSelect1_EnabledChanged);
            this.cmdSelect1.Click += new System.EventHandler(this.cmdSelect1_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(44, 183);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(176, 20);
            this.label9.TabIndex = 316;
            this.label9.Text = "Dosage Hour/Minute";
            this.label9.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // cmdDeleteEntries1
            // 
            this.cmdDeleteEntries1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDeleteEntries1.Location = new System.Drawing.Point(1375, 251);
            this.cmdDeleteEntries1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdDeleteEntries1.Name = "cmdDeleteEntries1";
            this.cmdDeleteEntries1.Size = new System.Drawing.Size(231, 34);
            this.cmdDeleteEntries1.TabIndex = 15;
            this.cmdDeleteEntries1.Text = "Delete Column1 Entries";
            this.cmdDeleteEntries1.UseVisualStyleBackColor = true;
            this.cmdDeleteEntries1.Click += new System.EventHandler(this.cmdDeleteEntries1_Click);
            // 
            // txtSymptoms
            // 
            this.txtSymptoms.BackColor = System.Drawing.Color.White;
            this.txtSymptoms.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSymptoms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtSymptoms.Location = new System.Drawing.Point(241, 100);
            this.txtSymptoms.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSymptoms.Name = "txtSymptoms";
            this.txtSymptoms.Size = new System.Drawing.Size(305, 26);
            this.txtSymptoms.TabIndex = 3;
            // 
            // lblConsultationDate
            // 
            this.lblConsultationDate.AutoSize = true;
            this.lblConsultationDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsultationDate.ForeColor = System.Drawing.Color.Maroon;
            this.lblConsultationDate.Location = new System.Drawing.Point(28, 331);
            this.lblConsultationDate.Name = "lblConsultationDate";
            this.lblConsultationDate.Size = new System.Drawing.Size(139, 20);
            this.lblConsultationDate.TabIndex = 315;
            this.lblConsultationDate.Text = "Consulted Date";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(23, 327);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dataGridView1.ShowCellErrors = false;
            this.dataGridView1.Size = new System.Drawing.Size(1889, 224);
            this.dataGridView1.TabIndex = 17;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEnter);
            this.dataGridView1.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellLeave);
            this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
            this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            this.dataGridView1.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_ColumnHeaderMouseClick);
            this.dataGridView1.CurrentCellDirtyStateChanged += new System.EventHandler(this.dataGridView1_CurrentCellDirtyStateChanged);
            this.dataGridView1.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_RowEnter);
            this.dataGridView1.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dataGridView1_RowsAdded);
            this.dataGridView1.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dataGridView1_RowsRemoved);
            this.dataGridView1.CursorChanged += new System.EventHandler(this.dataGridView1_CursorChanged);
            // 
            // lstSuggestedMedicine
            // 
            this.lstSuggestedMedicine.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstSuggestedMedicine.FormattingEnabled = true;
            this.lstSuggestedMedicine.ItemHeight = 20;
            this.lstSuggestedMedicine.Location = new System.Drawing.Point(1368, 36);
            this.lstSuggestedMedicine.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstSuggestedMedicine.Name = "lstSuggestedMedicine";
            this.lstSuggestedMedicine.Size = new System.Drawing.Size(518, 184);
            this.lstSuggestedMedicine.TabIndex = 13;
            this.lstSuggestedMedicine.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstSuggestedMedicine_MouseDoubleClick);
            // 
            // cmdAddSuggestedName
            // 
            this.cmdAddSuggestedName.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddSuggestedName.Location = new System.Drawing.Point(1218, 227);
            this.cmdAddSuggestedName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdAddSuggestedName.Name = "cmdAddSuggestedName";
            this.cmdAddSuggestedName.Size = new System.Drawing.Size(151, 85);
            this.cmdAddSuggestedName.TabIndex = 14;
            this.cmdAddSuggestedName.Text = "ADD SUGGESTED MEDICINE";
            this.cmdAddSuggestedName.UseVisualStyleBackColor = true;
            this.cmdAddSuggestedName.Click += new System.EventHandler(this.cmdAddSuggestedName_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(319, 292);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(191, 20);
            this.label8.TabIndex = 313;
            this.label8.Text = "Prescribed Medicines";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(1364, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(186, 20);
            this.label7.TabIndex = 312;
            this.label7.Text = "Suggested Medicines";
            // 
            // pbBachFlowers
            // 
            this.pbBachFlowers.Location = new System.Drawing.Point(556, 25);
            this.pbBachFlowers.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pbBachFlowers.Name = "pbBachFlowers";
            this.pbBachFlowers.Size = new System.Drawing.Size(315, 215);
            this.pbBachFlowers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbBachFlowers.TabIndex = 311;
            this.pbBachFlowers.TabStop = false;
            // 
            // cmdCloseForm
            // 
            this.cmdCloseForm.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.cmdCloseForm.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCloseForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCloseForm.Location = new System.Drawing.Point(1793, 807);
            this.cmdCloseForm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdCloseForm.Name = "cmdCloseForm";
            this.cmdCloseForm.Size = new System.Drawing.Size(119, 49);
            this.cmdCloseForm.TabIndex = 29;
            this.cmdCloseForm.Text = "CLOSE";
            this.cmdCloseForm.UseVisualStyleBackColor = false;
            this.cmdCloseForm.Click += new System.EventHandler(this.cmdCloseForm_Click);
            // 
            // cmdCancelNewConsultation
            // 
            this.cmdCancelNewConsultation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdCancelNewConsultation.Enabled = false;
            this.cmdCancelNewConsultation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCancelNewConsultation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancelNewConsultation.Location = new System.Drawing.Point(218, 807);
            this.cmdCancelNewConsultation.Margin = new System.Windows.Forms.Padding(4);
            this.cmdCancelNewConsultation.Name = "cmdCancelNewConsultation";
            this.cmdCancelNewConsultation.Size = new System.Drawing.Size(184, 49);
            this.cmdCancelNewConsultation.TabIndex = 20;
            this.cmdCancelNewConsultation.Text = "Cancel New Consultation";
            this.cmdCancelNewConsultation.UseVisualStyleBackColor = false;
            this.cmdCancelNewConsultation.EnabledChanged += new System.EventHandler(this.cmdCancelNewConsultation_EnabledChanged);
            this.cmdCancelNewConsultation.Click += new System.EventHandler(this.cmdCancelNewRecord_Click);
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(878, 817);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(189, 39);
            this.cmdSaveNewRecord.TabIndex = 23;
            this.cmdSaveNewRecord.Text = "Save Patient";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // cmdAddNewRecord
            // 
            this.cmdAddNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddNewRecord.Location = new System.Drawing.Point(426, 817);
            this.cmdAddNewRecord.Margin = new System.Windows.Forms.Padding(4);
            this.cmdAddNewRecord.Name = "cmdAddNewRecord";
            this.cmdAddNewRecord.Size = new System.Drawing.Size(189, 39);
            this.cmdAddNewRecord.TabIndex = 21;
            this.cmdAddNewRecord.Text = "Add New Patient";
            this.cmdAddNewRecord.UseVisualStyleBackColor = false;
            this.cmdAddNewRecord.EnabledChanged += new System.EventHandler(this.cmdAddNewRecord_EnabledChanged);
            this.cmdAddNewRecord.Click += new System.EventHandler(this.cmdAddNewRecord_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(101, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 20);
            this.label6.TabIndex = 303;
            this.label6.Text = "Patient Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(94, 140);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 20);
            this.label5.TabIndex = 302;
            this.label5.Text = "Doctors Name";
            // 
            // cmbDoctorsName
            // 
            this.cmbDoctorsName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoctorsName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDoctorsName.FormattingEnabled = true;
            this.cmbDoctorsName.Location = new System.Drawing.Point(241, 136);
            this.cmbDoctorsName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbDoctorsName.Name = "cmbDoctorsName";
            this.cmbDoctorsName.Size = new System.Drawing.Size(309, 28);
            this.cmbDoctorsName.TabIndex = 4;
            this.cmbDoctorsName.SelectedIndexChanged += new System.EventHandler(this.cmbDoctorsName_SelectedIndexChanged);
            // 
            // dtpConsultingDate1
            // 
            this.dtpConsultingDate1.Enabled = false;
            this.dtpConsultingDate1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpConsultingDate1.Location = new System.Drawing.Point(170, 254);
            this.dtpConsultingDate1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpConsultingDate1.Name = "dtpConsultingDate1";
            this.dtpConsultingDate1.Size = new System.Drawing.Size(310, 27);
            this.dtpConsultingDate1.TabIndex = 9;
            this.dtpConsultingDate1.ValueChanged += new System.EventHandler(this.dtpConsultingDate1_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 257);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(146, 20);
            this.label4.TabIndex = 299;
            this.label4.Text = "Consulted Date1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(125, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 20);
            this.label3.TabIndex = 295;
            this.label3.Text = "Symptoms";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(876, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 20);
            this.label2.TabIndex = 292;
            this.label2.Text = "Diagnosis";
            // 
            // rtbDiagnosis
            // 
            this.rtbDiagnosis.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbDiagnosis.Location = new System.Drawing.Point(880, 36);
            this.rtbDiagnosis.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtbDiagnosis.Name = "rtbDiagnosis";
            this.rtbDiagnosis.Size = new System.Drawing.Size(479, 184);
            this.rtbDiagnosis.TabIndex = 12;
            this.rtbDiagnosis.Text = "";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(27, 554);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dataGridView2.Size = new System.Drawing.Size(1885, 224);
            this.dataGridView2.TabIndex = 18;
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
            this.dataGridView2.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellEnter);
            this.dataGridView2.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView2_CellMouseClick);
            this.dataGridView2.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellValueChanged);
            this.dataGridView2.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_RowEnter);
            this.dataGridView2.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dataGridView2_RowsAdded);
            this.dataGridView2.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dataGridView2_RowsRemoved);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(101, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 20);
            this.label1.TabIndex = 286;
            this.label1.Text = "Patient Name";
            // 
            // CmbPatientName
            // 
            this.CmbPatientName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPatientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbPatientName.FormattingEnabled = true;
            this.CmbPatientName.Location = new System.Drawing.Point(241, 23);
            this.CmbPatientName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CmbPatientName.Name = "CmbPatientName";
            this.CmbPatientName.Size = new System.Drawing.Size(305, 28);
            this.CmbPatientName.TabIndex = 1;
            this.CmbPatientName.SelectedIndexChanged += new System.EventHandler(this.CmbPatientName_SelectedIndexChanged);
            this.CmbPatientName.SelectedValueChanged += new System.EventHandler(this.CmbPatientName_SelectedValueChanged);
            this.CmbPatientName.RightToLeftChanged += new System.EventHandler(this.CmbPatientName_RightToLeftChanged);
            // 
            // cmdCancelPatient
            // 
            this.cmdCancelPatient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdCancelPatient.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCancelPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancelPatient.Location = new System.Drawing.Point(639, 817);
            this.cmdCancelPatient.Margin = new System.Windows.Forms.Padding(4);
            this.cmdCancelPatient.Name = "cmdCancelPatient";
            this.cmdCancelPatient.Size = new System.Drawing.Size(214, 39);
            this.cmdCancelPatient.TabIndex = 22;
            this.cmdCancelPatient.Text = "Cancel New Patient";
            this.cmdCancelPatient.UseVisualStyleBackColor = false;
            this.cmdCancelPatient.EnabledChanged += new System.EventHandler(this.cmdCancelPatient_EnabledChanged);
            this.cmdCancelPatient.Click += new System.EventHandler(this.cmdCancelPatient_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(486, 257);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(146, 20);
            this.label11.TabIndex = 322;
            this.label11.Text = "Consulted Date2";
            // 
            // dtpConsultingDate2
            // 
            this.dtpConsultingDate2.Enabled = false;
            this.dtpConsultingDate2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpConsultingDate2.Location = new System.Drawing.Point(523, 288);
            this.dtpConsultingDate2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpConsultingDate2.Name = "dtpConsultingDate2";
            this.dtpConsultingDate2.Size = new System.Drawing.Size(328, 27);
            this.dtpConsultingDate2.TabIndex = 10;
            // 
            // cmdGeneratePrescription
            // 
            this.cmdGeneratePrescription.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.cmdGeneratePrescription.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdGeneratePrescription.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdGeneratePrescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGeneratePrescription.Location = new System.Drawing.Point(1546, 807);
            this.cmdGeneratePrescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmdGeneratePrescription.Name = "cmdGeneratePrescription";
            this.cmdGeneratePrescription.Size = new System.Drawing.Size(241, 72);
            this.cmdGeneratePrescription.TabIndex = 28;
            this.cmdGeneratePrescription.Text = "Generate Prescription";
            this.cmdGeneratePrescription.UseVisualStyleBackColor = false;
            this.cmdGeneratePrescription.Click += new System.EventHandler(this.cmdGeneratePrescription_Click);
            // 
            // cmdFlowers
            // 
            this.cmdFlowers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdFlowers.Location = new System.Drawing.Point(900, 229);
            this.cmdFlowers.Name = "cmdFlowers";
            this.cmdFlowers.Size = new System.Drawing.Size(153, 61);
            this.cmdFlowers.TabIndex = 323;
            this.cmdFlowers.Text = "Complete Set of Flowers 1";
            this.cmdFlowers.UseVisualStyleBackColor = true;
            this.cmdFlowers.Click += new System.EventHandler(this.cmdFlowers_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(1059, 229);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(153, 61);
            this.button1.TabIndex = 324;
            this.button1.Text = "Complete Set of Flowers 2";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmPatientMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 899);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmdFlowers);
            this.Controls.Add(this.cmdGeneratePrescription);
            this.Controls.Add(this.dtpConsultingDate2);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cmdCancelPatient);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.cmbMinute);
            this.Controls.Add(this.cmbHour);
            this.Controls.Add(this.cmdAddNewConsultation);
            this.Controls.Add(this.chkIsDeleted);
            this.Controls.Add(this.cmdDeleteEntries2);
            this.Controls.Add(this.cmdSelect2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtPatientName);
            this.Controls.Add(this.cmdSelect1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cmdDeleteEntries1);
            this.Controls.Add(this.txtSymptoms);
            this.Controls.Add(this.lblConsultationDate);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lstSuggestedMedicine);
            this.Controls.Add(this.cmdAddSuggestedName);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.pbBachFlowers);
            this.Controls.Add(this.cmdCloseForm);
            this.Controls.Add(this.cmdCancelNewConsultation);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.cmdAddNewRecord);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbDoctorsName);
            this.Controls.Add(this.dtpConsultingDate1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rtbDiagnosis);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CmbPatientName);
            this.Name = "frmPatientMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Patient Master";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmPatientMaster_Load);
            this.pnlScroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBachFlowers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdPrevRecord;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Button cmdNextRecord;
        private System.Windows.Forms.Button cmdLastRecord;
        private System.Windows.Forms.Button cmdFirstRecord;
        private System.Windows.Forms.ComboBox cmbMinute;
        private System.Windows.Forms.ComboBox cmbHour;
        private System.Windows.Forms.Button cmdAddNewConsultation;
        private System.Windows.Forms.CheckBox chkIsDeleted;
        private System.Windows.Forms.Button cmdDeleteEntries2;
        private System.Windows.Forms.Button cmdSelect2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.Button cmdSelect1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button cmdDeleteEntries1;
        private System.Windows.Forms.TextBox txtSymptoms;
        private System.Windows.Forms.Label lblConsultationDate;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ListBox lstSuggestedMedicine;
        private System.Windows.Forms.Button cmdAddSuggestedName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pbBachFlowers;
        private System.Windows.Forms.Button cmdCloseForm;
        private System.Windows.Forms.Button cmdCancelNewConsultation;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Button cmdAddNewRecord;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDoctorsName;
        private System.Windows.Forms.DateTimePicker dtpConsultingDate1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rtbDiagnosis;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CmbPatientName;
        private System.Windows.Forms.Button cmdCancelPatient;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dtpConsultingDate2;
        private System.Windows.Forms.Button cmdGeneratePrescription;
        private System.Windows.Forms.Button cmdFlowers;
        private System.Windows.Forms.Button button1;
    }
}

