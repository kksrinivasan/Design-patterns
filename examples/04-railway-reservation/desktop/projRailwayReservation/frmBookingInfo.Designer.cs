namespace projRailwayReservation
{
    partial class frmBookingInfo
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
            this.cmbBoardingStationName = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbUserName = new System.Windows.Forms.ComboBox();
            this.cmbBookingStatus = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbDestinationName = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpDateOfJourney = new System.Windows.Forms.DateTimePicker();
            this.cmdCancelNewRecord = new System.Windows.Forms.Button();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpBookingDate = new System.Windows.Forms.DateTimePicker();
            this.cmdAddSeatInfo = new System.Windows.Forms.Button();
            this.cmdCloseForm = new System.Windows.Forms.Button();
            this.txtBookingId = new System.Windows.Forms.TextBox();
            this.cmdSeatInfo = new System.Windows.Forms.Button();
            this.cmdDeleteBooking = new System.Windows.Forms.Button();
            this.lnkTrainName = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // cmbBoardingStationName
            // 
            this.cmbBoardingStationName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoardingStationName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBoardingStationName.FormattingEnabled = true;
            this.cmbBoardingStationName.Location = new System.Drawing.Point(896, 58);
            this.cmbBoardingStationName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbBoardingStationName.Name = "cmbBoardingStationName";
            this.cmbBoardingStationName.Size = new System.Drawing.Size(265, 28);
            this.cmbBoardingStationName.TabIndex = 5;
            this.cmbBoardingStationName.SelectedIndexChanged += new System.EventHandler(this.cmbBoardingStationName_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(650, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(203, 20);
            this.label4.TabIndex = 125;
            this.label4.Text = "Boarding Station Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(124, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 20);
            this.label3.TabIndex = 129;
            this.label3.Text = "User Name";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // cmbUserName
            // 
            this.cmbUserName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbUserName.FormattingEnabled = true;
            this.cmbUserName.Location = new System.Drawing.Point(278, 181);
            this.cmbUserName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbUserName.Name = "cmbUserName";
            this.cmbUserName.Size = new System.Drawing.Size(265, 28);
            this.cmbUserName.TabIndex = 4;
            this.cmbUserName.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // cmbBookingStatus
            // 
            this.cmbBookingStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBookingStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBookingStatus.FormattingEnabled = true;
            this.cmbBookingStatus.Location = new System.Drawing.Point(278, 136);
            this.cmbBookingStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbBookingStatus.Name = "cmbBookingStatus";
            this.cmbBookingStatus.Size = new System.Drawing.Size(265, 28);
            this.cmbBookingStatus.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(91, 140);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 20);
            this.label5.TabIndex = 131;
            this.label5.Text = "Booking Status";
            // 
            // cmbDestinationName
            // 
            this.cmbDestinationName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestinationName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDestinationName.FormattingEnabled = true;
            this.cmbDestinationName.Location = new System.Drawing.Point(896, 100);
            this.cmbDestinationName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbDestinationName.Name = "cmbDestinationName";
            this.cmbDestinationName.Size = new System.Drawing.Size(265, 28);
            this.cmbDestinationName.TabIndex = 6;
            this.cmbDestinationName.SelectedIndexChanged += new System.EventHandler(this.cmbDestinationName_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(621, 100);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(224, 20);
            this.label7.TabIndex = 135;
            this.label7.Text = "Destination Station Name";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(698, 140);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(147, 20);
            this.label8.TabIndex = 138;
            this.label8.Text = "Date Of Journey";
            // 
            // dtpDateOfJourney
            // 
            this.dtpDateOfJourney.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateOfJourney.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateOfJourney.Location = new System.Drawing.Point(896, 141);
            this.dtpDateOfJourney.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDateOfJourney.Name = "dtpDateOfJourney";
            this.dtpDateOfJourney.Size = new System.Drawing.Size(265, 27);
            this.dtpDateOfJourney.TabIndex = 7;
            // 
            // cmdCancelNewRecord
            // 
            this.cmdCancelNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdCancelNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCancelNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancelNewRecord.Location = new System.Drawing.Point(281, 277);
            this.cmdCancelNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdCancelNewRecord.Name = "cmdCancelNewRecord";
            this.cmdCancelNewRecord.Size = new System.Drawing.Size(212, 42);
            this.cmdCancelNewRecord.TabIndex = 12;
            this.cmdCancelNewRecord.Text = "Cancel New Record";
            this.cmdCancelNewRecord.UseVisualStyleBackColor = false;
            this.cmdCancelNewRecord.Click += new System.EventHandler(this.cmdCancelNewRecord_Click);
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(521, 277);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(168, 42);
            this.cmdSaveNewRecord.TabIndex = 13;
            this.cmdSaveNewRecord.Text = "Save Record";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(128, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 20);
            this.label2.TabIndex = 146;
            this.label2.Text = "Booking Id";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(103, 99);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 20);
            this.label6.TabIndex = 149;
            this.label6.Text = "Booking Date";
            // 
            // dtpBookingDate
            // 
            this.dtpBookingDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpBookingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBookingDate.Location = new System.Drawing.Point(278, 97);
            this.dtpBookingDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpBookingDate.Name = "dtpBookingDate";
            this.dtpBookingDate.Size = new System.Drawing.Size(265, 27);
            this.dtpBookingDate.TabIndex = 2;
            // 
            // cmdAddSeatInfo
            // 
            this.cmdAddSeatInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddSeatInfo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddSeatInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddSeatInfo.Location = new System.Drawing.Point(1222, 58);
            this.cmdAddSeatInfo.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdAddSeatInfo.Name = "cmdAddSeatInfo";
            this.cmdAddSeatInfo.Size = new System.Drawing.Size(212, 42);
            this.cmdAddSeatInfo.TabIndex = 9;
            this.cmdAddSeatInfo.Text = "Add Seat Info";
            this.cmdAddSeatInfo.UseVisualStyleBackColor = false;
            this.cmdAddSeatInfo.Click += new System.EventHandler(this.cmdAddSeatInfo_Click);
            // 
            // cmdCloseForm
            // 
            this.cmdCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCloseForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCloseForm.Location = new System.Drawing.Point(1222, 192);
            this.cmdCloseForm.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdCloseForm.Name = "cmdCloseForm";
            this.cmdCloseForm.Size = new System.Drawing.Size(212, 42);
            this.cmdCloseForm.TabIndex = 10;
            this.cmdCloseForm.Text = "Close Form";
            this.cmdCloseForm.UseVisualStyleBackColor = false;
            this.cmdCloseForm.Click += new System.EventHandler(this.cmdCloseForm_Click);
            // 
            // txtBookingId
            // 
            this.txtBookingId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookingId.Location = new System.Drawing.Point(278, 56);
            this.txtBookingId.Margin = new System.Windows.Forms.Padding(4);
            this.txtBookingId.Name = "txtBookingId";
            this.txtBookingId.ReadOnly = true;
            this.txtBookingId.Size = new System.Drawing.Size(265, 27);
            this.txtBookingId.TabIndex = 150;
            // 
            // cmdSeatInfo
            // 
            this.cmdSeatInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSeatInfo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSeatInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSeatInfo.Location = new System.Drawing.Point(1222, 128);
            this.cmdSeatInfo.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdSeatInfo.Name = "cmdSeatInfo";
            this.cmdSeatInfo.Size = new System.Drawing.Size(212, 42);
            this.cmdSeatInfo.TabIndex = 151;
            this.cmdSeatInfo.Text = "View Seat Info";
            this.cmdSeatInfo.UseVisualStyleBackColor = false;
            this.cmdSeatInfo.Click += new System.EventHandler(this.cmdSeatInfo_Click);
            // 
            // cmdDeleteBooking
            // 
            this.cmdDeleteBooking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdDeleteBooking.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdDeleteBooking.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDeleteBooking.Location = new System.Drawing.Point(721, 277);
            this.cmdDeleteBooking.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdDeleteBooking.Name = "cmdDeleteBooking";
            this.cmdDeleteBooking.Size = new System.Drawing.Size(168, 42);
            this.cmdDeleteBooking.TabIndex = 152;
            this.cmdDeleteBooking.Text = "Delete Record";
            this.cmdDeleteBooking.UseVisualStyleBackColor = false;
            this.cmdDeleteBooking.Click += new System.EventHandler(this.cmdDeleteBooking_Click);
            // 
            // lnkTrainName
            //
            this.lnkTrainName.AutoSize = true;
            this.lnkTrainName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkTrainName.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lnkTrainName.Location = new System.Drawing.Point(275, 22);
            this.lnkTrainName.Name = "lnkTrainName";
            this.lnkTrainName.Size = new System.Drawing.Size(124, 25);
            this.lnkTrainName.TabIndex = 153;
            this.lnkTrainName.TabStop = true;
            this.lnkTrainName.Text = "Train Name";
            this.lnkTrainName.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkTrainName_LinkClicked);
            //
            // frmBookingInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1499, 350);
            this.Controls.Add(this.lnkTrainName);
            this.Controls.Add(this.cmdDeleteBooking);
            this.Controls.Add(this.cmdSeatInfo);
            this.Controls.Add(this.txtBookingId);
            this.Controls.Add(this.cmdCloseForm);
            this.Controls.Add(this.cmdAddSeatInfo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtpBookingDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmdCancelNewRecord);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtpDateOfJourney);
            this.Controls.Add(this.cmbDestinationName);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbBookingStatus);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbUserName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbBoardingStationName);
            this.Controls.Add(this.label4);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBookingInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Booking Info";
            this.Load += new System.EventHandler(this.frmBookingInfo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbBoardingStationName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbUserName;
        private System.Windows.Forms.ComboBox cmbBookingStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDestinationName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpDateOfJourney;
        private System.Windows.Forms.Button cmdCancelNewRecord;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpBookingDate;
        private System.Windows.Forms.Button cmdAddSeatInfo;
        private System.Windows.Forms.Button cmdCloseForm;
        private System.Windows.Forms.TextBox txtBookingId;
        private System.Windows.Forms.Button cmdSeatInfo;
        private System.Windows.Forms.Button cmdDeleteBooking;
        private System.Windows.Forms.LinkLabel lnkTrainName;
    }
}