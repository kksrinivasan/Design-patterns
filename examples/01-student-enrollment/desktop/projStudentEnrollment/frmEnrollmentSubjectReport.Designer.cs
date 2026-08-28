namespace projStudentEnrollment
{
    partial class frmEnrollmentSubjectReport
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
            this.cmbSubjectName = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvSubject = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubject)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdExportPDF
            // 
            this.cmdExportPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExportPDF.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExportPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExportPDF.Location = new System.Drawing.Point(439, 479);
            this.cmdExportPDF.Margin = new System.Windows.Forms.Padding(5);
            this.cmdExportPDF.Name = "cmdExportPDF";
            this.cmdExportPDF.Size = new System.Drawing.Size(164, 34);
            this.cmdExportPDF.TabIndex = 218;
            this.cmdExportPDF.Text = "Export To Pdf";
            this.cmdExportPDF.UseVisualStyleBackColor = false;
            this.cmdExportPDF.Click += new System.EventHandler(this.cmdExportPDF_Click);
            // 
            // cmdManipulateXML
            // 
            this.cmdManipulateXML.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdManipulateXML.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdManipulateXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdManipulateXML.Location = new System.Drawing.Point(224, 479);
            this.cmdManipulateXML.Margin = new System.Windows.Forms.Padding(5);
            this.cmdManipulateXML.Name = "cmdManipulateXML";
            this.cmdManipulateXML.Size = new System.Drawing.Size(164, 34);
            this.cmdManipulateXML.TabIndex = 217;
            this.cmdManipulateXML.Text = "Manipulate XML";
            this.cmdManipulateXML.UseVisualStyleBackColor = false;
            this.cmdManipulateXML.Click += new System.EventHandler(this.cmdManipulateXML_Click);
            // 
            // chkEnrollment
            // 
            this.chkEnrollment.AutoSize = true;
            this.chkEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEnrollment.Location = new System.Drawing.Point(454, 26);
            this.chkEnrollment.Name = "chkEnrollment";
            this.chkEnrollment.Size = new System.Drawing.Size(149, 24);
            this.chkEnrollment.TabIndex = 216;
            this.chkEnrollment.Text = "All Enrollment";
            this.chkEnrollment.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(304, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 20);
            this.label1.TabIndex = 215;
            this.label1.Text = "Subject Report";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmbEnrollment
            // 
            this.cmbEnrollment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEnrollment.FormattingEnabled = true;
            this.cmbEnrollment.Location = new System.Drawing.Point(224, 26);
            this.cmbEnrollment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbEnrollment.Name = "cmbEnrollment";
            this.cmbEnrollment.Size = new System.Drawing.Size(207, 28);
            this.cmbEnrollment.TabIndex = 214;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(72, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(120, 20);
            this.label10.TabIndex = 213;
            this.label10.Text = "Enrollment Id";
            // 
            // cmbSubjectName
            // 
            this.cmbSubjectName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubjectName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubjectName.FormattingEnabled = true;
            this.cmbSubjectName.Location = new System.Drawing.Point(221, 73);
            this.cmbSubjectName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSubjectName.Name = "cmbSubjectName";
            this.cmbSubjectName.Size = new System.Drawing.Size(207, 28);
            this.cmbSubjectName.TabIndex = 212;
            this.cmbSubjectName.SelectedIndexChanged += new System.EventHandler(this.cmbStudentName_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(65, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 20);
            this.label3.TabIndex = 211;
            this.label3.Text = "Subject Name";
            // 
            // dgvSubject
            // 
            this.dgvSubject.AllowUserToAddRows = false;
            this.dgvSubject.AllowUserToDeleteRows = false;
            this.dgvSubject.AllowUserToResizeColumns = false;
            this.dgvSubject.AllowUserToResizeRows = false;
            this.dgvSubject.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubject.Location = new System.Drawing.Point(24, 143);
            this.dgvSubject.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.dgvSubject.MultiSelect = false;
            this.dgvSubject.Name = "dgvSubject";
            this.dgvSubject.ReadOnly = true;
            this.dgvSubject.RowHeadersWidth = 51;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSubject.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSubject.RowTemplate.Height = 24;
            this.dgvSubject.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubject.Size = new System.Drawing.Size(774, 314);
            this.dgvSubject.TabIndex = 210;
            // 
            // frmEnrollmentSubjectReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(812, 531);
            this.Controls.Add(this.cmdExportPDF);
            this.Controls.Add(this.cmdManipulateXML);
            this.Controls.Add(this.chkEnrollment);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbEnrollment);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cmbSubjectName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvSubject);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEnrollmentSubjectReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Enrollment Subject Report";
            this.Load += new System.EventHandler(this.frmEnrollmentSubjectReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubject)).EndInit();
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
        private System.Windows.Forms.ComboBox cmbSubjectName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvSubject;
    }
}