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
    public partial class TrainBookingReport : System.Web.UI.Page
    {
        Boolean PopulateFlag;

        Boolean TrainComboPopulateFlag;

        Boolean StationComboFlag;

        SqlConnection connSQL = new SqlConnection();

        public static Boolean SelectFlag;

        public DataSet dsTrainIdgenerated;

        public DataSet dsPopulateGrid;

        public DataSet dsTrainMaster;

        public DataRow drTrainMaster;

        public int TrainIdGenerated;

        private int GlobalComboIndex;

        protected void Page_Load(object sender, EventArgs e)
        {

            chkAllDates.AutoPostBack = true;

            dtpDateOfJourney.AutoPostBack = true;            

            PopulateTrainCombo();

            PopulateStationCombo();

            chkAllDates.Checked = true;

            ddlStationName_SelectedIndexChanged(sender, e);
        }

        public SqlConnection ConnectSQL()
        {
            return RailwayConnectionFactory.Configure(connSQL);
        }
        private void PopulateStationCombo()
        {
            if (!IsPostBack)
            {
                string sql = "SELECT StationId,StationName FROM StationMaster";

                DataSet dsPopulateStation = new DataSet();

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = ConnectSQL();
                    connSQL.Open();
                }

                SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

                dadapter.Fill(dsPopulateStation, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                ddlStationName.DataSource = dsPopulateStation;

                ddlStationName.DataTextField = "StationName";
                ddlStationName.DataValueField = "StationId";

                ddlStationName.SelectedIndex = 0;

                ddlStationName.DataBind();


            }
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
        protected void ddlTraiinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void ddlStationName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void PopulateGrid()
        {
            if (PopulateFlag == true)
            {
                return;
            }

            string sql1;

            if (chkAllDates.Checked == true)
            {
                sql1 = "select TrainIdBookingIdDetXML from TrainBookingInfo where TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + ddlTrainName.SelectedItem.Text.ToString() + "' and ";
                sql1 = sql1 + "TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/StationName)[1]', 'varchar(max)') like '" + ddlStationName.SelectedItem.Text.ToString() + "'";
            }
            else
            {
                sql1 = "select TrainIdBookingIdDetXML from TrainBookingInfo where TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + ddlTrainName.SelectedItem.Text.ToString() + "' and ";
                sql1 = sql1 + "TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/StationName)[1]', 'varchar(max)') like '" + ddlStationName.SelectedItem.Text.ToString() + "' and ";

                if (DateTime.TryParse(dtpDateOfJourney.Text.ToString(), out DateTime parsedDate))
                {
                    // 2. Format without leading zeroes
                    string cleanDate = parsedDate.ToString("M/d/yyyy");
                    sql1 = sql1 + "TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/DateOfJourney)[1]', 'varchar(max)') like '" + cleanDate + "'";
                }
            }

            DataTable dt = new DataTable();
            
            //dgvTrainBookingMaster.Columns.Clear();
            //dgvTrainBookingMaster.Rows.Clear();

            dt.Columns.Add("TrainId", typeof(int));
            dt.Columns.Add("StationId", typeof(int));
            dt.Columns.Add("TrainName", typeof(string));
            dt.Columns.Add("BookingId", typeof(string));
            dt.Columns.Add("BoardingStationName", typeof(string));
            dt.Columns.Add("DestinationStationName", typeof(string));
            dt.Columns.Add("BookingStatus", typeof(string));
            dt.Columns.Add("BookingDate", typeof(string));
            dt.Columns.Add("DateOfJourney", typeof(string));

            dgvTrainBookingMaster.DataSource = null;
            dgvTrainBookingMaster.DataBind();

            DataSet dsManipulateXML1 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter1 = new SqlDataAdapter(sql1, connSQL);

            dadapter1.Fill(dsManipulateXML1, "TrainBooking");

            for (int m = 0; m < dsManipulateXML1.Tables[0].Rows.Count; m++)
            {
                string strBookingMaster = "";

                strBookingMaster = dsManipulateXML1.Tables[0].Rows[m]["TrainIdBookingIdDetXML"].ToString();

                var serializer = new XmlSerializer(typeof(TrainMaster));

                using (var reader = new StringReader(strBookingMaster))
                {
                    var booking = (TrainMaster)serializer.Deserialize(reader);

                    //ComboPopulateFlag = true;

                    dt.Rows.Add();
                    dt.Rows[m]["TrainId"] = booking.TrainID;
                    dt.Rows[m]["StationId"] = booking.objStation[0].objSchedule[0].StationId;
                    dt.Rows[m]["TrainName"] = booking.TrainName;
                    dt.Rows[m]["BookingId"] = booking.objStation[0].objSchedule[0].objBooking[0].BookingId;
                    dt.Rows[m]["BoardingStationName"] = booking.objStation[0].objSchedule[0].objBooking[0].BoardingStationName;
                    dt.Rows[m]["DestinationStationName"] = booking.objStation[0].objSchedule[0].objBooking[0].DestinationStationName;
                    dt.Rows[m]["BookingStatus"] = booking.objStation[0].objSchedule[0].objBooking[0].BookingStatus;
                    dt.Rows[m]["BookingDate"] = booking.objStation[0].objSchedule[0].objBooking[0].BookingDate;
                    dt.Rows[m]["DateOfJourney"] = booking.objStation[0].objSchedule[0].objBooking[0].DateOfJourney;
                }

            }

            dgvTrainBookingMaster.DataSource = dt;
            dgvTrainBookingMaster.DataBind();
        }

        protected void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        protected void dtpDateOfJourney_TextChanged(object sender, EventArgs e)
        {
            chkAllDates.Checked = false;

            PopulateGrid();
        }

        protected void ddlTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
