namespace BACHNewConsultation
{
    partial class BACHFlowerSymptoms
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
            this.cmbSymptoms = new System.Windows.Forms.ComboBox();
            this.pbBachFlowers = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdSelectFlowerMedicine = new System.Windows.Forms.Button();
            this.cmbFlowerName = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbBachFlowers)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbSymptoms
            // 
            this.cmbSymptoms.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSymptoms.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSymptoms.FormattingEnabled = true;
            this.cmbSymptoms.Location = new System.Drawing.Point(52, 92);
            this.cmbSymptoms.Name = "cmbSymptoms";
            this.cmbSymptoms.Size = new System.Drawing.Size(742, 28);
            this.cmbSymptoms.TabIndex = 0;
            this.cmbSymptoms.SelectedIndexChanged += new System.EventHandler(this.cmbSymptoms_SelectedIndexChanged);
            // 
            // pbBachFlowers
            // 
            this.pbBachFlowers.Location = new System.Drawing.Point(825, 92);
            this.pbBachFlowers.Name = "pbBachFlowers";
            this.pbBachFlowers.Size = new System.Drawing.Size(366, 320);
            this.pbBachFlowers.TabIndex = 1;
            this.pbBachFlowers.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(49, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Symptoms and Flower Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(821, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Flower Image";
            // 
            // cmdSelectFlowerMedicine
            // 
            this.cmdSelectFlowerMedicine.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelectFlowerMedicine.Location = new System.Drawing.Point(52, 217);
            this.cmdSelectFlowerMedicine.Name = "cmdSelectFlowerMedicine";
            this.cmdSelectFlowerMedicine.Size = new System.Drawing.Size(292, 49);
            this.cmdSelectFlowerMedicine.TabIndex = 4;
            this.cmdSelectFlowerMedicine.Text = "Select Flower Medicine";
            this.cmdSelectFlowerMedicine.UseVisualStyleBackColor = true;
            this.cmdSelectFlowerMedicine.Click += new System.EventHandler(this.cmdSelectFlowerMedicine_Click);
            // 
            // cmbFlowerName
            // 
            this.cmbFlowerName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlowerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFlowerName.FormattingEnabled = true;
            this.cmbFlowerName.Location = new System.Drawing.Point(52, 152);
            this.cmbFlowerName.Name = "cmbFlowerName";
            this.cmbFlowerName.Size = new System.Drawing.Size(385, 28);
            this.cmbFlowerName.TabIndex = 5;
            this.cmbFlowerName.SelectedIndexChanged += new System.EventHandler(this.cmbFlowerName_SelectedIndexChanged);
            // 
            // BACHFlowerSymptoms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1213, 450);
            this.Controls.Add(this.cmbFlowerName);
            this.Controls.Add(this.cmdSelectFlowerMedicine);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbBachFlowers);
            this.Controls.Add(this.cmbSymptoms);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "BACHFlowerSymptoms";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Symptoms and Treatment";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbBachFlowers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbSymptoms;
        private System.Windows.Forms.PictureBox pbBachFlowers;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button cmdSelectFlowerMedicine;
        private System.Windows.Forms.ComboBox cmbFlowerName;
    }
}

