using BACHFLOWERXML.BaseClassFiles;
using BACHFLOWERXML.MedicineBaseClassFiles;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.Serialization;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace BACHFLOWERXML
{
    public partial class BACHDoctorsMaster : Form
    {

        DoctorConsultingSlot slot = new DoctorConsultingSlot();

        DataSet dsPopulateGrid = new DataSet();

        private Boolean PopulateFlag = false;

        private Boolean ComboPopulateFlag = false;

        private Boolean AddNewRecord = false;

        private Boolean ClearEntriesFlag = false;

        public static Bitmap AssignImage;

        public DOCTORMASTER objDoctorMaster;

        public static string OpenFileName;

        public static bool EnableDisableSelectRecord = false;

        public static int ProductComboSelectedIndex = 0;

        public string AssignedDosageTime;

        public int AssignedDosageIndex;

        private DateTime answer;

        LinkedList<Employee> objEmp = new LinkedList<Employee>();

        LinkedList<Designation> objDesig = new LinkedList<Designation>();

        SqlConnection conn = new SqlConnection(); 

        public FileReader objConn = new FileReader();
        public BACHDoctorsMaster()
        {
            InitializeComponent();
        }

        public class Employee
        {
            public static void SerializeObjectToXml(Employee obj, string filePath)
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Employee));
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, obj);
                }
            }

            public int EmpId { get; set; }
            public string EmpName { get; set; }
            public LinkedList<Designation> objDesig { get; set; }
        }

        public class Designation
        {
            public int DesigId { get; set; }
            public string DesigDescription { get; set; }
        }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            System.Windows.Forms.ComboBox comboBox = sender as System.Windows.Forms.ComboBox;
            if (comboBox != null)
            {
                // Get the selected value
                object selectedValue = comboBox.SelectedValue; // Or comboBox.SelectedItem, comboBox.Text

                // Access the DataGridView cell that is being edited
                DataGridViewComboBoxCell currentCell = dgvDoctorMaster.CurrentCell as DataGridViewComboBoxCell;

                if (currentCell != null)
                {
                    // Update the cell's value (optional, as the ComboBox usually updates it automatically)
                    // currentCell.Value = selectedValue;

                    // Perform other actions based on the selected value
                    // Example: Update another cell in the same row
                    // dgv.Rows[dgv.CurrentCell.RowIndex].Cells["OtherColumnName"].Value = "New Value";
                }
            }
        }
        private void BACHDoctorsMaster_Load(object sender, EventArgs e)
        {
            conn.ConnectionString = objConn.ReadConnectionString();

            conn.Open();    
            
            Employee emp = new Employee();

            emp.EmpId = 1;

            emp.EmpName = "Rama";


            Designation designation = new Designation();

            designation.DesigId = 1;

            designation.DesigDescription = "Manager";

            emp.objDesig = new LinkedList<Designation>();

            emp.objDesig.AddLast(designation);

            objEmp.AddLast(emp);

            cmdSelect1.Enabled = false;
            
            cmdDeleteCellEntry.Enabled = false;

            if (cmbDoctorsName.Items.Count > 0)
            {
                cmdSaveNewRecord.Enabled = true;
            }
            else
            {
                cmdSaveNewRecord.Enabled = false;
            }

            //ConstructXMLNew();

            dgvDoctorMaster.MultiSelect = false;

            dgvDoctorMaster.SelectionMode = DataGridViewSelectionMode.CellSelect;

            cmdSelect1.Enabled = false;

            cmdFirstRecord.Enabled = false;

            cmdNextRecord.Enabled = false;

            cmdPrevRecord.Enabled = false;

            cmdLastRecord.Enabled = false;

            //cmbDoctorsName.SelectedIndex = 0;

            cmbHour.Items.Add(0);

            cmbHour.Items.Add(1);

            cmbHour.Items.Add(2);

            cmbHour.Items.Add(3);

            cmbHour.Items.Add(4);

            cmbHour.Items.Add(5);

            cmbHour.Items.Add(6);

            cmbHour.Items.Add(7);

            cmbHour.Items.Add(8);

            cmbHour.Items.Add(9);

            cmbHour.Items.Add(10);

            cmbHour.Items.Add(11);

            cmbHour.Items.Add(12);

            cmbHour.Items.Add(13);

            cmbHour.Items.Add(14);

            cmbHour.Items.Add(15);

            cmbHour.Items.Add(16);

            cmbHour.Items.Add(17);

            cmbHour.Items.Add(18);

            cmbHour.Items.Add(19);

            cmbHour.Items.Add(20);

            cmbHour.Items.Add(21);

            cmbHour.Items.Add(22);

            cmbHour.Items.Add(23);

            cmbHour.Items.Add(24);

            cmbHour.SelectedIndex = 0;

            cmbMinute.Items.Add(0);

            cmbMinute.Items.Add("1");

            cmbMinute.Items.Add("5");

            cmbMinute.Items.Add("10");

            cmbMinute.Items.Add("15");

            cmbMinute.Items.Add("20");

            cmbMinute.Items.Add("25");

            cmbMinute.Items.Add("30");

            cmbMinute.Items.Add("35");

            cmbMinute.Items.Add("40");

            cmbMinute.Items.Add("45");

            cmbMinute.Items.Add("50");

            cmbMinute.Items.Add("55");

            cmbMinute.Items.Add("60");

            cmbMinute.SelectedIndex = 0;

            PopulateDataGridColumns();

            foreach (DataGridViewColumn col in dgvDoctorMaster.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                col.HeaderCell.Style.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Pixel);

                dgvDoctorMaster.RowHeadersWidth = 150;

            }

            Font selectedFont = new Font(this.Font, FontStyle.Bold);

            dgvDoctorMaster.Font = selectedFont;

            PopulateFlowerValues();

            cmdAddNewRecord.Enabled = true;

            ComboPopulateFlag = false;

            if (ComboPopulateFlag == false && cmbDoctorsName.Text.Trim() != "")
            {
                cmdSelect1.Enabled = true;

            }
            else
            {
                cmdSelect1.Enabled = false;
            }

            cmbDoctorsName_SelectedIndexChanged(sender, e);

            //cmdCancelNewConsultation.Enabled = true;

            dgvDoctorMaster.Refresh();

            cmdAddNewRecord.Enabled = true;

            //cmdAddNewConsultation.Enabled = true;

            //cmdAddNewConsultation.Enabled = false;

            //cmdCancelNewConsultation.Enabled = true;

            //cmdCancelNewConsultation.Enabled = false;

            dgvDoctorMaster.EditMode = DataGridViewEditMode.EditOnEnter;

            //dtpConsultingDate.Enabled = false;
        }

        private void PopulateFlowerValues()
        {
            if (dsPopulateGrid.Tables.Count > 0)
            {
                dsPopulateGrid.Tables[0].Rows.Clear();
            }

            string sql = " SELECT Distinct DoctorId,DoctorName FROM DoctorMaster order by DoctorId,DoctorName";

            dsPopulateGrid = new DataSet();

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            int ReadCount = 0;

            List<KeyValuePair<int, string>> loFormat = new List<KeyValuePair<int, string>>();

            for (int i = 0; i < dsPopulateGrid.Tables["FlowerDetails"].Rows.Count; i++)
            {
                loFormat.Add(new KeyValuePair<int, string>(Convert.ToInt32(dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["DoctorId"].ToString()), dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["DoctorName"].ToString()));
            }

            ComboPopulateFlag = true;

            if (loFormat.Count > 0)
            {
                cmbDoctorsName.DataSource = new BindingSource(loFormat, null);
                cmbDoctorsName.DisplayMember = "Value";
                cmbDoctorsName.ValueMember = "Key";

                cmdAddNewConsultation.Enabled = true;

                ComboPopulateFlag = false;

            }

            //cmbDoctorsName.SelectedIndex = 0;

            //cmbDoctorsName.SelectedIndex = cmbDoctorsName.FindStringExact(txtDoctorsName.Text);
        }

        
        private void PopulateDataGridColumns()
        {
            //dgvDoctorMaster.Columns.Add("Slot1", "Slot1");

            //dgvDoctorMaster.Columns.Add("Slot2", "Slot2");

            //dgvDoctorMaster.Columns.Add("Slot3", "Slot3");

            //dgvDoctorMaster.Columns.Add("Slot4", "Slot4");

            //dgvDoctorMaster.Columns.Add("Slot5", "Slot5");

            //dgvDoctorMaster.Columns.Add("Slot6", "Slot6");

            //dgvDoctorMaster.Columns.Add("Slot7", "Slot7");

            //dgvDoctorMaster.Columns.Add("Slot8", "Slot8");

            //dgvDoctorMaster.Columns.Add("Slot9", "Slot9");

            //dgvDoctorMaster.Columns.Add("Slot10", "Slot10");

            // Assuming 'dataGridView1' is the name of your DataGridView control

            // Create a new DataGridViewCheckBoxColumn

            for (int i = 0; i < dgvDoctorMaster.Columns.Count; i++)
            {
                dgvDoctorMaster.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;

                DataGridViewColumn column = dgvDoctorMaster.Columns[i];

                column.Width = 70;

                //dgvDoctorMaster.Rows
            }

            DataGridViewCheckBoxColumn col = new DataGridViewCheckBoxColumn();

            col.HeaderText = "Is Deleted";

            dgvDoctorMaster.Columns.Add(col);

            col.TrueValue = 1;

            col.FalseValue = 0;

            col.ThreeState = false;

            col.FlatStyle = FlatStyle.Popup;

            // For the entire DataGridView

            dgvDoctorMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvDoctorMaster.AllowUserToAddRows = false;

            dgvDoctorMaster.ScrollBars = ScrollBars.Both;

        }
        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        
        private void cmbDoctorsName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboPopulateFlag == true || cmbDoctorsName.SelectedItem == null)
            {
                return;
            }

            AddNewRecord = false;

            cmdSaveNewRecord.Enabled = true;

            cmdFirstRecord.Enabled = true;

            cmdNextRecord.Enabled = true;

            cmdPrevRecord.Enabled = true;

            cmdLastRecord.Enabled = true;

            int selectedKey = ((KeyValuePair<int, string>)cmbDoctorsName.SelectedItem).Key;

            string sql = " SELECT Distinct DoctorId,DoctorName,ConsultingDate FROM DoctorMaster order by DoctorId,DoctorName,ConsultingDate";

            dsPopulateGrid = new DataSet();

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sql

            DateTime HeaderCell1 = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[0]["ConsultingDate"].ToString());

            string HeaderCellValue = HeaderCell1.ToShortDateString();

            answer = Convert.ToDateTime(HeaderCellValue);

            DateTime HeaderCell = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[0]["ConsultingDate"].ToString());

            DateTime SubDate = Convert.ToDateTime(answer);

            string subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

            sql = " Select * from DoctorMaster  where DoctorId = " + selectedKey + ""; // and CAST(ConsultingDate AS DATE) = '" + subs + "'";

            dsPopulateGrid = new DataSet();

            dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (dsPopulateGrid.Tables[0].Rows.Count > 0)
            {
                txtDoctorsName.Text = dsPopulateGrid.Tables[0].Rows[0]["DoctorName"].ToString();

                txtSpecializations.Text = dsPopulateGrid.Tables[0].Rows[0]["Specialization"].ToString();

                dtpConsultingDate.Text = dsPopulateGrid.Tables[0].Rows[0]["ConsultingDate"].ToString();

                //answer = Convert.ToDateTime(dtpConsultingDate.Text);

                //if (dsPopulateGrid.Tables[0].Rows[0]["IsDeleted"].ToString() == "True")
                //{
                //    chkIsDeleted.Checked = true;
                //}
                //else
                //{
                //    chkIsDeleted.Checked = false;
                //}
 
                DataSet dsFilteredValues = new DataSet();

                if (dsPopulateGrid.Tables[0].Rows[0]["ConsultingSlot"].ToString() == "")
                {
                    dgvDoctorMaster.Rows.Clear();
                    cmdSelect1.Enabled = false;
                    cmdDeleteCellEntry.Enabled = false;

                    return;
                }

                dgvDoctorMaster.Rows.Clear();

                cmdSelect1.Enabled = false;

                cmdDeleteCellEntry.Enabled = false;

                sql = "Select ConsultingSlot from DoctorMaster where doctorId = " + selectedKey;

                DataSet PopulateDoctorMaster = new DataSet();

                SqlDataAdapter dadapter1 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                dadapter1.Fill(dsPopulateGrid, "DoctorMaster");

                for (int k = 0; k < dsPopulateGrid.Tables[0].Rows.Count; k++)
                {
                    StringReader sr2 = new StringReader(dsPopulateGrid.Tables[0].Rows[k]["ConsultingSlot"].ToString());

                    DateTime HeaderCell2 = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[k]["ConsultingDate"].ToString());

                    string HeaderCellValue2 = HeaderCell2.ToShortDateString();

                    answer = Convert.ToDateTime(HeaderCellValue2);

                    dgvDoctorMaster.Rows.Add();

                    dgvDoctorMaster.Rows[k].HeaderCell.Value = HeaderCellValue2.ToString();

                    DataSet dsFillGrid = new DataSet();

                    dsFillGrid.ReadXml(sr2);

                    //for (int j = 0; j < dsFilteredValues.Tables[0].Rows.Count; j++)
                    //{

                    //string LoopResult = dsPopulateGrid.Tables[0].Rows[k]["ConsultingSlot"].ToString();

                    //XmlDocument document = new XmlDocument();

                    //document.LoadXml(LoopResult);                    

                    dgvDoctorMaster.Rows[k].Cells[0].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot1"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[1].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot2"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[2].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot3"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[3].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot4"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[4].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot5"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[5].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot6"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[6].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot7"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[7].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot8"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[8].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot9"].ToString();

                    dgvDoctorMaster.Rows[k].Cells[9].Value = dsFillGrid.Tables[0].Rows[0]["ConsultingSlot10"].ToString();

                    if (dsPopulateGrid.Tables[0].Rows[k]["IsDeleted"].ToString() == "False")
                    { 
                        dgvDoctorMaster.Rows[k].DefaultCellStyle.BackColor = Color.White;

                        dgvDoctorMaster.Rows[k].Cells[10].Value = "false";
                    }
                    else if (dsPopulateGrid.Tables[0].Rows[k]["IsDeleted"].ToString() == "True" && dgvDoctorMaster.Rows[k].DefaultCellStyle.BackColor != Color.LightGreen)
                    {
                        dgvDoctorMaster.Rows[k].DefaultCellStyle.BackColor = Color.Red;

                        dgvDoctorMaster.Rows[k].Cells[10].Value = "true";

                    }

                    if (dgvDoctorMaster.Rows.Count > 0)
                    {
                        cmdSelect1.Enabled = true;
                        cmdDeleteCellEntry.Enabled = true;

                        cmdAddNewConsultation.Enabled = true;
                    }

                }

            }

            
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmbDoctorsName.Visible = false;
            txtDoctorsName.Focus();

            txtDoctorsName.Text = "";

            dtpConsultingDate.Enabled = false;
            dtpConsultingDate.Value = DateTime.Now;

            cmdAddNewRecord.Enabled = false;
            cmdCancelNewConsultation.Enabled = false;

            cmdFirstRecord.Enabled = false;
            cmdLastRecord.Enabled = false;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = false;

            cmdCancelNewDoctor.Enabled = true;
            cmdSaveNewRecord.Enabled = true;
            cmdAddNewConsultation.Enabled = false;

            cmdSelect1.Enabled = false;

            cmdDeleteCellEntry.Enabled = false;

            AddNewRecord = true;

            dgvDoctorMaster.Rows.Clear();

            cmbHour.Enabled = false;
            cmbMinute.Enabled = false;

        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbDoctorsName.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
            cmdNextRecord.Enabled = true;

            if (dgvDoctorMaster.Rows.Count > 0)
            {
                dgvDoctorMaster.Rows[0].Selected = true;
            }
        }


        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (cmbDoctorsName.Items.Count > 1 && cmbDoctorsName.SelectedIndex < cmbDoctorsName.Items.Count - 1)
            {
                cmbDoctorsName.SelectedIndex = cmbDoctorsName.SelectedIndex + 1;
                if (cmbDoctorsName.SelectedIndex == cmbDoctorsName.Items.Count - 1)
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
            if (cmbDoctorsName.Items.Count > 1 && cmbDoctorsName.SelectedIndex > 0)
            {
                cmbDoctorsName.SelectedIndex = cmbDoctorsName.SelectedIndex - 1;
                if (cmbDoctorsName.SelectedIndex == 0)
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
            cmbDoctorsName.SelectedIndex = cmbDoctorsName.Items.Count - 1;
            cmdNextRecord.Enabled = false;
            cmdPrevRecord.Enabled = true;
            //dgvDoctorMaster.Rows[cmbDoctorsName.Items.Count - 1].Selected = true;
        }

        private void dgvDoctorMaster_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            this.dgvDoctorMaster.RefreshEdit();
        }

        private long GenerateDoctorId(bool NewRecord)
        {
            int GeneratedDoctorId;

            string sql = "Select count(distinct(DoctorId)) as DistinctId from DoctorMaster";

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            DataSet ds = new DataSet();

            dadapter.Fill(ds, "DoctorMaster"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (cmbDoctorsName.Items.Count == 0)
            {
                GeneratedDoctorId = 1;

                return GeneratedDoctorId;
            }

            if (NewRecord == true)
            {
                GeneratedDoctorId = Convert.ToInt32(ds.Tables[0].Rows[0]["DistinctId"].ToString()) + 1;
            }
            else
            {
                GeneratedDoctorId = Convert.ToInt32(ds.Tables[0].Rows[0]["DistinctId"].ToString());
            }

            return GeneratedDoctorId;
        }
        private bool ControlDataValidation()
        {
            //GenerateDoctorId(AddNewRecord);

            using (new BoldMessageBox(this))
            {
                if (txtDoctorsName.Text.ToString().Trim() == "")
                {
                    MessageBox.Show("Doctors Name cannot be Blank.", "Validation", MessageBoxButtons.OK);
                    return false;
                }
                if (txtSpecializations.Text.ToString().Trim() == "")
                {
                    MessageBox.Show("Specialization Description cannot be Blank.", "Validation", MessageBoxButtons.OK);
                    return false;
                }
                if (dtpConsultingDate.Text.ToString() == "")
                {
                    MessageBox.Show("Consulting Date cannot be Blank.", "Validation", MessageBoxButtons.OK);
                    return false;
                }

            }

            return true;
        }


        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            bool AllowAdd = true;

            AllowAdd = ControlDataValidation();

            if (AllowAdd == false)
            {
                cmdAddNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdCancelNewConsultation.Enabled = false;
                return;
            }

            if (AddNewRecord == true)
            {
                objDoctorMaster = new DOCTORMASTER();

                objDoctorMaster.DoctorsId = GenerateDoctorId(AddNewRecord);
                objDoctorMaster.DoctorsName = txtDoctorsName.Text.ToString();

                ObjectSerializedXMLInsert(objDoctorMaster.DoctorsId, "");

                PopulateFlowerValues();

                cmbDoctorsName.SelectedIndex = 0;

                cmbDoctorsName_SelectedIndexChanged(sender, e);

                cmbDoctorsName.Visible = true;

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("Doctor Information is saved successfully.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvDoctorMaster.Focus();

                AddNewRecord = false;
            }
            else
            {
                if (dgvDoctorMaster.Rows.Count == 0)
                {
                    int DoctorId = (int)cmbDoctorsName.SelectedValue;

                    ObjectSerializedXMLUpdate(DoctorId,"",dtpConsultingDate.Value.ToString());

                    PopulateFlowerValues();

                    cmbDoctorsName.SelectedIndex = cmbDoctorsName.FindStringExact(txtDoctorsName.Text);

                    cmdAddNewRecord.Enabled = true;

                    cmdAddNewConsultation.Enabled = true;

                    cmdCancelNewConsultation.Enabled = false;

                    cmbDoctorsName.Enabled = true;

                    cmdFirstRecord.Enabled = true;

                    cmdNextRecord.Enabled = true;

                    cmdPrevRecord.Enabled = true;

                    cmdLastRecord.Enabled = true;

                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show("Doctor Information is saved successfully.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dgvDoctorMaster.Focus();

                    return;
                }

                slot.ConsultedDate = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].HeaderCell.Value.ToString();

                slot.DoctorsId = (int)cmbDoctorsName.SelectedValue;

                slot.DoctorsName = txtDoctorsName.Text.ToString();

                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot1"].Value == null)
                {
                    slot.ConsultingSlot1 = "";
                }
                else
                {
                    slot.ConsultingSlot1 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot1"].Value.ToString();
                }
                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot2"].Value == null)
                {
                    slot.ConsultingSlot2 = "";
                }
                else
                {
                    slot.ConsultingSlot2 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot2"].Value.ToString();
                }
                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot3"].Value == null)
                {
                    slot.ConsultingSlot3 = "";
                }
                else
                {
                    slot.ConsultingSlot3 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot3"].Value.ToString();
                }

                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot4"].Value == null)
                {
                    slot.ConsultingSlot4 = "";
                }
                else
                {
                    slot.ConsultingSlot4 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot4"].Value.ToString();
                }

                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot5"].Value == null)
                {
                    slot.ConsultingSlot5 = "";
                }
                else
                {
                    slot.ConsultingSlot5 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot5"].Value.ToString();
                }

                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot6"].Value == null)
                {
                    slot.ConsultingSlot6 = "";
                }
                else
                {
                    slot.ConsultingSlot6 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot6"].Value.ToString();
                }
                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot7"].Value == null)
                {
                    slot.ConsultingSlot7 = "";
                }
                else
                {
                    slot.ConsultingSlot7 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot7"].Value.ToString();
                }
                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot8"].Value == null)
                {
                    slot.ConsultingSlot8 = "";
                }
                else
                {
                    slot.ConsultingSlot8 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot8"].Value.ToString();
                }

                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot9"].Value == null)
                {
                    slot.ConsultingSlot9 = "";
                }
                else
                {
                    slot.ConsultingSlot9 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot9"].Value.ToString();
                }
                if (dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot10"].Value == null)
                {
                    slot.ConsultingSlot10 = "";
                }
                else
                {
                    slot.ConsultingSlot10 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot10"].Value.ToString();
                }

                ConstructXML();

                PopulateFlowerValues();

                cmbDoctorsName.SelectedIndex = cmbDoctorsName.FindStringExact(txtDoctorsName.Text);
                
                cmdAddNewRecord.Enabled = true;

                cmdAddNewConsultation.Enabled = true;

                cmdCancelNewConsultation.Enabled = false;

                cmbDoctorsName.Enabled = true;

                cmdFirstRecord.Enabled = true;

                cmdNextRecord.Enabled = true;

                cmdPrevRecord.Enabled = true;

                cmdLastRecord.Enabled = true;

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("Doctor Information is saved successfully.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvDoctorMaster.Focus();

            }
        }

        public void ObjectSerializedXMLInsert(long DoctorId, string str)
        {
            SqlConnection connection = new SqlConnection(objConn.ReadConnectionString());

            connection.Open();

            using (var command = new SqlCommand("Insert into DoctorMaster (DoctorId,DoctorName,ConsultingSlot,Specialization,ConsultingDate,IsDeleted) values (@DoctorId,@DoctorName,@ConsultingSlot,@Specialization,@ConsultingDate,@IsDeleted)", connection))
            {
                var param1 = new SqlParameter("@DoctorId", SqlDbType.BigInt)
                {
                    Value = DoctorId
                };

                command.Parameters.Add(param1);

                var param2 = new SqlParameter("@DoctorName", SqlDbType.VarChar)
                {
                    Value = txtDoctorsName.Text
                };

                command.Parameters.Add(param2);

                var param3 = new SqlParameter("@ConsultingSlot", SqlDbType.Xml)
                {
                    Value = str
                };

                command.Parameters.Add(param3);

                var param4 = new SqlParameter("@Specialization", SqlDbType.VarChar)
                {
                    Value = txtSpecializations.Text
                };

                command.Parameters.Add(param4);

                var param5 = new SqlParameter("@ConsultingDate", SqlDbType.Date)
                {
                    Value = dtpConsultingDate.Text
                };

                command.Parameters.Add(param5);

                var param6 = new SqlParameter("@IsDeleted", SqlDbType.Bit)
                {
                  Value = 0
                };

                command.Parameters.Add(param6);

                int rowsAffected = command.ExecuteNonQuery();

            }
        }

        private string ConstructXML()
        {
            StringBuilder sb = new StringBuilder();

            string str;

            using (StringWriter sw = new StringWriter(sb))
            {
                using (XmlTextWriter xtw = new XmlTextWriter(sw))
                {
                    string ConsultedDate = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].HeaderCell.Value.ToString();

                    //string ConsultedDate = dtpConsultingDate.Value.ToShortDateString();

                    xtw.Formatting = System.Xml.Formatting.Indented;
                    xtw.WriteStartElement("ConsultingDoctorDetails");

                    xtw.WriteAttributeString("DoctorId", cmbDoctorsName.SelectedValue.ToString());
                    xtw.WriteAttributeString("DoctorName", txtDoctorsName.Text.ToString());
                    xtw.WriteAttributeString("Specialization", txtSpecializations.Text.ToString());
                    xtw.WriteAttributeString("ConsultingDate", ConsultedDate.ToString());
                    xtw.WriteAttributeString("ConsultingSlot1", slot.ConsultingSlot1.ToString());
                    xtw.WriteAttributeString("ConsultingSlot2", slot.ConsultingSlot2.ToString());
                    xtw.WriteAttributeString("ConsultingSlot3", slot.ConsultingSlot3.ToString());
                    xtw.WriteAttributeString("ConsultingSlot4", slot.ConsultingSlot4.ToString());
                    xtw.WriteAttributeString("ConsultingSlot5", slot.ConsultingSlot5.ToString());
                    xtw.WriteAttributeString("ConsultingSlot6", slot.ConsultingSlot6.ToString());
                    xtw.WriteAttributeString("ConsultingSlot7", slot.ConsultingSlot7.ToString());
                    xtw.WriteAttributeString("ConsultingSlot8", slot.ConsultingSlot8.ToString());
                    xtw.WriteAttributeString("ConsultingSlot9", slot.ConsultingSlot9.ToString());
                    xtw.WriteAttributeString("ConsultingSlot10", slot.ConsultingSlot10.ToString());

                    xtw.WriteEndElement();

                    str = sb.ToString();

                    string xml = str;

                    int DoctorId = (int)cmbDoctorsName.SelectedValue;

                    Boolean GreenSlot = false;

                    if (dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].DefaultCellStyle.BackColor == Color.LightGreen == true)
                    {
                        GreenSlot = true;
                    }

                    string ReturnXMLFinal = xml;

                    if (GreenSlot == true)
                    {
                        ObjectSerializedXMLGreenRowInsert(DoctorId, ReturnXMLFinal, ConsultedDate);

                        dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].DefaultCellStyle.BackColor = Color.White;

                        GreenSlot = false;
                    }
                    else
                    {
                        ObjectSerializedXMLUpdate(DoctorId, ReturnXMLFinal,ConsultedDate);
                    }

                    //PopulateFlowerValues();

                    return xml;

                }

            }

        }

        private string ConstructXMLNew()
        {
            StringBuilder sb = new StringBuilder();

            string str;

            using (StringWriter sw = new StringWriter(sb))
            {
                using (XmlTextWriter xtw = new XmlTextWriter(sw))
                {
                    xtw.Formatting = System.Xml.Formatting.Indented;
                    
                    xtw.WriteStartElement("EmpDetails");

                    for (int i = 0; i < objEmp.Count; i++)
                    {
                        xtw.WriteAttributeString("EmpId", objEmp.ElementAt(i).EmpId.ToString());
                        xtw.WriteAttributeString("EmpName", objEmp.ElementAt(i).EmpName.ToString());

                        xtw.WriteStartElement("DesigDetails");

                        for (int j = 0; j < objEmp.ElementAt(i).objDesig.Count; j++)
                        {
                            xtw.WriteAttributeString("DesigId", objEmp.ElementAt(i).objDesig.ElementAt(j).DesigId.ToString());
                            xtw.WriteAttributeString("DesigDesc", objEmp.ElementAt(i).objDesig.ElementAt(j).DesigDescription.ToString());
                        }

                        xtw.WriteEndElement();
                    }

                    xtw.WriteEndElement();
                    
                    // Convert the LinkedList to a Dictionary
                    //Dictionary<int, string> EmpDictionary = objEmp.ToDictionary(
                    //    person => person.EmpId,    // Key selector: use the Id property as the dictionary key
                    //    person => person.EmpName
                    //);

                    //// Convert the LinkedList to a Dictionary
                    //Dictionary<int, string> DictDictionary = objDesig.ToDictionary(
                    //    person => person.DesigId,    // Key selector: use the Id property as the dictionary key
                    //    person => person.DesigDescription
                    //);

                    //// Print the dictionary to verify
                    //foreach (var entry in EmpDictionary)
                    //{
                    //    xtw.WriteAttributeString("EmpId",entry.Key.ToString());
                    //    xtw.WriteAttributeString("EmpName", entry.Value.ToString());

                    //    xtw.WriteEndElement();

                    //    //foreach (var entry2 in objEmp.)
                    //    //{
                    //    //    xtw.WriteAttributeString("DesigId", entry2.Key.ToString());
                    //    //    xtw.WriteAttributeString("DesigDesc", entry2.Value.ToString());

                    //    //    xtw.WriteEndElement();

                    //    //}


                    //}

                    str = sb.ToString();

                    string xml = str;

                    return xml;

                }

            }
        }
        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmdAddNewRecord.Enabled = true;

            cmdSaveNewRecord.Enabled = true;

            cmbDoctorsName.Visible = true;

            cmbDoctorsName.Enabled = true;

            //cmbDoctorsName.SelectedIndex = 0;

            if (dgvDoctorMaster.Rows.Count >= 1)
            {
                if (dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].DefaultCellStyle.BackColor == Color.LightGreen)
                {
                    dgvDoctorMaster.Rows.Remove(dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1]);

                }

                if (dgvDoctorMaster.Rows.Count > 0)
                {

                    dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].HeaderCell.Value = answer.AddDays(-1).ToShortDateString();

                    answer = answer.AddDays(-1);

                    dtpConsultingDate.Value = answer;

                    cmdAddNewConsultation.Enabled = true;
                }
            }

            cmdFirstRecord.Enabled = true;

            cmdNextRecord.Enabled = true;

            cmdAddNewConsultation.Enabled = true;

        }

        private void cmdDeleteEntries_Click(object sender, EventArgs e)
        {

            
        }
        public void ObjectSerializedXMLUpdate(long DoctorId, string str, string ConsultingDate)
        {

            DateTime SubDate = Convert.ToDateTime(ConsultingDate);

            string subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

            string sql = "Update DoctorMaster set DoctorName = '" + txtDoctorsName.Text.ToString() + "', Specialization = '" + txtSpecializations.Text.ToString() + "' where DoctorId = " + DoctorId + "";

            ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);

            sql = "Update DoctorMaster set DoctorName = '" + txtDoctorsName.Text.ToString() + "', Specialization = '" + txtSpecializations.Text.ToString() + "',ConsultingSlot = '" + str + "' where DoctorId = " + DoctorId + " and ConsultingDate = '" + subs + "'";

            ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);

            for (int i = 0; i < dgvDoctorMaster.Rows.Count; i++)
            {
                SubDate = Convert.ToDateTime(dgvDoctorMaster.Rows[i].HeaderCell.Value.ToString());

                subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

                if (dgvDoctorMaster.Rows[i].Cells[10].Value != null && dgvDoctorMaster.Rows[i].Cells[10].Value.ToString()== "True")
                {
                    sql = " Update DoctorMaster set IsDeleted = 1";

                    sql = sql + " where DoctorId = " + DoctorId + " and ConsultingDate = '" + subs + "'";
                }
                else
                {
                    sql = " Update DoctorMaster set IsDeleted = 0";

                    sql = sql + " where DoctorId = " + DoctorId + " and ConsultingDate = '" + subs + "'";

                }

                ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);
            }

        }

        public void ExecuteSqlTransaction(string connectionString, string sql)
        {
            using (SqlConnection connection = new SqlConnection(objConn.ReadConnectionString()))
            {
                connection.Open();
                SqlTransaction transaction = null;

                try
                {
                    // Start a local transaction
                    transaction = connection.BeginTransaction();

                    // Create a SqlCommand object
                    SqlCommand command = connection.CreateCommand();

                    // Assign both the transaction object and connection to the Command object
                    command.Connection = connection;
                    command.Transaction = transaction;

                    // Execute the first command within the transaction
                    command.CommandText = sql;
                    command.ExecuteNonQuery();

                    // Attempt to commit the transaction
                    transaction.Commit();
                    Console.WriteLine("Transaction committed successfully.");
                }
                catch (Exception ex)
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    // Attempt to roll back the transaction if an error occurs
                    try
                    {
                        if (transaction != null)
                        {
                            transaction.Rollback();
                            Console.WriteLine("Transaction rolled back.");
                        }
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine("Rollback error: " + rollbackEx.Message);
                    }
                }
            }
        }

        public void ObjectSerializedXMLGreenRowInsert(long DoctorId, string str, string ConsultingDate)
        {

            DateTime FormatDate = Convert.ToDateTime(ConsultingDate.ToString());

            string SubDate = FormatDate.Year.ToString() + "-" + FormatDate.Month.ToString() + "-" + FormatDate.Day.ToString();

            string sql = "DELETE FROM DoctorMaster WHERE CAST(ConsultingDate AS DATE) = '" +  SubDate + "' and DoctorId = " + DoctorId + "";

            ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);

            sql = "Insert into DoctorMaster (DoctorId,DoctorName,ConsultingSlot,ConsultingDate,Specialization,IsDeleted)";

            sql = sql + " values (" + DoctorId + ",'" + txtDoctorsName.Text + "','" + str + "','" + SubDate + "','" + txtSpecializations.Text + "'," + 0 + ")";

            ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);
            

        }
        
        private void cmdSelect1_Click(object sender, EventArgs e)
        {
            List<DOCTORMASTER> list = new List<DOCTORMASTER>();

            int RowIndex = dgvDoctorMaster.CurrentCell.RowIndex;

            dgvDoctorMaster.Rows[RowIndex].Cells[dgvDoctorMaster.CurrentCell.ColumnIndex].Value = cmbHour.Text.Trim() + ":" + cmbMinute.Text.Trim();

            dgvDoctorMaster.CommitEdit(DataGridViewDataErrorContexts.Commit);

            slot.ConsultedDate = dgvDoctorMaster.Rows[RowIndex].HeaderCell.Value.ToString();

            slot.DoctorsId = (int)cmbDoctorsName.SelectedValue;

            slot.DoctorsName = txtDoctorsName.Text.ToString();

            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot1"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot1"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot1 = "";
            }
            else
            {
                slot.ConsultingSlot1 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot1"].Value.ToString();
            }
            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot2"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot2"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot2 = "";
            }
            else
            {
                slot.ConsultingSlot2 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot2"].Value.ToString();
            }
            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot3"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot3"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot3 = "";
            }
            else
            {
                slot.ConsultingSlot3 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot3"].Value.ToString();
            }

            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot4"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot4"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot4 = "";
            }
            else
            {
                slot.ConsultingSlot4 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot4"].Value.ToString();
            }

            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot5"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot5"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot5 = "";
            }
            else
            {
                slot.ConsultingSlot5 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot5"].Value.ToString();
            }

            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot6"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot6"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot6 = "";
            }
            else
            {
                slot.ConsultingSlot6 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot6"].Value.ToString();
            }
            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot7"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot7"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot7 = "";
            }
            else
            {
                slot.ConsultingSlot7 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot7"].Value.ToString();
            }
            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot8"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot8"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot8 = "";
            }
            else 
            {
                slot.ConsultingSlot8 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot8"].Value.ToString(); 
            }

            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot9"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot9"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot9 = "";
            }
            else
            {
                slot.ConsultingSlot9 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot9"].Value.ToString();
            }
            if (dgvDoctorMaster.Rows[RowIndex].Cells["Slot10"].Value == null || dgvDoctorMaster.Rows[RowIndex].Cells["Slot10"].Value.ToString() == "0:0")
            {
                slot.ConsultingSlot10 = "";
            }
            else
            {
                slot.ConsultingSlot10 = dgvDoctorMaster.Rows[RowIndex].Cells["Slot10"].Value.ToString();
            }

            ConstructXML();

            PopulateFlowerValues();

            cmbDoctorsName.SelectedIndex = cmbDoctorsName.FindStringExact(txtDoctorsName.Text);
        }
        private void cmdAddNewConsultation_Click(object sender, EventArgs e)
        {
            if (cmbDoctorsName.Text.Trim() == "")
            {
                cmdSelect1.Enabled = false;
                cmdDeleteCellEntry.Enabled = false;
                return;
            }

            if (dgvDoctorMaster.Rows.Count == 0)
            {
                dtpConsultingDate.Value = DateTime.Now;

                answer = Convert.ToDateTime(dtpConsultingDate.Value);

                dgvDoctorMaster.Rows.Add();
            }

            else if (dgvDoctorMaster.Rows.Count >= 1)
            {
                dgvDoctorMaster.Rows.Add();

                answer = answer.AddDays(1);

                //answer = Convert.ToDateTime(dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].HeaderCell.Value.ToString());
            }
            
            if (dgvDoctorMaster.Rows.Count > 0)
            {
                //answer = answer.AddDays(1);

                dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].HeaderCell.Value = answer.ToShortDateString(); 

                dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightGreen;

                dtpConsultingDate.Text = answer.ToShortDateString();

                dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].Cells[0].Value = "0:0";

                dgvDoctorMaster.CurrentCell = dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1].Cells[0];


            }

            //ObjectSerializedXMLGreenRowInsert(Convert.ToInt64(cmbDoctorsName.SelectedValue),DateInsert,answer.ToShortDateString());

            cmdFirstRecord.Enabled = false;

            cmdNextRecord.Enabled = false;

            cmdPrevRecord.Enabled = false;

            cmdLastRecord.Enabled = false;

            cmdCancelNewDoctor.Enabled = false;

            cmdCancelNewConsultation.Enabled = true;

            cmdAddNewRecord.Enabled = false;

            cmdSaveNewRecord.Enabled = true;

            cmdSelect1.Enabled = true;

            cmdDeleteCellEntry.Enabled = true;

            cmbHour.Enabled = true;

            cmbMinute.Enabled = true;
        }

        private void cmdCancelNewDoctor_Click(object sender, EventArgs e)
        {
            Font selectedFont = new Font(this.Font, FontStyle.Bold);

            dgvDoctorMaster.Font = selectedFont;

            PopulateFlowerValues();

            cmdAddNewRecord.Enabled = true;

            cmbDoctorsName.Visible = true;
            
            cmdSelect1.Enabled = true;

            cmbDoctorsName.SelectedIndex = 0;

            cmbDoctorsName_SelectedIndexChanged(sender, e);

            cmdCancelNewConsultation.Enabled = true;

            dgvDoctorMaster.Refresh();

            cmdAddNewRecord.Enabled = true;

            cmdSaveNewRecord.Enabled = true;

            
            cmdCancelNewConsultation.Enabled = false;

            cmdCancelNewConsultation.Enabled = true;

            cmdAddNewConsultation.Enabled = false;

            cmdAddNewConsultation.Enabled = true;

            if (cmbDoctorsName.Items.Count == 0)
            {
                cmdSelect1.Enabled = false;
            }

            if (cmbDoctorsName.Items.Count > 0)
            {
                cmdSaveNewRecord.Enabled = true;
            }
            else
            {
                cmdSaveNewRecord.Enabled = false;
            }

        }

        private void dgvDoctorMaster_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //cmbHour.Text = "";

            //cmbMinute.Text = "";

            if (dgvDoctorMaster.Rows[e.RowIndex].HeaderCell.Value != null)
            {
                dtpConsultingDate.Text = dgvDoctorMaster.Rows[e.RowIndex].HeaderCell.Value.ToString();
            }

        }

        private void dgvDoctorMaster_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the edited column is your ComboBox column
            if (e.ColumnIndex == 12) // Replace with your column index
            {
                // Retrieve the editing control if it's still available (it might not be if focus moved quickly)
                System.Windows.Forms.ComboBox comboBox = dgvDoctorMaster.EditingControl as System.Windows.Forms.ComboBox;
                if (comboBox != null)
                {
                    comboBox.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
                }
            }
        }

        private void dgvDoctorMaster_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            // Check if the current column is your ComboBox column
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 12) // Replace with your column index
            {
                System.Windows.Forms.ComboBox comboBox = e.Control as System.Windows.Forms.ComboBox;
                if (comboBox != null)
                {
                    // Unsubscribe to prevent multiple subscriptions if the control is reused
                    comboBox.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
                    // Subscribe to the SelectedIndexChanged event
                    comboBox.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
                }
            }
        }

        private void dgvDoctorMaster_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // Check if the current cell is a DataGridViewCheckBoxCell
            if (dgvDoctorMaster.IsCurrentCellDirty && dgvDoctorMaster.CurrentCell is DataGridViewCheckBoxCell)
            {
                // Commit the edit immediately to trigger CellValueChanged
                dgvDoctorMaster.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvDoctorMaster_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 10)
            {

                //DataGridViewCheckBoxCell checkCell = this.dgvDoctorMaster.CurrentCell as DataGridViewCheckBoxCell;

                //if (cell != null && !cell.ReadOnly)
                {
                    //cell.Value = ((bool)cell.Value);

                    DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)dgvDoctorMaster.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    // Get the boolean value of the checkbox
                    bool isChecked = Convert.ToBoolean(checkCell.Value);

                    if (isChecked)
                    {
                        checkCell.Value = Convert.ToBoolean(checkCell.FalseValue);
                    }
                    else
                    {
                        checkCell.Value = Convert.ToBoolean(checkCell.TrueValue);
                    }

                    this.dgvDoctorMaster.RefreshEdit();
                    this.dgvDoctorMaster.NotifyCurrentCellDirty(true);
                }
            }
        }

        private void dgvDoctorMaster_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 10)
            {
                // Ensure the event is for the correct column (replace "YourCheckBoxColumnName" with your actual column name or index)
                if (e.ColumnIndex == dgvDoctorMaster.Columns[10].Index)
                {
                    // Get the DataGridViewCheckBoxCell
                    DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)dgvDoctorMaster.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    // Get the boolean value of the checkbox
                    bool isChecked = Convert.ToBoolean(checkCell.Value);

                    // Perform actions based on the checkbox state
                    if (isChecked && dgvDoctorMaster.Rows[e.RowIndex].DefaultCellStyle.BackColor != Color.LightGreen)
                    {
                        dgvDoctorMaster.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;

                    }
                    else if (isChecked == true) 
                    {
                        //dgvDoctorMaster.Rows.Remove(dgvDoctorMaster.Rows[dgvDoctorMaster.Rows.Count - 1]);

                        cmbDoctorsName_SelectedIndexChanged(sender, e);

                        dgvDoctorMaster.RefreshEdit();

                    }
                    else if (isChecked == false)
                    {
                        dgvDoctorMaster.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }

        private void cmdDeleteCellEntry_Click(object sender, EventArgs e)
        {

            ClearEntriesFlag = true;

            slot = new DoctorConsultingSlot();

            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 0)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot1"].Value = "";

                slot.ConsultingSlot1 = "";
            }
            else
            {
                slot.ConsultingSlot1 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot1"].Value.ToString();
            }

            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 1)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot2"].Value = "";

                slot.ConsultingSlot2 = "";
            }
            else
            {
                slot.ConsultingSlot2 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot2"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 2)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot3"].Value = "";

                slot.ConsultingSlot3 = "";
            }
            else
            {
                slot.ConsultingSlot3 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot3"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 3)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot4"].Value = "";

                slot.ConsultingSlot4 = "";
            }
            else
            {
                slot.ConsultingSlot4 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot4"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 4)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot5"].Value = "";

                slot.ConsultingSlot5 = "";
            }
            else
            {
                slot.ConsultingSlot5 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot5"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 5)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot6"].Value = "";

                slot.ConsultingSlot6 = "";
            }
            else
            {
                slot.ConsultingSlot6 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot6"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 6)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot7"].Value = "";

                slot.ConsultingSlot7 = "";
            }
            else
            {
                slot.ConsultingSlot7 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot7"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 7)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot8"].Value = "";

                slot.ConsultingSlot8 = "";
            }
            else
            {
                slot.ConsultingSlot8 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot8"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 8)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot9"].Value = "";

                slot.ConsultingSlot9 = "";
            }
            else
            {
                slot.ConsultingSlot9 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot9"].Value.ToString();
            }
            if (dgvDoctorMaster.CurrentCell.ColumnIndex == 9)
            {
                dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot10"].Value = "";

                slot.ConsultingSlot10 = "";
            }
            else
            {
                slot.ConsultingSlot10 = dgvDoctorMaster.Rows[dgvDoctorMaster.CurrentRow.Index].Cells["Slot10"].Value.ToString();
            }

            dgvDoctorMaster.CommitEdit(DataGridViewDataErrorContexts.Commit);

            dgvDoctorMaster.Refresh();

            ConstructXML();

            PopulateFlowerValues();

            string DoctorName = txtDoctorsName.Text;

            cmbDoctorsName_SelectedIndexChanged(sender, e);

            cmbDoctorsName.SelectedIndex = cmbDoctorsName.FindStringExact(DoctorName);

            dgvDoctorMaster.Refresh();

            ClearEntriesFlag = false;
        }

        private void cmdAddNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdAddNewRecord.Enabled == false)
            {
                // Set the background color to red
                cmdAddNewRecord.BackColor = System.Drawing.Color.MistyRose;
                
                cmdAddNewConsultation.Enabled = false;

                cmdCancelNewDoctor.Enabled = false;

                //cmdCancelNewDoctor.Enabled = true;

            }
            else
            {
                cmdCancelNewDoctor.Enabled = true;

                cmdCancelNewDoctor.Enabled = false;
                // Set the background color to a default or different color when enabled
                cmdAddNewRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdCancelNewDoctor_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdCancelNewDoctor.Enabled == false)
            {
                // Set the background color to red
                cmdCancelNewDoctor.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdCancelNewDoctor.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdSaveNewRecord_DragOver(object sender, DragEventArgs e)
        {

        }

        private void cmdSaveNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdSaveNewRecord.Enabled == false)
            {
                // Set the background color to red
                cmdSaveNewRecord.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdSaveNewRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdAddNewConsultation_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdAddNewConsultation.Enabled == false)
            {
                // Set the background color to red
                cmdAddNewConsultation.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdAddNewConsultation.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdCancelNewConsultation_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdCancelNewConsultation.Enabled == false)
            {
                // Set the background color to red
                cmdCancelNewConsultation.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdCancelNewConsultation.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdFirstRecord_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void cmdPrevRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdPrevRecord.Enabled == false)
            {
                // Set the background color to red
                cmdPrevRecord.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdPrevRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdNextRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdNextRecord.Enabled == false)
            {
                // Set the background color to red
                cmdNextRecord.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdNextRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void dgvDoctorMaster_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Ensure a valid cell was double-clicked (not a header or empty area)
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Access the clicked cell's value
                string cellValue = dgvDoctorMaster.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();

                if (cellValue.Trim() == "")
                {
                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show("No Doctor Appointment slot is selected.","Validation",MessageBoxButtons.OK);
                        return;
                    }
                }
                else
                {
                    frmAppointmentMaster.HourValue = cellValue.Split(':')[0].ToString();

                    frmAppointmentMaster.MinuteValue = cellValue.Split(':')[1].ToString();

                    frmAppointmentMaster.DoctorsName = cmbDoctorsName.Text;

                    frmAppointmentMaster.Specializaion = txtSpecializations.Text;

                    frmAppointmentMaster.AppointmentDate = dtpConsultingDate.Value.ToShortDateString();

                    frmAppointmentMaster frm = new frmAppointmentMaster();

                    frm.ShowDialog();
                }

                // Example: Display the cell value in a message box
                //MessageBox.Show($"Double-clicked cell value: {cellValue}");

                // You can also get the entire row
                //DataGridViewRow selectedRow = dgvDoctorMaster.Rows[e.RowIndex];

                // Or specific cell values from the row
                // string someOtherColumnValue = selectedRow.Cells["YourColumnName"].Value?.ToString();
            }
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDoctorMaster_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvDoctorMaster.Columns[e.ColumnIndex].SortMode = DataGridViewColumnSortMode.NotSortable;

        }

        private void dgvDoctorMaster_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //dgvDoctorMaster.Columns[e.ColumnIndex].DisplayIndex = 0;
        }

        private void cmdCancelNewDoctor_Enter(object sender, EventArgs e)
        {

        }

        private void dgvDoctorMaster_Scroll(object sender, ScrollEventArgs e)
        {
            
        }

        private void dgvDoctorMaster_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void cmdSelect1_EnabledChanged(object sender, EventArgs e)
        {
            if (dgvDoctorMaster.Rows.Count == 0)
            {
                cmdSelect1.Enabled = false;

            }
            else
            {
                cmdSelect1.Enabled = true;
            }
        }

        private void dgvDoctorMaster_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (dgvDoctorMaster.Rows.Count == 0)
            {
                cmdSelect1.Enabled = false;

            }
            else
            {
                cmdSelect1.Enabled = true;
            }
        }

        private void dgvDoctorMaster_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (dgvDoctorMaster.Rows.Count == 0)
            {
                cmdSelect1.Enabled = false;

            }
            else
            {
                cmdSelect1.Enabled = true;
            }
        }

        private void cmdDoctorSlotReport_Click(object sender, EventArgs e)
        {

        }
    }


}

