namespace projStudentEnrollment
{
    partial class MDIParent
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.studentDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.subjectFacultyNMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSubjectCodeMaster = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEnrollmentMaster = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEnrollmentReport = new System.Windows.Forms.ToolStripMenuItem();
            this.subReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.studentEnrollmentReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.facultyEnrollmentReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.studentDetailsToolStripMenuItem,
            this.subjectFacultyNMasterToolStripMenuItem,
            this.mnuSubjectCodeMaster,
            this.mnuEnrollmentMaster,
            this.mnuEnrollmentReport,
            this.subReportsToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1018, 31);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // studentDetailsToolStripMenuItem
            // 
            this.studentDetailsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.studentDetailsToolStripMenuItem.Name = "studentDetailsToolStripMenuItem";
            this.studentDetailsToolStripMenuItem.Size = new System.Drawing.Size(148, 27);
            this.studentDetailsToolStripMenuItem.Text = "Student Details";
            this.studentDetailsToolStripMenuItem.Click += new System.EventHandler(this.studentDetailsToolStripMenuItem_Click);
            // 
            // subjectFacultyNMasterToolStripMenuItem
            // 
            this.subjectFacultyNMasterToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.subjectFacultyNMasterToolStripMenuItem.Name = "subjectFacultyNMasterToolStripMenuItem";
            this.subjectFacultyNMasterToolStripMenuItem.Size = new System.Drawing.Size(140, 27);
            this.subjectFacultyNMasterToolStripMenuItem.Text = "Faculty Master";
            this.subjectFacultyNMasterToolStripMenuItem.Click += new System.EventHandler(this.subjectFacultyNMasterToolStripMenuItem_Click);
            // 
            // mnuSubjectCodeMaster
            // 
            this.mnuSubjectCodeMaster.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuSubjectCodeMaster.Name = "mnuSubjectCodeMaster";
            this.mnuSubjectCodeMaster.Size = new System.Drawing.Size(190, 27);
            this.mnuSubjectCodeMaster.Text = "Subject Code Master";
            this.mnuSubjectCodeMaster.Click += new System.EventHandler(this.mnuSubjectCodeMaster_Click);
            // 
            // mnuEnrollmentMaster
            // 
            this.mnuEnrollmentMaster.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuEnrollmentMaster.Name = "mnuEnrollmentMaster";
            this.mnuEnrollmentMaster.Size = new System.Drawing.Size(172, 27);
            this.mnuEnrollmentMaster.Text = "Enrollment Master";
            this.mnuEnrollmentMaster.Click += new System.EventHandler(this.mnuEnrollmentMaster_Click);
            // 
            // mnuEnrollmentReport
            // 
            this.mnuEnrollmentReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.mnuEnrollmentReport.Name = "mnuEnrollmentReport";
            this.mnuEnrollmentReport.Size = new System.Drawing.Size(172, 27);
            this.mnuEnrollmentReport.Text = "Enrollment Report";
            this.mnuEnrollmentReport.Click += new System.EventHandler(this.mnuEnrollmentReport_Click);
            // 
            // subReportsToolStripMenuItem
            // 
            this.subReportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.studentEnrollmentReportToolStripMenuItem,
            this.toolStripMenuItem1,
            this.facultyEnrollmentReportToolStripMenuItem});
            this.subReportsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subReportsToolStripMenuItem.Name = "subReportsToolStripMenuItem";
            this.subReportsToolStripMenuItem.Size = new System.Drawing.Size(122, 27);
            this.subReportsToolStripMenuItem.Text = "Sub Reports";
            // 
            // studentEnrollmentReportToolStripMenuItem
            // 
            this.studentEnrollmentReportToolStripMenuItem.Name = "studentEnrollmentReportToolStripMenuItem";
            this.studentEnrollmentReportToolStripMenuItem.Size = new System.Drawing.Size(312, 28);
            this.studentEnrollmentReportToolStripMenuItem.Text = "Student Enrollment Report";
            this.studentEnrollmentReportToolStripMenuItem.Click += new System.EventHandler(this.studentEnrollmentReportToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(312, 28);
            this.toolStripMenuItem1.Text = "Subject  Enrollment Report";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 532);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip.Size = new System.Drawing.Size(1018, 26);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(49, 20);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // facultyEnrollmentReportToolStripMenuItem
            // 
            this.facultyEnrollmentReportToolStripMenuItem.Name = "facultyEnrollmentReportToolStripMenuItem";
            this.facultyEnrollmentReportToolStripMenuItem.Size = new System.Drawing.Size(312, 28);
            this.facultyEnrollmentReportToolStripMenuItem.Text = "Faculty Enrollment Report";
            this.facultyEnrollmentReportToolStripMenuItem.Click += new System.EventHandler(this.facultyEnrollmentReportToolStripMenuItem_Click);
            // 
            // MDIParent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::projStudentEnrollment.Properties.Resources.Students;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(1018, 558);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MDIParent";
            this.Text = "MDIParent";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem studentDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem subjectFacultyNMasterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuSubjectCodeMaster;
        private System.Windows.Forms.ToolStripMenuItem mnuEnrollmentMaster;
        private System.Windows.Forms.ToolStripMenuItem mnuEnrollmentReport;
        private System.Windows.Forms.ToolStripMenuItem subReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem studentEnrollmentReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem facultyEnrollmentReportToolStripMenuItem;
    }
}



