using iTextSharp.text;
using iTextSharp.text.pdf;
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
    public partial class frmTrainScheduleReport : Form
    {
        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();

        DataSet dsPopulateGrid;

        Boolean PopulateFlag;
        public frmTrainScheduleReport()
        {
            InitializeComponent();
        }

        private void PopulateStationCombo()
        {

            string sql = "SELECT StationId,StationName FROM StationMaster";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connSQL);

            dadapter.Fill(dsPopulateGrid, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            PopulateFlag = true;
            cmbStationName.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbStationName.DisplayMember = "StationName";
            cmbStationName.ValueMember = "StationId";
            PopulateFlag = false;

            cmbStationName.SelectedIndex = 0;

        }
        private void frmTrainScheduleReport_Load(object sender, EventArgs e)
        {
            PopulateStationCombo();

            cmbStationName_SelectedIndexChanged(sender, e);
        }

        private void cmbStationName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PopulateFlag == true)
            {
                return;
            }
            string sql1 = "select TrainScheduleIdDet from TrainScheduleMaster where TrainScheduleIdDet.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/StationName)[1]', 'varchar(max)') like '" + cmbStationName.Text.ToString() + "'";

            dgvTrainScheduleMaster.Columns.Clear();
            dgvTrainScheduleMaster.Rows.Clear();

            dgvTrainScheduleMaster.Columns.Add("TrainId", "TrainId");
            dgvTrainScheduleMaster.Columns.Add("StationId", "StationId");
            dgvTrainScheduleMaster.Columns.Add("TrainName", "TrainName");
            dgvTrainScheduleMaster.Columns.Add("SourceStationName", "SourceStationName");
            dgvTrainScheduleMaster.Columns.Add("DayOfArrival", "DayOfArrival");
            dgvTrainScheduleMaster.Columns.Add("DayOfDeparture", "DayOfDeparture");
            dgvTrainScheduleMaster.Columns.Add("ArrivalTime", "ArrivalTime");
            dgvTrainScheduleMaster.Columns.Add("DepartureTime", "DepartureTime");

            DataSet dsManipulateXML1 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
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

                    dgvTrainScheduleMaster.Rows.Add();
                    dgvTrainScheduleMaster.Rows[m].Cells["TrainId"].Value = schedule.TrainID;
                    dgvTrainScheduleMaster.Rows[m].Cells["StationId"].Value = schedule.objStation[0].objSchedule[0].StationId;
                    dgvTrainScheduleMaster.Rows[m].Cells["TrainName"].Value = schedule.TrainName;
                    dgvTrainScheduleMaster.Rows[m].Cells["SourceStationName"].Value = schedule.objStation[0].StationName;
                    dgvTrainScheduleMaster.Rows[m].Cells["DayOfArrival"].Value = schedule.objStation[0].objSchedule[0].DayOfArrival;
                    dgvTrainScheduleMaster.Rows[m].Cells["DayOfDeparture"].Value = schedule.objStation[0].objSchedule[0].DayOfDeparture;
                    dgvTrainScheduleMaster.Rows[m].Cells["ArrivalTime"].Value = schedule.objStation[0].objSchedule[0].ArrivalTime;
                    dgvTrainScheduleMaster.Rows[m].Cells["DepartureTime"].Value = schedule.objStation[0].objSchedule[0].DepartureTime;
                }
 
                dgvTrainScheduleMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTrainScheduleMaster.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);
            
            }
        }

        public void ExportToPDF(DataGridView dgv, string filePath)
        {
            if (dgvTrainScheduleMaster.Rows.Count > 0)
            {

                try
                {
                    PdfPTable pdfTable = new PdfPTable(dgvTrainScheduleMaster.Columns.Count);
                    pdfTable.DefaultCell.Padding = 3;
                    pdfTable.WidthPercentage = 100;
                    pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                    foreach (DataGridViewColumn column in dgvTrainScheduleMaster.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                        pdfTable.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dgvTrainScheduleMaster.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            pdfTable.AddCell(cell.Value.ToString());
                        }
                    }

                    using (FileStream stream = new FileStream(filePath, FileMode.Create))
                    {
                        Document pdfDoc = new Document(PageSize.A3, 10f, 20f, 20f, 10f);
                        PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();
                        pdfDoc.Add(pdfTable);
                        pdfDoc.Close();
                        stream.Close();
                    }

                    MessageBox.Show("Data Exported Successfully !!!", "Info");

                    CompanionPaths.OpenFile(filePath);


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                }
            }
        }
        private void cmdExport_Click(object sender, EventArgs e)
        {
            ExportToPDF(
                dgvTrainScheduleMaster,
                CompanionPaths.GetOutputFile("RailwayReservation", "TrainScheduleReport.pdf"));
        }
    }
}
