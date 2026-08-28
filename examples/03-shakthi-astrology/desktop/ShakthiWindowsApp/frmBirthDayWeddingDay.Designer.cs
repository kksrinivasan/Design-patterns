namespace ShakthiWindowsApp
{
    partial class frmBirthDayWeddingDay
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtpDateOfMarriage = new System.Windows.Forms.DateTimePicker();
            this.label33 = new System.Windows.Forms.Label();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvDateOfBirth = new System.Windows.Forms.DataGridView();
            this.dgvDateOfMarriage = new System.Windows.Forms.DataGridView();
            this.cmdMarriageDaySearch = new System.Windows.Forms.Button();
            this.cmdDateOfBirthSearch = new System.Windows.Forms.Button();
            this.cmdSelectBirthDay = new System.Windows.Forms.Button();
            this.cmdSelectMarriageDay = new System.Windows.Forms.Button();
            this.cmdClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDateOfBirth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDateOfMarriage)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpDateOfMarriage
            // 
            this.dtpDateOfMarriage.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateOfMarriage.Location = new System.Drawing.Point(718, 24);
            this.dtpDateOfMarriage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDateOfMarriage.Name = "dtpDateOfMarriage";
            this.dtpDateOfMarriage.Size = new System.Drawing.Size(273, 22);
            this.dtpDateOfMarriage.TabIndex = 84;
            this.dtpDateOfMarriage.ValueChanged += new System.EventHandler(this.dtpDateOfMarriage_ValueChanged);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(582, 27);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(126, 16);
            this.label33.TabIndex = 83;
            this.label33.Text = "Date Of Marriage";
            this.label33.Click += new System.EventHandler(this.label33_Click);
            // 
            // dtpDateOfBirth
            // 
            this.dtpDateOfBirth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateOfBirth.Location = new System.Drawing.Point(148, 23);
            this.dtpDateOfBirth.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.Size = new System.Drawing.Size(268, 22);
            this.dtpDateOfBirth.TabIndex = 86;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(33, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 16);
            this.label7.TabIndex = 85;
            this.label7.Text = "Date Of Birth";
            // 
            // dgvDateOfBirth
            // 
            this.dgvDateOfBirth.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDateOfBirth.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvDateOfBirth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDateOfBirth.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgvDateOfBirth.Location = new System.Drawing.Point(19, 67);
            this.dgvDateOfBirth.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvDateOfBirth.Name = "dgvDateOfBirth";
            this.dgvDateOfBirth.ReadOnly = true;
            this.dgvDateOfBirth.Size = new System.Drawing.Size(535, 362);
            this.dgvDateOfBirth.TabIndex = 87;
            this.dgvDateOfBirth.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDateOfBirth_CellContentDoubleClick);
            // 
            // dgvDateOfMarriage
            // 
            this.dgvDateOfMarriage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDateOfMarriage.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvDateOfMarriage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDateOfMarriage.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgvDateOfMarriage.Location = new System.Drawing.Point(582, 67);
            this.dgvDateOfMarriage.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvDateOfMarriage.Name = "dgvDateOfMarriage";
            this.dgvDateOfMarriage.ReadOnly = true;
            this.dgvDateOfMarriage.Size = new System.Drawing.Size(535, 362);
            this.dgvDateOfMarriage.TabIndex = 88;
            this.dgvDateOfMarriage.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDateOfMarriage_CellContentDoubleClick);
            // 
            // cmdMarriageDaySearch
            // 
            this.cmdMarriageDaySearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdMarriageDaySearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdMarriageDaySearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdMarriageDaySearch.Location = new System.Drawing.Point(1003, 17);
            this.cmdMarriageDaySearch.Margin = new System.Windows.Forms.Padding(5);
            this.cmdMarriageDaySearch.Name = "cmdMarriageDaySearch";
            this.cmdMarriageDaySearch.Size = new System.Drawing.Size(114, 34);
            this.cmdMarriageDaySearch.TabIndex = 89;
            this.cmdMarriageDaySearch.Text = "Search";
            this.cmdMarriageDaySearch.UseVisualStyleBackColor = false;
            this.cmdMarriageDaySearch.Click += new System.EventHandler(this.cmdMarriageDaySearch_Click);
            // 
            // cmdDateOfBirthSearch
            // 
            this.cmdDateOfBirthSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdDateOfBirthSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdDateOfBirthSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDateOfBirthSearch.Location = new System.Drawing.Point(440, 14);
            this.cmdDateOfBirthSearch.Margin = new System.Windows.Forms.Padding(5);
            this.cmdDateOfBirthSearch.Name = "cmdDateOfBirthSearch";
            this.cmdDateOfBirthSearch.Size = new System.Drawing.Size(114, 34);
            this.cmdDateOfBirthSearch.TabIndex = 90;
            this.cmdDateOfBirthSearch.Text = "Search";
            this.cmdDateOfBirthSearch.UseVisualStyleBackColor = false;
            this.cmdDateOfBirthSearch.Click += new System.EventHandler(this.cmdDateOfBirthSearch_Click);
            // 
            // cmdSelectBirthDay
            // 
            this.cmdSelectBirthDay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSelectBirthDay.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSelectBirthDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelectBirthDay.Location = new System.Drawing.Point(377, 443);
            this.cmdSelectBirthDay.Margin = new System.Windows.Forms.Padding(5);
            this.cmdSelectBirthDay.Name = "cmdSelectBirthDay";
            this.cmdSelectBirthDay.Size = new System.Drawing.Size(178, 34);
            this.cmdSelectBirthDay.TabIndex = 91;
            this.cmdSelectBirthDay.Text = "Select and Send SMS";
            this.cmdSelectBirthDay.UseVisualStyleBackColor = false;
            this.cmdSelectBirthDay.Click += new System.EventHandler(this.cmdSelectBirthDay_Click);
            // 
            // cmdSelectMarriageDay
            // 
            this.cmdSelectMarriageDay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdSelectMarriageDay.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSelectMarriageDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSelectMarriageDay.Location = new System.Drawing.Point(941, 443);
            this.cmdSelectMarriageDay.Margin = new System.Windows.Forms.Padding(5);
            this.cmdSelectMarriageDay.Name = "cmdSelectMarriageDay";
            this.cmdSelectMarriageDay.Size = new System.Drawing.Size(176, 34);
            this.cmdSelectMarriageDay.TabIndex = 92;
            this.cmdSelectMarriageDay.Text = "Select and Send SMS";
            this.cmdSelectMarriageDay.UseVisualStyleBackColor = false;
            this.cmdSelectMarriageDay.Click += new System.EventHandler(this.cmdSelectMarriageDay_Click);
            // 
            // cmdClose
            // 
            this.cmdClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.cmdClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClose.Location = new System.Drawing.Point(793, 443);
            this.cmdClose.Margin = new System.Windows.Forms.Padding(5);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(123, 34);
            this.cmdClose.TabIndex = 96;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = false;
            this.cmdClose.Click += new System.EventHandler(this.cmdClose_Click);
            // 
            // frmBirthDayWeddingDay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1129, 488);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.cmdSelectMarriageDay);
            this.Controls.Add(this.cmdSelectBirthDay);
            this.Controls.Add(this.cmdDateOfBirthSearch);
            this.Controls.Add(this.cmdMarriageDaySearch);
            this.Controls.Add(this.dgvDateOfMarriage);
            this.Controls.Add(this.dgvDateOfBirth);
            this.Controls.Add(this.dtpDateOfBirth);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dtpDateOfMarriage);
            this.Controls.Add(this.label33);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmBirthDayWeddingDay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Birth Day Wedding Day Customer Selection";
            this.Load += new System.EventHandler(this.frmBirthDayWeddingDay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDateOfBirth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDateOfMarriage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDateOfMarriage;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvDateOfBirth;
        private System.Windows.Forms.DataGridView dgvDateOfMarriage;
        private System.Windows.Forms.Button cmdMarriageDaySearch;
        private System.Windows.Forms.Button cmdDateOfBirthSearch;
        private System.Windows.Forms.Button cmdSelectBirthDay;
        private System.Windows.Forms.Button cmdSelectMarriageDay;
        private System.Windows.Forms.Button cmdClose;
    }
}