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
    public partial class TrainScheduleReport : System.Web.UI.Page
    {
        SqlConnection connSQL = new SqlConnection();

        Boolean PopulateFlag;
        public SqlConnection ConnectSQL()
        {
            return RailwayConnectionFactory.Configure(connSQL);
        }
        protected void Page_Load(object sender, EventArgs e)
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

                ddlSourceStation.DataSource = dsPopulateStation;

                ddlSourceStation.DataTextField = "StationName";
                ddlSourceStation.DataValueField = "StationId";

                ddlSourceStation.SelectedIndex = 0;

                ddlSourceStation.DataBind();

                ddlSourceStation_SelectedIndexChanged(sender, e);

            }
        }
        protected void ddlSourceStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PopulateFlag == true)
            {
                return;
            }
            string sql1 = "select TrainScheduleIdDet from TrainScheduleMaster where TrainScheduleIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/StationName)[1]', 'varchar(max)') like '" + ddlSourceStation.SelectedItem.Text.ToString() + "'";

            DataTable dt = new DataTable();

            dt.Columns.Add("TrainId", typeof(int));
            dt.Columns.Add("StationId", typeof(int));
            dt.Columns.Add("TrainName", typeof(string));
            dt.Columns.Add("SourceStationName", typeof(string));
            dt.Columns.Add("DayOfArrival", typeof(string));
            dt.Columns.Add("DayOfDeparture", typeof(string));
            dt.Columns.Add("ArrivalTime", typeof(string));
            dt.Columns.Add("DepartureTime", typeof(string));

            dgvTrainScheduleMaster.DataSource = null;
            dgvTrainScheduleMaster.DataBind();

            DataSet dsManipulateXML1 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter1 = new SqlDataAdapter(sql1, connSQL);

            dadapter1.Fill(dsManipulateXML1, "TrainSchedule");

            for (int m = 0; m < dsManipulateXML1.Tables[0].Rows.Count; m++)
            {
                string strScheduleMaster = "";

                strScheduleMaster = dsManipulateXML1.Tables[0].Rows[m]["TrainScheduleIdDet"].ToString();

                var serializer = new XmlSerializer(typeof(TrainMaster));

                using (var reader = new StringReader(strScheduleMaster))
                {
                    var schedule = (TrainMaster)serializer.Deserialize(reader);

                    //ComboPopulateFlag = true;

                    dt.Rows.Add();
                    dt.Rows[m]["TrainId"] = schedule.TrainID;
                    dt.Rows[m]["StationId"] = schedule.objStation[0].objSchedule[0].StationId;
                    dt.Rows[m]["TrainName"] = schedule.TrainName;
                    dt.Rows[m]["SourceStationName"] = schedule.objStation[0].StationName;
                    dt.Rows[m]["DayOfArrival"] = schedule.objStation[0].objSchedule[0].DayOfArrival;
                    dt.Rows[m]["DayOfDeparture"] = schedule.objStation[0].objSchedule[0].DayOfDeparture;
                    dt.Rows[m]["ArrivalTime"] = schedule.objStation[0].objSchedule[0].ArrivalTime;
                    dt.Rows[m]["DepartureTime"] = schedule.objStation[0].objSchedule[0].DepartureTime;
                }

            }

            dgvTrainScheduleMaster.DataSource = dt;
            dgvTrainScheduleMaster.DataBind();
        }
    }
}
