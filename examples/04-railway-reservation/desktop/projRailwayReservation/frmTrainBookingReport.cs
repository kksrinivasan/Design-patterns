using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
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
    public partial class frmTrainBookingReport : Form
    {
        Boolean PopulateFlag;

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
        public frmTrainBookingReport()
        {
            InitializeComponent();
        }

        private void frmTrainBookingReport_Load(object sender, EventArgs e)
        {
            Size workingArea = Screen.FromControl(this).WorkingArea.Size;
            Size = new Size(Math.Min(Width, workingArea.Width), Math.Min(Height, workingArea.Height));

            PopulateTrainCombo();

            PopulateStationCombo();

            chkAllDates.Checked = true;

            cmbStationName_SelectedIndexChanged(sender, e);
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


        private void PopulateGrid()
        {
            if (PopulateFlag == true)
            {
                return;
            }

            string sql1;

            if (chkAllDates.Checked == true)
            {
                sql1 = "select TrainIdBookingIdDetXML from TrainBookingInfo where TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + cmbTrainName.Text.ToString() + "' and ";
                sql1 = sql1 + "TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/StationName)[1]', 'varchar(max)') like '" + cmbStationName.Text.ToString() + "'";
            }
            else
            {
                sql1 = "select TrainIdBookingIdDetXML from TrainBookingInfo where TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName)[1]', 'varchar(max)') like '" + cmbTrainName.Text.ToString() + "' and ";
                sql1 = sql1 + "TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/StationName)[1]', 'varchar(max)') like '" + cmbStationName.Text.ToString() + "' and ";
                sql1 = sql1 + "TrainIdBookingIdDetXML.value('(TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/DateOfJourney)[1]', 'varchar(max)') like '" + dtpDateOfJourney.Value.ToShortDateString() + "'";
            }

            dgvTrainBookingMaster.Columns.Clear();
            dgvTrainBookingMaster.Rows.Clear();

            dgvTrainBookingMaster.Columns.Add("TrainId", "TrainId");
            dgvTrainBookingMaster.Columns.Add("StationId", "StationId");
            dgvTrainBookingMaster.Columns.Add("TrainName", "TrainName");
            dgvTrainBookingMaster.Columns.Add("BoardingStationName", "BoardingStationName");
            dgvTrainBookingMaster.Columns.Add("DestinationStationName", "DestinationStationName");
            dgvTrainBookingMaster.Columns.Add("BookingStatus", "BookingStatus");
            dgvTrainBookingMaster.Columns.Add("BookingDate", "BookingDate");
            dgvTrainBookingMaster.Columns.Add("DateOfJourney", "DateOfJourney");

            DataSet dsManipulateXML1 = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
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

                    dgvTrainBookingMaster.Rows.Add();
                    dgvTrainBookingMaster.Rows[m].Cells["TrainId"].Value = booking.TrainID;
                    dgvTrainBookingMaster.Rows[m].Cells["StationId"].Value = booking.objStation[0].objSchedule[0].StationId;
                    dgvTrainBookingMaster.Rows[m].Cells["TrainName"].Value = booking.TrainName;
                    dgvTrainBookingMaster.Rows[m].Cells["BoardingStationName"].Value = booking.objStation[0].objSchedule[0].objBooking[0].BoardingStationName;
                    dgvTrainBookingMaster.Rows[m].Cells["DestinationStationName"].Value = booking.objStation[0].objSchedule[0].objBooking[0].DestinationStationName;
                    dgvTrainBookingMaster.Rows[m].Cells["BookingStatus"].Value = booking.objStation[0].objSchedule[0].objBooking[0].BookingStatus;
                    dgvTrainBookingMaster.Rows[m].Cells["BookingDate"].Value = booking.objStation[0].objSchedule[0].objBooking[0].BookingDate;
                    dgvTrainBookingMaster.Rows[m].Cells["DateOfJourney"].Value = booking.objStation[0].objSchedule[0].objBooking[0].DateOfJourney;
                }

                dgvTrainBookingMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTrainBookingMaster.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

            }
        }
        private void cmbStationName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void cmbTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void chkAllDates_CheckedChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        public void ExportToPDF(DataGridView dgv, string filePath)
        {
            if (dgvTrainBookingMaster.Rows.Count > 0)
            {

                try
                {
                    PdfPTable pdfTable = new PdfPTable(dgvTrainBookingMaster.Columns.Count);
                    pdfTable.DefaultCell.Padding = 3;
                    pdfTable.WidthPercentage = 100;
                    pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                    foreach (DataGridViewColumn column in dgvTrainBookingMaster.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                        pdfTable.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dgvTrainBookingMaster.Rows)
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
                dgvTrainBookingMaster,
                CompanionPaths.GetOutputFile("RailwayReservation", "TrainBookingReport.pdf"));
        }

        private void dtpDateOfJourney_ValueChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }
    }
}
