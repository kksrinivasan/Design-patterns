namespace projRailwayReservation
{
    partial class frmSeatMaster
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPerSeatBookingAmount = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.cmdFirstRecord = new System.Windows.Forms.Button();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.cmdNextRecord = new System.Windows.Forms.Button();
            this.cmdLastRecord = new System.Windows.Forms.Button();
            this.cmdPrevRecord = new System.Windows.Forms.Button();
            this.cmdAddPassenger = new System.Windows.Forms.Button();
            this.cmdCloseForm = new System.Windows.Forms.Button();
            this.cmbBookingId = new System.Windows.Forms.ComboBox();
            this.cmbPassengerInfo = new System.Windows.Forms.ComboBox();
            this.cmbAvailableStatus = new System.Windows.Forms.ComboBox();
            this.cmbSeatNumber = new System.Windows.Forms.ComboBox();
            this.cmbClassType = new System.Windows.Forms.ComboBox();
            this.cmdSaveSelected = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTotalBookedAmount = new System.Windows.Forms.TextBox();
            this.cmdDeleteSeatBooked = new System.Windows.Forms.Button();
            this.lnkBookingId = new System.Windows.Forms.LinkLabel();
            this.lblTrainName = new System.Windows.Forms.Label();
            this.pnlScroll.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(59, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 20);
            this.label2.TabIndex = 129;
            this.label2.Text = "Booking Id";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(644, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 20);
            this.label3.TabIndex = 135;
            this.label3.Text = "Class Type";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(45, 146);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 20);
            this.label4.TabIndex = 133;
            this.label4.Text = "Seat Number";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(523, 150);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(224, 20);
            this.label5.TabIndex = 139;
            this.label5.Text = "Per Seat Booking Amount";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(16, 192);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(145, 20);
            this.label6.TabIndex = 137;
            this.label6.Text = "Available Status";
            // 
            // txtPerSeatBookingAmount
            // 
            this.txtPerSeatBookingAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPerSeatBookingAmount.Location = new System.Drawing.Point(795, 146);
            this.txtPerSeatBookingAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txtPerSeatBookingAmount.Name = "txtPerSeatBookingAmount";
            this.txtPerSeatBookingAmount.Size = new System.Drawing.Size(245, 27);
            this.txtPerSeatBookingAmount.TabIndex = 140;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(603, 61);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(152, 20);
            this.label7.TabIndex = 141;
            this.label7.Text = "Passenger Name";
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(16, 280);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(244, 42);
            this.cmdSaveNewRecord.TabIndex = 147;
            this.cmdSaveNewRecord.Text = "Save Fresh Record";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.EnabledChanged += new System.EventHandler(this.cmdSaveNewRecord_EnabledChanged);
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // cmdFirstRecord
            // 
            this.cmdFirstRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdFirstRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdFirstRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdFirstRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdFirstRecord.Location = new System.Drawing.Point(18, 18);
            this.cmdFirstRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdFirstRecord.Name = "cmdFirstRecord";
            this.cmdFirstRecord.Size = new System.Drawing.Size(171, 42);
            this.cmdFirstRecord.TabIndex = 14;
            this.cmdFirstRecord.Text = "First Booking";
            this.cmdFirstRecord.UseVisualStyleBackColor = false;
            this.cmdFirstRecord.Click += new System.EventHandler(this.cmdFirstRecord_Click);
            // 
            // pnlScroll
            // 
            this.pnlScroll.BackColor = System.Drawing.SystemColors.Control;
            this.pnlScroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlScroll.Controls.Add(this.cmdNextRecord);
            this.pnlScroll.Controls.Add(this.cmdLastRecord);
            this.pnlScroll.Controls.Add(this.cmdPrevRecord);
            this.pnlScroll.Controls.Add(this.cmdFirstRecord);
            this.pnlScroll.Location = new System.Drawing.Point(195, 343);
            this.pnlScroll.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(781, 73);
            this.pnlScroll.TabIndex = 148;
            // 
            // cmdNextRecord
            // 
            this.cmdNextRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdNextRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdNextRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdNextRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNextRecord.Location = new System.Drawing.Point(208, 18);
            this.cmdNextRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdNextRecord.Name = "cmdNextRecord";
            this.cmdNextRecord.Size = new System.Drawing.Size(171, 42);
            this.cmdNextRecord.TabIndex = 15;
            this.cmdNextRecord.Text = "Next Booking";
            this.cmdNextRecord.UseVisualStyleBackColor = false;
            this.cmdNextRecord.Click += new System.EventHandler(this.cmdNextRecord_Click);
            // 
            // cmdLastRecord
            // 
            this.cmdLastRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdLastRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdLastRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdLastRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLastRecord.Location = new System.Drawing.Point(588, 16);
            this.cmdLastRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdLastRecord.Name = "cmdLastRecord";
            this.cmdLastRecord.Size = new System.Drawing.Size(171, 42);
            this.cmdLastRecord.TabIndex = 17;
            this.cmdLastRecord.Text = "Last Booking";
            this.cmdLastRecord.UseVisualStyleBackColor = false;
            this.cmdLastRecord.Click += new System.EventHandler(this.cmdLastRecord_Click);
            // 
            // cmdPrevRecord
            // 
            this.cmdPrevRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdPrevRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdPrevRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdPrevRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrevRecord.Location = new System.Drawing.Point(398, 18);
            this.cmdPrevRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdPrevRecord.Name = "cmdPrevRecord";
            this.cmdPrevRecord.Size = new System.Drawing.Size(171, 42);
            this.cmdPrevRecord.TabIndex = 16;
            this.cmdPrevRecord.Text = "Prev Booking";
            this.cmdPrevRecord.UseVisualStyleBackColor = false;
            this.cmdPrevRecord.Click += new System.EventHandler(this.cmdPrevRecord_Click);
            // 
            // cmdAddPassenger
            // 
            this.cmdAddPassenger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddPassenger.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddPassenger.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddPassenger.Location = new System.Drawing.Point(795, 280);
            this.cmdAddPassenger.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdAddPassenger.Name = "cmdAddPassenger";
            this.cmdAddPassenger.Size = new System.Drawing.Size(195, 42);
            this.cmdAddPassenger.TabIndex = 151;
            this.cmdAddPassenger.Text = "Add Passenger";
            this.cmdAddPassenger.UseVisualStyleBackColor = false;
            this.cmdAddPassenger.Click += new System.EventHandler(this.cmdAddPassenger_Click);
            // 
            // cmdCloseForm
            // 
            this.cmdCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCloseForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCloseForm.Location = new System.Drawing.Point(1025, 280);
            this.cmdCloseForm.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdCloseForm.Name = "cmdCloseForm";
            this.cmdCloseForm.Size = new System.Drawing.Size(160, 42);
            this.cmdCloseForm.TabIndex = 152;
            this.cmdCloseForm.Text = "Close Form";
            this.cmdCloseForm.UseVisualStyleBackColor = false;
            this.cmdCloseForm.Click += new System.EventHandler(this.cmdCloseForm_Click);
            // 
            // cmbBookingId
            // 
            this.cmbBookingId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBookingId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBookingId.FormattingEnabled = true;
            this.cmbBookingId.Location = new System.Drawing.Point(203, 102);
            this.cmbBookingId.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbBookingId.Name = "cmbBookingId";
            this.cmbBookingId.Size = new System.Drawing.Size(245, 28);
            this.cmbBookingId.TabIndex = 153;
            this.cmbBookingId.SelectedIndexChanged += new System.EventHandler(this.cmbBookingId_SelectedIndexChanged);
            // 
            // cmbPassengerInfo
            // 
            this.cmbPassengerInfo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPassengerInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPassengerInfo.FormattingEnabled = true;
            this.cmbPassengerInfo.Location = new System.Drawing.Point(795, 58);
            this.cmbPassengerInfo.Name = "cmbPassengerInfo";
            this.cmbPassengerInfo.Size = new System.Drawing.Size(245, 28);
            this.cmbPassengerInfo.TabIndex = 170;
            this.cmbPassengerInfo.SelectedIndexChanged += new System.EventHandler(this.cmbPassengerInfo_SelectedIndexChanged);
            // 
            // cmbAvailableStatus
            // 
            this.cmbAvailableStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailableStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAvailableStatus.FormattingEnabled = true;
            this.cmbAvailableStatus.Location = new System.Drawing.Point(203, 192);
            this.cmbAvailableStatus.Name = "cmbAvailableStatus";
            this.cmbAvailableStatus.Size = new System.Drawing.Size(245, 28);
            this.cmbAvailableStatus.TabIndex = 171;
            this.cmbAvailableStatus.SelectedIndexChanged += new System.EventHandler(this.cmbAvailableStatus_SelectedIndexChanged);
            // 
            // cmbSeatNumber
            // 
            this.cmbSeatNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeatNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSeatNumber.FormattingEnabled = true;
            this.cmbSeatNumber.Location = new System.Drawing.Point(203, 149);
            this.cmbSeatNumber.Name = "cmbSeatNumber";
            this.cmbSeatNumber.Size = new System.Drawing.Size(245, 28);
            this.cmbSeatNumber.TabIndex = 172;
            this.cmbSeatNumber.SelectedIndexChanged += new System.EventHandler(this.cmbSeatNumber_SelectedIndexChanged);
            // 
            // cmbClassType
            // 
            this.cmbClassType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClassType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbClassType.FormattingEnabled = true;
            this.cmbClassType.Location = new System.Drawing.Point(795, 105);
            this.cmbClassType.Name = "cmbClassType";
            this.cmbClassType.Size = new System.Drawing.Size(245, 28);
            this.cmbClassType.TabIndex = 173;
            // 
            // cmdSaveSelected
            // 
            this.cmdSaveSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveSelected.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveSelected.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveSelected.Location = new System.Drawing.Point(286, 280);
            this.cmdSaveSelected.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdSaveSelected.Name = "cmdSaveSelected";
            this.cmdSaveSelected.Size = new System.Drawing.Size(250, 42);
            this.cmdSaveSelected.TabIndex = 174;
            this.cmdSaveSelected.Text = "Save Selected Booking";
            this.cmdSaveSelected.UseVisualStyleBackColor = false;
            this.cmdSaveSelected.EnabledChanged += new System.EventHandler(this.cmdSaveSelected_EnabledChanged);
            this.cmdSaveSelected.Click += new System.EventHandler(this.cmdSaveSelected_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(564, 201);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(188, 20);
            this.label9.TabIndex = 176;
            this.label9.Text = "Total Booked Amount";
            // 
            // txtTotalBookedAmount
            // 
            this.txtTotalBookedAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalBookedAmount.Location = new System.Drawing.Point(795, 202);
            this.txtTotalBookedAmount.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalBookedAmount.Name = "txtTotalBookedAmount";
            this.txtTotalBookedAmount.Size = new System.Drawing.Size(245, 27);
            this.txtTotalBookedAmount.TabIndex = 175;
            // 
            // cmdDeleteSeatBooked
            // 
            this.cmdDeleteSeatBooked.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdDeleteSeatBooked.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdDeleteSeatBooked.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDeleteSeatBooked.Location = new System.Drawing.Point(550, 280);
            this.cmdDeleteSeatBooked.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdDeleteSeatBooked.Name = "cmdDeleteSeatBooked";
            this.cmdDeleteSeatBooked.Size = new System.Drawing.Size(215, 42);
            this.cmdDeleteSeatBooked.TabIndex = 177;
            this.cmdDeleteSeatBooked.Text = "Delete Seat Booking";
            this.cmdDeleteSeatBooked.UseVisualStyleBackColor = false;
            this.cmdDeleteSeatBooked.EnabledChanged += new System.EventHandler(this.cmdDeleteSeatBooked_EnabledChanged);
            this.cmdDeleteSeatBooked.Click += new System.EventHandler(this.cmdDeleteSeatBooked_Click);
            // 
            // lnkBookingId
            //
            this.lnkBookingId.AutoSize = true;
            this.lnkBookingId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkBookingId.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lnkBookingId.Location = new System.Drawing.Point(200, 58);
            this.lnkBookingId.Name = "lnkBookingId";
            this.lnkBookingId.Size = new System.Drawing.Size(114, 25);
            this.lnkBookingId.TabIndex = 180;
            this.lnkBookingId.TabStop = true;
            this.lnkBookingId.Text = "Booking Id";
            this.lnkBookingId.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBookingId_LinkClicked);
            //
            // lblTrainName
            //
            this.lblTrainName.AutoSize = true;
            this.lblTrainName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrainName.Location = new System.Drawing.Point(200, 20);
            this.lblTrainName.Name = "lblTrainName";
            this.lblTrainName.Size = new System.Drawing.Size(106, 20);
            this.lblTrainName.TabIndex = 181;
            this.lblTrainName.Text = "Train Name";
            //
            // frmSeatMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1232, 440);
            this.Controls.Add(this.lblTrainName);
            this.Controls.Add(this.lnkBookingId);
            this.Controls.Add(this.cmdDeleteSeatBooked);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtTotalBookedAmount);
            this.Controls.Add(this.cmdSaveSelected);
            this.Controls.Add(this.cmbClassType);
            this.Controls.Add(this.cmbSeatNumber);
            this.Controls.Add(this.cmbAvailableStatus);
            this.Controls.Add(this.cmbPassengerInfo);
            this.Controls.Add(this.cmbBookingId);
            this.Controls.Add(this.cmdCloseForm);
            this.Controls.Add(this.cmdAddPassenger);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtPerSeatBookingAmount);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSeatMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Seat Master";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSeatMaster_FormClosed);
            this.Load += new System.EventHandler(this.frmSeatMaster_Load);
            this.pnlScroll.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPerSeatBookingAmount;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Button cmdFirstRecord;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Button cmdNextRecord;
        private System.Windows.Forms.Button cmdLastRecord;
        private System.Windows.Forms.Button cmdPrevRecord;
        private System.Windows.Forms.Button cmdAddPassenger;
        private System.Windows.Forms.Button cmdCloseForm;
        private System.Windows.Forms.ComboBox cmbBookingId;
        private System.Windows.Forms.ComboBox cmbPassengerInfo;
        private System.Windows.Forms.ComboBox cmbAvailableStatus;
        private System.Windows.Forms.ComboBox cmbSeatNumber;
        private System.Windows.Forms.ComboBox cmbClassType;
        private System.Windows.Forms.Button cmdSaveSelected;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtTotalBookedAmount;
        private System.Windows.Forms.Button cmdDeleteSeatBooked;
        private System.Windows.Forms.LinkLabel lnkBookingId;
        private System.Windows.Forms.Label lblTrainName;
    }
}