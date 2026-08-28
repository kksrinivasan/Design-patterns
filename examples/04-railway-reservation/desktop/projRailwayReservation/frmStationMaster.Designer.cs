namespace projRailwayReservation
{
    partial class frmStationMaster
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
            this.txtStationName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmdCancelNewRecord = new System.Windows.Forms.Button();
            this.cmdSaveNewRecord = new System.Windows.Forms.Button();
            this.cmdAddNewRecord = new System.Windows.Forms.Button();
            this.cmdNextRecord = new System.Windows.Forms.Button();
            this.cmdLastRecord = new System.Windows.Forms.Button();
            this.cmbStationName = new System.Windows.Forms.ComboBox();
            this.cmdPrevRecord = new System.Windows.Forms.Button();
            this.cmdFirstRecord = new System.Windows.Forms.Button();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvStationMaster = new System.Windows.Forms.DataGridView();
            this.txtStationNumber = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtStationLocation = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmdSelect = new System.Windows.Forms.Button();
            this.cmdCloseForm = new System.Windows.Forms.Button();
            this.pnlScroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStationMaster)).BeginInit();
            this.SuspendLayout();
            // 
            // txtStationName
            // 
            this.txtStationName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStationName.Location = new System.Drawing.Point(685, 29);
            this.txtStationName.Name = "txtStationName";
            this.txtStationName.Size = new System.Drawing.Size(245, 27);
            this.txtStationName.TabIndex = 120;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(529, 29);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 20);
            this.label4.TabIndex = 119;
            this.label4.Text = "Station Name";
            // 
            // cmdCancelNewRecord
            // 
            this.cmdCancelNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cmdCancelNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCancelNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCancelNewRecord.Location = new System.Drawing.Point(371, 573);
            this.cmdCancelNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdCancelNewRecord.Name = "cmdCancelNewRecord";
            this.cmdCancelNewRecord.Size = new System.Drawing.Size(212, 42);
            this.cmdCancelNewRecord.TabIndex = 116;
            this.cmdCancelNewRecord.Text = "Cancel New Record";
            this.cmdCancelNewRecord.UseVisualStyleBackColor = false;
            this.cmdCancelNewRecord.Click += new System.EventHandler(this.cmdCancelNewRecord_Click);
            // 
            // cmdSaveNewRecord
            // 
            this.cmdSaveNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSaveNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSaveNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSaveNewRecord.Location = new System.Drawing.Point(611, 573);
            this.cmdSaveNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdSaveNewRecord.Name = "cmdSaveNewRecord";
            this.cmdSaveNewRecord.Size = new System.Drawing.Size(168, 42);
            this.cmdSaveNewRecord.TabIndex = 117;
            this.cmdSaveNewRecord.Text = "Save Record";
            this.cmdSaveNewRecord.UseVisualStyleBackColor = false;
            this.cmdSaveNewRecord.Click += new System.EventHandler(this.cmdSaveNewRecord_Click);
            // 
            // cmdAddNewRecord
            // 
            this.cmdAddNewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdAddNewRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdAddNewRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddNewRecord.Location = new System.Drawing.Point(131, 573);
            this.cmdAddNewRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdAddNewRecord.Name = "cmdAddNewRecord";
            this.cmdAddNewRecord.Size = new System.Drawing.Size(212, 42);
            this.cmdAddNewRecord.TabIndex = 115;
            this.cmdAddNewRecord.Text = "Add New Record";
            this.cmdAddNewRecord.UseVisualStyleBackColor = false;
            this.cmdAddNewRecord.Click += new System.EventHandler(this.cmdAddNewRecord_Click);
            // 
            // cmdNextRecord
            // 
            this.cmdNextRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdNextRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdNextRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdNextRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNextRecord.Location = new System.Drawing.Point(179, 11);
            this.cmdNextRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdNextRecord.Name = "cmdNextRecord";
            this.cmdNextRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdNextRecord.TabIndex = 15;
            this.cmdNextRecord.Text = "Next Station";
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
            this.cmdLastRecord.Location = new System.Drawing.Point(493, 11);
            this.cmdLastRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdLastRecord.Name = "cmdLastRecord";
            this.cmdLastRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdLastRecord.TabIndex = 17;
            this.cmdLastRecord.Text = "Last Station";
            this.cmdLastRecord.UseVisualStyleBackColor = false;
            this.cmdLastRecord.Click += new System.EventHandler(this.cmdLastRecord_Click);
            // 
            // cmbStationName
            // 
            this.cmbStationName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStationName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStationName.FormattingEnabled = true;
            this.cmbStationName.Location = new System.Drawing.Point(225, 27);
            this.cmbStationName.Name = "cmbStationName";
            this.cmbStationName.Size = new System.Drawing.Size(245, 28);
            this.cmbStationName.TabIndex = 114;
            this.cmbStationName.SelectedIndexChanged += new System.EventHandler(this.cmbStationName_SelectedIndexChanged);
            // 
            // cmdPrevRecord
            // 
            this.cmdPrevRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdPrevRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.cmdPrevRecord.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdPrevRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrevRecord.Location = new System.Drawing.Point(336, 11);
            this.cmdPrevRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdPrevRecord.Name = "cmdPrevRecord";
            this.cmdPrevRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdPrevRecord.TabIndex = 16;
            this.cmdPrevRecord.Text = "Prev Station";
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
            this.cmdFirstRecord.Location = new System.Drawing.Point(22, 11);
            this.cmdFirstRecord.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdFirstRecord.Name = "cmdFirstRecord";
            this.cmdFirstRecord.Size = new System.Drawing.Size(140, 42);
            this.cmdFirstRecord.TabIndex = 14;
            this.cmdFirstRecord.Text = "First Station";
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
            this.pnlScroll.Location = new System.Drawing.Point(123, 640);
            this.pnlScroll.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(659, 74);
            this.pnlScroll.TabIndex = 118;
            this.pnlScroll.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlScroll_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(470, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 20);
            this.label3.TabIndex = 113;
            this.label3.Text = "Station Info";
            // 
            // dgvStationMaster
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStationMaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvStationMaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvStationMaster.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvStationMaster.Location = new System.Drawing.Point(44, 148);
            this.dgvStationMaster.Name = "dgvStationMaster";
            this.dgvStationMaster.ReadOnly = true;
            this.dgvStationMaster.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvStationMaster.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvStationMaster.RowTemplate.Height = 24;
            this.dgvStationMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStationMaster.Size = new System.Drawing.Size(1008, 404);
            this.dgvStationMaster.TabIndex = 112;
            this.dgvStationMaster.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStationMaster_RowEnter);
            this.dgvStationMaster.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgvStationMaster_RowPostPaint);
            // 
            // txtStationNumber
            // 
            this.txtStationNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStationNumber.Location = new System.Drawing.Point(225, 68);
            this.txtStationNumber.Name = "txtStationNumber";
            this.txtStationNumber.Size = new System.Drawing.Size(245, 27);
            this.txtStationNumber.TabIndex = 111;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(40, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 20);
            this.label2.TabIndex = 110;
            this.label2.Text = "Station Number";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 20);
            this.label1.TabIndex = 109;
            this.label1.Text = "Station Name";
            // 
            // txtStationLocation
            // 
            this.txtStationLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStationLocation.Location = new System.Drawing.Point(685, 66);
            this.txtStationLocation.Name = "txtStationLocation";
            this.txtStationLocation.Size = new System.Drawing.Size(245, 27);
            this.txtStationLocation.TabIndex = 123;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(511, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(146, 20);
            this.label5.TabIndex = 122;
            this.label5.Text = "Station Location";
            // 
            // cmdSelect
            // 
            this.cmdSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSelect.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelect.Location = new System.Drawing.Point(813, 573);
            this.cmdSelect.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdSelect.Name = "cmdSelect";
            this.cmdSelect.Size = new System.Drawing.Size(168, 42);
            this.cmdSelect.TabIndex = 124;
            this.cmdSelect.Text = "Select Record";
            this.cmdSelect.UseVisualStyleBackColor = false;
            this.cmdSelect.Click += new System.EventHandler(this.cmdSelect_Click);
            // 
            // cmdCloseForm
            // 
            this.cmdCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdCloseForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCloseForm.Location = new System.Drawing.Point(813, 652);
            this.cmdCloseForm.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.cmdCloseForm.Name = "cmdCloseForm";
            this.cmdCloseForm.Size = new System.Drawing.Size(212, 42);
            this.cmdCloseForm.TabIndex = 153;
            this.cmdCloseForm.Text = "Close Form";
            this.cmdCloseForm.UseVisualStyleBackColor = false;
            this.cmdCloseForm.Click += new System.EventHandler(this.cmdCloseForm_Click);
            // 
            // frmStationMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1074, 729);
            this.Controls.Add(this.cmdCloseForm);
            this.Controls.Add(this.cmdSelect);
            this.Controls.Add(this.txtStationLocation);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtStationName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmdCancelNewRecord);
            this.Controls.Add(this.cmdSaveNewRecord);
            this.Controls.Add(this.cmdAddNewRecord);
            this.Controls.Add(this.cmbStationName);
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvStationMaster);
            this.Controls.Add(this.txtStationNumber);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmStationMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Station Master";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmStationMaster_FormClosing);
            this.Load += new System.EventHandler(this.frmStationMaster_Load);
            this.pnlScroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStationMaster)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtStationName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button cmdCancelNewRecord;
        private System.Windows.Forms.Button cmdSaveNewRecord;
        private System.Windows.Forms.Button cmdAddNewRecord;
        private System.Windows.Forms.Button cmdNextRecord;
        private System.Windows.Forms.Button cmdLastRecord;
        private System.Windows.Forms.ComboBox cmbStationName;
        private System.Windows.Forms.Button cmdPrevRecord;
        private System.Windows.Forms.Button cmdFirstRecord;
        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvStationMaster;
        private System.Windows.Forms.TextBox txtStationNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtStationLocation;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button cmdSelect;
        private System.Windows.Forms.Button cmdCloseForm;
    }
}