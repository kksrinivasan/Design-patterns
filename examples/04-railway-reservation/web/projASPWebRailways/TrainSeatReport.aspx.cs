using projASPWebRailways.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

namespace projASPWebRailways
{
    public partial class TrainSeatReport : System.Web.UI.Page
    {
        Boolean TrainComboPopulateFlag;

        Boolean PopulateFlag;

        DataSet dsPopulateGrid;

        SqlConnection connSQL = new SqlConnection();

        private void PopulateTrainCombo()
        {
            if (!IsPostBack)
            {
                string sql = "SELECT TrainId,TrainName FROM TrainMaster";

                DataSet dsTrainMaster = new DataSet();

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = ConnectSQL();
                    connSQL.Open();
                }

                SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

                dadapter.Fill(dsTrainMaster, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                ddlTrainName.DataSource = dsTrainMaster;

                ddlTrainName.DataTextField = "TrainName";
                ddlTrainName.DataValueField = "TrainId";

                ddlTrainName.SelectedIndex = 0;

                ddlTrainName.DataBind();


            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            chkAllDates.AutoPostBack = true;

            dtpDateOfJourney.AutoPostBack = true;

            if (ddlAvailableStatus.Items.Count == 0)
            {
                ddlAvailableStatus.Items.Add("AVAILABLE");
                ddlAvailableStatus.Items.Add("BOOKED");
                ddlAvailableStatus.Items.Add("CANCELLED");
            }

            PopulateTrainCombo();

            chkAllDates.Checked = true;

            ddlTrainName_SelectedIndexChanged(sender, e);
        }

        private void PopulateGrid()
        {
            if (TrainComboPopulateFlag == true)
            {
                return;
            }

            string sql1;

            if (chkAllDates.Checked == true)
            {
                sql1 = "select SeatMasterIdDet from SeatMaster where SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + ddlTrainName.SelectedItem.Text.ToString() + "' and ";
                sql1 = sql1 + " SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/objSeat/SeatMaster/AvailabilityStatus)[1]', 'varchar(max)') like '" + ddlAvailableStatus.SelectedItem.Text.ToString() + "'";
            }
            else
            {
                sql1 = "select SeatMasterIdDet from SeatMaster where SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + ddlTrainName.SelectedItem.Text.ToString() + "' and ";
                sql1 = sql1 + " SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/objSeat/SeatMaster/AvailabilityStatus)[1]', 'varchar(max)') like '" + ddlAvailableStatus.SelectedItem.Text.ToString() + "' and";
                if (DateTime.TryParse(dtpDateOfJourney.Text.ToString(), out DateTime parsedDate))
                {
                    // 2. Format without leading zeroes
                    string cleanDate = parsedDate.ToString("M/d/yyyy");
                    sql1 = sql1 + " SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/DateOfJourney)[1]', 'varchar(max)') like '" + cleanDate + "'";
                }

                
            }

            dgvTrainSeatBookingMaster.Columns.Clear();

            dgvTrainSeatBookingMaster.DataSource = null;

            DataTable dt = new DataTable();

            dt.Columns.Add("TrainId", typeof(int));
            dt.Columns.Add("TrainName", typeof(string));
            dt.Columns.Add("SourceStationName", typeof(string));
            dt.Columns.Add("BookingId", typeof(string));
            dt.Columns.Add("SeatNumber", typeof(string));
            dt.Columns.Add("ClassType", typeof(string));
            dt.Columns.Add("AvailabilityStatus", typeof(string));
            dt.Columns.Add("BookingDate", typeof(string));
            dt.Columns.Add("DateOfJourney", typeof(string));
            dt.Columns.Add("PassengerName", typeof(string));

            DataSet dsManipulateXML1 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter1 = new SqlDataAdapter(sql1, connSQL);

            dadapter1.Fill(dsManipulateXML1, "SeatBooking");

            for (int m = 0; m < dsManipulateXML1.Tables[0].Rows.Count; m++)
            {
                string strBookingMaster = "";

                strBookingMaster = dsManipulateXML1.Tables[0].Rows[m]["SeatMasterIdDet"].ToString();

                var serializer = new XmlSerializer(typeof(TrainMaster));

                using (var reader = new StringReader(strBookingMaster))
                {
                    var booking = (TrainMaster)serializer.Deserialize(reader);

                    dt.Rows.Add();
                    dt.Rows[m]["TrainId"] = booking.TrainID;
                    dt.Rows[m]["TrainName"] = booking.TrainName;
                    dt.Rows[m]["SourceStationName"] = booking.objStation[0].objSchedule[0].StationName;
                    dt.Rows[m]["BookingId"] = booking.objStation[0].objSchedule[0].objBooking[0].BookingId;
                    dt.Rows[m]["SeatNumber"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].SeatNumber;
                    dt.Rows[m]["ClassType"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].ClassType;
                    dt.Rows[m]["AvailabilityStatus"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].AvailabilityStatus;
                    dt.Rows[m]["BookingDate"] = booking.objStation[0].objSchedule[0].objBooking[0].BookingDate;
                    dt.Rows[m]["DateOfJourney"] = booking.objStation[0].objSchedule[0].objBooking[0].DateOfJourney;
                    dt.Rows[m]["PassengerName"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].PassengerName;
                }

            }

            dgvTrainSeatBookingMaster.DataSource = dt;
            dgvTrainSeatBookingMaster.DataBind();
        }

        public SqlConnection ConnectSQL()
        {
            return RailwayConnectionFactory.Configure(connSQL);
        }

        protected void ddlTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void ddlAvailableStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void dtpDateOfJourney_TextChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }
    }
}
