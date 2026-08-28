using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    public partial class frmAddDetails : Form
    {
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();
        public DataSet dsCustomerEnquiryMaster;

        public bool IsNewDetail;
        public string CustomerId;
        public string EnquiryId;
        public long EnquiryIdGenerated;

        public string DateOfConsultaion;
        public string HourOfConsultation;
        public string MinOfConsultation;
        public string AMOrPM;
        public string TimeOfConsultation;
        public string EnquiryClassification;
        public string RemediesPrescribed;
        public string OtherComments;
                
        public frmAddDetails()
        {
            InitializeComponent();
        }

        private void GetCustomerEnquiry()
        {
            string CustomerEnquiryClassification = "";
            conn = objConn.OpenConnection();
            dsCustomerEnquiryMaster = new DataSet();
            string sql = "select CustomerEnquiryClassification from CustomerEnquiryComboMaster";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerEnquiryClassification", CustomerEnquiryClassification);
                SqlCommand cmdAll = new SqlCommand(sql, conn);
                SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                adapterAll.Fill(dsCustomerEnquiryMaster, "CustomerEnquiryClassification");
            }
        }
        
        private void frmAddDetails_Load(object sender, EventArgs e)
        {
            cmbAMPM.Items.Add("AM");
            cmbAMPM.Items.Add("PM");
            cmbAMPM.SelectedIndex = 0;
            GetCustomerEnquiry();
            for (int i = 0; i < dsCustomerEnquiryMaster.Tables[0].Rows.Count; i++)
            {
                cmbEnquiryClassification.Items.Add(dsCustomerEnquiryMaster.Tables[0].Rows[i][0].ToString());
            }
           
            //cmbEnquiryClassification.Items.Add("Profession");
            //cmbEnquiryClassification.Items.Add("Marriage");
            //cmbEnquiryClassification.Items.Add("Job");
            //cmbEnquiryClassification.Items.Add("Education");
            //cmbEnquiryClassification.Items.Add("Personal Query");
            //cmbEnquiryClassification.Items.Add("Others");
            cmbEnquiryClassification.SelectedIndex = 0;
            txtCustomerId.Text = CustomerId.ToString();
            txtEnquiryId.Text = EnquiryId.ToString();
            if (IsNewDetail == false)
            {
                dtpDateOfConsultation.Value = Convert.ToDateTime(DateOfConsultaion);
                txtHourOfConsultation.Text = HourOfConsultation;
                txtMinOfConsultation.Text = MinOfConsultation;
                cmbAMPM.Text = AMOrPM;
                cmbEnquiryClassification.Text = EnquiryClassification;
                rtbRemedies.Text = RemediesPrescribed;
                rtbOtherComments.Text = OtherComments;                
            }
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction;
            DateTime TimeOfConsultation = DateTime.Now;

            if (cmbEnquiryClassification.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Enquiry Classification cannot be Empty.", "Enquiry Classification Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbEnquiryClassification.Focus();
                    return;
                }
            }

            if (txtHourOfConsultation.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Hour of Consultation cannot be Empty.", "Hour of Consultation Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHourOfConsultation.Focus();
                    return;
                }
            }

            if (txtMinOfConsultation.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Minute Of Consultation cannot be Empty.", "Minute Of Consultation Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMinOfConsultation.Focus();
                    return;
                }
            }

            if (Convert.ToInt16(txtHourOfConsultation.Text.Trim()) > 12)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Hour of Consultation cannot be greater than Twelve.", "Hour of Consultation Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHourOfConsultation.Focus();
                    return;
                }
            }

            if (Convert.ToInt16(txtMinOfConsultation.Text.Trim()) > 59)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Minute Of Consultation cannot be greater than Fifty Nine.", "Minute Of Consultation Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMinOfConsultation.Focus();
                    return;
                }
            }

            if (cmbAMPM.Text == "AM")
            {
                TimeOfConsultation = Convert.ToDateTime(txtHourOfConsultation.Text.ToString() + ":" + txtMinOfConsultation.Text.ToString() + " AM");
            }
            else if (cmbAMPM.Text == "PM")
            {
                TimeOfConsultation = Convert.ToDateTime(txtHourOfConsultation.Text.ToString() + ":" + txtMinOfConsultation.Text.ToString() + " PM");
            }

            string time = TimeOfConsultation.ToString("HH:mm");

            if (IsNewDetail == true)
            {
                string InsertSQL = "INSERT INTO[dbo].[CustomerEnquiryMaster]([CustomerId],[EnquiryId],[DateOfConsultaion],[HourOfConsultation],[MinOfConsultation],[AMOrPM],[TimeOfConsultation],[EnquiryClassification],[RemediesPrescribed],[OtherComments],[EnquiryIdGenerated])  VALUES ";
                string ValueSQL = "( '" + CustomerId + "','" + EnquiryId + "','" + dtpDateOfConsultation.Value.Date.ToShortDateString() + "','" + txtHourOfConsultation.Text.ToString() + "','" + txtMinOfConsultation.Text.ToString() + "','" + cmbAMPM.Text.ToString() + "','" + time.ToString() + "','" + cmbEnquiryClassification.Text + "','" + rtbRemedies.Text.ToString() + "','" + rtbOtherComments.Text.ToString() + "'," + EnquiryIdGenerated + ")";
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
                IsNewDetail = false;
            }
            else if (IsNewDetail == false)
            {
                string UpdateSQL = "UPDATE[dbo].[CustomerEnquiryMaster] SET [DateOfConsultaion] = '" + dtpDateOfConsultation.Value.Date.ToShortDateString() + "',";
                UpdateSQL = UpdateSQL + "[HourOfConsultation] = '" + txtHourOfConsultation.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "[MinOfConsultation] = '" + txtMinOfConsultation.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "[AMOrPM] = '" + cmbAMPM.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "[TimeOfConsultation] = '" + time + "',";
                UpdateSQL = UpdateSQL + "[EnquiryClassification] = '" + cmbEnquiryClassification.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "[RemediesPrescribed] = '" + rtbRemedies.Text.ToString() + "',";
                UpdateSQL = UpdateSQL + "[OtherComments] = '" + rtbOtherComments.Text.ToString() + "'";
                UpdateSQL = UpdateSQL + " WHERE CustomerId = '" + CustomerId.ToString() + "' and EnquiryId = '" + EnquiryId.ToString() + "'";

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
            }

            using (new BoldMessageBox(this))
            {
                MessageBox.Show(this, "The Enquiry Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtpDateOfConsultation.Focus();
            }
        }

        private void cmbEnquiryClassification_KeyPress(object sender, KeyPressEventArgs e)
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
                //CustomerComboPopulateFlag = true;
                cb.SelectedIndex = intIdx;
                //CustomerComboPopulateFlag = false;
                cb.SelectionStart = strFindStr.Length;
                cb.SelectionLength = cb.Text.Length;
                e.Handled = true;
            }
            else
                e.Handled = true;
        }

        private void txtMinOfConsultation_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)) e.Handled = true;         //Just Digits
            if (e.KeyChar == (char)8) e.Handled = false;            //Allow Backspace
            if (e.KeyChar == (char)13) e.Handled = false;  //Allow Enter     
        }

        private void txtHourOfConsultation_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)) e.Handled = true;         //Just Digits
            if (e.KeyChar == (char)8) e.Handled = false;            //Allow Backspace
            if (e.KeyChar == (char)13) e.Handled = false;  //Allow Enter     
        }

        private void cmdAddDeleteEnquiry_Click(object sender, EventArgs e)
        {
            frmAddDeleteEnquiry frm = new frmAddDeleteEnquiry();
            frm.ShowDialog();
            GetCustomerEnquiry();
            cmbEnquiryClassification.Items.Clear();
            for (int i = 0; i < dsCustomerEnquiryMaster.Tables[0].Rows.Count; i++)
            {
                cmbEnquiryClassification.Items.Add(dsCustomerEnquiryMaster.Tables[0].Rows[i][0].ToString());
            }
            cmbEnquiryClassification.SelectedIndex = 0;
        }
    }
}
