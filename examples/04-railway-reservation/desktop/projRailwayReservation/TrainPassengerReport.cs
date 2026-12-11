using projRailwayReservation.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace projRailwayReservation
{
    public partial class TrainPassengerReport : Form
    {
        Boolean TrainComboPopulateFlag;

        Boolean PopulateFlag;

        DataSet dsPopulateGrid;

        SqlConnection connSQL = new SqlConnection();

        ConnectionPooling objConn = new ConnectionPooling();
        public TrainPassengerReport()
        {
            InitializeComponent();
        }

        private void PopulateGrid()
        {
            if (TrainComboPopulateFlag == true)
            {
                return;
            }

            if (cmbTrainName.SelectedValue == null)
                return;

            DateTime? journeyDate = chkAllDates.Checked ? (DateTime?)null : dtpDateOfJourney.Value.Date;

            dgvTrainPassengerReport.Columns.Clear();
            dgvTrainPassengerReport.Rows.Clear();

            dgvTrainPassengerReport.Columns.Add("TrainId", "TrainId");
            dgvTrainPassengerReport.Columns.Add("TrainName", "TrainName");
            dgvTrainPassengerReport.Columns.Add("SeatNumber", "SeatNumber");
            dgvTrainPassengerReport.Columns.Add("ClassType", "ClassType");
            dgvTrainPassengerReport.Columns.Add("DateOfJourney", "DateOfJourney");
            dgvTrainPassengerReport.Columns.Add("PassengerName", "PassengerName");
            dgvTrainPassengerReport.Columns.Add("Age", "Age");
            dgvTrainPassengerReport.Columns.Add("Address", "Address");

            DataTable results = RailwayReports.GetSeats(objConn.ConnectSQL(), Convert.ToInt32(cmbTrainName.SelectedValue),
                null, journeyDate);

            for (int m = 0; m < results.Rows.Count; m++)
            {
                string strBookingMaster = results.Rows[m]["SeatMasterIdDet"].ToString();

                var serializer = new XmlSerializer(typeof(TrainMaster));

                using (var reader = new StringReader(strBookingMaster))
                {
                    var booking = (TrainMaster)serializer.Deserialize(reader);

                    //ComboPopulateFlag = true;

                    dgvTrainPassengerReport.Rows.Add();
                    dgvTrainPassengerReport.Rows[m].Cells["TrainId"].Value = booking.TrainID;
                    dgvTrainPassengerReport.Rows[m].Cells["TrainName"].Value = booking.TrainName;
                    dgvTrainPassengerReport.Rows[m].Cells["SeatNumber"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].SeatNumber;
                    dgvTrainPassengerReport.Rows[m].Cells["ClassType"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].ClassType;
                    dgvTrainPassengerReport.Rows[m].Cells["DateOfJourney"].Value = booking.objStation[0].objSchedule[0].objBooking[0].DateOfJourney;
                    dgvTrainPassengerReport.Rows[m].Cells["PassengerName"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].PassengerName;
                    dgvTrainPassengerReport.Rows[m].Cells["Age"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].Age;
                    dgvTrainPassengerReport.Rows[m].Cells["Address"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].Address;
                }

                dgvTrainPassengerReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTrainPassengerReport.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

            }
        }
        private void TrainPassengerReport_Load(object sender, EventArgs e)
        {
            chkAllDates.Checked = true;

            TrainComboPopulateFlag = true;

            PopulateTrainCombo();

            TrainComboPopulateFlag = false;

            cmbTrainName.SelectedIndex = 0;

            cmbTrainName_SelectedIndexChanged(sender, e);
        }

        private void PopulateTrainCombo()
        {
            string sql = "SELECT TrainId,TrainName FROM TrainMaster";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "TrainDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            TrainComboPopulateFlag = true;
            cmbTrainName.DataSource = dsPopulateGrid.Tables["TrainDetails"];
            cmbTrainName.DisplayMember = "TrainName";
            cmbTrainName.ValueMember = "TrainId";

            cmbTrainName.SelectedIndex = 0;
        }
        private void cmbTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void dtpDateOfJourney_ValueChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }
    }
}
