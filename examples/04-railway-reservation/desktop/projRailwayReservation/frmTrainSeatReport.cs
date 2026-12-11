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
    public partial class frmTrainSeatReport : Form
    {
        Boolean TrainComboPopulateFlag;

        Boolean PopulateFlag;

        DataSet dsPopulateGrid;

        ConnectionPooling objConn = new ConnectionPooling();

        SqlConnection connSQL = new SqlConnection();
        public frmTrainSeatReport()
        {
            InitializeComponent();
            chkAllDates.CheckedChanged += (sender, e) => PopulateGrid();
        }

        private void PopulateGrid()
        {
            if (TrainComboPopulateFlag == true)
            {
                return;
            }

            if (cmbTrainName.SelectedValue == null || cmbAvailableStatus.SelectedIndex < 0)
            {
                return;
            }

            dgvTrainSeatBookingMaster.Columns.Clear();
            dgvTrainSeatBookingMaster.Rows.Clear();

            dgvTrainSeatBookingMaster.Columns.Add("TrainId", "TrainId");
            dgvTrainSeatBookingMaster.Columns.Add("TrainName", "TrainName");
            dgvTrainSeatBookingMaster.Columns.Add("BookingId", "BookingId");
            dgvTrainSeatBookingMaster.Columns.Add("SeatNumber", "SeatNumber");
            dgvTrainSeatBookingMaster.Columns.Add("ClassType", "ClassType");
            dgvTrainSeatBookingMaster.Columns.Add("AvailabilityStatus", "AvailabilityStatus");
            dgvTrainSeatBookingMaster.Columns.Add("BookingDate", "BookingDate");
            dgvTrainSeatBookingMaster.Columns.Add("DateOfJourney", "DateOfJourney");
            dgvTrainSeatBookingMaster.Columns.Add("PassengerName", "PassengerName");

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            DateTime? journeyDate = chkAllDates.Checked ? (DateTime?)null : dtpDateOfJourney.Value.Date;
            DataTable results = RailwayReports.GetSeats(connSQL, Convert.ToInt32(cmbTrainName.SelectedValue),
                cmbAvailableStatus.Text, journeyDate);

            for (int m = 0; m < results.Rows.Count; m++)
            {
                string strBookingMaster = "";

                strBookingMaster = results.Rows[m]["SeatMasterIdDet"].ToString();

                var serializer = new XmlSerializer(typeof(TrainMaster));

                using (var reader = new StringReader(strBookingMaster))
                {
                    var booking = (TrainMaster)serializer.Deserialize(reader);

                    //ComboPopulateFlag = true;

                    dgvTrainSeatBookingMaster.Rows.Add();
                    dgvTrainSeatBookingMaster.Rows[m].Cells["TrainId"].Value = booking.TrainID;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["TrainName"].Value = booking.TrainName;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["BookingId"].Value = booking.objStation[0].objSchedule[0].objBooking[0].BookingId;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["SeatNumber"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].SeatNumber;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["ClassType"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].ClassType;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["AvailabilityStatus"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].AvailabilityStatus;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["BookingDate"].Value = booking.objStation[0].objSchedule[0].objBooking[0].BookingDate;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["DateOfJourney"].Value = booking.objStation[0].objSchedule[0].objBooking[0].DateOfJourney;
                    dgvTrainSeatBookingMaster.Rows[m].Cells["PassengerName"].Value = booking.objStation[0].objSchedule[0].objBooking[0].objSeat[0].objPassenger[0].PassengerName;
                }

                dgvTrainSeatBookingMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTrainSeatBookingMaster.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font(DataGridView.DefaultFont, FontStyle.Bold);

            }
        }
        private void frmTrainSeatReport_Load(object sender, EventArgs e)
        {
            PopulateTrainCombo();

            chkAllDates.Checked = true;

            cmbAvailableStatus.Items.Add("AVAILABLE");
            cmbAvailableStatus.Items.Add("BOOKED");
            cmbAvailableStatus.Items.Add("CANCELLED");
            cmbAvailableStatus.SelectedIndex = 0;

            cmbTrainName_SelectedIndexChanged(sender, e);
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

        private void cmbTrainName_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void cmbAvailableStatus_RightToLeftChanged(object sender, EventArgs e)
        {

        }

        private void cmbAvailableStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrid();
        }

        private void dtpDateOfJourney_ValueChanged(object sender, EventArgs e)
        {
            if (chkAllDates.Checked)
            {
                chkAllDates.Checked = false;
                return;
            }
            PopulateGrid();
        }

        public void ExportToPDF(DataGridView dgv, string filePath)
        {
            if (dgvTrainSeatBookingMaster.Rows.Count > 0)
            {

                try
                {
                    PdfPTable pdfTable = new PdfPTable(dgvTrainSeatBookingMaster.Columns.Count);
                    pdfTable.DefaultCell.Padding = 3;
                    pdfTable.WidthPercentage = 100;
                    pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                    foreach (DataGridViewColumn column in dgvTrainSeatBookingMaster.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                        pdfTable.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dgvTrainSeatBookingMaster.Rows)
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
                dgvTrainSeatBookingMaster,
                CompanionPaths.GetOutputFile("RailwayReservation", "TrainSeatBookingReport.pdf"));
        }
    }
}
