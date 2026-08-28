namespace ShakthiWindowsApp
{
    partial class frmAddDeleteEnquiry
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEnquiryClassification = new System.Windows.Forms.TextBox();
            this.dgvEnquiryDetails = new System.Windows.Forms.DataGridView();
            this.cmdAddEnquiry = new System.Windows.Forms.Button();
            this.cmdDeleteEnquiry = new System.Windows.Forms.Button();
            this.cmdClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnquiryDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(33, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Enquiry Classification";
            // 
            // txtEnquiryClassification
            // 
            this.txtEnquiryClassification.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEnquiryClassification.Location = new System.Drawing.Point(220, 39);
            this.txtEnquiryClassification.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEnquiryClassification.Name = "txtEnquiryClassification";
            this.txtEnquiryClassification.Size = new System.Drawing.Size(277, 22);
            this.txtEnquiryClassification.TabIndex = 4;
            // 
            // dgvEnquiryDetails
            // 
            this.dgvEnquiryDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEnquiryDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEnquiryDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEnquiryDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEnquiryDetails.Location = new System.Drawing.Point(36, 85);
            this.dgvEnquiryDetails.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvEnquiryDetails.Name = "dgvEnquiryDetails";
            this.dgvEnquiryDetails.ReadOnly = true;
            this.dgvEnquiryDetails.Size = new System.Drawing.Size(461, 331);
            this.dgvEnquiryDetails.TabIndex = 14;
            // 
            // cmdAddEnquiry
            // 
            this.cmdAddEnquiry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddEnquiry.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddEnquiry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddEnquiry.Location = new System.Drawing.Point(36, 439);
            this.cmdAddEnquiry.Margin = new System.Windows.Forms.Padding(5);
            this.cmdAddEnquiry.Name = "cmdAddEnquiry";
            this.cmdAddEnquiry.Size = new System.Drawing.Size(123, 34);
            this.cmdAddEnquiry.TabIndex = 95;
            this.cmdAddEnquiry.Text = "Add Enquiry";
            this.cmdAddEnquiry.UseVisualStyleBackColor = false;
            this.cmdAddEnquiry.Click += new System.EventHandler(this.cmdAddEnquiry_Click);
            // 
            // cmdDeleteEnquiry
            // 
            this.cmdDeleteEnquiry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdDeleteEnquiry.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdDeleteEnquiry.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDeleteEnquiry.Location = new System.Drawing.Point(200, 439);
            this.cmdDeleteEnquiry.Margin = new System.Windows.Forms.Padding(5);
            this.cmdDeleteEnquiry.Name = "cmdDeleteEnquiry";
            this.cmdDeleteEnquiry.Size = new System.Drawing.Size(123, 34);
            this.cmdDeleteEnquiry.TabIndex = 96;
            this.cmdDeleteEnquiry.Text = "Delete Enquiry";
            this.cmdDeleteEnquiry.UseVisualStyleBackColor = false;
            this.cmdDeleteEnquiry.Click += new System.EventHandler(this.cmdDeleteEnquiry_Click);
            // 
            // cmdClose
            // 
            this.cmdClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(374, 439);
            this.cmdClose.Margin = new System.Windows.Forms.Padding(5);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(123, 34);
            this.cmdClose.TabIndex = 97;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = false;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // frmAddDeleteEnquiry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 487);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.cmdDeleteEnquiry);
            this.Controls.Add(this.cmdAddEnquiry);
            this.Controls.Add(this.dgvEnquiryDetails);
            this.Controls.Add(this.txtEnquiryClassification);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmAddDeleteEnquiry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddDeleteEnquiry";
            this.Load += new System.EventHandler(this.frmAddDeleteEnquiry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnquiryDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEnquiryClassification;
        private System.Windows.Forms.DataGridView dgvEnquiryDetails;
        private System.Windows.Forms.Button cmdAddEnquiry;
        private System.Windows.Forms.Button cmdDeleteEnquiry;
        private System.Windows.Forms.Button cmdClose;
    }
}