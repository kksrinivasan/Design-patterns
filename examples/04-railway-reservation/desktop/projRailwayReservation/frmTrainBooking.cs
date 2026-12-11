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

        private string GetNextBookingId()
        {
            using (var connection = new ConnectionPooling().ConnectSQL())
            using (var command = new SqlCommand("SELECT NEXT VALUE FOR dbo.RailwayBookingNumber", connection))
            {
                connection.Open();
                long number = Convert.ToInt64(command.ExecuteScalar());
                return "B" + number.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        private void cmdAddFreshBooking_Click(object sender, EventArgs e)
        {
            if (cmbTrainName.SelectedValue == null)
            {
                return;
            }

            try
            {
                string bookingId = GetNextBookingId();
                frmBookingInfo.TrainId = Convert.ToInt32(cmbTrainName.SelectedValue);
                frmBookingInfo.TrainInfo = cmbTrainName.Text;
                frmBookingInfo.BookingId = bookingId;
                using (var form = new frmBookingInfo())
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Booking could not be opened", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshBookings();
        }

        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdDeleteBookingInfo_Click(object sender, EventArgs e)
        {
            if (dgvTrainMaster.CurrentRow == null || dgvTrainMaster.CurrentRow.IsNewRow)
            {
                return;
            }

            int trainId = Convert.ToInt32(dgvTrainMaster.CurrentRow.Cells["TrainId"].Value);
            string bookingId = Convert.ToString(dgvTrainMaster.CurrentRow.Cells["BookingId"].Value);
            try
            {
                bool deleted = ConnectionPooling.DeleteBooking(trainId, bookingId);
                MessageBox.Show(this, deleted ? "Booking and its seats deleted." : "This booking no longer exists.", "Railway booking");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Booking could not be deleted", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RefreshBookings();
        }

        private void RefreshBookings()
        {
            try
            {
                cmbTrainName_SelectedIndexChanged(this, EventArgs.Empty);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Booking list could not be refreshed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
