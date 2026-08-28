using System;
using iTextSharp.text;
using iTextSharp.text.pdf;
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
using System.Xml.Linq;

namespace projRailwayReservation
{
    public partial class frmConsolidatedStation : Form
    {
        Boolean RepopulateFlag;

        ConnectionPooling objConn = new ConnectionPooling();

        Boolean StationComboPopulateFlag;

        public DataSet dsStationIdgenerated;

        public DataSet dsPopulateGrid;

        public DataSet dsStationMaster = new DataSet();

        public DataRow drStationMaster;

        public int StationIdGenerated;

        private int GlobalComboIndex;

        SqlConnection connSQL = new SqlConnection();
        public frmConsolidatedStation()
        {
            InitializeComponent();
        }

        private void frmConsolidatedStation_Load(object sender, EventArgs e)
        {
            if (connSQL.State == ConnectionState.Closed)
            {
                connSQL = objConn.ConnectSQL();
                connSQL.Open();
            }

            string sql = "select StationId,StationNumber,StationName,StationLocation from StationMaster order by StationId";
            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, connSQL))
            {
                System.Data.SqlClient.SqlCommand cmdAll = new System.Data.SqlClient.SqlCommand(sql, connSQL);
                SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                adapterAll.Fill(dsStationMaster, "StationMaster");
            }

            dgvStationConsolidated.DataSource = dsStationMaster.Tables[0];
        }

        public void ExportToPDF(DataGridView dgv, string filePath)
        {
            if (dgvStationConsolidated.Rows.Count > 0)
            {

                try
                {
                    PdfPTable pdfTable = new PdfPTable(dgvStationConsolidated.Columns.Count);
                    pdfTable.DefaultCell.Padding = 3;
                    pdfTable.WidthPercentage = 100;
                    pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                    foreach (DataGridViewColumn column in dgvStationConsolidated.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                        cell.BackgroundColor = new iTextSharp.text.BaseColor(100, 140, 140);
                        pdfTable.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dgvStationConsolidated.Rows)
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
                dgvStationConsolidated,
                CompanionPaths.GetOutputFile("RailwayReservation", "StationReport.pdf"));
        }
    }
     
       
}
