using iTextSharp.text;
using iTextSharp.text.pdf;
using projRailwayReservation.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projRailwayReservation
{
    public partial class frmTrainsPlyingReport : Form
    {

        Boolean RepopulateFlag;

        ConnectionPooling objConn = new ConnectionPooling();

        Boolean TrainComboPopulateFlag;

        private bool updatingStationSelectors;

        public TrainMasterMain objTrain = new TrainMasterMain();

        public DataSet dsTrainIdgenerated;

        private readonly DataTable stations = new DataTable();

        public DataRow drTrainMaster;

        public int TrainIdGenerated;

        private int GlobalComboIndex;

        public frmTrainsPlyingReport()
        {
            InitializeComponent();
        }

        private void fmTrainsPlyingReport_Load(object sender, EventArgs e)
        {
            PopulateStationCombo();
        }

        private void PopulateStationCombo()
        {
            const string sql = "SELECT StationId, StationName FROM StationMaster ORDER BY StationId";
            using (var adapter = new SqlDataAdapter(sql, objConn.ConnectSQL()))
            {
                adapter.Fill(stations);
            }

            updatingStationSelectors = true;
            try
            {
                cmbSourceStation.DisplayMember = "StationName";
                cmbSourceStation.ValueMember = "StationId";
                cmbSourceStation.DataSource = stations;
                cmbDestinationStation.DisplayMember = "StationName";
                cmbDestinationStation.ValueMember = "StationId";
            }
            finally
            {
                updatingStationSelectors = false;
            }

            UpdateDestinationStations();
        }

        private void UpdateDestinationStations()
        {
            var sourceStation = cmbSourceStation.SelectedItem as DataRowView;
            updatingStationSelectors = true;
            try
            {
                cmbDestinationStation.DataSource = sourceStation == null
                    ? null
                    : new DataView(stations)
                    {
                        RowFilter = "StationId <> " + ((int)sourceStation["StationId"]).ToString(CultureInfo.InvariantCulture)
                    };
                cmbDestinationStation.SelectedIndex = cmbDestinationStation.Items.Count == 0 ? -1 : 0;
            }
            finally
            {
                updatingStationSelectors = false;
            }

            RenderReport();
        }

        private void RenderReport()
        {
            var sourceStation = cmbSourceStation.SelectedItem as DataRowView;
            var destinationStation = cmbDestinationStation.SelectedItem as DataRowView;
            if (sourceStation == null || destinationStation == null)
            {
                dgvTrainMaster.DataSource = null;
                return;
            }

            const string sql = "SELECT TrainId, TrainNumber, TrainName, SourceStation, DestinationStation " +
                "FROM TrainMaster WHERE SourceStation = @SourceStation AND DestinationStation = @DestinationStation " +
                "ORDER BY TrainId";
            var report = new DataTable();
            using (var command = new SqlCommand(sql, objConn.ConnectSQL()))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@SourceStation", SqlDbType.VarChar, 50).Value = sourceStation["StationName"];
                command.Parameters.Add("@DestinationStation", SqlDbType.VarChar, 50).Value = destinationStation["StationName"];
                adapter.Fill(report);
            }

            dgvTrainMaster.DataSource = report;
        }

        private void cmbSourceStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updatingStationSelectors)
            {
                UpdateDestinationStations();
            }
        }

        private void cmbDestinationStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!updatingStationSelectors)
            {
                RenderReport();
            }
        }

        private void dgvTrainMaster_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();

            while (strRowNumber.Length < dgvTrainMaster.RowCount.ToString().Length) strRowNumber = "0" + strRowNumber;

            SizeF size = e.Graphics.MeasureString(strRowNumber, dgvTrainMaster.Font);

            //adjust the width of the column that contains the row header cells 
            //if necessary
            if (dgvTrainMaster.RowHeadersWidth < (int)(size.Width + 20)) dgvTrainMaster.RowHeadersWidth = (int)(size.Width + 20);

            Brush b = SystemBrushes.ControlText;

            System.Drawing.Font fb = new System.Drawing.Font(dgvTrainMaster.Font, FontStyle.Bold);
            e.Graphics.DrawString(strRowNumber, fb, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + ((e.RowBounds.Height - size.Height) / 2));
        }

        private void cmdExport_Click(object sender, EventArgs e)
        {
            ExportToPDF(
                dgvTrainMaster,
                CompanionPaths.GetOutputFile("RailwayReservation", "TrainReport.pdf"));
        }

        public void ExportToPDF(DataGridView dgv, string filePath)
        {
            if (dgvTrainMaster.Rows.Count > 0)
            {

                try
                {
                    PdfPTable pdfTable = new PdfPTable(dgvTrainMaster.Columns.Count);
                    pdfTable.DefaultCell.Padding = 3;
                    pdfTable.WidthPercentage = 100;
                    pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                    foreach (DataGridViewColumn column in dgvTrainMaster.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                        pdfTable.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dgvTrainMaster.Rows)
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
    }
}
