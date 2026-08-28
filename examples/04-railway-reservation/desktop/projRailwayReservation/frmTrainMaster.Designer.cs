namespace projRailwayReservation
{
    partial class frmTrainMaster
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbTrainName = new System.Windows.Forms.ComboBox();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.cmdNextRecord = new System.Windows.Forms.Button();
            this.cmdLastRecord = new System.Windows.Forms.Button();
            this.cmdPrevRecord = new System.Windows.Forms.Button();
            this.cmdFirstRecord = new System.Windows.Forms.Button();
            this.cmdCancelNewRecord = new System.Windows.Forms.Button();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.cmdAddNewRecord = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTrainName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTrainNumber = new System.Windows.Forms.TextBox();
            this.cmbSourceStation = new System.Windows.Forms.ComboBox();
            this.cmbDestinationStation = new System.Windows.Forms.ComboBox();
            this.dgvTrainMaster = new System.Windows.Forms.DataGridView();
            this.cmdCloseForm = new System.Windows.Forms.Button();
            this.pnlScroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainMaster)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(56, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Train Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(56, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Train Number";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(565, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "Train Info";
            // 
            // cmbTrainName
            // 
            this.cmbTrainName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrainName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTrainName.FormattingEnabled = true;
            this.cmbTrainName.Location = new System.Drawing.Point(241, 50);
            this.cmbTrainName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbTrainName.Name = "cmbTrainName";
            this.cmbTrainName.Size = new System.Drawing.Size(245, 28);
            this.cmbTrainName.TabIndex = 9;
            this.cmbTrainName.SelectedIndexChanged += new System.EventHandler(this.cmbTrainInfo_SelectedIndexChanged);
            // 
            // pnlScroll
            // 
            this.pnlScroll.BackColor = System.Drawing.SystemColors.Control;
            this.pnlScroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlScroll.Controls.Add(this.cmdNextRecord);
            this.pnlScroll.Controls.Add(this.cmdLastRecord);
            this.pnlScroll.Controls.Add(this.cmdPrevRecord);
            this.pnlScroll.Controls.Add(this.cmdFirstRecord);
            this.pnlScroll.Location = new System.Drawing.Point(204, 692);
            this.pnlScroll.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(659, 73);
            this.pnlScroll.TabIndex = 105;
            this.pnlScroll.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlScroll_Paint);
            // 
            // cmdNextRecord
            // 
            this.cmdNextRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdNextRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdNextRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdNextRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNextRecord.Location = new System.Drawing.Point(183, 11);
            this.cmdNextRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdNextRecord.Name = "cmdNextRecord";
            this.cmdNextRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdNextRecord.TabIndex = 15;
            this.cmdNextRecord.Text = "Next Train";
            this.cmdNextRecord.UseVisualStyleBackColor = false;
            this.cmdNextRecord.EnabledChanged += new System.EventHandler(this.cmdNextRecord_EnabledChanged);
            this.cmdNextRecord.Click += new System.EventHandler(this.cmdNextRecord_Click);
            // 
            // cmdLastRecord
            // 
            this.cmdLastRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdLastRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdLastRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdLastRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLastRecord.Location = new System.Drawing.Point(491, 11);
            this.cmdLastRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdLastRecord.Name = "cmdLastRecord";
            this.cmdLastRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdLastRecord.TabIndex = 17;
            this.cmdLastRecord.Text = "Last Train";
            this.cmdLastRecord.UseVisualStyleBackColor = false;
            this.cmdLastRecord.Click += new System.EventHandler(this.cmdLastRecord_Click);
            // 
            // cmdPrevRecord
            // 
            this.cmdPrevRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdPrevRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdPrevRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdPrevRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrevRecord.Location = new System.Drawing.Point(337, 11);
            this.cmdPrevRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdPrevRecord.Name = "cmdPrevRecord";
            this.cmdPrevRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdPrevRecord.TabIndex = 16;
            this.cmdPrevRecord.Text = "Prev Train";
            this.cmdPrevRecord.UseVisualStyleBackColor = false;
            this.cmdPrevRecord.EnabledChanged += new System.EventHandler(this.cmdPrevRecord_EnabledChanged);
            this.cmdPrevRecord.Click += new System.EventHandler(this.cmdPrevRecord_Click);
            // 
            // cmdFirstRecord
            // 
            this.cmdFirstRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdFirstRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdFirstRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdFirstRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdFirstRecord.Location = new System.Drawing.Point(19, 11);
            this.cmdFirstRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdFirstRecord.Name = "cmdFirstRecord";
            this.cmdFirstRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdFirstRecord.TabIndex = 14;
            this.cmdFirstRecord.Text = "First Train";
            this.cmdFirstRecord.UseVisualStyleBackColor = false;
            this.cmdFirstRecord.Click += new System.EventHandler(this.cmdFirstRecord_Click);
            // 
            // cmdCancelNewRecord
            // 
            this.cmdCancelNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdCancelNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCancelNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancelNewRecord.Location = new System.Drawing.Point(378, 628);
            this.cmdCancelNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdCancelNewRecord.Name = "cmdCancelNewRecord";
            this.cmdCancelNewRecord.Size = new System.Drawing.Size(212, 42);
            this.cmdCancelNewRecord.TabIndex = 103;
            this.cmdCancelNewRecord.Text = "Cancel New Record";
            this.cmdCancelNewRecord.UseVisualStyleBackColor = false;
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(618, 628);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(168, 42);
            this.cmdSaveNewRecord.TabIndex = 104;
            this.cmdSaveNewRecord.Text = "Save Record";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // cmdAddNewRecord
            // 
            this.cmdAddNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddNewRecord.Location = new System.Drawing.Point(138, 628);
            this.cmdAddNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdAddNewRecord.Name = "cmdAddNewRecord";
            this.cmdAddNewRecord.Size = new System.Drawing.Size(212, 42);
            this.cmdAddNewRecord.TabIndex = 102;
            this.cmdAddNewRecord.Text = "Add New Record";
            this.cmdAddNewRecord.UseVisualStyleBackColor = false;
            this.cmdAddNewRecord.Click += new System.EventHandler(this.cmdAddNewRecord_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(583, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 20);
            this.label4.TabIndex = 106;
            this.label4.Text = "Train Name";
            // 
            // txtTrainName
            // 
            this.txtTrainName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrainName.Location = new System.Drawing.Point(735, 58);
            this.txtTrainName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTrainName.Name = "txtTrainName";
            this.txtTrainName.Size = new System.Drawing.Size(245, 27);
            this.txtTrainName.TabIndex = 107;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(561, 106);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 20);
            this.label5.TabIndex = 109;
            this.label5.Text = "Source Station";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(32, 156);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 20);
            this.label6.TabIndex = 110;
            this.label6.Text = "Destination Station";
            // 
            // txtTrainNumber
            // 
            this.txtTrainNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrainNumber.Location = new System.Drawing.Point(241, 103);
            this.txtTrainNumber.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTrainNumber.Name = "txtTrainNumber";
            this.txtTrainNumber.Size = new System.Drawing.Size(245, 27);
            this.txtTrainNumber.TabIndex = 4;
            // 
            // cmbSourceStation
            // 
            this.cmbSourceStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSourceStation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSourceStation.FormattingEnabled = true;
            this.cmbSourceStation.Location = new System.Drawing.Point(735, 105);
            this.cmbSourceStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSourceStation.Name = "cmbSourceStation";
            this.cmbSourceStation.Size = new System.Drawing.Size(245, 28);
            this.cmbSourceStation.TabIndex = 111;
            this.cmbSourceStation.SelectedIndexChanged += new System.EventHandler(this.cmbSourceStation_SelectedIndexChanged);
            // 
            // cmbDestinationStation
            // 
            this.cmbDestinationStation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestinationStation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDestinationStation.FormattingEnabled = true;
            this.cmbDestinationStation.Location = new System.Drawing.Point(241, 156);
            this.cmbDestinationStation.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbDestinationStation.Name = "cmbDestinationStation";
            this.cmbDestinationStation.Size = new System.Drawing.Size(245, 28);
            this.cmbDestinationStation.TabIndex = 112;
            this.cmbDestinationStation.SelectedIndexChanged += new System.EventHandler(this.cmbDestinationStation_SelectedIndexChanged);
            // 
            // dgvTrainMaster
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTrainMaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTrainMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTrainMaster.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTrainMaster.Location = new System.Drawing.Point(36, 198);
            this.dgvTrainMaster.Name = "dgvTrainMaster";
            this.dgvTrainMaster.ReadOnly = true;
            this.dgvTrainMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTrainMaster.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTrainMaster.RowTemplate.Height = 24;
            this.dgvTrainMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrainMaster.Size = new System.Drawing.Size(1114, 404);
            this.dgvTrainMaster.TabIndex = 113;
            this.dgvTrainMaster.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrainMaster_RowEnter);
            this.dgvTrainMaster.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvTrainMaster_RowPostPaint);
            // 
            // cmdCloseForm
            // 
            this.cmdCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCloseForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCloseForm.Location = new System.Drawing.Point(818, 628);
            this.cmdCloseForm.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdCloseForm.Name = "cmdCloseForm";
            this.cmdCloseForm.Size = new System.Drawing.Size(212, 42);
            this.cmdCloseForm.TabIndex = 153;
            this.cmdCloseForm.Text = "Close Form";
            this.cmdCloseForm.UseVisualStyleBackColor = false;
            this.cmdCloseForm.Click += new System.EventHandler(this.cmdCloseForm_Click);
            // 
            // frmTrainMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1172, 769);
            this.Controls.Add(this.cmdCloseForm);
            this.Controls.Add(this.dgvTrainMaster);
            this.Controls.Add(this.cmbDestinationStation);
            this.Controls.Add(this.cmbSourceStation);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtTrainName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.cmdCancelNewRecord);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.cmdAddNewRecord);
            this.Controls.Add(this.cmbTrainName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTrainNumber);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTrainMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Train Master";
            this.Load += new System.EventHandler(this.frmTrainMaster_Load);
            this.pnlScroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainMaster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbTrainName;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Button cmdNextRecord;
        private System.Windows.Forms.Button cmdLastRecord;
        private System.Windows.Forms.Button cmdPrevRecord;
        private System.Windows.Forms.Button cmdFirstRecord;
        private System.Windows.Forms.Button cmdCancelNewRecord;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Button cmdAddNewRecord;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTrainName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTrainNumber;
        private System.Windows.Forms.ComboBox cmbSourceStation;
        private System.Windows.Forms.ComboBox cmbDestinationStation;
        private System.Windows.Forms.DataGridView dgvTrainMaster;
        private System.Windows.Forms.Button cmdCloseForm;
    }
}

