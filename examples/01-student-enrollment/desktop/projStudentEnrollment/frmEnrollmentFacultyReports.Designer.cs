namespace projStudentEnrollment
{
    partial class frmEnrollmentFacultyReports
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
            this.cmdExportPDF = new System.Windows.Forms.Button();
            this.cmdManipulateXML = new System.Windows.Forms.Button();
            this.chkEnrollment = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbEnrollment = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbFacultyName = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvFaculty = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdExportPDF
            // 
            this.cmdExportPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExportPDF.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExportPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExportPDF.Location = new System.Drawing.Point(439, 473);
            this.cmdExportPDF.Margin = new System.Windows.Forms.Padding(5);
            this.cmdExportPDF.Name = "cmdExportPDF";
            this.cmdExportPDF.Size = new System.Drawing.Size(164, 34);
            this.cmdExportPDF.TabIndex = 227;
            this.cmdExportPDF.Text = "Export To Pdf";
            this.cmdExportPDF.UseVisualStyleBackColor = false;
            this.cmdExportPDF.Click += new System.EventHandler(this.cmdExportPDF_Click);
            // 
            // cmdManipulateXML
            // 
            this.cmdManipulateXML.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdManipulateXML.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdManipulateXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdManipulateXML.Location = new System.Drawing.Point(224, 473);
            this.cmdManipulateXML.Margin = new System.Windows.Forms.Padding(5);
            this.cmdManipulateXML.Name = "cmdManipulateXML";
            this.cmdManipulateXML.Size = new System.Drawing.Size(164, 34);
            this.cmdManipulateXML.TabIndex = 226;
            this.cmdManipulateXML.Text = "Manipulate XML";
            this.cmdManipulateXML.UseVisualStyleBackColor = false;
            this.cmdManipulateXML.Click += new System.EventHandler(this.cmdManipulateXML_Click);
            // 
            // chkEnrollment
            // 
            this.chkEnrollment.AutoSize = true;
            this.chkEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEnrollment.Location = new System.Drawing.Point(454, 20);
            this.chkEnrollment.Name = "chkEnrollment";
            this.chkEnrollment.Size = new System.Drawing.Size(149, 24);
            this.chkEnrollment.TabIndex = 225;
            this.chkEnrollment.Text = "All Enrollment";
            this.chkEnrollment.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(304, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 20);
            this.label1.TabIndex = 224;
            this.label1.Text = "Faculty Report";
            // 
            // cmbEnrollment
            // 
            this.cmbEnrollment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEnrollment.FormattingEnabled = true;
            this.cmbEnrollment.Location = new System.Drawing.Point(224, 20);
            this.cmbEnrollment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbEnrollment.Name = "cmbEnrollment";
            this.cmbEnrollment.Size = new System.Drawing.Size(207, 28);
            this.cmbEnrollment.TabIndex = 223;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(72, 24);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(120, 20);
            this.label10.TabIndex = 222;
            this.label10.Text = "Enrollment Id";
            // 
            // cmbFacultyName
            // 
            this.cmbFacultyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFacultyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFacultyName.FormattingEnabled = true;
            this.cmbFacultyName.Location = new System.Drawing.Point(221, 67);
            this.cmbFacultyName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbFacultyName.Name = "cmbFacultyName";
            this.cmbFacultyName.Size = new System.Drawing.Size(207, 28);
            this.cmbFacultyName.TabIndex = 221;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(65, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 20);
            this.label3.TabIndex = 220;
            this.label3.Text = "Faculty Name";
            // 
            // dgvFaculty
            // 
            this.dgvFaculty.AllowUserToAddRows = false;
            this.dgvFaculty.AllowUserToDeleteRows = false;
            this.dgvFaculty.AllowUserToResizeColumns = false;
            this.dgvFaculty.AllowUserToResizeRows = false;
            this.dgvFaculty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFaculty.Location = new System.Drawing.Point(24, 137);
            this.dgvFaculty.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.dgvFaculty.MultiSelect = false;
            this.dgvFaculty.Name = "dgvFaculty";
            this.dgvFaculty.ReadOnly = true;
            this.dgvFaculty.RowHeadersWidth = 51;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvFaculty.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFaculty.RowTemplate.Height = 24;
            this.dgvFaculty.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFaculty.Size = new System.Drawing.Size(774, 314);
            this.dgvFaculty.TabIndex = 219;
            // 
            // frmEnrollmentFacultyReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(815, 528);
            this.Controls.Add(this.cmdExportPDF);
            this.Controls.Add(this.cmdManipulateXML);
            this.Controls.Add(this.chkEnrollment);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbEnrollment);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cmbFacultyName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvFaculty);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEnrollmentFacultyReports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Enrollment Faculty Reports";
            this.Load += new System.EventHandler(this.frmEnrollmentFacultyReports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaculty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdExportPDF;
        private System.Windows.Forms.Button cmdManipulateXML;
        private System.Windows.Forms.CheckBox chkEnrollment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbEnrollment;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbFacultyName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvFaculty;
    }
}