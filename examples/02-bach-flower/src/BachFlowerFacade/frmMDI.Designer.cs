namespace projBachFlowerFacade
{
    partial class frmMDI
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
            this.cmdPatientMaster = new System.Windows.Forms.Button();
            this.cmdDoctorMaster = new System.Windows.Forms.Button();
            this.cmdSymptomsAndPrescription = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdPatientMaster
            // 
            this.cmdPatientMaster.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdPatientMaster.BackColor = System.Drawing.Color.Peru;
            this.cmdPatientMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPatientMaster.Location = new System.Drawing.Point(39, 31);
            this.cmdPatientMaster.Name = "cmdPatientMaster";
            this.cmdPatientMaster.Size = new System.Drawing.Size(298, 53);
            this.cmdPatientMaster.TabIndex = 1;
            this.cmdPatientMaster.Text = "PATIENT MASTER";
            this.cmdPatientMaster.UseVisualStyleBackColor = false;
            this.cmdPatientMaster.Click += new System.EventHandler(this.cmdPatientMaster_Click);
            // 
            // cmdDoctorMaster
            // 
            this.cmdDoctorMaster.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdDoctorMaster.BackColor = System.Drawing.Color.Peru;
            this.cmdDoctorMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDoctorMaster.Location = new System.Drawing.Point(339, 31);
            this.cmdDoctorMaster.Name = "cmdDoctorMaster";
            this.cmdDoctorMaster.Size = new System.Drawing.Size(298, 53);
            this.cmdDoctorMaster.TabIndex = 2;
            this.cmdDoctorMaster.Text = "DOCTOR MASTER";
            this.cmdDoctorMaster.UseVisualStyleBackColor = false;
            this.cmdDoctorMaster.Click += new System.EventHandler(this.cmdDoctorMaster_Click);
            // 
            // cmdSymptomsAndPrescription
            // 
            this.cmdSymptomsAndPrescription.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cmdSymptomsAndPrescription.BackColor = System.Drawing.Color.Peru;
            this.cmdSymptomsAndPrescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSymptomsAndPrescription.Location = new System.Drawing.Point(639, 31);
            this.cmdSymptomsAndPrescription.Name = "cmdSymptomsAndPrescription";
            this.cmdSymptomsAndPrescription.Size = new System.Drawing.Size(298, 53);
            this.cmdSymptomsAndPrescription.TabIndex = 4;
            this.cmdSymptomsAndPrescription.Text = "SYMPTOMS AND PRESCRIPTION";
            this.cmdSymptomsAndPrescription.UseVisualStyleBackColor = false;
            this.cmdSymptomsAndPrescription.Click += new System.EventHandler(this.cmdSymptomsAndPrescription_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::projBachFlowerFacade.Properties.Resources.Shivam1;
            this.pictureBox2.Location = new System.Drawing.Point(39, 117);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(1253, 628);
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // frmMDI
            // 
            this.AcceptButton = this.cmdDoctorMaster;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1339, 757);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.cmdSymptomsAndPrescription);
            this.Controls.Add(this.cmdDoctorMaster);
            this.Controls.Add(this.cmdPatientMaster);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMDI";
            this.Text = "BACH FLOWERS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMDI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cmdPatientMaster;
        private System.Windows.Forms.Button cmdDoctorMaster;
        private System.Windows.Forms.Button cmdSymptomsAndPrescription;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

