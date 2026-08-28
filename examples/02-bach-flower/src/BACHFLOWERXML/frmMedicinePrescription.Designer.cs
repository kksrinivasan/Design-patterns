namespace BACHFLOWERXML
{
    partial class frmMedicinePrescription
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
            this.cmdGeneratePrescription = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbDoctorsName = new System.Windows.Forms.ComboBox();
            this.CmbPatientName = new System.Windows.Forms.ComboBox();
            this.dtpConsultingDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.lblConsultationDate = new System.Windows.Forms.Label();
            this.dgvBACHPrescription = new System.Windows.Forms.DataGridView();
            this.chkDateSelection = new System.Windows.Forms.CheckBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSGST = new System.Windows.Forms.TextBox();
            this.txtCGST = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBACHPrescription)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdGeneratePrescription
            // 
            this.cmdGeneratePrescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGeneratePrescription.Location = new System.Drawing.Point(949, 525);
            this.cmdGeneratePrescription.Name = "cmdGeneratePrescription";
            this.cmdGeneratePrescription.Size = new System.Drawing.Size(192, 48);
            this.cmdGeneratePrescription.TabIndex = 0;
            this.cmdGeneratePrescription.Text = "Generate Prescription";
            this.cmdGeneratePrescription.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(101, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 20);
            this.label6.TabIndex = 307;
            this.label6.Text = "Patient Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(94, 91);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 20);
            this.label5.TabIndex = 306;
            this.label5.Text = "Doctors Name";
            // 
            // cmbDoctorsName
            // 
            this.cmbDoctorsName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoctorsName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDoctorsName.FormattingEnabled = true;
            this.cmbDoctorsName.Items.AddRange(new object[] {
            "Rama",
            "Mohan"});
            this.cmbDoctorsName.Location = new System.Drawing.Point(241, 90);
            this.cmbDoctorsName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbDoctorsName.Name = "cmbDoctorsName";
            this.cmbDoctorsName.Size = new System.Drawing.Size(309, 28);
            this.cmbDoctorsName.TabIndex = 305;
            // 
            // CmbPatientName
            // 
            this.CmbPatientName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPatientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbPatientName.FormattingEnabled = true;
            this.CmbPatientName.Location = new System.Drawing.Point(241, 35);
            this.CmbPatientName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CmbPatientName.Name = "CmbPatientName";
            this.CmbPatientName.Size = new System.Drawing.Size(305, 28);
            this.CmbPatientName.TabIndex = 304;
            // 
            // dtpConsultingDate
            // 
            this.dtpConsultingDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpConsultingDate.Location = new System.Drawing.Point(241, 146);
            this.dtpConsultingDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpConsultingDate.Name = "dtpConsultingDate";
            this.dtpConsultingDate.Size = new System.Drawing.Size(211, 27);
            this.dtpConsultingDate.TabIndex = 322;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(29, 149);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(187, 20);
            this.label4.TabIndex = 323;
            this.label4.Text = "Consulting Date From";
            // 
            // lblConsultationDate
            // 
            this.lblConsultationDate.AutoSize = true;
            this.lblConsultationDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsultationDate.ForeColor = System.Drawing.Color.Maroon;
            this.lblConsultationDate.Location = new System.Drawing.Point(29, 221);
            this.lblConsultationDate.Name = "lblConsultationDate";
            this.lblConsultationDate.Size = new System.Drawing.Size(139, 20);
            this.lblConsultationDate.TabIndex = 325;
            this.lblConsultationDate.Text = "Consulted Date";
            // 
            // dgvBACHPrescription
            // 
            this.dgvBACHPrescription.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBACHPrescription.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBACHPrescription.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBACHPrescription.Location = new System.Drawing.Point(12, 201);
            this.dgvBACHPrescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvBACHPrescription.Name = "dgvBACHPrescription";
            this.dgvBACHPrescription.ReadOnly = true;
            this.dgvBACHPrescription.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvBACHPrescription.RowHeadersWidth = 51;
            this.dgvBACHPrescription.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBACHPrescription.RowTemplate.Height = 24;
            this.dgvBACHPrescription.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgvBACHPrescription.ShowCellErrors = false;
            this.dgvBACHPrescription.Size = new System.Drawing.Size(1129, 298);
            this.dgvBACHPrescription.TabIndex = 324;
            // 
            // chkDateSelection
            // 
            this.chkDateSelection.AutoSize = true;
            this.chkDateSelection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDateSelection.Location = new System.Drawing.Point(949, 147);
            this.chkDateSelection.Name = "chkDateSelection";
            this.chkDateSelection.Size = new System.Drawing.Size(194, 24);
            this.chkDateSelection.TabIndex = 326;
            this.chkDateSelection.Text = "All Consulting Date";
            this.chkDateSelection.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(692, 142);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(211, 27);
            this.dateTimePicker1.TabIndex = 327;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(488, 149);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(171, 20);
            this.label1.TabIndex = 328;
            this.label1.Text = "Consulting Date Till";
            // 
            // txtSGST
            // 
            this.txtSGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSGST.Location = new System.Drawing.Point(692, 88);
            this.txtSGST.Name = "txtSGST";
            this.txtSGST.Size = new System.Drawing.Size(124, 27);
            this.txtSGST.TabIndex = 330;
            // 
            // txtCGST
            // 
            this.txtCGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCGST.Location = new System.Drawing.Point(692, 36);
            this.txtCGST.Name = "txtCGST";
            this.txtCGST.Size = new System.Drawing.Size(124, 27);
            this.txtCGST.TabIndex = 329;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(609, 89);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 20);
            this.label10.TabIndex = 332;
            this.label10.Text = "SGST";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(604, 37);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 20);
            this.label9.TabIndex = 331;
            this.label9.Text = "CGST";
            // 
            // frmMedicinePrescription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1166, 585);
            this.Controls.Add(this.txtSGST);
            this.Controls.Add(this.txtCGST);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.chkDateSelection);
            this.Controls.Add(this.lblConsultationDate);
            this.Controls.Add(this.dgvBACHPrescription);
            this.Controls.Add(this.dtpConsultingDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbDoctorsName);
            this.Controls.Add(this.CmbPatientName);
            this.Controls.Add(this.cmdGeneratePrescription);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMedicinePrescription";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Medicine Prescription";
            this.Load += new System.EventHandler(this.frmMedicinePrescription_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBACHPrescription)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdGeneratePrescription;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDoctorsName;
        private System.Windows.Forms.ComboBox CmbPatientName;
        private System.Windows.Forms.DateTimePicker dtpConsultingDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblConsultationDate;
        private System.Windows.Forms.DataGridView dgvBACHPrescription;
        private System.Windows.Forms.CheckBox chkDateSelection;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSGST;
        private System.Windows.Forms.TextBox txtCGST;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
    }
}