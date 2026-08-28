using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace projASPWebRailways
{
    public partial class TrainStationReport : System.Web.UI.Page
    {
        SqlConnection connSQL = new SqlConnection();

        public DataSet dsStationMaster = new DataSet();
        public SqlConnection ConnectSQL()
        {
            return RailwayConnectionFactory.Configure(connSQL);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = ConnectSQL();
                connSQL.Open();
            }

            string sql = "select StationId,StationNumber,StationName,StationLocation from StationMaster order by StationId";
            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
            {
                System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
                SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                adapterAll.Fill(dsStationMaster, "StationMaster");
            }

            dgvTrainBookingMaster.DataSource = dsStationMaster.Tables[0];
            dgvTrainBookingMaster.DataBind();
        }

        protected void ddlTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void ddlStationName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void dtpDateOfJourney_TextChanged(object sender, EventArgs e)
        {

        }

        protected void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
