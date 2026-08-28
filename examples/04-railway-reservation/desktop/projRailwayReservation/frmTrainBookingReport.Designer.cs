namespace projRailwayReservation
{
    partial class frmTrainBookingReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmdExport = new System.Windows.Forms.Button();
            this.cmbTrainName = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbStationName = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpDateOfJourney = new System.Windows.Forms.DateTimePicker();
            this.chkAllDates = new System.Windows.Forms.CheckBox();
            this.dgvTrainBookingMaster = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainBookingMaster)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdExport
            // 
            this.cmdExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdExport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExport.Location = new System.Drawing.Point(506, 543);
            this.cmdExport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdExport.Name = "cmdExport";
            this.cmdExport.Size = new System.Drawing.Size(123, 28);
            this.cmdExport.TabIndex = 184;
            this.cmdExport.Text = "Export To PDF";
            this.cmdExport.UseVisualStyleBackColor = false;
            this.cmdExport.Click += new System.EventHandler(this.cmdExport_Click);
            // 
            // cmbTrainName
            // 
            this.cmbTrainName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrainName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTrainName.FormattingEnabled = true;
            this.cmbTrainName.Location = new System.Drawing.Point(133, 20);
            this.cmbTrainName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbTrainName.Name = "cmbTrainName";
            this.cmbTrainName.Size = new System.Drawing.Size(185, 25);
            this.cmbTrainName.TabIndex = 186;
            this.cmbTrainName.SelectedIndexChanged += new System.EventHandler(this.cmbTrainName_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 17);
            this.label1.TabIndex = 185;
            this.label1.Text = "Train Name";
            // 
            // cmbStationName
            // 
            this.cmbStationName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStationName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStationName.FormattingEnabled = true;
            this.cmbStationName.Location = new System.Drawing.Point(473, 20);
            this.cmbStationName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbStationName.Name = "cmbStationName";
            this.cmbStationName.Size = new System.Drawing.Size(185, 25);
            this.cmbStationName.TabIndex = 188;
            this.cmbStationName.SelectedIndexChanged += new System.EventHandler(this.cmbStationName_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(335, 24);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 17);
            this.label2.TabIndex = 187;
            this.label2.Text = "Station Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(667, 24);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 17);
            this.label3.TabIndex = 189;
            this.label3.Text = "Date Of Journey";
            // 
            // dtpDateOfJourney
            // 
            this.dtpDateOfJourney.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateOfJourney.Location = new System.Drawing.Point(798, 23);
            this.dtpDateOfJourney.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpDateOfJourney.Name = "dtpDateOfJourney";
            this.dtpDateOfJourney.Size = new System.Drawing.Size(267, 22);
            this.dtpDateOfJourney.TabIndex = 190;
            this.dtpDateOfJourney.ValueChanged += new System.EventHandler(this.dtpDateOfJourney_ValueChanged);
            // 
            // chkAllDates
            // 
            this.chkAllDates.AutoSize = true;
            this.chkAllDates.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllDates.Location = new System.Drawing.Point(1075, 22);
            this.chkAllDates.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkAllDates.Name = "chkAllDates";
            this.chkAllDates.Size = new System.Drawing.Size(92, 21);
            this.chkAllDates.TabIndex = 191;
            this.chkAllDates.Text = "All Dates";
            this.chkAllDates.UseVisualStyleBackColor = true;
            this.chkAllDates.CheckedChanged += new System.EventHandler(this.chkAllDates_CheckedChanged);
            // 
            // dgvTrainBookingMaster
            // 
            this.dgvTrainBookingMaster.AllowUserToAddRows = false;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrainBookingMaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvTrainBookingMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTrainBookingMaster.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgvTrainBookingMaster.Location = new System.Drawing.Point(37, 63);
            this.dgvTrainBookingMaster.Margin = new System.Windows.Forms.Padding(2);
            this.dgvTrainBookingMaster.Name = "dgvTrainBookingMaster";
            this.dgvTrainBookingMaster.ReadOnly = true;
            this.dgvTrainBookingMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTrainBookingMaster.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.dgvTrainBookingMaster.RowTemplate.Height = 24;
            this.dgvTrainBookingMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrainBookingMaster.Size = new System.Drawing.Size(1128, 462);
            this.dgvTrainBookingMaster.TabIndex = 192;
            // 
            // frmTrainBookingReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1176, 604);
            this.Controls.Add(this.dgvTrainBookingMaster);
            this.Controls.Add(this.chkAllDates);
            this.Controls.Add(this.dtpDateOfJourney);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbStationName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbTrainName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmdExport);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTrainBookingReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Train Booking Report";
            this.Load += new System.EventHandler(this.frmTrainBookingReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainBookingMaster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button cmdExport;
        private System.Windows.Forms.ComboBox cmbTrainName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbStationName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDateOfJourney;
        private System.Windows.Forms.CheckBox chkAllDates;
        private System.Windows.Forms.DataGridView dgvTrainBookingMaster;
    }
}