using System;
using System.Xml;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    public partial class frmStaffMaster : Form
    {
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();
        public DataSet dsBookMemberCopy;
        public DataSet dsStaffIdGenerated;
        public DataSet dsLoginIdCheck;
        public bool StaffComboPopulateFlag;
        public bool SaveReleaseFlag;
        public int GlobalComboIndex;
        public DataRow drStaffMaster;
        public DataSet dsStaffMaster;
        public long StaffIdGenerated;
        public Color DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
        public Color DeletionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
        public string StaffId = "";
        public string StaffName = "";
        public string StaffAddress = "";
        public string StaffFatherOrSpouseName = "";
        public string StaffMobileNo = "";
        public string StaffPhoneNo = "";
        public string StaffNo = "";
        public string StaffEmailId = "";
        public string StaffStatus = "";
        public string StaffDOJ = "";
        public string StaffDOL = "";
        public string StaffLoginId = "";
        public string OldStaffLoginId = "";
        public string StaffLoginPassword = "";
        public bool OldNextButtonState;
        public bool OldPrevButtonState;

        public frmStaffMaster()
        {
            InitializeComponent();
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmdDeleteRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            cmbStaffName.Enabled = false;
            cmbStaffName.Visible = false;
            cmdCancelNewRecord.Enabled = true;
            cmdAddNewRecord.Enabled = false;

            OldNextButtonState = cmdNextRecord.Enabled;
            OldPrevButtonState = cmdPrevRecord.Enabled;
            dgvStaffMaster.Enabled = false;

            cmdFirstRecord.Enabled = false;
            cmdLastRecord.Enabled = false;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = false;

            ClearControls();
            txtStaffName.Focus();
            cmbStatus.SelectedIndex = 0;
            chkDOJ.Visible = true;
            chkDOL.Visible = true;
        }
        private long FetchMaxStaffIdGenerated()
        {
            dsStaffIdGenerated = new DataSet();
            string sql = "Select Max(StaffIdGenerated) from StaffMaster";
            conn = objConn.OpenConnection();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dsStaffIdGenerated, "StaffMaster");
                }
            }
            if (dsStaffIdGenerated.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt64(dsStaffIdGenerated.Tables[0].Rows[0][0].ToString()) + 1;
            }
            return 0;
        }

        private void ClearControls()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl.GetType().ToString() == "System.Windows.Forms.TextBox" || ctrl.GetType().ToString() == "System.Windows.Forms.RichTextBox")
                {
                    ctrl.Text = "";
                }
            }
        }

        public DataRow GetStaff(bool GetAllRecord, string StaffId, string RecordIndex)
        {
            dsStaffMaster = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtFirst = new DataTable();
            DataTable dtLast = new DataTable();
            conn = objConn.OpenConnection();
            string sql;
            using (conn)
            {
                if (GetAllRecord == false)
                {
                    sql = "select * from StaffMaster where StaffId = '" + StaffId + "' order by StaffName";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("StaffId", StaffId);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                            if (dt.Rows.Count == 0)
                            {
                                pnlScroll.Enabled = false;
                                return null;
                            }
                            else
                            {
                                pnlScroll.Enabled = true;
                            }
                            DataColumn[] dc;
                            dc = new DataColumn[1];
                            dc[0] = dt.Rows[0].Table.Columns["StaffIdGenerated"];
                            dt.PrimaryKey = dc;
                            conn.Close();
                        }
                    }
                    return dt.Rows[0];
                }
                else
                {
                    sql = "select * from StaffMaster order by StaffName";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("StaffId", StaffId);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            SqlCommand cmdAll = new SqlCommand(sql, conn);
                            SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                            adapter.Fill(dt);
                            adapterAll.Fill(dsStaffMaster, "StaffMaster");
                            if (dt.Rows.Count == 0)
                            {
                                pnlScroll.Enabled = false;
                                return null;
                            }
                            else
                            {
                                pnlScroll.Enabled = true;
                            }
                            DataColumn[] dc;
                            dc = new DataColumn[1];
                            dc[0] = dt.Rows[0].Table.Columns["StaffIdGenerated"];
                            dt.PrimaryKey = dc;
                            conn.Close();
                        }
                    }
                }

            }
            return dt.Rows[0];
        }

        private void PopulateStaffCombo()
        {
            cmbStaffName.DisplayMember = "StaffMaster.StaffName";
            cmbStaffName.ValueMember = "StaffMaster.StaffId";
            cmbStaffName.SelectedValue = "StaffMaster.StaffId";

            if (dsStaffMaster.Tables.Count > 0)
            {
                dgvStaffMaster.AutoGenerateColumns = true;
                dgvStaffMaster.DataSource = dsStaffMaster;
                dgvStaffMaster.DataMember = dsStaffMaster.Tables["StaffMaster"].ToString();
                dgvStaffMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvStaffMaster.Columns[10].DefaultCellStyle.Format = "dddd, MMMM d, yyyy"; //"MMMM dd, yyyy";
                dgvStaffMaster.Columns[11].DefaultCellStyle.Format = "dddd, MMMM d, yyyy";
                dgvStaffMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
                dgvStaffMaster.Refresh();
            }
            else
            {
                dgvStaffMaster.Rows.Clear();
                dgvStaffMaster.Refresh();
            }
        }

        private void frmStaffMaster_Load(object sender, EventArgs e)
        {
            dgvStaffMaster.AllowUserToAddRows = false;
            dgvStaffMaster.MultiSelect = false;
            drStaffMaster = GetStaff(true, "", "All");
            if (drStaffMaster != null)
            {
                StaffComboPopulateFlag = true;
                cmbStaffName.DataSource = dsStaffMaster;
                PopulateStaffCombo();
                StaffComboPopulateFlag = false;
                AssignValuesToAllControls();
                cmbStaffName.SelectedIndex = 0;
                cmdSaveNewRecord.Enabled = true;
                cmdDeleteRecord.Enabled = true;
                cmdAddNewRecord_Click(sender, e);    
            }
            else
            {
                dtpDOJ.Visible = false;
                dtpDOL.Visible = false;
                cmdSaveNewRecord.Enabled = false;
            }
            txtStaffId.Enabled = false;
            cmbStaffName.Focus();
            cmdDeleteRecord.BackColor = DeletionColor;
        }
        private void AssignValuesToAllControls()
        {
            StaffIdGenerated = Convert.ToInt64(drStaffMaster["StaffIdGenerated"].ToString());
            string StaffId = drStaffMaster["StaffId"].ToString();
            string StaffName = drStaffMaster["StaffName"].ToString();
            string StaffAddress = drStaffMaster["Address"].ToString();
            string StaffFatherOrSpouseName = drStaffMaster["FatherOrSpouseName"].ToString();
            string StaffState = drStaffMaster["Address"].ToString();
            string StaffMobileNo = drStaffMaster["MobileNo"].ToString();
            string StaffPhoneNo = drStaffMaster["PhoneNo"].ToString();
            string StaffNo = drStaffMaster["StaffNo"].ToString();
            string StaffStatus = drStaffMaster["Status"].ToString();
            string StaffEMailId = drStaffMaster["EMailId"].ToString();
            string StaffDOJ = drStaffMaster["DateOfJoin"].ToString();
            string StaffDOL = drStaffMaster["DateOfLeaving"].ToString();
            string StaffLoginId = drStaffMaster["LoginId"].ToString();
            string StaffLoginPassword = drStaffMaster["LoginPassword"].ToString();
            string Status = drStaffMaster["Status"].ToString();
            if (Status == "ACTIVE")
            {
                cmbStatus.SelectedIndex = 0;
            }
            else if (Status == "INACTIVE")
            {
                cmbStatus.SelectedIndex = 1;
            }
            txtStaffId.Text = StaffId.ToString();
            txtStaffName.Text = StaffName.ToString();
            rtbStaffAddress.Text = StaffAddress.ToString();
            txtStaffFatherOrSpouseName.Text = StaffFatherOrSpouseName.ToString();
            txtStaffMobileNo.Text = StaffMobileNo.ToString();
            txtStaffPhoneNo.Text = StaffPhoneNo.ToString();
            txtStaffNo.Text = StaffNo.ToString();
            txtStaffEmailId.Text = StaffEMailId.ToString();
            if (StaffDOJ == "")
            {
                dtpDOJ.Visible = false;
            }
            else
            {
                dtpDOJ.Visible = true;
                chkDOJ.Checked = true;
                dtpDOJ.Text = StaffDOJ.ToString();
            }
            if (StaffDOL == "")
            {
                dtpDOL.Visible = false;
            }
            else
            {
                dtpDOL.Visible = true;
                chkDOL.Checked = true;
                dtpDOL.Text = StaffDOL.ToString();
            }
            txtLoginId.Text = StaffLoginId.ToString();
            txtLoginPassword.Text = "";
            OldStaffLoginId = StaffLoginId.ToString();
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {

            cmbStaffName.Enabled = true;
            cmbStaffName.Visible = true;
            cmbStaffName.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {

            cmbStaffName.Enabled = true;
            cmbStaffName.Visible = true;
            if (cmbStaffName.Items.Count > 1)
            {
                cmbStaffName.SelectedIndex = cmbStaffName.SelectedIndex + 1;
                if (cmbStaffName.SelectedIndex == cmbStaffName.Items.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                }
            }
        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {
            cmbStaffName.Enabled = true;
            cmbStaffName.Visible = true;
            if (cmbStaffName.Items.Count > 1)
            {
                cmbStaffName.SelectedIndex = cmbStaffName.SelectedIndex - 1;
                if (cmbStaffName.SelectedIndex == 0)
                {
                    cmdPrevRecord.Enabled = false;
                }
            }
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbStaffName.Enabled = true;
            cmbStaffName.Visible = true;
            cmbStaffName.SelectedIndex = cmbStaffName.Items.Count - 1;
            cmdNextRecord.Enabled = false;
        }

        private void cmdPrevRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdPrevRecord.Enabled == false)
            {
                cmdPrevRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdPrevRecord.BackColor = DefaultColor;
            }
        }

        private void cmdNextRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdNextRecord.Enabled == false)
            {
                cmdNextRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdNextRecord.BackColor = DefaultColor;
            }
        }

        private void cmdFirstRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdFirstRecord.Enabled == false)
            {
                cmdFirstRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdFirstRecord.BackColor = DefaultColor;
            }
        }

        private void cmdLastRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdLastRecord.Enabled == false)
            {
                cmdLastRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdLastRecord.BackColor = DefaultColor;
            }
        }

        private void cmbStaffName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (StaffComboPopulateFlag == false && SaveReleaseFlag == false)
            {
                drStaffMaster = GetStaff(false, cmbStaffName.SelectedValue.ToString(), "None");
                if (drStaffMaster != null)
                {
                    AssignValuesToAllControls();
                }
                if (cmbStaffName.Visible == true)
                {
                    GlobalComboIndex = cmbStaffName.SelectedIndex;
                    if (GlobalComboIndex == cmbStaffName.Items.Count - 1)
                    {
                        cmdNextRecord.Enabled = false;
                        cmdPrevRecord.Enabled = true;
                    }
                    else if (GlobalComboIndex == 0)
                    {
                        cmdPrevRecord.Enabled = false;
                        cmdNextRecord.Enabled = true;
                    }
                    else
                    {
                        cmdPrevRecord.Enabled = true;
                        cmdNextRecord.Enabled = true;
                    }
                }
                cmbStaffName.Visible = true;
                cmbStaffName.Refresh();
            }
        }

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmdDeleteRecord.Enabled = true;
            cmbStaffName.Enabled = true;
            cmbStaffName.Visible = true;
            cmdCancelNewRecord.Enabled = false;
            cmdAddNewRecord.Enabled = true;
            if (cmbStaffName.Items.Count > 0)
            {
                cmbStaffName_SelectedIndexChanged(sender, e);
            }
            else
            {
                cmdDeleteRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = false;
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
            cmdPrevRecord.Enabled = OldPrevButtonState;
            cmdNextRecord.Enabled = OldNextButtonState;
            dgvStaffMaster.Enabled = true;
        }

        private bool ValidateStaffDetails()
        {
            if (ValidateExpression() == false)
            {
                return false;
            }
            if (dtpDOL.Value < dtpDOJ.Value)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Date of Leaving Cannot be Lesser than Date of Join.", "Staff Mobile No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        private bool ValidateExpression()
        {
            string MobileNo;
            String EmailId;

            if (txtStaffName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Staff Name cannot be Empty.", "Staff Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtStaffName.Focus();
                    return false;
                }
            }

            if (cmdAddNewRecord.Enabled == false)
            {
                dsLoginIdCheck = new DataSet();
                string sql = "Select * from StaffMaster where LoginId = '" + txtLoginId.Text.ToString() + "'";
                conn = objConn.OpenConnection();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dsLoginIdCheck, "BookMaster");
                    }
                }
                if (dsLoginIdCheck.Tables[0].Rows.Count > 0)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "This Login Id is already available in the Staff Master.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtLoginId.Focus();
                        conn.Close();
                        return false;
                    }
                }
            }
            else
            {
                dsLoginIdCheck = new DataSet();
                string sql = "Select * from StaffMaster where LoginId = '" + txtLoginId.Text.ToString() + "' and LoginId Not in ('" + OldStaffLoginId.ToString() +"')";
                conn = objConn.OpenConnection();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dsLoginIdCheck, "BookMaster");
                    }
                }
                if (dsLoginIdCheck.Tables[0].Rows.Count > 0)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "This Login Id is already available in the Staff Master.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtLoginId.Focus();
                        conn.Close();
                        return false;
                    }
                }
            }

            if (txtStaffMobileNo.Text.Trim() != "")
            {
                MobileNo = txtStaffMobileNo.Text.Trim();
                Regex regex = new Regex(@"[a-zA-Z]");
                bool isMatch = regex.IsMatch(MobileNo);
                if (isMatch == true)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "The Mobile No entered is not valid.", "Staff Mobile No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtStaffMobileNo.Focus();
                        return false;
                    }
                }
            }

            if (txtStaffEmailId.Text.Trim() != "")
            {
                EmailId = txtStaffEmailId.Text.Trim();
                Regex regexNew = new Regex("@");
                MatchCollection coll = regexNew.Matches(EmailId);
                int CountAt = 0;
                foreach (Match match in coll)
                {
                    CountAt++;
                    if (CountAt > 1)
                    {
                        using (new BoldMessageBox(this))
                        {
                            MessageBox.Show(this, "The Email Id entered is not valid.", "Staff Email Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtStaffEmailId.Focus();
                            return false;
                        }
                    }
                }
                if (CountAt == 0)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "The Email Id entered is not valid.", "Staff Email Id Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtStaffEmailId.Focus();
                        return false;
                    }
                }
            }
            return true;
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            using (new BoldMessageBox(this))
            {
                if (MessageBox.Show(this, "Do You Really Want to Save the Record ?", "Save Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.No)
                {
                    return;
                }
            }
            GatherStaffDetails();
            if (ValidateStaffDetails() == false)
            {
                return;
            }
            if (cmdAddNewRecord.Enabled == true)
            {
                SaveStaffDetails(false);
                RepopulateSavedValues(false);
            }
            else
            {
                SaveStaffDetails(true);
                RepopulateSavedValues(true);
             }
            SaveReleaseFlag = true;
            cmbStaffName.Visible = true;
            cmbStaffName.Enabled = true;
            cmdAddNewRecord.Enabled = true;
            cmdCancelNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            cmdDeleteRecord.Enabled = true;
            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
            dgvStaffMaster.Enabled = true;
            SaveReleaseFlag = false;
        }

        private void RepopulateSavedValues(bool AddMode)
        {
            drStaffMaster = GetStaff(true, "", "All");
            if (drStaffMaster != null)
            {
                StaffComboPopulateFlag = true;
                cmbStaffName.DataSource = null;
                cmbStaffName.DataSource = dsStaffMaster;
                PopulateStaffCombo();
                StaffComboPopulateFlag = false;
                AssignValuesToAllControls();
                cmbStaffName.Enabled = true;
                cmbStaffName.Visible = true;
                cmbStaffName.SelectedValue = StaffId.ToString();
            }
        }

        private void SaveStaffDetails(bool IsNewRecord)
        {
            SqlTransaction transaction;
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";

            if (string.IsNullOrWhiteSpace(StaffLoginPassword))
            {
                StaffLoginPassword = IsNewRecord
                    ? ""
                    : drStaffMaster["LoginPassword"].ToString();
            }
            else
            {
                StaffLoginPassword = PasswordSecurity.HashPassword(StaffLoginPassword);
            }

            if (IsNewRecord == true)
            {
                long StaffIdGenerated = FetchMaxStaffIdGenerated();
                string StaffIdAdd = "STAFF" + StaffIdGenerated.ToString();
                if (StaffDOJ != null && StaffDOL != null)
                {
                    InsertSQL = "Insert into StaffMaster (StaffId,StaffIdGenerated,StaffName,Address,FatherOrSpouseName,MobileNo,PhoneNo,StaffNo,";
                    InsertSQL = InsertSQL + "Status,EmailId,DateOfJoin,DateOfLeaving,LoginId,LoginPassword) values ('" + StaffIdAdd + "',"+ StaffIdGenerated + ",";
                    ValueSQL =  "'" + StaffName + "','" + StaffAddress + "','" + StaffFatherOrSpouseName + "','" + StaffMobileNo + "','" + StaffPhoneNo + "','" + StaffNo + "','" + StaffStatus + "','" + StaffEmailId + "','" + StaffDOJ + "','" + StaffDOL + "','" + StaffLoginId + "','" + StaffLoginPassword + "')";
                }

                if (StaffDOJ == null && StaffDOL != null)
                {
                    InsertSQL = "Insert into StaffMaster (StaffId,StaffIdGenerated,StaffName,Address,FatherOrSpouseName,MobileNo,PhoneNo,StaffNo,";
                    InsertSQL = InsertSQL + "Status,EmailId,DateOfLeaving,LoginId,LoginPassword) values ('" + StaffIdAdd + "'," + StaffIdGenerated + ",";
                    ValueSQL =  "'" + StaffName + "','" + StaffAddress + "','" + StaffFatherOrSpouseName + "','" + StaffMobileNo + "','" + StaffPhoneNo + "','" + StaffNo + "','" + StaffStatus + "','" + StaffEmailId + "','" + StaffDOL + "','" + StaffLoginId + "','" + StaffLoginPassword + "')";
                }

                if (StaffDOJ != null && StaffDOL == null)
                {
                    InsertSQL = "Insert into StaffMaster (StaffId,StaffIdGenerated,StaffName,Address,FatherOrSpouseName,MobileNo,PhoneNo,StaffNo,";
                    InsertSQL = InsertSQL + "Status,EmailId,DateOfJoin,LoginId,LoginPassword) values ('" + StaffIdAdd + "'," + StaffIdGenerated + ",";
                    ValueSQL =  "'" + StaffName + "','" + StaffAddress + "','" + StaffFatherOrSpouseName + "','" + StaffMobileNo + "','" + StaffPhoneNo + "','" + StaffNo + "','" + StaffStatus + "','" + StaffEmailId + "','" + StaffDOJ + "','" + StaffLoginId + "','" + StaffLoginPassword + "')";
                }
                if (StaffDOJ == null && StaffDOL == null)
                {
                    InsertSQL = "Insert into StaffMaster (StaffId,StaffIdGenerated,StaffName,Address,FatherOrSpouseName,MobileNo,PhoneNo,StaffNo,";
                    InsertSQL = InsertSQL + "Status,EmailId,LoginId,LoginPassword) values ('" + StaffIdAdd + "'," + StaffIdGenerated + ",";
                    ValueSQL =  "'" + StaffName + "','" + StaffAddress + "','" + StaffFatherOrSpouseName + "','" + StaffMobileNo + "','" + StaffPhoneNo + "','" + StaffNo + "','" + StaffStatus + "','" + StaffEmailId + "','" + StaffLoginId + "','" + StaffLoginPassword + "')";
                }

                InsertSQL = InsertSQL + ValueSQL;
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
                StaffId = StaffIdAdd;
            }
            else if (IsNewRecord == false)
            {
                if (StaffDOJ != null && StaffDOL != null)
                {
                    UpdateSQL = "Update StaffMaster set StaffName = '" + StaffName + "',Address = '" + StaffAddress + "', FatherOrSpouseName = '" + StaffFatherOrSpouseName + "', MobileNo = '" + StaffMobileNo + "', PhoneNo = '" + StaffPhoneNo + "', StaffNo = '" + StaffNo + "', Status = '" + StaffStatus + "',EmailId = '" + StaffEmailId + "',DateOfJoin = '" + StaffDOJ + "', DateOfLeaving = '" + StaffDOL + "', LoginId = '" + StaffLoginId + "', LoginPassword = '" + StaffLoginPassword + "' Where StaffId = '" + cmbStaffName.SelectedValue.ToString().Trim() + "'";
                }
                if (StaffDOJ == null && StaffDOL != null)
                {
                    UpdateSQL = "Update StaffMaster set StaffName = '" + StaffName + "',Address = '" + StaffAddress + "', FatherOrSpouseName = '" + StaffFatherOrSpouseName + "', MobileNo = '" + StaffMobileNo + "', PhoneNo = '" + StaffPhoneNo + "', StaffNo = '" + StaffNo + "', Status = '" + StaffStatus + "',EmailId = '" + StaffEmailId + "',DateOfJoin = NULL, DateOfLeaving = '" + StaffDOL + "', LoginId = '" + StaffLoginId + "', LoginPassword = '" + StaffLoginPassword + "' Where StaffId = '" + cmbStaffName.SelectedValue.ToString().Trim() + "'";
                }
                if (StaffDOJ != null && StaffDOL == null)
                {
                    UpdateSQL = "Update StaffMaster set StaffName = '" + StaffName + "',Address = '" + StaffAddress + "', FatherOrSpouseName = '" + StaffFatherOrSpouseName + "', MobileNo = '" + StaffMobileNo + "', PhoneNo = '" + StaffPhoneNo + "', StaffNo = '" + StaffNo + "', Status = '" + StaffStatus + "',EmailId = '" + StaffEmailId + "',DateOfJoin = '" + StaffDOJ + "', DateOfLeaving = NULL, LoginId = '" + StaffLoginId + "', LoginPassword = '" + StaffLoginPassword + "' Where StaffId = '" + cmbStaffName.SelectedValue.ToString().Trim() + "'";
                }
                if (StaffDOJ == null && StaffDOL == null)
                {
                    UpdateSQL = "Update StaffMaster set StaffName = '" + StaffName + "',Address = '" + StaffAddress + "', FatherOrSpouseName = '" + StaffFatherOrSpouseName + "', MobileNo = '" + StaffMobileNo + "', PhoneNo = '" + StaffPhoneNo + "', StaffNo = '" + StaffNo + "', Status = '" + StaffStatus + "',EmailId = '" + StaffEmailId + "',DateOfJoin = NULL, DateOfLeaving = NULL, LoginId = '" + StaffLoginId + "', LoginPassword = '" + StaffLoginPassword + "' Where StaffId = '" + cmbStaffName.SelectedValue.ToString().Trim() + "'";
                }
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
                StaffId = cmbStaffName.SelectedValue.ToString().Trim();
            }
        }
        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {
            using (new BoldMessageBox(this))
            {
                if (MessageBox.Show("Do you wish to Physically Delete the Record?", "Confirmed Deletion", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    PhysicalDeleteRecord();
                }
            }
        }

        private void PhysicalDeleteRecord()
        {
            SqlTransaction transaction;
            
            string DeleteSQL = "Delete from StaffMaster where StaffId = '" + cmbStaffName.SelectedValue.ToString() + "'";
            SqlConnection connNew = objConn.OpenConnection();
            transaction = connNew.BeginTransaction();
            using (connNew)
            {
                using (SqlCommand cmd = new SqlCommand(DeleteSQL, connNew, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    connNew.Close();
                }
            }

            using (new BoldMessageBox(this))
            {
                MessageBox.Show(this, "This Staff Information is Permanently Deleted.", "Deletion Confirmartion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            drStaffMaster = GetStaff(true, "", "All");
            if (drStaffMaster != null)
            {
                StaffComboPopulateFlag = true;
                cmbStaffName.DataSource = dsStaffMaster;
                PopulateStaffCombo();
                StaffComboPopulateFlag = false;
                AssignValuesToAllControls();
                cmbStaffName.SelectedIndex = 0;
            }
            else
            {
                StaffComboPopulateFlag = true;
                cmbStaffName.DataSource = null;
                PopulateStaffCombo();
                //dgvStaffMaster.DataSource = null;
                txtStaffId.Text = "";
                txtStaffName.Text = "";
                //cmdDeleteRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = false;
            }

            txtStaffId.Enabled = false;
            cmbStaffName.Focus();
        }

        private void GatherStaffDetails()
        {
            StaffName = txtStaffName.Text;
            if (rtbStaffAddress.Text.Trim() == "")
            {
                StaffAddress = null;
            }
            else
            {
                StaffAddress = rtbStaffAddress.Text;
            }


            if (txtStaffFatherOrSpouseName.Text.Trim() == "")
            {
                StaffFatherOrSpouseName = null;
            }
            else
            {
                StaffFatherOrSpouseName = txtStaffFatherOrSpouseName.Text;
            }

            if (txtStaffMobileNo.Text.Trim() == "")
            {
                StaffMobileNo = null;
            }
            else
            {
                StaffMobileNo = txtStaffMobileNo.Text;
            }

            if (txtStaffPhoneNo.Text.Trim() == "")
            {
                StaffPhoneNo = null;
            }
            else
            {
                StaffPhoneNo = txtStaffPhoneNo.Text;
            }

            if (txtStaffNo.Text.Trim() == "")
            {
                StaffNo = null;
            }
            else
            {
                StaffNo = txtStaffNo.Text;
            }

            if (txtStaffEmailId.Text.Trim() == "")
            {
                StaffEmailId = null;
            }
            else
            {
                StaffEmailId = txtStaffEmailId.Text;
            }

            StaffStatus = cmbStatus.Text.ToString();

            if (chkDOJ.Checked == true)
            {
                StaffDOJ = dtpDOJ.Value.ToShortDateString();
            }
            else
            {
                StaffDOJ = null;
            }

            if (chkDOL.Checked == true)
            {
                StaffDOL = dtpDOL.Value.ToShortDateString();
            }
            else
            {
                StaffDOL = null;
            }

            if (txtLoginId.Text.Trim() == "")
            {
                StaffLoginId = null;
            }
            else
            {
                StaffLoginId = txtLoginId.Text;
            }
            if (txtLoginPassword.Text.Trim() == "")
            {
                StaffLoginPassword = null;
            }
            else
            {
                StaffLoginPassword = txtLoginPassword.Text;                
            }
        }

        private void frmStaffMaster_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cmdAddNewRecord.Enabled == false)
            {
                using (new BoldMessageBox(this))
                {
                    string MessageText = "Do you wish to Cancel the Staff Details to be Saved? ";
                    if (MessageBox.Show(MessageText, "Discard Changes", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                    {
                        e.Cancel = false;
                    }
                    else
                    {
                        e.Cancel = true;
                    }
                }
            }
        }

        private void chkDOJ_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDOJ.Checked == true)
            {
                dtpDOJ.Visible = true;
            }
            else
            {
                dtpDOJ.Visible = false;
            }
        }

        private void chkDOL_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDOL.Checked == true)
            {
                dtpDOL.Visible = true;
            }
            else
            {
                dtpDOL.Visible = false;
            }
        }

        private void cmdCancelNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdCancelNewRecord.Enabled == false)
            {
                cmdCancelNewRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdCancelNewRecord.BackColor = DefaultColor;
            }
        }

        private void cmdAddNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdAddNewRecord.Enabled == false)
            {
                cmdAddNewRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdAddNewRecord.BackColor = DefaultColor;
            }
        }

        private void cmdSaveNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdSaveNewRecord.Enabled == false)
            {
                cmdSaveNewRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdSaveNewRecord.BackColor = DefaultColor;
            }
        }

        private void cmdDeleteRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdDeleteRecord.Enabled == false)
            {
                cmdDeleteRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdDeleteRecord.BackColor = DefaultColor;
            }
        }

        private void dgvStaffMaster_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStaffMaster.CurrentRow != null)
            {
                if (dgvStaffMaster.CurrentRow.Index >= dgvStaffMaster.Rows.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                    cmdPrevRecord.Enabled = true;

                }
                else if (dgvStaffMaster.CurrentRow.Index == 0)
                {
                    cmdNextRecord.Enabled = true;
                    cmdPrevRecord.Enabled = false;
                }
                else
                {
                    cmdNextRecord.Enabled = true;
                    cmdPrevRecord.Enabled = true;
                }
            }
        }

        private void dgvStaffMaster_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void cmbStaffName_KeyPress(object sender, KeyPressEventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            cb.DroppedDown = true;
            string strFindStr = "";
            if (e.KeyChar == (char)8)
            {
                if (cb.SelectionStart <= 1)
                {
                    cb.Text = "";
                    return;
                }

                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text.Substring(0, cb.Text.Length - 1);
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart - 1);
            }
            else
            {
                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text + e.KeyChar;
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart) + e.KeyChar;
            }
            int intIdx = -1;
            // Search the string in the ComboBox list.
            intIdx = cb.FindString(strFindStr);
            if (intIdx != -1)
            {
                cb.SelectedText = "";
                cb.SelectedIndex = intIdx;
                cb.SelectionStart = strFindStr.Length;
                cb.SelectionLength = cb.Text.Length;
                e.Handled = true;
            }
            else
                e.Handled = true;
        }

        private void dgvStaffMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //dgvStaffMaster method overrides the DataGridView's RowPostPaint event 
            //in order to automatically draw numbers on the row header cells
            //and to automatically adjust the width of the column containing
            //the row header cells so that it can accommodate the new row
            //numbers,

            //store a string representation of the row number in 'strRowNumber'
            string strRowNumber = (e.RowIndex + 1).ToString();

            //prepend leading zeros to the string if necessary to improve
            //appearance. For example, if there are ten rows in the grid,
            //row seven will be numbered as "07" instead of "7". Similarly, if 
            //there are 100 rows in the grid, row seven will be numbered as "007".
            while (strRowNumber.Length < dgvStaffMaster.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            //determine the display size of the row number string using
            //the DataGridView's current font.
            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvStaffMaster.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvStaffMaster.RowHeadersWidth < (int)(size.Width + 20)) dgvStaffMaster.RowHeadersWidth = (int)(size.Width + 20);

            //dgvStaffMaster brush will be used to draw the row number string on the
            //row header cell using the system's current ControlText color
            Brush b = SystemBrushes.ControlText;

            //draw the row number string on the current row header cell using
            //the brush defined above and the DataGridView's default font
            System.Drawing.Font fb = new System.Drawing.Font(dgvStaffMaster.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));

            //call the base object's OnRowPostPaint method
            //dgvStaffMaster.RowPostPaint(e);
        }

        private void cmbStaffName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                StaffComboPopulateFlag = false;
                cmbStaffName_SelectedIndexChanged(sender, e);
            }
        }

        private void txtStaffName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                rtbStaffAddress.Focus();
            }
        }

        private void txtStaffId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                rtbStaffAddress.Focus();
            }
        }

        private void rtbStaffAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtStaffFatherOrSpouseName.Focus();
            }
        }

        private void txtStaffFatherOrSpouseName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtStaffMobileNo.Focus();
            }
        }

        private void txtStaffMobileNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtStaffPhoneNo.Focus();
            }
        }

        private void txtStaffPhoneNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtStaffNo.Focus();
            }
        }

        private void txtStaffNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtStaffEmailId.Focus();
            }
        }

        private void txtStaffEmailId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                cmbStatus.Focus();
            }
        }

        private void cmbStatus_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                chkDOJ.Focus();
            }
        }

        private void chkDOJ_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                dtpDOJ.Focus();
            }
        }

        private void dtpDOJ_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                chkDOL.Focus();
            }
        }

        private void chkDOL_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                dtpDOL.Focus();
            }
        }

        private void dtpDOL_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtLoginId.Focus();
            }
        }

        private void txtLoginId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtLoginPassword.Focus();
            }
        }

        private void txtLoginPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                cmdSaveNewRecord.Focus();
            }
        }
    }
}
