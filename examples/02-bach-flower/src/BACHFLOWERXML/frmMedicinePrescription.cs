using Newtonsoft.Json;
using System;
using System.Globalization;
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
using System.Xml;
using Microsoft.Office.Interop.Word;
using Cell = Microsoft.Office.Interop.Word.Cell;
using Row = Microsoft.Office.Interop.Word.Row;
using Table = Microsoft.Office.Interop.Word.Table;
using Application = System.Windows.Forms.Application;
using BACHFLOWERXML.BaseClassFiles;
using BACHFLOWERXML;

namespace BACHFLOWERXML
{
    public partial class frmMedicinePrescription : Form
    {
        private DataSet ds = new DataSet();

        DataSet dsPopulateGrid = new DataSet();

        private Boolean PopulateFlag = false;

        private Boolean AddNewRecord = false;

        public static Bitmap AssignCustomerImage;

        public static Bitmap AssignEmployeeImage;

        //public static OrderMaster objOrderMaster = new OrderMaster();

        //public OrderMaster objOrder = new OrderMaster();

        //public InvoiceMaster objInvoiceMaster = new InvoiceMaster();

        public static int OrderComboSelectedIndex = 0;

        public frmMedicinePrescription()
        {
            InitializeComponent();
        }

        private void frmMedicinePrescription_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Enabled = false;
        }

        //private void cmdGenerateInvoice_Click(object sender, EventArgs e)
        //{
        //    Double FinalPrice = 0;

        //    Double CGSTPercentage = Convert.ToDouble(txtCGST.Text.ToString());

        //    Double SGSTPercentage = Convert.ToDouble(txtSGST.Text.ToString());

        //    for (int i = 0; i < dgvBACHPrescription.Rows.Count; i++)
        //    {
        //        int UnitsInOrder = Convert.ToInt32(dgvBACHPrescription.Rows[i].Cells["UnitsInOrder"].Value.ToString());
        //        Double UnitPrice = Convert.ToDouble(dgvBACHPrescription.Rows[i].Cells["UnitPrice"].Value.ToString());

        //        Double ProductPrice = UnitsInOrder * UnitPrice;

        //        FinalPrice = FinalPrice + ProductPrice;
        //    }

        //    Double CGSTValue = FinalPrice * (CGSTPercentage / 100);
        //    Double SGSTValue = FinalPrice * (SGSTPercentage / 100);

        //    FinalPrice = FinalPrice + CGSTValue + SGSTValue;

        //    objInvoiceMaster.OrderId = ((KeyValuePair<int, string>)cmbOrderNumber.SelectedItem).Key;
        //    objInvoiceMaster.OrderNumber = "ORDER " + ((KeyValuePair<int, string>)cmbOrderNumber.SelectedItem).Key.ToString();
        //    objInvoiceMaster.CustomerName = cmbCustomerName.Text.ToString();
        //    objInvoiceMaster.OrderedDate = dtpOrderedDate.Value;
        //    objInvoiceMaster.SellingDate = dtpSellingDate.Value;
        //    objInvoiceMaster.ShippingDate = dtpShippedDate.Value;
        //    objInvoiceMaster.InvoiceAmount = FinalPrice;
        //    objInvoiceMaster.CGSTPercentage = CGSTPercentage;
        //    objInvoiceMaster.SGSTPercentage = SGSTPercentage;
        //    objInvoiceMaster.CGSTValue = CGSTValue;
        //    objInvoiceMaster.SGSTValue = SGSTValue;
        //    objInvoiceMaster.IsDeleted = false;

        //    XmlDocument doc = new XmlDocument();

        //    XDocument doc1 = XDocument.Parse("<InvoiceMaster></InvoiceMaster>");

        //    XElement xFileRoot = doc1.Descendants("InvoiceMaster").FirstOrDefault();

        //    var jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(objInvoiceMaster);

        //    XmlNode node1 = JsonConvert.DeserializeXmlNode(jsonString, "InvoiceDetails");

