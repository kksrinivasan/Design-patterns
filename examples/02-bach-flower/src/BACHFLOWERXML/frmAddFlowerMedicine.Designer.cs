namespace BACHFLOWERXML
{
    partial class frmAddFlowerMedicine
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
            this.cmbFlowerName = new System.Windows.Forms.ComboBox();
            this.cmdSelectFlowerMedicine = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pbBachFlowers = new System.Windows.Forms.PictureBox();
            this.cmbSymptomsExplained = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbBachFlowers)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbFlowerName
            // 
            this.cmbFlowerName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlowerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFlowerName.FormattingEnabled = true;
            this.cmbFlowerName.Location = new System.Drawing.Point(42, 154);
            this.cmbFlowerName.Name = "cmbFlowerName";
            this.cmbFlowerName.Size = new System.Drawing.Size(385, 28);
            this.cmbFlowerName.TabIndex = 11;
            this.cmbFlowerName.SelectedIndexChanged += new System.EventHandler(this.cmbFlowerName_SelectedIndexChanged);
            // 
            // cmdSelectFlowerMedicine
            // 
            this.cmdSelectFlowerMedicine.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelectFlowerMedicine.Location = new System.Drawing.Point(42, 219);
            this.cmdSelectFlowerMedicine.Name = "cmdSelectFlowerMedicine";
            this.cmdSelectFlowerMedicine.Size = new System.Drawing.Size(292, 49);
            this.cmdSelectFlowerMedicine.TabIndex = 10;
            this.cmdSelectFlowerMedicine.Text = "Select Flower Medicine";
            this.cmdSelectFlowerMedicine.UseVisualStyleBackColor = true;
            this.cmdSelectFlowerMedicine.Click += new System.EventHandler(this.cmdSelectFlowerMedicine_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(811, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Flower Image";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(39, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Symptoms and Flower Name";
            // 
            // pbBachFlowers
            // 
            this.pbBachFlowers.Location = new System.Drawing.Point(815, 94);
            this.pbBachFlowers.Name = "pbBachFlowers";
            this.pbBachFlowers.Size = new System.Drawing.Size(366, 320);
            this.pbBachFlowers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbBachFlowers.TabIndex = 7;
            this.pbBachFlowers.TabStop = false;
            // 
            // cmbSymptomsExplained
            // 
            this.cmbSymptomsExplained.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSymptomsExplained.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSymptomsExplained.FormattingEnabled = true;
            this.cmbSymptomsExplained.Location = new System.Drawing.Point(42, 94);
            this.cmbSymptomsExplained.Name = "cmbSymptomsExplained";
            this.cmbSymptomsExplained.Size = new System.Drawing.Size(742, 28);
            this.cmbSymptomsExplained.TabIndex = 6;
            // 
            // frmAddFlowerMedicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1196, 435);
            this.Controls.Add(this.cmbFlowerName);
            this.Controls.Add(this.cmdSelectFlowerMedicine);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbBachFlowers);
            this.Controls.Add(this.cmbSymptomsExplained);
            this.Name = "frmAddFlowerMedicine";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmAddFlowerMedicine";
            this.Load += new System.EventHandler(this.frmAddFlowerMedicine_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbBachFlowers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbFlowerName;
        private System.Windows.Forms.Button cmdSelectFlowerMedicine;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pbBachFlowers;
        private System.Windows.Forms.ComboBox cmbSymptomsExplained;
    }
}