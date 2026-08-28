using projRailwayReservation.Models;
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

namespace projRailwayReservation
{
    public partial class frmTrainBooking : Form
    {
        DataSet dsTrainMaster = new DataSet();

        DataSet dsTrainStationInfo = new DataSet();

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();

        DataSet dsBookingIdgenerated = new DataSet();

        Boolean ComboTrainPopulateFLag;
        public frmTrainBooking()
        {
            InitializeComponent();
        }
        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTrainBooking_Load(object sender, EventArgs e)
        {
            ComboTrainPopulateFLag = true;
            PopulateTrainCombo();
            ComboTrainPopulateFLag = false;

            cmbTrainName_SelectedIndexChanged(sender, e);
        }

        private void PopulateTrainCombo()
        {

            string sql = "SELECT TrainId,TrainName FROM TrainMaster";

            dsTrainMaster = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsTrainMaster, "TrainDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbTrainName.DataSource = dsTrainMaster.Tables["TrainDetails"];
            cmbTrainName.DisplayMember = "TrainName";
            cmbTrainName.ValueMember = "TrainId";

            cmbTrainName.SelectedIndex = 0;

            
        }

        private string FetchMaxBookingIdGenerated()
        {
            dsBookingIdgenerated = new DataSet();

            string sql = "Select BookingId from SeatMaster order by BookingId desc";

            connSQL.Dispose();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            using (connSQL)
            {
                using (SqlCommand cmd = new SqlCommand(sql))
                {
                    cmd.Connection = connSQL;
                    //connSQL.Open();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        //Create a new DataTable.
                        DataTable dtStudentIdGenerated = new DataTable("MaxId");

                        //Load DataReader into the DataTable.
                        dtStudentIdGenerated.Load(sdr);

                        if (dtStudentIdGenerated.Rows.Count > 0)
                        {
                            if (dtStudentIdGenerated.Rows[0][0].ToString() != "")
                            {
                                int strCoerce = Convert.ToInt32(dtStudentIdGenerated.Rows[0][0].ToString().Substring(1)) + 1;

                                return "B" + strCoerce;
                            }
                            else
                            {
                                return "B1";
                            }
                        }
                    }
                    connSQL.Close();
                }
            }

            return "B1";

        }

        private void cmdAddFreshBooking_Click(object sender, EventArgs e)
        {
            frmBookingInfo frm = new frmBookingInfo();
            frmBookingInfo.TrainId = Convert.ToInt32(cmbTrainName.SelectedValue);
            frmBookingInfo.TrainInfo = cmbTrainName.Text.ToString();
            frmBookingInfo.BookingId = FetchMaxBookingIdGenerated();
            frm.ShowDialog();
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdDeleteBookingInfo_Click(object sender, EventArgs e)
        {
            try
            {
                string DeleteSQL;

                DeleteSQL = "Delete from TrainBookingInfo where TrainId = " + cmbTrainName.SelectedValue + " and BookingId = '" + dgvTrainMaster.Rows[dgvTrainMaster.CurrentRow.Index].Cells[1].Value.ToString() + "'";

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(DeleteSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                }

                DeleteSQL = "Delete from SeatMaster where BookingId = '" + dgvTrainMaster.Rows[dgvTrainMaster.CurrentRow.Index].Cells[1].Value.ToString() + "' and TrainId = " + cmbTrainName.SelectedValue + "";

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(DeleteSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "The Train Booking Info are Deleted Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmbTrainName.Focus();
                    }
                    cmbTrainName.SelectedIndex = 0;

                    cmbTrainName_SelectedIndexChanged(sender, e);
                }
            }
            catch (Exception ex)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void cmbTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboTrainPopulateFLag == true)
            {
                return;
            }

            string sqlBracket = "SELECT [TrainId],[BookingId],[TrainName],[BoardingStationName],[DestinationStationName],[UserId],[UserName],[BookingStatus],[DateOfJourney],[BookingDate],[TotalBookedAmount] from TrainBookingInfo where TrainId = " + cmbTrainName.SelectedValue;

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapterBracket = new SqlDataAdapter(sqlBracket, connSQL);

            if (dsTrainStationInfo.Tables.Count > 0)
            {
                dsTrainStationInfo.Tables[0].Clear();
            }

            dadapterBracket.Fill(dsTrainStationInfo, "TrainDetails");

            dgvTrainMaster.DataSource = null;
            dgvTrainMaster.Rows.Clear();
            dgvTrainMaster.Refresh();

            if (dsTrainStationInfo.Tables[0].Rows.Count > 0)
            {
                dgvTrainMaster.AutoGenerateColumns = true;
                dgvTrainMaster.DataSource = dsTrainStationInfo;
                dgvTrainMaster.DataMember = dsTrainStationInfo.Tables["TrainDetails"].ToString();
                dgvTrainMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTrainMaster.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
                dgvTrainMaster.Refresh();
            }
            else
            {
                dgvTrainMaster.Rows.Clear();
                dgvTrainMaster.Refresh();
            }
        }

        private void cmbTrainName_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbTrainName.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbTrainName.Items.Count > 1 && cmbTrainName.SelectedIndex < cmbTrainName.Items.Count - 1)
            {
                cmbTrainName.SelectedIndex = cmbTrainName.SelectedIndex + 1;
                if (cmbTrainName.SelectedIndex == cmbTrainName.Items.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                    cmdPrevRecord.Enabled = true;

                }

            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {
            if (cmbTrainName.Items.Count > 1 && cmbTrainName.SelectedIndex > 0)
            {
                cmbTrainName.SelectedIndex = cmbTrainName.SelectedIndex - 1;
                if (cmbTrainName.SelectedIndex == 0)
                {
                    cmdPrevRecord.Enabled = false;
                    cmdNextRecord.Enabled = true;

                }
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbTrainName.SelectedIndex = cmbTrainName.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
        }

        private void dgvTrainMaster_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void dgvTrainMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvTrainMaster.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvTrainMaster.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvTrainMaster.RowHeadersWidth < (int)(size.Width + 20)) dgvTrainMaster.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvTrainMaster.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private void pnlScroll_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
