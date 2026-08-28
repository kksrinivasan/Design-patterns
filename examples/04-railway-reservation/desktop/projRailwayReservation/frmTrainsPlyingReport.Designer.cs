namespace projRailwayReservation
{
    partial class frmTrainsPlyingReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbDestinationStation = new System.Windows.Forms.ComboBox();
            this.cmbSourceStation = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvTrainMaster = new System.Windows.Forms.DataGridView();
            this.cmdExport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainMaster)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbDestinationStation
            // 
            this.cmbDestinationStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestinationStation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDestinationStation.FormattingEnabled = true;
            this.cmbDestinationStation.Location = new System.Drawing.Point(666, 46);
            this.cmbDestinationStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbDestinationStation.Name = "cmbDestinationStation";
            this.cmbDestinationStation.Size = new System.Drawing.Size(245, 28);
            this.cmbDestinationStation.TabIndex = 116;
            this.cmbDestinationStation.SelectedIndexChanged += new System.EventHandler(this.cmbDestinationStation_SelectedIndexChanged);
            // 
            // cmbSourceStation
            // 
            this.cmbSourceStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSourceStation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSourceStation.FormattingEnabled = true;
            this.cmbSourceStation.Location = new System.Drawing.Point(191, 46);
            this.cmbSourceStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSourceStation.Name = "cmbSourceStation";
            this.cmbSourceStation.Size = new System.Drawing.Size(245, 28);
            this.cmbSourceStation.TabIndex = 115;
            this.cmbSourceStation.SelectedIndexChanged += new System.EventHandler(this.cmbSourceStation_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(457, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 20);
            this.label6.TabIndex = 114;
            this.label6.Text = "Destination Station";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(17, 50);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 20);
            this.label5.TabIndex = 113;
            this.label5.Text = "Source Station";
            // 
            // dgvTrainMaster
            // 
            this.dgvTrainMaster.AllowUserToAddRows = false;
            this.dgvTrainMaster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrainMaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvTrainMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTrainMaster.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvTrainMaster.Location = new System.Drawing.Point(21, 96);
            this.dgvTrainMaster.Name = "dgvTrainMaster";
            this.dgvTrainMaster.ReadOnly = true;
            this.dgvTrainMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTrainMaster.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvTrainMaster.RowTemplate.Height = 24;
            this.dgvTrainMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrainMaster.Size = new System.Drawing.Size(1114, 404);
            this.dgvTrainMaster.TabIndex = 117;
            this.dgvTrainMaster.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvTrainMaster_RowPostPaint);
            // 
            // cmdExport
            // 
            this.cmdExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExport.Location = new System.Drawing.Point(461, 540);
            this.cmdExport.Margin = new System.Windows.Forms.Padding(5);
            this.cmdExport.Name = "cmdExport";
            this.cmdExport.Size = new System.Drawing.Size(164, 34);
            this.cmdExport.TabIndex = 183;
            this.cmdExport.Text = "Export To PDF";
            this.cmdExport.UseVisualStyleBackColor = false;
            this.cmdExport.Click += new System.EventHandler(this.cmdExport_Click);
            // 
            // frmTrainsPlyingReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1154, 613);
            this.Controls.Add(this.cmdExport);
            this.Controls.Add(this.dgvTrainMaster);
            this.Controls.Add(this.cmbDestinationStation);
            this.Controls.Add(this.cmbSourceStation);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Name = "frmTrainsPlyingReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Trains Plying Report";
            this.Load += new System.EventHandler(this.fmTrainsPlyingReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainMaster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbDestinationStation;
        private System.Windows.Forms.ComboBox cmbSourceStation;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvTrainMaster;
        private System.Windows.Forms.Button cmdExport;
    }
}