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
    public partial class _Default : Page
    {

        SqlConnection connSQL = new SqlConnection();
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

                ddlDestinationStation.DataSource = dsPopulateStation;

                ddlDestinationStation.DataTextField = "StationName";
                ddlDestinationStation.DataValueField = "StationId";

                ddlDestinationStation.SelectedIndex = 0;

                ddlDestinationStation.DataBind();

                DataSet ds = new DataSet();

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = ConnectSQL();
                    connSQL.Open();
                }


                using (connSQL)
                {
                    SqlDataAdapter sda = new SqlDataAdapter("SELECT TrainId,TrainNumber,TrainName,SourceStation,DestinationStation FROM TrainMaster where SourceStation = '" + ddlSourceStation.SelectedItem.Text.ToString() + "' and DestinationStation = '" + ddlDestinationStation.SelectedItem.Text.ToString() + "'", connSQL);
                    sda.Fill(ds);
                }

                dgvTrainStation.DataSource = ds;
                dgvTrainStation.DataBind();
            }

        }
        public SqlConnection ConnectSQL()
        {
            return RailwayConnectionFactory.Configure(connSQL);
        }

        protected void ddlSourceStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = ConnectSQL();
                connSQL.Open();
            }


            using (connSQL)
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT TrainId,TrainNumber,TrainName,SourceStation,DestinationStation FROM TrainMaster where SourceStation = '" + ddlSourceStation.SelectedItem.Text.ToString() + "' and DestinationStation = '" + ddlDestinationStation.SelectedItem.Text.ToString() + "'", connSQL);
                sda.Fill(ds);
            }

            dgvTrainStation.DataSource = ds;
            dgvTrainStation.DataBind();
        }

        protected void ddlDestinationStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = ConnectSQL();
                connSQL.Open();
            }


            using (connSQL)
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT TrainId,TrainNumber,TrainName,SourceStation,DestinationStation FROM TrainMaster where SourceStation = '" + ddlSourceStation.SelectedItem.Text.ToString() + "' and DestinationStation = '" + ddlDestinationStation.SelectedItem.Text.ToString() + "'", connSQL);
                sda.Fill(ds);
            }

            dgvTrainStation.DataSource = ds;
            dgvTrainStation.DataBind();
        }
    }
}
