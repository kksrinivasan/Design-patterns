namespace projStudentEnrollment
{
    partial class frmSubjectFacultyMaster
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
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdNextRecord = new System.Windows.Forms.Button();
            this.cmdLastRecord = new System.Windows.Forms.Button();
            this.cmdPrevRecord = new System.Windows.Forms.Button();
            this.cmdClose = new System.Windows.Forms.Button();
            this.dgvFacultyMaster = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.cmdCancelNewRecord = new System.Windows.Forms.Button();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.cmdAddNewRecord = new System.Windows.Forms.Button();
            this.cmdFirstRecord = new System.Windows.Forms.Button();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFacultyName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chkIsDeleted = new System.Windows.Forms.CheckBox();
            this.cmbFacultyName = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyMaster)).BeginInit();
            this.pnlScroll.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(488, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 20);
            this.label5.TabIndex = 147;
            this.label5.Text = "Faculty Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(91, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 20);
            this.label2.TabIndex = 144;
            this.label2.Text = "Department";
            // 
            // cmdNextRecord
            // 
            this.cmdNextRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdNextRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdNextRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdNextRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNextRecord.Location = new System.Drawing.Point(173, 10);
            this.cmdNextRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdNextRecord.Name = "cmdNextRecord";
            this.cmdNextRecord.Size = new System.Drawing.Size(155, 34);
            this.cmdNextRecord.TabIndex = 37;
            this.cmdNextRecord.Text = "Next Faculty";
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
            this.cmdLastRecord.Location = new System.Drawing.Point(505, 10);
            this.cmdLastRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdLastRecord.Name = "cmdLastRecord";
            this.cmdLastRecord.Size = new System.Drawing.Size(155, 34);
            this.cmdLastRecord.TabIndex = 39;
            this.cmdLastRecord.Text = "Last Faculty";
            this.cmdLastRecord.UseVisualStyleBackColor = false;
            this.cmdLastRecord.Click += new System.EventHandler(this.cmdLastRecord_Click);
            // 
            // cmdPrevRecord
            // 
            this.cmdPrevRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdPrevRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdPrevRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdPrevRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrevRecord.Location = new System.Drawing.Point(341, 10);
            this.cmdPrevRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdPrevRecord.Name = "cmdPrevRecord";
            this.cmdPrevRecord.Size = new System.Drawing.Size(155, 34);
            this.cmdPrevRecord.TabIndex = 38;
            this.cmdPrevRecord.Text = "Prev Faculty";
            this.cmdPrevRecord.UseVisualStyleBackColor = false;
            this.cmdPrevRecord.EnabledChanged += new System.EventHandler(this.cmdPrevRecord_EnabledChanged);
            this.cmdPrevRecord.Click += new System.EventHandler(this.cmdPrevRecord_Click);
            // 
            // cmdClose
            // 
            this.cmdClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(697, 523);
            this.cmdClose.Margin = new System.Windows.Forms.Padding(5);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(123, 34);
            this.cmdClose.TabIndex = 160;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = false;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // dgvFacultyMaster
            // 
            this.dgvFacultyMaster.AllowUserToAddRows = false;
            this.dgvFacultyMaster.AllowUserToDeleteRows = false;
            this.dgvFacultyMaster.AllowUserToResizeColumns = false;
            this.dgvFacultyMaster.AllowUserToResizeRows = false;
            this.dgvFacultyMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacultyMaster.Location = new System.Drawing.Point(32, 206);
            this.dgvFacultyMaster.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvFacultyMaster.MultiSelect = false;
            this.dgvFacultyMaster.Name = "dgvFacultyMaster";
            this.dgvFacultyMaster.ReadOnly = true;
            this.dgvFacultyMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvFacultyMaster.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFacultyMaster.RowTemplate.Height = 24;
            this.dgvFacultyMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFacultyMaster.Size = new System.Drawing.Size(845, 298);
            this.dgvFacultyMaster.TabIndex = 159;
            this.dgvFacultyMaster.ColumnAdded += new System.Windows.Forms.DataGridViewColumnEventHandler(this.dgvFacultyMaster_ColumnAdded);
            this.dgvFacultyMaster.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFacultyMaster_RowEnter);
            this.dgvFacultyMaster.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvFacultyMaster_RowPostPaint);
            this.dgvFacultyMaster.SelectionChanged += new System.EventHandler(this.dgvFacultyMaster_SelectionChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(377, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(134, 20);
            this.label7.TabIndex = 158;
            this.label7.Text = "Faculty Master";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Location = new System.Drawing.Point(235, 114);
            this.cmbDepartment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(207, 28);
            this.cmbDepartment.TabIndex = 157;
            // 
            // cmdCancelNewRecord
            // 
            this.cmdCancelNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdCancelNewRecord.Enabled = false;
            this.cmdCancelNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCancelNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancelNewRecord.Location = new System.Drawing.Point(252, 520);
            this.cmdCancelNewRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdCancelNewRecord.Name = "cmdCancelNewRecord";
            this.cmdCancelNewRecord.Size = new System.Drawing.Size(213, 41);
            this.cmdCancelNewRecord.TabIndex = 153;
            this.cmdCancelNewRecord.Text = "Cancel New Record";
            this.cmdCancelNewRecord.UseVisualStyleBackColor = false;
            this.cmdCancelNewRecord.Click += new System.EventHandler(this.cmdCancelNewRecord_Click);
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(499, 523);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(164, 34);
            this.cmdSaveNewRecord.TabIndex = 155;
            this.cmdSaveNewRecord.Text = "Save Record";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.EnabledChanged += new System.EventHandler(this.cmdSaveNewRecord_EnabledChanged);
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // cmdAddNewRecord
            // 
            this.cmdAddNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddNewRecord.Location = new System.Drawing.Point(29, 523);
            this.cmdAddNewRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdAddNewRecord.Name = "cmdAddNewRecord";
            this.cmdAddNewRecord.Size = new System.Drawing.Size(189, 34);
            this.cmdAddNewRecord.TabIndex = 152;
            this.cmdAddNewRecord.Text = "Add New Record";
            this.cmdAddNewRecord.UseVisualStyleBackColor = false;
            this.cmdAddNewRecord.EnabledChanged += new System.EventHandler(this.cmdAddNewRecord_EnabledChanged);
            this.cmdAddNewRecord.Click += new System.EventHandler(this.cmdAddNewRecord_Click);
            // 
            // cmdFirstRecord
            // 
            this.cmdFirstRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdFirstRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdFirstRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdFirstRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdFirstRecord.Location = new System.Drawing.Point(8, 10);
            this.cmdFirstRecord.Margin = new System.Windows.Forms.Padding(5);
            this.cmdFirstRecord.Name = "cmdFirstRecord";
            this.cmdFirstRecord.Size = new System.Drawing.Size(155, 34);
            this.cmdFirstRecord.TabIndex = 36;
            this.cmdFirstRecord.Text = "First Faculty";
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
            this.pnlScroll.Location = new System.Drawing.Point(32, 567);
            this.pnlScroll.Margin = new System.Windows.Forms.Padding(5);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(673, 60);
            this.pnlScroll.TabIndex = 156;
            // 
            // txtDesignation
            // 
            this.txtDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesignation.Location = new System.Drawing.Point(656, 113);
            this.txtDesignation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(207, 26);
            this.txtDesignation.TabIndex = 164;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(509, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 20);
            this.label1.TabIndex = 163;
            this.label1.Text = "Designation";
            // 
            // txtFacultyName
            // 
            this.txtFacultyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacultyName.Location = new System.Drawing.Point(656, 71);
            this.txtFacultyName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtFacultyName.Name = "txtFacultyName";
            this.txtFacultyName.Size = new System.Drawing.Size(207, 26);
            this.txtFacultyName.TabIndex = 165;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(72, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 20);
            this.label4.TabIndex = 166;
            this.label4.Text = "Faculty Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(91, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 20);
            this.label3.TabIndex = 168;
            this.label3.Text = "Is Deleted";
            // 
            // chkIsDeleted
            // 
            this.chkIsDeleted.AutoSize = true;
            this.chkIsDeleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsDeleted.Location = new System.Drawing.Point(235, 167);
            this.chkIsDeleted.Margin = new System.Windows.Forms.Padding(4);
            this.chkIsDeleted.Name = "chkIsDeleted";
            this.chkIsDeleted.Size = new System.Drawing.Size(117, 24);
            this.chkIsDeleted.TabIndex = 169;
            this.chkIsDeleted.Text = "Is Deleted";
            this.chkIsDeleted.UseVisualStyleBackColor = true;
            // 
            // cmbFacultyName
            // 
            this.cmbFacultyName.DisplayMember = "FacultyId";
            this.cmbFacultyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFacultyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFacultyName.FormattingEnabled = true;
            this.cmbFacultyName.Location = new System.Drawing.Point(235, 67);
            this.cmbFacultyName.Margin = new System.Windows.Forms.Padding(4);
            this.cmbFacultyName.Name = "cmbFacultyName";
            this.cmbFacultyName.Size = new System.Drawing.Size(207, 28);
            this.cmbFacultyName.TabIndex = 170;
            this.cmbFacultyName.ValueMember = "FacultyId";
            this.cmbFacultyName.SelectedIndexChanged += new System.EventHandler(this.cmbFacultyName_SelectedIndexChanged);
            // 
            // frmSubjectFacultyMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(909, 654);
            this.Controls.Add(this.cmbFacultyName);
            this.Controls.Add(this.chkIsDeleted);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtFacultyName);
            this.Controls.Add(this.txtDesignation);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.dgvFacultyMaster);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbDepartment);
            this.Controls.Add(this.cmdCancelNewRecord);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.cmdAddNewRecord);
            this.Controls.Add(this.pnlScroll);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSubjectFacultyMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmSubjectFacultyMaster";
            this.Load += new System.EventHandler(this.frmSubjectFacultyMaster_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyMaster)).EndInit();
            this.pnlScroll.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button cmdNextRecord;
        private System.Windows.Forms.Button cmdLastRecord;
        private System.Windows.Forms.Button cmdPrevRecord;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.DataGridView dgvFacultyMaster;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Button cmdCancelNewRecord;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Button cmdAddNewRecord;
        private System.Windows.Forms.Button cmdFirstRecord;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFacultyName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkIsDeleted;
        private System.Windows.Forms.ComboBox cmbFacultyName;
    }
}