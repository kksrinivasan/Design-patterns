namespace projRailwayReservation
{
    partial class frmTrainSeatReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbTrainName = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbAvailableStatus = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvTrainSeatBookingMaster = new System.Windows.Forms.DataGridView();
            this.cmdExport = new System.Windows.Forms.Button();
            this.chkAllDates = new System.Windows.Forms.CheckBox();
            this.dtpDateOfJourney = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainSeatBookingMaster)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbTrainName
            // 
            this.cmbTrainName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrainName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTrainName.FormattingEnabled = true;
            this.cmbTrainName.Location = new System.Drawing.Point(204, 44);
            this.cmbTrainName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbTrainName.Name = "cmbTrainName";
            this.cmbTrainName.Size = new System.Drawing.Size(245, 28);
            this.cmbTrainName.TabIndex = 11;
            this.cmbTrainName.SelectedIndexChanged += new System.EventHandler(this.cmbTrainName_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(64, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "Train Name";
            // 
            // cmbAvailableStatus
            // 
            this.cmbAvailableStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailableStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAvailableStatus.FormattingEnabled = true;
            this.cmbAvailableStatus.Location = new System.Drawing.Point(652, 44);
            this.cmbAvailableStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbAvailableStatus.Name = "cmbAvailableStatus";
            this.cmbAvailableStatus.Size = new System.Drawing.Size(265, 28);
            this.cmbAvailableStatus.TabIndex = 132;
            this.cmbAvailableStatus.SelectedIndexChanged += new System.EventHandler(this.cmbAvailableStatus_SelectedIndexChanged);
            this.cmbAvailableStatus.RightToLeftChanged += new System.EventHandler(this.cmbAvailableStatus_RightToLeftChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(468, 49);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 20);
            this.label5.TabIndex = 133;
            this.label5.Text = "Available Status";
            // 
            // dgvTrainSeatBookingMaster
            // 
            this.dgvTrainSeatBookingMaster.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrainSeatBookingMaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTrainSeatBookingMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTrainSeatBookingMaster.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTrainSeatBookingMaster.Location = new System.Drawing.Point(15, 97);
            this.dgvTrainSeatBookingMaster.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvTrainSeatBookingMaster.Name = "dgvTrainSeatBookingMaster";
            this.dgvTrainSeatBookingMaster.ReadOnly = true;
            this.dgvTrainSeatBookingMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTrainSeatBookingMaster.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTrainSeatBookingMaster.RowTemplate.Height = 24;
            this.dgvTrainSeatBookingMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrainSeatBookingMaster.Size = new System.Drawing.Size(1629, 569);
            this.dgvTrainSeatBookingMaster.TabIndex = 193;
            // 
            // cmdExport
            // 
            this.cmdExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExport.Location = new System.Drawing.Point(609, 699);
            this.cmdExport.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.cmdExport.Name = "cmdExport";
            this.cmdExport.Size = new System.Drawing.Size(164, 34);
            this.cmdExport.TabIndex = 194;
            this.cmdExport.Text = "Export To PDF";
            this.cmdExport.UseVisualStyleBackColor = false;
            this.cmdExport.Click += new System.EventHandler(this.cmdExport_Click);
            // 
            // chkAllDates
            // 
            this.chkAllDates.AutoSize = true;
            this.chkAllDates.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllDates.Location = new System.Drawing.Point(1496, 47);
            this.chkAllDates.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkAllDates.Name = "chkAllDates";
            this.chkAllDates.Size = new System.Drawing.Size(109, 24);
            this.chkAllDates.TabIndex = 197;
            this.chkAllDates.Text = "All Dates";
            this.chkAllDates.UseVisualStyleBackColor = true;
            // 
            // dtpDateOfJourney
            // 
            this.dtpDateOfJourney.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateOfJourney.Location = new System.Drawing.Point(1123, 46);
            this.dtpDateOfJourney.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDateOfJourney.Name = "dtpDateOfJourney";
            this.dtpDateOfJourney.Size = new System.Drawing.Size(355, 26);
            this.dtpDateOfJourney.TabIndex = 196;
            this.dtpDateOfJourney.ValueChanged += new System.EventHandler(this.dtpDateOfJourney_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(936, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 20);
            this.label3.TabIndex = 195;
            this.label3.Text = "Date Of Journey";
            // 
            // frmTrainSeatReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1659, 750);
            this.Controls.Add(this.chkAllDates);
            this.Controls.Add(this.dtpDateOfJourney);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmdExport);
            this.Controls.Add(this.dgvTrainSeatBookingMaster);
            this.Controls.Add(this.cmbAvailableStatus);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbTrainName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmTrainSeatReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Train Seat Report";
            this.Load += new System.EventHandler(this.frmTrainSeatReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainSeatBookingMaster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbTrainName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbAvailableStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvTrainSeatBookingMaster;
        private System.Windows.Forms.Button cmdExport;
        private System.Windows.Forms.CheckBox chkAllDates;
        private System.Windows.Forms.DateTimePicker dtpDateOfJourney;
        private System.Windows.Forms.Label label3;
    }
}