namespace projStudentEnrollment
{
    partial class frmEnrollmentStudentReport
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
            this.chkEnrollment = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbEnrollment = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbStudentName = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvStudent = new System.Windows.Forms.DataGridView();
            this.cmdExportPDF = new System.Windows.Forms.Button();
            this.cmdManipulateXML = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).BeginInit();
            this.SuspendLayout();
            // 
            // chkEnrollment
            // 
            this.chkEnrollment.AutoSize = true;
            this.chkEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEnrollment.Location = new System.Drawing.Point(443, 28);
            this.chkEnrollment.Name = "chkEnrollment";
            this.chkEnrollment.Size = new System.Drawing.Size(149, 24);
            this.chkEnrollment.TabIndex = 207;
            this.chkEnrollment.Text = "All Enrollment";
            this.chkEnrollment.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(293, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 20);
            this.label1.TabIndex = 206;
            this.label1.Text = "Student Report";
            // 
            // cmbEnrollment
            // 
            this.cmbEnrollment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEnrollment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEnrollment.FormattingEnabled = true;
            this.cmbEnrollment.Location = new System.Drawing.Point(213, 28);
            this.cmbEnrollment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbEnrollment.Name = "cmbEnrollment";
            this.cmbEnrollment.Size = new System.Drawing.Size(207, 28);
            this.cmbEnrollment.TabIndex = 205;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(61, 32);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(120, 20);
            this.label10.TabIndex = 204;
            this.label10.Text = "Enrollment Id";
            // 
            // cmbStudentName
            // 
            this.cmbStudentName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStudentName.FormattingEnabled = true;
            this.cmbStudentName.Location = new System.Drawing.Point(210, 75);
            this.cmbStudentName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbStudentName.Name = "cmbStudentName";
            this.cmbStudentName.Size = new System.Drawing.Size(207, 28);
            this.cmbStudentName.TabIndex = 203;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(54, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 20);
            this.label3.TabIndex = 202;
            this.label3.Text = "Student Name";
            // 
            // dgvStudent
            // 
            this.dgvStudent.AllowUserToAddRows = false;
            this.dgvStudent.AllowUserToDeleteRows = false;
            this.dgvStudent.AllowUserToResizeColumns = false;
            this.dgvStudent.AllowUserToResizeRows = false;
            this.dgvStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudent.Location = new System.Drawing.Point(13, 145);
            this.dgvStudent.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.dgvStudent.MultiSelect = false;
            this.dgvStudent.Name = "dgvStudent";
            this.dgvStudent.ReadOnly = true;
            this.dgvStudent.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvStudent.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvStudent.RowTemplate.Height = 24;
            this.dgvStudent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudent.Size = new System.Drawing.Size(774, 314);
            this.dgvStudent.TabIndex = 201;
            this.dgvStudent.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudent_CellContentClick);
            // 
            // cmdExportPDF
            // 
            this.cmdExportPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExportPDF.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExportPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExportPDF.Location = new System.Drawing.Point(428, 481);
            this.cmdExportPDF.Margin = new System.Windows.Forms.Padding(5);
            this.cmdExportPDF.Name = "cmdExportPDF";
            this.cmdExportPDF.Size = new System.Drawing.Size(164, 34);
            this.cmdExportPDF.TabIndex = 209;
            this.cmdExportPDF.Text = "Export To Pdf";
            this.cmdExportPDF.UseVisualStyleBackColor = false;
            this.cmdExportPDF.Click += new System.EventHandler(this.cmdExportPDF_Click);
            // 
            // cmdManipulateXML
            // 
            this.cmdManipulateXML.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdManipulateXML.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdManipulateXML.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdManipulateXML.Location = new System.Drawing.Point(213, 481);
            this.cmdManipulateXML.Margin = new System.Windows.Forms.Padding(5);
            this.cmdManipulateXML.Name = "cmdManipulateXML";
            this.cmdManipulateXML.Size = new System.Drawing.Size(164, 34);
            this.cmdManipulateXML.TabIndex = 208;
            this.cmdManipulateXML.Text = "Manipulate XML";
            this.cmdManipulateXML.UseVisualStyleBackColor = false;
            this.cmdManipulateXML.Click += new System.EventHandler(this.cmdManipulateXML_Click);
            // 
            // frmEnrollmentStudentReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(798, 532);
            this.Controls.Add(this.cmdExportPDF);
            this.Controls.Add(this.cmdManipulateXML);
            this.Controls.Add(this.chkEnrollment);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbEnrollment);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cmbStudentName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvStudent);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEnrollmentStudentReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Enrollment Student Report";
            this.Load += new System.EventHandler(this.frmEnrollmentStudentReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkEnrollment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbEnrollment;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbStudentName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvStudent;
        private System.Windows.Forms.Button cmdExportPDF;
        private System.Windows.Forms.Button cmdManipulateXML;
    }
}