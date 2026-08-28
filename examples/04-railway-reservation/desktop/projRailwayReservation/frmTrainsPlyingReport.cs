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

namespace projRailwayReservation
{
    public partial class frmTrainsPlyingReport : Form
    {

        Boolean RepopulateFlag;

        ConnectionPooling objConn = new ConnectionPooling();

        Boolean TrainComboPopulateFlag;

        Boolean PopulateStationComboFlag;

        public TrainMasterMain objTrain = new TrainMasterMain();

        public DataSet dsTrainIdgenerated;

        public DataSet dsPopulateGrid;

        public DataSet dsTrainMaster = new DataSet();

        public DataRow drTrainMaster;

        public int TrainIdGenerated;

        private int GlobalComboIndex;

        SqlConnection connSQL = new SqlConnection();
        public frmTrainsPlyingReport()
        {
            InitializeComponent();
        }

        private void fmTrainsPlyingReport_Load(object sender, EventArgs e)
        {
            PopulateStationCombo();

            RenderReport();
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

            cmbSourceStation.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbSourceStation.DisplayMember = "StationName";
            cmbSourceStation.ValueMember = "StationId";

            cmbSourceStation.SelectedIndex = 0;

            sql = "SELECT StationId,StationName FROM StationMaster where StationId NOT IN (" + cmbSourceStation.SelectedValue + ")";

            dsPopulateGrid = new DataSet();

            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            SqlDataAdapter dadapter2 = new SqlDataAdapter(sql, connSQL);

            dadapter2.Fill(dsPopulateGrid, "StationDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            cmbDestinationStation.DataSource = dsPopulateGrid.Tables["StationDetails"];
            cmbDestinationStation.DisplayMember = "StationName";
            cmbDestinationStation.ValueMember = "StationId";

            cmbDestinationStation.SelectedIndex = 0;


        }
        private void RenderReport()
        {
            string sql = "select TrainId,TrainNumber,TrainName,SourceStation,DestinationStation from TrainMaster where SourceStation = '" + cmbSourceStation.Text.ToString() + "' and DestinationStation = '" + cmbDestinationStation.Text + "' order by TrainId";

            SqlConnection connSQL = new SqlConnection();
            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                //connSQL.Open();
            }

            System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
            SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
            adapterAll.Fill(dsTrainMaster, "TrainMaster");

            dgvTrainMaster.DataSource = dsTrainMaster.Tables[0];


        }

        private void cmbSourceStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            RenderReport();
        }

        private void cmbDestinationStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            RenderReport();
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
