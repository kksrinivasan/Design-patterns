namespace projRailwayReservation
{
    partial class TrainPassengerReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbTrainName = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpDateOfJourney = new System.Windows.Forms.DateTimePicker();
            this.chkAllDates = new System.Windows.Forms.CheckBox();
            this.cmdExport = new System.Windows.Forms.Button();
            this.dgvTrainPassengerReport = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainPassengerReport)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbTrainName
            // 
            this.cmbTrainName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrainName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTrainName.FormattingEnabled = true;
            this.cmbTrainName.Location = new System.Drawing.Point(220, 39);
            this.cmbTrainName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbTrainName.Name = "cmbTrainName";
            this.cmbTrainName.Size = new System.Drawing.Size(245, 28);
            this.cmbTrainName.TabIndex = 200;
            this.cmbTrainName.SelectedIndexChanged += new System.EventHandler(this.cmbTrainName_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(65, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.TabIndex = 199;
            this.label1.Text = "Train Name";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(489, 44);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(147, 20);
            this.label8.TabIndex = 202;
            this.label8.Text = "Date Of Journey";
            // 
            // dtpDateOfJourney
            // 
            this.dtpDateOfJourney.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateOfJourney.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateOfJourney.Location = new System.Drawing.Point(687, 41);
            this.dtpDateOfJourney.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateOfJourney.Name = "dtpDateOfJourney";
            this.dtpDateOfJourney.Size = new System.Drawing.Size(265, 27);
            this.dtpDateOfJourney.TabIndex = 201;
            this.dtpDateOfJourney.ValueChanged += new System.EventHandler(this.dtpDateOfJourney_ValueChanged);
            // 
            // chkAllDates
            // 
            this.chkAllDates.AutoSize = true;
            this.chkAllDates.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllDates.Location = new System.Drawing.Point(1023, 42);
            this.chkAllDates.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chkAllDates.Name = "chkAllDates";
            this.chkAllDates.Size = new System.Drawing.Size(109, 24);
            this.chkAllDates.TabIndex = 203;
            this.chkAllDates.Text = "All Dates";
            this.chkAllDates.UseVisualStyleBackColor = true;
            this.chkAllDates.CheckedChanged += new System.EventHandler(this.chkAllDates_CheckedChanged);
            // 
            // cmdExport
            // 
            this.cmdExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExport.Location = new System.Drawing.Point(517, 666);
            this.cmdExport.Margin = new System.Windows.Forms.Padding(5);
            this.cmdExport.Name = "cmdExport";
            this.cmdExport.Size = new System.Drawing.Size(172, 34);
            this.cmdExport.TabIndex = 205;
            this.cmdExport.Text = "Export To PDF";
            this.cmdExport.UseVisualStyleBackColor = false;
            // 
            // dgvTrainPassengerReport
            // 
            this.dgvTrainPassengerReport.AllowUserToAddRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrainPassengerReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvTrainPassengerReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTrainPassengerReport.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvTrainPassengerReport.Location = new System.Drawing.Point(31, 105);
            this.dgvTrainPassengerReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvTrainPassengerReport.Name = "dgvTrainPassengerReport";
            this.dgvTrainPassengerReport.ReadOnly = true;
            this.dgvTrainPassengerReport.RowHeadersWidth = 51;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTrainPassengerReport.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvTrainPassengerReport.RowTemplate.Height = 24;
            this.dgvTrainPassengerReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrainPassengerReport.Size = new System.Drawing.Size(1188, 550);
            this.dgvTrainPassengerReport.TabIndex = 204;
            // 
            // TrainPassengerReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1233, 716);
            this.Controls.Add(this.cmdExport);
            this.Controls.Add(this.dgvTrainPassengerReport);
            this.Controls.Add(this.chkAllDates);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtpDateOfJourney);
            this.Controls.Add(this.cmbTrainName);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrainPassengerReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Train Passenger Report";
            this.Load += new System.EventHandler(this.TrainPassengerReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainPassengerReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbTrainName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpDateOfJourney;
        private System.Windows.Forms.CheckBox chkAllDates;
        private System.Windows.Forms.Button cmdExport;
        private System.Windows.Forms.DataGridView dgvTrainPassengerReport;
    }
}