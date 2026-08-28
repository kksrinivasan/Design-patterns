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
    public partial class TrainStation : System.Web.UI.Page
    {
        Boolean RepopulateFlag;

        //ConnectionPooling objConn = new ConnectionPooling();

        Boolean StationComboPopulateFlag;

        public DataSet dsStationIdgenerated;

        public DataSet dsPopulateGrid;

        public DataSet dsStationMaster = new DataSet();

        public DataRow drStationMaster;

        public int StationIdGenerated;

        private int GlobalComboIndex;

        SqlConnection connSQL = new SqlConnection();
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

            dgvTrainStation.DataSource = dsStationMaster.Tables[0];
            dgvTrainStation.DataBind();
        }

        public SqlConnection ConnectSQL()
        {
            return RailwayConnectionFactory.Configure(connSQL);
        }
    }
}