        //    XDocument doc2 = XDocument.Parse(node1.OuterXml);

        //    XElement xFileChild = doc2.Descendants("InvoiceDetails").FirstOrDefault();

        //    xFileRoot.Add(xFileChild);

        //    string str = xFileRoot.ToString();

        //    connection.Open();

        //    using (var DeleteCommand = new SqlCommand("Delete from InvoiceMaster where OrderId = " + objInvoiceMaster.OrderId + "", connection))
        //    {
        //        DeleteCommand.ExecuteNonQuery();
        //    }

        //    using (var command = new SqlCommand("Insert into InvoiceMaster (OrderId,InvoiceDate,InvoiceXML,IsDeleted) values (@OrderId,@InvoiceDate,@InvoiceXML,@IsDeleted)", connection))
        //    {
        //        var param1 = new SqlParameter("@OrderId", SqlDbType.Int)
        //        {
        //            Value = objInvoiceMaster.OrderId
        //        };

        //        command.Parameters.Add(param1);

        //        var param2 = new SqlParameter("@InvoiceDate", SqlDbType.DateTime)
        //        {
        //            Value = dtpSellingDate.Value
        //        };

        //        command.Parameters.Add(param2);

        //        var param3 = new SqlParameter("@InvoiceXML", SqlDbType.Xml)
        //        {
        //            Value = str
        //        };

        //        command.Parameters.Add(param3);

        //        var param4 = new SqlParameter("@IsDeleted", SqlDbType.Bit)
        //        {
        //            Value = 0
        //        };

        //        command.Parameters.Add(param4);

        //        int rowsAffected = command.ExecuteNonQuery();
        //    }

        //    CreateDocument(cmbCustomerName.Text.ToString());
        //}

        //private void CreateDocument(string CustomerName)
        //{
        //    try
        //    {
        //        //Create an instance for word app
        //        Microsoft.Office.Interop.Word.Application winword = new Microsoft.Office.Interop.Word.Application();

        //        //Set animation status for word application
        //        winword.ShowAnimation = false;

        //        //Set status for word application is to be visible or not.
        //        winword.Visible = false;

        //        //Create a missing variable for missing value
        //        object missing = System.Reflection.Missing.Value;

        //        //Create a new document
        //        Microsoft.Office.Interop.Word.Document document = winword.Documents.Add(ref missing, ref missing, ref missing, ref missing);

        //        //Add header into the document
        //        foreach (Microsoft.Office.Interop.Word.Section section in document.Sections)
        //        {
        //            Microsoft.Office.Interop.Word.Range headerRange = section.Headers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
        //            headerRange.Fields.Add(headerRange, Microsoft.Office.Interop.Word.WdFieldType.wdFieldPage);
        //            headerRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
        //            headerRange.Font.Color = WdColor.wdColorBrown;
        //            headerRange.Font.Size = 12;
        //            headerRange.Font.Bold = 1;
        //            headerRange.Text = "Customer Name - " + CustomerName.ToString();
        //        }

        //        //Add the footers into the document
        //        foreach (Microsoft.Office.Interop.Word.Section wordSection in document.Sections)
        //        {
        //            Microsoft.Office.Interop.Word.Range footerRange = wordSection.Footers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
        //            footerRange.Font.Color = WdColor.wdColorBrown;
        //            footerRange.Font.Size = 10;
        //            footerRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
        //            footerRange.Text = "Design Patterns Using C# - Educational Example";
        //        }

        //        //adding text to document
        //        document.Content.SetRange(0, 6);

        //        string Para1 = "ORDER NUMBER : " + cmbOrderNumber.Text + "                                                                        Selling Date - " + dtpSellingDate.Value.ToShortDateString() + Environment.NewLine;
        //        Para1 = Para1 + "DEMO AYURVEDIC STORE " + Environment.NewLine + "CONSULTANT" + Environment.NewLine + "DEMO CONSULTANT" + Environment.NewLine + "Mobile Number : 0000000000" + Environment.NewLine;
        //        document.Content.Text = Para1;
        //        document.Content.Font.Color = WdColor.wdColorBrown;
        //        document.Content.Font.Bold = 1;

