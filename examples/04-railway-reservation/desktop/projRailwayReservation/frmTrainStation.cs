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
using System.Xml;
using System.Xml.Serialization;
using static projRailwayReservation.Models.TrainMaster;

namespace projRailwayReservation
{
    public partial class frmTrainStation : Form
    {
        Boolean RepopulateFlag;

        ConnectionPooling objConn = new ConnectionPooling();

        Boolean TrainComboPopulateFlag;

        Boolean StationComboFlag;

        public static frmStationMaster objStationMaster = new frmStationMaster();

        public static Boolean SelectFlag;

        public TrainMasterMain objTrain = new TrainMasterMain();

        public DataSet dsTrainIdgenerated;

        public DataSet dsPopulateGrid;

        public DataSet dsTrainMaster;

        public DataRow drTrainMaster;

        public int TrainIdGenerated;

        private int GlobalComboIndex;

        SqlConnection connSQL = new SqlConnection();
        public frmTrainStation()
        {
            InitializeComponent();
        }

        private string GenerateXML(int RowIndex)
        {
            TrainMaster objTrain = new TrainMaster();
            objTrain.TrainID = Convert.ToInt32(cmbTrainName.SelectedValue);
            objTrain.TrainName = cmbTrainName.Text;

            objTrain.objStation = new List<TrainMaster.StationMaster>();

            TrainMaster.StationMaster objTrainStation = new TrainMaster.StationMaster();

            objTrainStation.StationId = Convert.ToInt32(dgvTrainStation.Rows[RowIndex].Cells[0].Value.ToString());
            objTrainStation.StationName = dgvTrainStation.Rows[RowIndex].Cells[1].Value.ToString();
            objTrainStation.StationNumber = dgvTrainStation.Rows[RowIndex].Cells[2].Value.ToString();
            objTrainStation.StationLocation = dgvTrainStation.Rows[RowIndex].Cells[3].Value.ToString();

            objTrain.objStation.Add(objTrainStation);

            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

            var settings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
            };

            string xml;
            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializerOld = new XmlSerializer(objTrain.GetType());
                serializerOld.Serialize(writer, objTrain, emptyNamespaces);
                xml = stream.ToString();
            }

            return xml;
        }

        private void SaveTrainStationDetails()
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";

            for (int i = 0; i < dgvTrainStation.Rows.Count; i++)
            {
                string TrainStationIdXML = GenerateXML(i);

                string DeleteSQL = "Delete from TrainStationRelation where TrainId = " + cmbTrainName.SelectedValue + " and StationId = " + dgvTrainStation.Rows[i].Cells[0].Value.ToString() + "";

                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(DeleteSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                }

                InsertSQL = "Insert into TrainStationRelation (TrainId,StationId,TrainName,StationName,StationNumber,StationLocation,TrainStationIdDet) values (";
                InsertSQL = InsertSQL + cmbTrainName.SelectedValue + ",'" + dgvTrainStation.Rows[i].Cells[0].Value.ToString() + "','" + cmbTrainName.Text.ToString() + "','" + dgvTrainStation.Rows[i].Cells[1].Value.ToString() + "','" + dgvTrainStation.Rows[i].Cells[2].Value.ToString() + "','" + dgvTrainStation.Rows[i].Cells[3].Value.ToString() + "','" + TrainStationIdXML + "')";
                if (connSQL.State == ConnectionState.Closed)
                {
                    connSQL = objConn.ConnectSQL();
                    connSQL.Open();
                }

                using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(InsertSQL, connSQL))
                {
                    cmd.ExecuteNonQuery();
                }
            }

        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            SaveTrainStationDetails();

            RepopulateFlag = true;
            //StationComboPopulateFlag = true;
            //RepopulateSavedValues();
            //AssignValuesToAllControls();
            RepopulateFlag = false;
            cmdAddNewRecord.Enabled = true;
            cmdCancelNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
            using (new BoldMessageBox(this))
            {
                MessageBox.Show(this, "The Station Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbTrainName.Focus();
            }

            cmbTrainName.Visible = true;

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
            TrainComboPopulateFlag = false;

            cmbTrainName.SelectedIndex = 0;

        }
        private void frmTrainStation_Load(object sender, EventArgs e)
        {
            TrainMaster objTrain = new TrainMaster();

            TrainMaster.StationMaster objStationMaster = new TrainMaster.StationMaster();

            PopulateTrainCombo();

            dgvTrainStation.Columns.Add("StationId", "StationId");
            dgvTrainStation.Columns.Add("StationName", "StationName");
            dgvTrainStation.Columns.Add("StationNumber", "StationNumber");
            dgvTrainStation.Columns.Add("StationLocation", "StationLocation");

            cmbTrainName_SelectedIndexChanged(sender, e);

        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            objStationMaster.ShowDialog();

            if (SelectFlag == false)
            {
                return;
            }

            for (int j = 0; j < dgvTrainStation.Rows.Count; j++)
            {
                if (dgvTrainStation.Rows[j].Cells[0].Value != null)
                {
                    if (dgvTrainStation.Rows[j].Cells[0].Value.ToString() == frmStationMaster.objStation.StationId.ToString())
                    {
                        using (new BoldMessageBox(this))
                        {
                            MessageBox.Show("This Station is already Selected.");
                        }
                        return;
                    }
                }
            }

            dgvTrainStation.Rows.Add();

            int i = dgvTrainStation.Rows.Count - 1;

            dgvTrainStation.CurrentCell = dgvTrainStation.Rows[i].Cells[0];

            dgvTrainStation.Columns[0].Frozen = true;

            dgvTrainStation.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

            dgvTrainStation.CurrentRow.Selected = false;
            dgvTrainStation.Rows[i].Selected = true;

            dgvTrainStation.Rows[i].Cells[0].Value = frmStationMaster.objStation.StationId.ToString();
            dgvTrainStation.Rows[i].Cells[1].Value = frmStationMaster.objStation.StationName.ToString();
            dgvTrainStation.Rows[i].Cells[2].Value = frmStationMaster.objStation.StationNumber.ToString();
            dgvTrainStation.Rows[i].Cells[3].Value = frmStationMaster.objStation.StationLocation.ToString();

        }

        private void dgvTrainStation_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvTrainStation.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvTrainStation.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvTrainStation.RowHeadersWidth < (int)(size.Width + 20)) dgvTrainStation.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvTrainStation.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private void cmbTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TrainComboPopulateFlag == true)
            {
                return;
            }

            string sql = "SELECT * FROM TrainStationRelation where TrainId = " + cmbTrainName.SelectedValue;

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "TrainDetails");

            //dgvTrainStation.CurrentCell = dgvTrainStation.Rows[i].Cells[0];

            dgvTrainStation.Columns[0].Frozen = true;

            dgvTrainStation.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

            dgvTrainStation.Rows.Clear();

            for (int i = 0; i < dsPopulateGrid.Tables[0].Rows.Count; i++)
            {
                dgvTrainStation.Rows.Add();

                dgvTrainStation.Rows[i].Cells[0].Value = dsPopulateGrid.Tables[0].Rows[i]["StationId"].ToString();
                dgvTrainStation.Rows[i].Cells[1].Value = dsPopulateGrid.Tables[0].Rows[i]["StationName"].ToString();
                dgvTrainStation.Rows[i].Cells[2].Value = dsPopulateGrid.Tables[0].Rows[i]["StationNumber"].ToString();
                dgvTrainStation.Rows[i].Cells[3].Value = dsPopulateGrid.Tables[0].Rows[i]["StationLocation"].ToString();
            }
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

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
