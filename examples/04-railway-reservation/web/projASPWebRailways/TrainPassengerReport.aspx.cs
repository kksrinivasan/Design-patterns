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
    public partial class TraiPassengerReport : System.Web.UI.Page
    {
        SqlConnection connSQL = new SqlConnection();

        Boolean PopulateFlag;

        Boolean TrainComboPopulateFlag;

        public SqlConnection ConnectSQL()
        {
            return RailwayConnectionFactory.Configure(connSQL);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                chkAllDates.AutoPostBack = true;

                dtpDateOfJourney.AutoPostBack = true;

                chkAllDates.Checked = true;

                TrainComboPopulateFlag = true;

                PopulateTrainCombo();

                TrainComboPopulateFlag = false;

                ddlTrainName.SelectedIndex = 0;

                ddlTrainName_SelectedIndexChanged(sender, e);
            }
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
                sql1 = "select SeatMasterIdDet from SeatMaster where SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + ddlTrainName.SelectedItem.Text.ToString() + "'";
            }
            else
            {
                sql1 = "select SeatMasterIdDet from SeatMaster where SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + ddlTrainName.SelectedItem.Text + "' and ";
                
                if (DateTime.TryParse(dtpDateOfJourney.Text.ToString(), out DateTime parsedDate))
                {
                    // 2. Format without leading zeroes
                    string cleanDate = parsedDate.ToLongDateString();
                        
                    sql1 = sql1 + " SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/DateOfJourney)[1]', 'varchar(max)') like '" + cleanDate + "'";
                }
                else
                {
                    string cleanDate = DateTime.Now.ToLongDateString();

                    dtpDateOfJourney.Text = DateTime.Now.ToString("yyyy-MM-dd"); 

                    sql1 = sql1 + " SeatMasterIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/DateOfJourney)[1]', 'varchar(max)') like '" + cleanDate + "'";
                }
            }

            dgvTrainPassengerReport.Columns.Clear();
            dgvTrainPassengerReport.DataSource = null;


            DataTable dt = new DataTable();

            dt.Columns.Add("TrainId", typeof(int));
            dt.Columns.Add("BookingId", typeof(string));
            dt.Columns.Add("TrainName", typeof(string));
            dt.Columns.Add("SeatNumber", typeof(string));
            dt.Columns.Add("ClassType", typeof(string));
            dt.Columns.Add("DateOfJourney", typeof(string));
            dt.Columns.Add("PassengerName", typeof(string));
            dt.Columns.Add("Age", typeof(int));
            dt.Columns.Add("Address", typeof(string));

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
                    dt.Rows[m]["BookingId"] = booking.objStation[0].objSchedule[0].objBooking[0].BookingId;
                    dt.Rows[m]["TrainName"] = booking.TrainName;
                    dt.Rows[m]["SeatNumber"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].SeatNumber;
                    dt.Rows[m]["ClassType"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].ClassType;
                    dt.Rows[m]["DateOfJourney"] = booking.objStation[0].objSchedule[0].objBooking[0].DateOfJourney;
                    dt.Rows[m]["PassengerName"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].PassengerName;
                    dt.Rows[m]["Age"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].Age;
                    dt.Rows[m]["Address"] = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].Address;

                }

            }

            dt.DefaultView.Sort = "TrainId,BookingId ASC";
            dgvTrainPassengerReport.DataSource = dt;
            dgvTrainPassengerReport.DataBind();

        }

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
        protected void ddlTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void ddlStationName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void dtpDateOfJourney_TextChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }
        
    }
}