        //        //Add paragraph with Heading 2 style
        //        Microsoft.Office.Interop.Word.Paragraph para2 = document.Content.Paragraphs.Add(ref missing);
        //        object styleHeading2 = "Heading 2";
        //        para2.Range.set_Style(ref styleHeading2);
        //        para2.Range.Text = "Ayurvedic Products Purchased";
        //        para2.Range.Font.Size = 11;
        //        para2.Range.Font.Bold = 1;
        //        para2.Range.Font.Color = WdColor.wdColorBrown;
        //        para2.Range.Font.Name = "Arial";
        //        para2.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

        //        //rng.Select();
        //        para2.Range.InsertParagraphAfter();

        //        //Create a 5X5 table and insert some dummy record
        //        Table firstTable = document.Tables.Add(para2.Range, dgvBACHPrescription.Rows.Count + 1, 4, ref missing, ref missing);

        //        firstTable.Borders.Enable = 1;
        //        foreach (Row row in firstTable.Rows)
        //        {
        //            //int n = 1;
        //            int m = 0;
        //            foreach (Cell cell in row.Cells)
        //            {
        //                //Header row
        //                if (cell.RowIndex == 1)
        //                {
        //                    if (m == 0)
        //                    {
        //                        cell.Range.Text = "Product Name";
        //                    }
        //                    if (m == 1)
        //                    {
        //                        cell.Range.Text = "Units In Order";
        //                    }
        //                    if (m == 2)
        //                    {
        //                    }
        //                    if (m == 3)
        //                    {
        //                        cell.Range.Text = "Product Price";
        //                    }

        //                    cell.Range.Font.Bold = 1;
        //                    //other format properties goes here
        //                    cell.Range.Font.Name = "verdana";
        //                    cell.Range.Font.Size = 10;
        //                    //cell.Range.Font.ColorIndex = WdColorIndex.wdGray25;                            
        //                    cell.Shading.BackgroundPatternColor = WdColor.wdColorGray25;
        //                    //Center alignment for the Header cells
        //                    cell.VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
        //                    cell.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

        //                }
        //                //Data row
        //                else
        //                {

        //                }

        //                //n++;
        //                m++;
        //            }
        //        }

        //        int UnitsInOrder = 0;

        //        Double UnitPrice = 0;

        //        Double ProductPrice = 0;

        //        Double RecurringProductPrice = 0;

        //        Double InvoiceAmount = 0;

        //        foreach (Row row in firstTable.Rows)
        //        {

        //            foreach (Cell cell in row.Cells)
        //            {
        //                if (cell.RowIndex > 1)
        //                {
        //                    if (cell.ColumnIndex == 1)
        //                    {
        //                        cell.Range.Text = dgvBACHPrescription[1, cell.RowIndex - 2].Value.ToString();
        //                    }
        //                    if (cell.ColumnIndex == 2)
        //                    {
        //                        cell.Range.Text = dgvBACHPrescription[3, cell.RowIndex - 2].Value.ToString();

        //                        UnitsInOrder = Convert.ToInt32(dgvBACHPrescription[3, cell.RowIndex - 2].Value.ToString());
        //                    }
        //                    if (cell.ColumnIndex == 3)
        //                    {
        //                        cell.Range.Text = dgvBACHPrescription[5, cell.RowIndex - 2].Value.ToString();

        //                        UnitPrice = Convert.ToDouble(dgvBACHPrescription[5, cell.RowIndex - 2].Value.ToString());
        //                    }
        //                    if (cell.ColumnIndex == 4)
        //                    {
        //                        ProductPrice = UnitsInOrder * UnitPrice;

        //                        RecurringProductPrice = RecurringProductPrice + ProductPrice;

        //                        InvoiceAmount = InvoiceAmount + ProductPrice;

        //                        cell.Range.Text = ProductPrice.ToString();
        //                    }
        //                }

        //            }

        //            //n++;

        //        }

        //        Double OriginalRecurringPrice = 0;

        //        firstTable.Rows.Add();

        //        Row rowNew = firstTable.Rows[firstTable.Rows.Count];

        //        foreach (Cell cell in rowNew.Cells)
        //        {
        //            if (cell.RowIndex > 1)
        //            {
        //                if (cell.ColumnIndex == 1)
        //                {
        //                    cell.Range.Text = "CGST Percentage";
        //                }
        //                if (cell.ColumnIndex == 2)
        //                {
        //                    cell.Range.Text = Convert.ToDouble(txtCGST.Text).ToString();
        //                }
        //                if (cell.ColumnIndex == 3)
        //                {
        //                    cell.Range.Text = "CGST Value";

        //                }
        //                if (cell.ColumnIndex == 4)
        //                {
        //                    OriginalRecurringPrice = RecurringProductPrice;

        //                    Double CGSTValue = Convert.ToDouble(txtCGST.Text);

        //                    RecurringProductPrice = CGSTValue * (RecurringProductPrice / 100);

        //                    InvoiceAmount = InvoiceAmount + RecurringProductPrice;

        //                    cell.Range.Text = RecurringProductPrice.ToString();
        //                }
        //            }

        //        }

        //        firstTable.Rows.Add();

        //        rowNew = firstTable.Rows[firstTable.Rows.Count];

        //        foreach (Cell cell in rowNew.Cells)
        //        {
        //            if (cell.RowIndex > 1)
        //            {
        //                if (cell.ColumnIndex == 1)
        //                {
        //                    cell.Range.Text = "SGST Percentage";
        //                }
        //                if (cell.ColumnIndex == 2)
        //                {
        //                    cell.Range.Text = Convert.ToDouble(txtSGST.Text).ToString();
        //                }
        //                if (cell.ColumnIndex == 3)
        //                {
        //                    cell.Range.Text = "SGST Value";

        //                }
        //                if (cell.ColumnIndex == 4)
        //                {
        //                    Double SGSTValue = Convert.ToDouble(txtSGST.Text);

        //                    OriginalRecurringPrice = SGSTValue * (OriginalRecurringPrice / 100);

        //                    InvoiceAmount = InvoiceAmount + OriginalRecurringPrice;

        //                    cell.Range.Text = OriginalRecurringPrice.ToString();
        //                }
        //            }

        //        }

        //        firstTable.Rows.Add();

        //        rowNew = firstTable.Rows[firstTable.Rows.Count];

        //        foreach (Cell cell in rowNew.Cells)
        //        {
        //            if (cell.RowIndex > 1)
        //            {
        //                if (cell.ColumnIndex == 3)
        //                {
        //                    cell.Range.Text = "Invoice Amount";

        //                }
        //                if (cell.ColumnIndex == 4)
        //                {
        //                    cell.Range.Text = InvoiceAmount.ToString();
        //                }
        //            }

        //        }

        //        //Save the document

        //        document.SpellingChecked = true;
        //        document.ShowSpellingErrors = false;
        //        document.SaveAs2(ref filename);
        //        document.Close(ref missing, ref missing, ref missing);
        //        document = null;
        //        winword.Quit(ref missing, ref missing, ref missing);
        //        winword = null;

        //        using (new BoldMessageBox(this))
        //        {
        //            MessageBox.Show("Report is generated Successfully.          ");
        //        }

        //        System.Diagnostics.Process.Start(filename.ToString());

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //        GC.Collect();

        //    }
        //}

        //private void cmdGeneratePrescription_Click(object sender, EventArgs e)
        //{

        //}

        //private void frmMedicinePrescription_Load(object sender, EventArgs e)
        //{

        //}
    }

}

        
