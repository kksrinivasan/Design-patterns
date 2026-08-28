using BACHFLOWERXML.BaseClassFiles;
using BACHNewConsultation;
using Microsoft.Office.Interop.Word;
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
using static BACHFLOWERXML.BACHDoctorsMaster;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace projBachFlowerFacade
{
    public partial class frmPatientMaster : Form
    {
        public static int ScrollConstant = 0;

        public static int ColumnIndex = 0;

        public bool DeleteEntriesFlag = false;

        public static int RowDateColumn;

        public int DeleteRowIndex;

        public int DeleteColumnIndex;

        public bool RightMoveFlag = false;

        public bool LeftMoveFlag = false;

        public bool AddNewRecord;

        public bool AddNewFlowerRecord;

        public DataSet dsPopulateGrid = new DataSet();

        public DataSet dsPopulateGrid2 = new DataSet();

        DateTimePicker oDateTimePicker;

        //DataTable DataReturn1 = new DataTable();

        //DataTable DataReturn2 = new DataTable();

        //DataTable DataReturnSuccess = new DataTable();

        public static PATIENTMASTER objPatient = new PATIENTMASTER();

        //public PATIENTMASTER objPatient = new PATIENTMASTER();

        public Boolean ComboPopulateFlag;

        public string AssignedDosageTime;

        public int AssignedDosageIndex;

        DataSet dsFilteredValues = new DataSet();

        //DataTable dt = new DataTable();

        public DOSAGETIME DosageTime = new DOSAGETIME();

        private string strFileName;

        public string SelectedDoctorName;

        private DateTime answer1;

        private DateTime answer2;

        private Boolean ClearEntriesFlag = false;

        public Boolean AddNewDoctor;

        public FileReader objConn = new FileReader();

        private WdOrientation wdOrientLandscape = new WdOrientation();
        public frmPatientMaster()
        {
            InitializeComponent();

            //this.IsMdiContainer = true;
        }

        private void PopulateDataGridColumns()
        {
            DataSet dataSet = new DataSet();

            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("AGRIMONY", "AGRIMONY");

            dataGridView1.Columns.Add("ASPEN", "ASPEN");

            dataGridView1.Columns.Add("BEECH", "BEECH");

            dataGridView1.Columns.Add("CENTAURY", "CENTAURY");

            dataGridView1.Columns.Add("CERATO", "CERATO");

            dataGridView1.Columns.Add("CHERRYPLUM", "CHERRYPLUM");

            dataGridView1.Columns.Add("CHESTNUTBUD", "CHESTNUTBUD");

            dataGridView1.Columns.Add("CHICORY", "CHICORY");

            dataGridView1.Columns.Add("CLEMATIS", "CLEMATIS");

            dataGridView1.Columns.Add("CRABAPPLE", "CRABAPPLE");

            dataGridView1.Columns.Add("ELM", "ELM");

            dataGridView1.Columns.Add("GENTIAN", "GENTIAN");

            dataGridView1.Columns.Add("GORSE", "GORSE");

            dataGridView1.Columns.Add("HEATHER", "HEATHER");

            dataGridView1.Columns.Add("HOLLY", "HOLLY");

            dataGridView1.Columns.Add("HONEYSUCKLE", "HONEYSUCKLE");

            dataGridView1.Columns.Add("HORNBEAM", "HORNBEAM");

            dataGridView1.Columns.Add("IMPATIENS", "IMPATIENS");

            dataGridView1.Columns.Add("LARCH", "LARCH");

            dataGridView1.Columns.Add("MIMULUS", "MIMULUS");

            //dataGridView1.Columns.Add("MUSTARD", "MUSTARD");

            //dataGridView1.DataSource = dt;

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // For the entire DataGridView
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridView1.ScrollBars = ScrollBars.Both;

            dataGridView1.AllowUserToAddRows = false;

            dataGridView2.Columns.Add("MUSTARD", "MUSTARD");

            dataGridView2.Columns.Add("OAK", "OAK");

            dataGridView2.Columns.Add("OLIVE", "OLIVE");

            dataGridView2.Columns.Add("PINE", "PINE");

            dataGridView2.Columns.Add("REDCHESTNUT", "REDCHESTNUT");

            dataGridView2.Columns.Add("ROCKROSE", "ROCKROSE");

            dataGridView2.Columns.Add("ROCKWATER", "ROCKWATER");

            dataGridView2.Columns.Add("SCLERANTHUS", "SCLERANTHUS");

            dataGridView2.Columns.Add("STAROFBETHLEHEM", "STAROFBETHLEHEM");

            dataGridView2.Columns.Add("SWEETCHESTNUT", "SWEETCHESTNUT");

            dataGridView2.Columns.Add("VERVAIN", "VERVAIN");

            dataGridView2.Columns.Add("VINE", "VINE");

            dataGridView2.Columns.Add("WALNUT", "WALNUT");

            dataGridView2.Columns.Add("WATERVIOLET", "WATERVIOLET");

            dataGridView2.Columns.Add("WHITECHESTNUT", "WHITECHESTNUT");

            dataGridView2.Columns.Add("WILDOAT", "WILDOAT");

            dataGridView2.Columns.Add("WILDROSE", "WILDROSE");

            dataGridView2.Columns.Add("WILLOW", "WILLOW");

            dataGridView2.Columns.Add("RESCUEREMEDY", "RESCUEREMEDY");

            for (int i = 0; i < dataGridView2.Columns.Count; i++)
            {
                dataGridView2.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

                dataGridView2.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // For the entire DataGridView
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridView2.AllowUserToAddRows = false;

            dataGridView2.ScrollBars = ScrollBars.Both;

            dataGridView1.RowHeadersWidth = 50;

            dataGridView2.RowHeadersWidth = 50;

            DataGridViewCheckBoxColumn col1 = new DataGridViewCheckBoxColumn();

            col1.HeaderText = "Is Deleted";

            dataGridView1.Columns.Add(col1);

            col1.TrueValue = 1;

            col1.FalseValue = 0;

            col1.ThreeState = false;

            col1.FlatStyle = FlatStyle.Popup;

            DataGridViewCheckBoxColumn col2 = new DataGridViewCheckBoxColumn();

            col2.HeaderText = "Is Deleted";

            dataGridView2.Columns.Add(col2);

            col2.TrueValue = 1;

            col2.FalseValue = 0;

            col2.ThreeState = false;

            col2.FlatStyle = FlatStyle.Popup;

            // For the entire DataGridView

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.ScrollBars = ScrollBars.Both;

            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridView2.AllowUserToAddRows = false;

            dataGridView2.ScrollBars = ScrollBars.Both;
        }

        private void PopulateDoctorValues()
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

            //List<KeyValuePair<int, string>> loFormat = new List<KeyValuePair<int, string>>();

            //for (int i = 0; i < dsPopulateGrid.Tables["FlowerDetails"].Rows.Count; i++)
            //{
            //    loFormat.Add(new KeyValuePair<int, string>(Convert.ToInt32(dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["DoctorId"].ToString()), dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["DoctorName"].ToString()));
            //}

            //ComboPopulateFlag = true;

            //if (loFormat.Count > 0)
            //{
            //    cmbDoctorsName.DataSource = new BindingSource(loFormat, null);
            //    cmbDoctorsName.DisplayMember = "Value";
            //    cmbDoctorsName.ValueMember = "Key";

            //    //cmdAddNewConsultation.Enabled = true;

            //    ComboPopulateFlag = false;

            //}

            // Assign DataTable as DataSource.
            cmbDoctorsName.DataSource = dsPopulateGrid.Tables["FlowerDetails"];
            cmbDoctorsName.DisplayMember = "DoctorName";
            cmbDoctorsName.ValueMember = "DoctorId";

        }
        private void frmPatientMaster_Load(object sender, EventArgs e)
        {
            //cmbHour.Text = DateTime.Now.Hour.ToString();

            //cmbMinute.Text = DateTime.Now.Minute.ToString(); 

            lstSuggestedMedicine.Items.Clear();

            cmdDeleteEntries1.Enabled = false;

            cmdDeleteEntries2.Enabled = false;

            cmdAddSuggestedName.Enabled = false;

            cmdSelect1.Enabled = false;

            cmdSelect2.Enabled = false;

            //cmbDoctorsName.SelectedIndex = 0;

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

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                col.HeaderCell.Style.Font = new System.Drawing.Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Pixel);

                dataGridView1.RowHeadersWidth = 150;

            }

            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                col.HeaderCell.Style.Font = new System.Drawing.Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Pixel);

                dataGridView2.RowHeadersWidth = 150;

            }

            // Set up a custom font to represent the current column:
            System.Drawing.Font selectedFont = new System.Drawing.Font(this.Font, FontStyle.Bold);

            dataGridView1.Font = selectedFont;

            dataGridView2.Font = selectedFont;

            PopulateFlowerValues(false);

            if (CmbPatientName.Items.Count > 0)
            {
                cmdAddNewConsultation.Enabled = true;

                dataGridView1.Focus();
            }
            else
            {
                cmdAddNewConsultation.Enabled = false;

                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Sunflower");

                dataGridView1.Focus();
            }

            //conn.Open();

            ComboPopulateFlag = false;

            if (ComboPopulateFlag == false)
            {
                cmdSelect1.Enabled = true;

                cmdSelect2.Enabled = true;

                //UpdateChildGrids();
            }

            PopulateDoctorValues();

            CmbPatientName_SelectedIndexChanged(sender, e);

            dataGridView1.Refresh();

            dataGridView2.Refresh();

            cmdSaveNewRecord.Enabled = true;

            cmdCancelNewConsultation.Enabled = false;

        }

        private long GeneratePatientId(bool NewRecord)
        {
            int GeneratedPatientId;

            string sql = "Select count(distinct(PatientId)) as DistinctId from PatientMaster1";

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            DataSet ds = new DataSet();

            dadapter.Fill(ds, "PatientMaster"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (CmbPatientName.Items.Count == 0)
            {
                GeneratedPatientId = 1;

                return GeneratedPatientId;
            }

            if (NewRecord == true)
            {
                GeneratedPatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["DistinctId"].ToString()) + 1;
            }
            else
            {
                GeneratedPatientId = Convert.ToInt32(ds.Tables[0].Rows[0]["DistinctId"].ToString());
            }

            return GeneratedPatientId;
        }
        private void PopulateFlowerValues(Boolean AvoidPopulateDoctor)
        {
            if (dsPopulateGrid.Tables.Count > 0)
            {
                dsPopulateGrid.Tables[0].Rows.Clear();
            }

            string sql = "SELECT distinct PatientId,PatientName FROM PatientMaster1 order by PatientId";

            dsPopulateGrid = new DataSet();

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails");

            int ReadCount = 0;

            List<KeyValuePair<int, string>> loFormat = new List<KeyValuePair<int, string>>();

            for (int i = 0; i < dsPopulateGrid.Tables["FlowerDetails"].Rows.Count; i++)
            {
                loFormat.Add(new KeyValuePair<int, string>(Convert.ToInt32(dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["PatientId"].ToString()), dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["PatientName"].ToString()));
            }

            ComboPopulateFlag = true;

            if (loFormat.Count > 0)
            {
                CmbPatientName.DataSource = new BindingSource(loFormat, null);
                CmbPatientName.DisplayMember = "Value";
                CmbPatientName.ValueMember = "Key";

                CmbPatientName.SelectedIndex = 0;

                cmdAddSuggestedName.Enabled = true;

                ComboPopulateFlag = false;

            }

            if (dsPopulateGrid.Tables.Count > 0)
            {
                dsPopulateGrid.Tables[0].Rows.Clear();
            }

            if (AvoidPopulateDoctor == true)
            {
                return;
            }

            sql = " SELECT distinct DoctorId, DoctorName FROM DoctorMaster order by DoctorId,DoctorName";

            dsPopulateGrid = new DataSet();

            dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            ReadCount = 0;

            List<KeyValuePair<int, string>> loFormatNew = new List<KeyValuePair<int, string>>();

            for (int i = 0; i < dsPopulateGrid.Tables["FlowerDetails"].Rows.Count; i++)
            {
                loFormatNew.Add(new KeyValuePair<int, string>(Convert.ToInt32(dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["DoctorId"].ToString()), dsPopulateGrid.Tables["FlowerDetails"].Rows[i]["DoctorName"].ToString()));
            }

            ComboPopulateFlag = true;

            if (loFormatNew.Count > 0)
            {
                cmbDoctorsName.DataSource = new BindingSource(loFormatNew, null);
                cmbDoctorsName.DisplayMember = "Value";
                cmbDoctorsName.ValueMember = "Key";

                //cmbDoctorsName.SelectedIndex = cmbDoctorsName.FindStringExact(cmbDoctorsName.Tag.ToString());

                cmdAddSuggestedName.Enabled = true;

                ComboPopulateFlag = false;

            }

        }


        private void CmbPatientName_RightToLeftChanged(object sender, EventArgs e)
        {

        }

        private void CmbPatientName_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPatientName.Text = CmbPatientName.Text;

            if (ComboPopulateFlag == true || CmbPatientName.SelectedItem == null)
            {
                return;
            }

            dataGridView1.Rows.Clear();

            dataGridView2.Rows.Clear();

            cmdSaveNewRecord.Enabled = true;

            cmdFirstRecord.Enabled = true;

            cmdNextRecord.Enabled = true;

            cmdPrevRecord.Enabled = true;

            cmdLastRecord.Enabled = true;

            int selectedKey = ((KeyValuePair<int, string>)CmbPatientName.SelectedItem).Key;

            string sql = " SELECT * FROM PatientMaster1 order by PatientId,DoctorId,ConsultedDate1";

            dsPopulateGrid = new DataSet();

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statements written in sql

            DateTime HeaderCell1 = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[0]["ConsultedDate1"].ToString());

            string HeaderCellValue1 = HeaderCell1.ToShortDateString();

            answer1 = Convert.ToDateTime(HeaderCellValue1);

            //DateTime HeaderCell = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[selectedKey - 1]["ConsultedDate"].ToString());

            DateTime SubDate = Convert.ToDateTime(answer1);

            string subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

            sql = " Select * from PatientMaster1 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

            dsPopulateGrid = new DataSet();

            dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "PatientDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (dsPopulateGrid.Tables[0].Rows.Count > 0)
            {
                txtPatientName.Text = dsPopulateGrid.Tables[0].Rows[0]["PatientName"].ToString();

                cmbDoctorsName.Text = dsPopulateGrid.Tables[0].Rows[0]["DoctorsName"].ToString();

                dtpConsultingDate1.Text = dsPopulateGrid.Tables[0].Rows[0]["ConsultedDate1"].ToString();

                //dtpConsultingDate2.Text = dsPopulateGrid.Tables[0].Rows[0]["ConsultedDate2"].ToString();

                txtSymptoms.Text = dsPopulateGrid.Tables[0].Rows[0]["Symptoms"].ToString();

                rtbDiagnosis.Text = dsPopulateGrid.Tables[0].Rows[0]["Diagnosis"].ToString();

                dtpConsultingDate1.Value = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[0]["ConsultedDate1"].ToString());

                //dtpConsultingDate2.Value = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[0]["ConsultedDate2"].ToString());

                lstSuggestedMedicine.Items.Clear();

                string SuggestedMedicines = dsPopulateGrid.Tables[0].Rows[0]["SuggestedMedicines"].ToString();

                if (SuggestedMedicines.Split(',').Length > 0)
                {
                    for (int i = 0; i < SuggestedMedicines.Split(',').Length; i++)
                    {
                        lstSuggestedMedicine.Items.Add(SuggestedMedicines.Split(',')[i].ToString().Trim());
                    }
                }


                //DataSet dsFilteredValues = new DataSet();
                //Boolean Escape1 = false;

                //if (dsPopulateGrid.Tables[0].Rows[0]["PatientMedicine1"].ToString() == "")
                //{
                //    dataGridView1.Rows.Clear();
                //    cmdSelect1.Enabled = false;
                //    cmdDeleteEntries1.Enabled = false;
                //    Escape1 = true;
                //    return;
                //}

                //Boolean Escape2 = false;

                //if (dsPopulateGrid.Tables[0].Rows[0]["PatientMedicine2"].ToString() == "")
                //{
                //    dataGridView2.Rows.Clear();
                //    cmdSelect2.Enabled = false;
                //    cmdDeleteEntries2.Enabled = false;
                //    Escape2 = true;
                //}

                //if (Escape1 == true && Escape2 == true)
                //{
                //    return;
                //}

                //sql = " SELECT * FROM PatientMaster2 order by PatientId,DoctorId,ConsultedDate2";

                sql = " Select * from PatientMaster2 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

                dsPopulateGrid2 = new DataSet();

                SqlDataAdapter dadapter2 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                dadapter2.Fill(dsPopulateGrid2, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statements written in sql

                DateTime HeaderCell2 = Convert.ToDateTime(dsPopulateGrid2.Tables[0].Rows[0]["ConsultedDate2"].ToString());

                string HeaderCellValue2 = HeaderCell2.ToShortDateString();

                answer2 = Convert.ToDateTime(HeaderCellValue2);

                //DateTime HeaderCell = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[selectedKey - 1]["ConsultedDate"].ToString());

                DateTime SubDate2 = Convert.ToDateTime(answer2);

                string subs2 = SubDate2.Year.ToString() + "-" + SubDate2.Month.ToString() + "-" + SubDate2.Day.ToString();

                sql = " Select * from PatientMaster2 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

                dsPopulateGrid2 = new DataSet();

                dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                dadapter.Fill(dsPopulateGrid2, "PatientDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                if (dsPopulateGrid2.Tables[0].Rows.Count > 0)
                {
                    txtPatientName.Text = dsPopulateGrid2.Tables[0].Rows[0]["PatientName"].ToString();

                    cmbDoctorsName.Text = dsPopulateGrid2.Tables[0].Rows[0]["DoctorsName"].ToString();

                    //dtpConsultingDate1.Text = dsPopulateGrid2.Tables[0].Rows[0]["ConsultedDate1"].ToString();

                    dtpConsultingDate2.Text = dsPopulateGrid2.Tables[0].Rows[0]["ConsultedDate2"].ToString();

                    txtSymptoms.Text = dsPopulateGrid2.Tables[0].Rows[0]["Symptoms"].ToString();

                    rtbDiagnosis.Text = dsPopulateGrid2.Tables[0].Rows[0]["Diagnosis"].ToString();

                    //dtpConsultingDate1.Value = Convert.ToDateTime(dsPopulateGrid2.Tables[0].Rows[0]["ConsultedDate1"].ToString());

                    dtpConsultingDate2.Value = Convert.ToDateTime(dsPopulateGrid2.Tables[0].Rows[0]["ConsultedDate2"].ToString());

                    lstSuggestedMedicine.Items.Clear();

                    SuggestedMedicines = dsPopulateGrid2.Tables[0].Rows[0]["SuggestedMedicines"].ToString();

                    if (SuggestedMedicines.Split(',').Length > 0)
                    {
                        for (int i = 0; i < SuggestedMedicines.Split(',').Length; i++)
                        {
                            lstSuggestedMedicine.Items.Add(SuggestedMedicines.Split(',')[i].ToString().Trim());
                        }
                    }

                    Boolean Escape1 = false;

                    Boolean Escape2 = false;

                    if (dsPopulateGrid.Tables[0].Rows[0]["PatientMedicine1"].ToString() == "")
                    {
                        dataGridView1.Rows.Clear();
                        cmdSelect1.Enabled = false;
                        cmdDeleteEntries1.Enabled = false;
                        Escape1 = true;
                    }

                    if (dsPopulateGrid2.Tables[0].Rows[0]["PatientMedicine2"].ToString() == "")
                    {
                        dataGridView2.Rows.Clear();
                        cmdSelect2.Enabled = false;
                        cmdDeleteEntries2.Enabled = false;
                        Escape2 = true;
                    }

                    if (Escape1 == true && Escape2 == true)
                    {
                        return;
                    }

                    dataGridView1.Rows.Clear();

                    cmdDeleteEntries1.Enabled = false;

                    cmdDeleteEntries2.Enabled = false;

                    sql = "Select PatientMedicine1,ConsultedDate1 from PatientMaster1 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

                    DataSet PopulateDoctorMaster = new DataSet();

                    SqlDataAdapter dadapter1 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                    dadapter1.Fill(dsPopulateGrid, "PatientMaster");

                    for (int k = 0; k < dsPopulateGrid.Tables[0].Rows.Count; k++)
                    {

                        DateTime HeaderCellNew1 = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[k]["ConsultedDate1"].ToString());

                        string HeaderCellNewValue1 = HeaderCellNew1.ToShortDateString();

                        answer1 = Convert.ToDateTime(HeaderCellNewValue1);

                        dataGridView1.Rows.Add();

                        dataGridView1.Rows[k].HeaderCell.Value = HeaderCellNewValue1.ToString();

                        DataSet dsFillGrid = new DataSet();

                        StringReader sr2 = new StringReader(dsPopulateGrid.Tables[0].Rows[k]["PatientMedicine1"].ToString());

                        if (dsPopulateGrid.Tables[0].Rows[k]["PatientMedicine1"].ToString() == "")
                        {
                            continue;
                        }

                        dsFillGrid.ReadXml(sr2);

                        dataGridView1.Rows[k].Cells[0].Value = dsFillGrid.Tables[0].Rows[0]["AGRIMONY"].ToString();

                        dataGridView1.Rows[k].Cells[1].Value = dsFillGrid.Tables[0].Rows[0]["ASPEN"].ToString();

                        dataGridView1.Rows[k].Cells[2].Value = dsFillGrid.Tables[0].Rows[0]["BEECH"].ToString();

                        dataGridView1.Rows[k].Cells[3].Value = dsFillGrid.Tables[0].Rows[0]["CENTAURY"].ToString();

                        dataGridView1.Rows[k].Cells[4].Value = dsFillGrid.Tables[0].Rows[0]["CERATO"].ToString();

                        dataGridView1.Rows[k].Cells[5].Value = dsFillGrid.Tables[0].Rows[0]["CHERRYPLUM"].ToString();

                        dataGridView1.Rows[k].Cells[6].Value = dsFillGrid.Tables[0].Rows[0]["CHESTNUTBUD"].ToString();

                        dataGridView1.Rows[k].Cells[7].Value = dsFillGrid.Tables[0].Rows[0]["CHICORY"].ToString();

                        dataGridView1.Rows[k].Cells[8].Value = dsFillGrid.Tables[0].Rows[0]["CLEMATIS"].ToString();

                        dataGridView1.Rows[k].Cells[9].Value = dsFillGrid.Tables[0].Rows[0]["CRABAPPLE"].ToString();

                        dataGridView1.Rows[k].Cells[10].Value = dsFillGrid.Tables[0].Rows[0]["ELM"].ToString();

                        dataGridView1.Rows[k].Cells[11].Value = dsFillGrid.Tables[0].Rows[0]["GENTIAN"].ToString();

                        dataGridView1.Rows[k].Cells[12].Value = dsFillGrid.Tables[0].Rows[0]["GORSE"].ToString();

                        dataGridView1.Rows[k].Cells[13].Value = dsFillGrid.Tables[0].Rows[0]["HEATHER"].ToString();

                        dataGridView1.Rows[k].Cells[14].Value = dsFillGrid.Tables[0].Rows[0]["HOLLY"].ToString();

                        dataGridView1.Rows[k].Cells[15].Value = dsFillGrid.Tables[0].Rows[0]["HONEYSUCKLE"].ToString();

                        dataGridView1.Rows[k].Cells[16].Value = dsFillGrid.Tables[0].Rows[0]["HORNBEAM"].ToString();

                        dataGridView1.Rows[k].Cells[17].Value = dsFillGrid.Tables[0].Rows[0]["IMPATIENS"].ToString();

                        dataGridView1.Rows[k].Cells[18].Value = dsFillGrid.Tables[0].Rows[0]["LARCH"].ToString();

                        dataGridView1.Rows[k].Cells[19].Value = dsFillGrid.Tables[0].Rows[0]["MIMULUS"].ToString();

                        if (dsPopulateGrid.Tables[0].Rows[k]["IsDeleted"].ToString() == "False")
                        {
                            dataGridView1.Rows[k].DefaultCellStyle.BackColor = Color.White;

                            dataGridView1.Rows[k].Cells[20].Value = "false";
                        }
                        else if (dsPopulateGrid.Tables[0].Rows[k]["IsDeleted"].ToString() == "True" && dataGridView1.Rows[k].DefaultCellStyle.BackColor != Color.LightGreen)
                        {
                            dataGridView1.Rows[k].DefaultCellStyle.BackColor = Color.Red;

                            dataGridView1.Rows[k].Cells[20].Value = "true";

                        }
                    }

                    //JumpStatement:;

                    sql = "Select PatientMedicine2,ConsultedDate2 from PatientMaster2 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

                    DataSet PopulateDoctorMaster2 = new DataSet();

                    dadapter2 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                    dadapter2.Fill(PopulateDoctorMaster2, "PatientMaster");

                    for (int m = 0; m < PopulateDoctorMaster2.Tables[0].Rows.Count; m++)
                    {
                        if (PopulateDoctorMaster2.Tables[0].Rows[m]["PatientMedicine2"].ToString() == "")
                        {
                            continue;
                        }

                        StringReader sr3 = new StringReader(PopulateDoctorMaster2.Tables[0].Rows[m]["PatientMedicine2"].ToString());

                        DateTime HeaderCell3 = Convert.ToDateTime(PopulateDoctorMaster2.Tables[0].Rows[m]["ConsultedDate2"].ToString());

                        string HeaderCellValue3 = HeaderCell3.ToShortDateString();

                        answer2 = Convert.ToDateTime(HeaderCellValue3);

                        dataGridView2.Rows.Add();

                        dataGridView2.Rows[m].HeaderCell.Value = HeaderCellValue3.ToString();

                        DataSet dsFillGrid = new DataSet();

                        dsFillGrid.ReadXml(sr3);

                        dataGridView2.Rows[m].Cells[0].Value = dsFillGrid.Tables[0].Rows[0]["MUSTARD"].ToString();
                        dataGridView2.Rows[m].Cells[1].Value = dsFillGrid.Tables[0].Rows[0]["OAK"].ToString();
                        dataGridView2.Rows[m].Cells[2].Value = dsFillGrid.Tables[0].Rows[0]["OLIVE"].ToString();
                        dataGridView2.Rows[m].Cells[3].Value = dsFillGrid.Tables[0].Rows[0]["PINE"].ToString();
                        dataGridView2.Rows[m].Cells[4].Value = dsFillGrid.Tables[0].Rows[0]["REDCHESTNUT"].ToString();
                        dataGridView2.Rows[m].Cells[5].Value = dsFillGrid.Tables[0].Rows[0]["ROCKROSE"].ToString();
                        dataGridView2.Rows[m].Cells[6].Value = dsFillGrid.Tables[0].Rows[0]["ROCKWATER"].ToString();
                        dataGridView2.Rows[m].Cells[7].Value = dsFillGrid.Tables[0].Rows[0]["SCLERANTHUS"].ToString();
                        dataGridView2.Rows[m].Cells[8].Value = dsFillGrid.Tables[0].Rows[0]["STAROFBETHLEHEM"].ToString();
                        dataGridView2.Rows[m].Cells[9].Value = dsFillGrid.Tables[0].Rows[0]["SWEETCHESTNUT"].ToString();
                        dataGridView2.Rows[m].Cells[10].Value = dsFillGrid.Tables[0].Rows[0]["VERVAIN"].ToString();
                        dataGridView2.Rows[m].Cells[11].Value = dsFillGrid.Tables[0].Rows[0]["VINE"].ToString();
                        dataGridView2.Rows[m].Cells[12].Value = dsFillGrid.Tables[0].Rows[0]["WALNUT"].ToString();
                        dataGridView2.Rows[m].Cells[13].Value = dsFillGrid.Tables[0].Rows[0]["WATERVIOLET"].ToString();
                        dataGridView2.Rows[m].Cells[14].Value = dsFillGrid.Tables[0].Rows[0]["WHITECHESTNUT"].ToString();
                        dataGridView2.Rows[m].Cells[15].Value = dsFillGrid.Tables[0].Rows[0]["WILDOAT"].ToString();
                        dataGridView2.Rows[m].Cells[16].Value = dsFillGrid.Tables[0].Rows[0]["WILDROSE"].ToString();
                        dataGridView2.Rows[m].Cells[17].Value = dsFillGrid.Tables[0].Rows[0]["WILLOW"].ToString();
                        dataGridView2.Rows[m].Cells[18].Value = dsFillGrid.Tables[0].Rows[0]["RESCUEREMEDY"].ToString();

                        if (dsPopulateGrid.Tables[0].Rows[m]["IsDeleted"].ToString() == "False")
                        {
                            dataGridView2.Rows[m].DefaultCellStyle.BackColor = Color.White;

                            dataGridView2.Rows[m].Cells[19].Value = "false";
                        }
                        else if (dsPopulateGrid.Tables[0].Rows[m]["IsDeleted"].ToString() == "True" && dataGridView2.Rows[m].DefaultCellStyle.BackColor != Color.LightGreen)
                        {
                            dataGridView2.Rows[m].DefaultCellStyle.BackColor = Color.Red;

                            dataGridView2.Rows[m].Cells[19].Value = "true";

                        }

                        if (dataGridView1.Rows.Count > 0)
                        {
                            cmdSelect1.Enabled = true;
                            cmdDeleteEntries1.Enabled = true;
                            cmdAddNewConsultation.Enabled = true;
                        }

                        if (dataGridView2.Rows.Count > 0)
                        {
                            cmdSelect2.Enabled = true;
                            cmdDeleteEntries2.Enabled = true;
                            cmdAddNewConsultation.Enabled = true;
                        }

                    }

                }

            }

        }
        private void cmdSelect1_Click(object sender, EventArgs e)
        {
            List<DOCTORMASTER> list = new List<DOCTORMASTER>();

            int RowIndex = dataGridView1.CurrentCell.RowIndex;

            // Assuming 'dataGridView1' is your DataGridView control
            // To get the header cell of the first column (index 0):
            DataGridViewColumnHeaderCell columnHeaderCell = dataGridView1.Columns[ColumnIndex].HeaderCell;

            // You can then access properties of the header cell, like its Value:
            string headerText = columnHeaderCell.Value.ToString();

            //DosageTime.MedicineName = dataGridView1.Rows[0].Cells[ColumnIndex].Value.ToString();

            dataGridView1.Rows[RowIndex].Cells[dataGridView1.CurrentCell.ColumnIndex].Value = cmbHour.Text.Trim() + ":" + cmbMinute.Text.Trim();

            dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);

            DosageTime.ConsultedDate = dataGridView1.Rows[RowIndex].HeaderCell.Value.ToString();

            //int currentColumnIndex = dataGridView1.CurrentCell.ColumnIndex;

            // Assuming you want to make the second column (index 1) bold
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].DefaultCellStyle.Font = new System.Drawing.Font(dataGridView1.Font, FontStyle.Bold);
            }

            DosageTime.DosageList = new List<MedicineDosage>();

            MedicineDosage objMedDosage = new MedicineDosage();

            if (dataGridView1.Rows[RowIndex].Cells["AGRIMONY"].Value == null || dataGridView1.Rows[RowIndex].Cells["AGRIMONY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "AGRIMONY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "AGRIMONY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["AGRIMONY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["ASPEN"].Value == null || dataGridView1.Rows[RowIndex].Cells["ASPEN"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ASPEN";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ASPEN";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["ASPEN"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["BEECH"].Value == null || dataGridView1.Rows[RowIndex].Cells["BEECH"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "BEECH";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "BEECH";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["BEECH"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView1.Rows[RowIndex].Cells["CENTAURY"].Value == null || dataGridView1.Rows[RowIndex].Cells["CENTAURY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CENTAURY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CENTAURY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CENTAURY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView1.Rows[RowIndex].Cells["CERATO"].Value == null || dataGridView1.Rows[RowIndex].Cells["CERATO"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CERATO";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CERATO";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CERATO"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView1.Rows[RowIndex].Cells["CHERRYPLUM"].Value == null || dataGridView1.Rows[RowIndex].Cells["CHERRYPLUM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CHERRYPLUM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CHERRYPLUM";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CHERRYPLUM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CHESTNUTBUD"].Value == null || dataGridView1.Rows[RowIndex].Cells["CHESTNUTBUD"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CHESTNUTBUD";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CHESTNUTBUD";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CHESTNUTBUD"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CHICORY"].Value == null || dataGridView1.Rows[RowIndex].Cells["CHICORY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CHICORY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CHICORY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CHICORY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CLEMATIS"].Value == null || dataGridView1.Rows[RowIndex].Cells["CLEMATIS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CLEMATIS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CLEMATIS";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CLEMATIS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CRABAPPLE"].Value == null || dataGridView1.Rows[RowIndex].Cells["CRABAPPLE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CRABAPPLE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CRABAPPLE";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CRABAPPLE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["ELM"].Value == null || dataGridView1.Rows[RowIndex].Cells["ELM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ELM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ELM";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["ELM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["GENTIAN"].Value == null || dataGridView1.Rows[RowIndex].Cells["GENTIAN"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "GENTIAN";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "GENTIAN";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["GENTIAN"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["GORSE"].Value == null || dataGridView1.Rows[RowIndex].Cells["GORSE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "GORSE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "GORSE";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["GORSE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HEATHER"].Value == null || dataGridView1.Rows[RowIndex].Cells["HEATHER"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HEATHER";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HEATHER";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HEATHER"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HOLLY"].Value == null || dataGridView1.Rows[RowIndex].Cells["HOLLY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HOLLY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HOLLY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HOLLY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HONEYSUCKLE"].Value == null || dataGridView1.Rows[RowIndex].Cells["HONEYSUCKLE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HONEYSUCKLE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HONEYSUCKLE";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HONEYSUCKLE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HORNBEAM"].Value == null || dataGridView1.Rows[RowIndex].Cells["HORNBEAM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HORNBEAM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HORNBEAM";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HORNBEAM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["IMPATIENS"].Value == null || dataGridView1.Rows[RowIndex].Cells["IMPATIENS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "IMPATIENS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "IMPATIENS";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["IMPATIENS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["LARCH"].Value == null || dataGridView1.Rows[RowIndex].Cells["LARCH"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "LARCH";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "LARCH";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["LARCH"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["MIMULUS"].Value == null || dataGridView1.Rows[RowIndex].Cells["MIMULUS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "MIMULUS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "MIMULUS";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["MIMULUS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }


            ConstructXML("dataGridView1");

            AssignMultiGridValues2();

            ConstructXML("dataGridView2");

            PopulateFlowerValues(true);

            CmbPatientName.SelectedIndex = CmbPatientName.FindStringExact(txtPatientName.Text);
        }

        private string ConstructXML(string DatagridName)
        {
            StringBuilder sb = new StringBuilder();

            string str;

            using (StringWriter sw = new StringWriter(sb))
            {
                using (XmlTextWriter xtw = new XmlTextWriter(sw))
                {
                    string ConsultedDate1 = "";

                    string ConsultedDate2 = "";

                    ConsultedDate1 = dataGridView1.Rows[dataGridView1.CurrentRow.Index].HeaderCell.Value.ToString();

                    ConsultedDate2 = dataGridView2.Rows[dataGridView2.CurrentRow.Index].HeaderCell.Value.ToString();

                    //string ConsultedDate = dtpConsultingDate.Value.ToShortDateString();

                    xtw.Formatting = System.Xml.Formatting.Indented;
                    xtw.WriteStartElement("PatientMedicineDetails");

                    xtw.WriteAttributeString("PatientId", CmbPatientName.SelectedValue.ToString());
                    xtw.WriteAttributeString("PatientName", CmbPatientName.Text.ToString());
                    xtw.WriteAttributeString("DoctorId", cmbDoctorsName.SelectedValue.ToString());
                    xtw.WriteAttributeString("DoctorsName", cmbDoctorsName.Text.ToString());

                    if (DatagridName == "dataGridView1")
                    {
                        xtw.WriteAttributeString("ConsultedDate1", ConsultedDate1.ToString());
                    }
                    if (DatagridName == "dataGridView2")
                    {
                        xtw.WriteAttributeString("ConsultedDate2", ConsultedDate2.ToString());
                    }

                    xtw.WriteAttributeString(DosageTime.DosageList[0].MedicineName, DosageTime.DosageList[0].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[1].MedicineName, DosageTime.DosageList[1].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[2].MedicineName, DosageTime.DosageList[2].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[3].MedicineName, DosageTime.DosageList[3].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[4].MedicineName, DosageTime.DosageList[4].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[5].MedicineName, DosageTime.DosageList[5].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[6].MedicineName, DosageTime.DosageList[6].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[7].MedicineName, DosageTime.DosageList[7].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[8].MedicineName, DosageTime.DosageList[8].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[9].MedicineName, DosageTime.DosageList[9].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[10].MedicineName, DosageTime.DosageList[10].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[11].MedicineName, DosageTime.DosageList[11].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[12].MedicineName, DosageTime.DosageList[12].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[13].MedicineName, DosageTime.DosageList[13].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[14].MedicineName, DosageTime.DosageList[14].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[15].MedicineName, DosageTime.DosageList[15].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[16].MedicineName, DosageTime.DosageList[16].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[17].MedicineName, DosageTime.DosageList[17].DosageTimeAssigned.ToString());
                    xtw.WriteAttributeString(DosageTime.DosageList[18].MedicineName, DosageTime.DosageList[18].DosageTimeAssigned.ToString());

                    if (DatagridName == "dataGridView1")
                    {
                        xtw.WriteAttributeString(DosageTime.DosageList[19].MedicineName, DosageTime.DosageList[19].DosageTimeAssigned.ToString());
                    }

                    xtw.WriteEndElement();

                    str = sb.ToString();

                    string xml = str;

                    int PatientId = (int)CmbPatientName.SelectedValue;

                    Boolean GreenSlot = false;

                    if (DatagridName == "dataGridView1")
                    {
                        if (dataGridView1.Rows[dataGridView1.Rows.Count - 1].DefaultCellStyle.BackColor == Color.LightGreen == true)
                        {
                            GreenSlot = true;
                        }
                        else
                        {
                            ObjectSerializedXMLUpdate((long)Convert.ToUInt64(PatientId), xml, "", (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue), ConsultedDate1, ConsultedDate2, DatagridName);
                        }
                    }
                    else if (DatagridName == "dataGridView2")
                    {
                        if (dataGridView2.Rows[dataGridView2.Rows.Count - 1].DefaultCellStyle.BackColor == Color.LightGreen == true)
                        {
                            GreenSlot = true;
                        }
                        else
                        {
                            ObjectSerializedXMLUpdate((long)Convert.ToUInt64(PatientId), "", xml, (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue), ConsultedDate1, ConsultedDate2, DatagridName);
                        }
                    }

                    string ReturnXMLFinal = xml;

                    if (GreenSlot == true)
                    {
                        ObjectSerializedXMLGreenRowInsert((long)Convert.ToUInt64(PatientId), (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue), ReturnXMLFinal, ConsultedDate1, ConsultedDate2, DatagridName);

                        if (DatagridName == "dataGridView1")
                        {
                            dataGridView1.Rows[dataGridView1.CurrentRow.Index].DefaultCellStyle.BackColor = Color.White;
                        }
                        if (DatagridName == "dataGridView2")
                        {
                            dataGridView2.Rows[dataGridView2.CurrentRow.Index].DefaultCellStyle.BackColor = Color.White;
                        }

                        GreenSlot = false;
                    }

                    PopulateFlowerValues(true);

                    return xml;


                }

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


        public void ObjectSerializedXMLUpdate(long PatientId, string str1, string str2, long DoctorId, string ConsultingDate1, string ConsultingDate2, string DataGridName)
        {

            DateTime SubDate = Convert.ToDateTime(ConsultingDate1);

            string subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

            string FetchSugestedMedicineString = "";

            for (int i = 0; i < lstSuggestedMedicine.Items.Count; i++)
            {
                if (i == 0)
                {
                    FetchSugestedMedicineString = lstSuggestedMedicine.Items[i].ToString();
                }
                else
                {
                    FetchSugestedMedicineString = FetchSugestedMedicineString + "," + lstSuggestedMedicine.Items[i].ToString();
                }
            }

            string sql = "";

            sql = "Update PatientMaster1 set PatientName = '" + txtPatientName.Text + "', Symptoms = '" + txtSymptoms.Text + "',Diagnosis = '" + rtbDiagnosis.Text.ToString() + "',SuggestedMedicines = '" + FetchSugestedMedicineString + "' where PatientId = " + (long)Convert.ToUInt64(CmbPatientName.SelectedValue.ToString()) + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

            ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);

            sql = "Update PatientMaster2 set PatientName = '" + txtPatientName.Text + "', Symptoms = '" + txtSymptoms.Text + "',Diagnosis = '" + rtbDiagnosis.Text.ToString() + "',SuggestedMedicines = '" + FetchSugestedMedicineString + "' where PatientId = " + (long)Convert.ToUInt64(CmbPatientName.SelectedValue.ToString()) + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

            ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);

            string ConsultedDate1 = "";

            string ConsultedDate2 = "";

            if (DataGridName == "dataGridView1" && dataGridView1.CurrentRow != null)
            {
                ConsultedDate1 = dataGridView1.Rows[dataGridView1.CurrentRow.Index].HeaderCell.Value.ToString();

            }
            else if (DataGridName == "dataGridView2" && dataGridView2.CurrentRow != null)
            {
                ConsultedDate2 = dataGridView2.Rows[dataGridView2.CurrentRow.Index].HeaderCell.Value.ToString();

            }

            if (DataGridName == "dataGridView1" && dataGridView1.CurrentRow != null)
            {
                SubDate = Convert.ToDateTime(ConsultedDate1.ToString());

                subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

                sql = "Update PatientMaster1 set PatientMedicine1 = '" + str1 + "' where PatientId = " + (long)Convert.ToUInt64(CmbPatientName.SelectedValue.ToString()) + " and DoctorId = " + (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue.ToString()) + " and ConsultedDate1 = '" + subs + "'";

                ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);
            }
            else if (DataGridName == "dataGridView2" && dataGridView2.CurrentRow != null)
            {
                SubDate = Convert.ToDateTime(ConsultedDate2.ToString());

                subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

                sql = "Update PatientMaster2 set PatientMedicine2 = '" + str2 + "' where PatientId = " + (long)Convert.ToUInt64(CmbPatientName.SelectedValue.ToString()) + " and DoctorId = " + (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue.ToString()) + " and ConsultedDate2 = '" + subs + "'";

                ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);
            }

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                SubDate = Convert.ToDateTime(dataGridView1.Rows[i].HeaderCell.Value.ToString());

                subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

                if (dataGridView1.Rows[i].Cells[20].Value != null && dataGridView1.Rows[i].Cells[20].Value.ToString() == "True")
                {
                    sql = "Update PatientMaster1 set IsDeleted = 1 where PatientId = " + PatientId + " and ConsultedDate1 = '" + subs + "' and DoctorId = " + (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue.ToString()) + "";
                }
                else
                {
                    sql = "Update PatientMaster1 set IsDeleted = 0 where PatientId = " + PatientId + " and ConsultedDate1 = '" + subs + "' and DoctorId = " + (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue.ToString()) + "";

                }

                ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);

            }

            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                SubDate = Convert.ToDateTime(dataGridView2.Rows[i].HeaderCell.Value.ToString());

                subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

                if (dataGridView2.Rows[i].Cells[18].Value != null && dataGridView2.Rows[i].Cells[18].Value.ToString() == "True")
                {
                    sql = "Update PatientMaster2 set IsDeleted = 1 where PatientId = " + PatientId + " and ConsultedDate2 = '" + subs + "' and DoctorId = " + (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue.ToString()) + "";
                }
                else
                {
                    sql = "Update PatientMaster2 set IsDeleted = 0 where PatientId = " + PatientId + " and ConsultedDate2 = '" + subs + "' and DoctorId = " + (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue.ToString()) + "";

                }

                ExecuteSqlTransaction(objConn.ReadConnectionString(), sql);

            }

        }
        public void ObjectSerializedXMLGreenRowInsert(long PatientId, long DoctorId, string str, string ConsultingDate1, string ConsultingDate2, string DatagridName)
        {

            using (var con = new SqlConnection(objConn.ReadConnectionString()))
            {

                con.Open();

                DateTime FormatDate1 = Convert.ToDateTime(ConsultingDate1.ToString());

                string SubDate1 = FormatDate1.Year.ToString() + "-" + FormatDate1.Month.ToString() + "-" + FormatDate1.Day.ToString();

                DateTime FormatDate2 = Convert.ToDateTime(ConsultingDate2.ToString());

                string SubDate2 = FormatDate2.Year.ToString() + "-" + FormatDate2.Month.ToString() + "-" + FormatDate2.Day.ToString();

                if (DatagridName == "dataGridView1")
                {
                    string sql = "DELETE FROM PatientMaster1 WHERE CAST(ConsultedDate1 AS DATE) = '" + SubDate1 + "' and PatientId = " + PatientId + " and DoctorId = " + DoctorId + "";

                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                if (DatagridName == "dataGridView2")
                {
                    string sql = "DELETE FROM PatientMaster2 WHERE CAST(ConsultedDate2 AS DATE) = '" + SubDate2 + "' and PatientId = " + PatientId + " and DoctorId = " + DoctorId + "";

                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                string FetchSugestedMedicineString = "";

                for (int i = 0; i < lstSuggestedMedicine.Items.Count; i++)
                {
                    if (i == 0)
                    {
                        FetchSugestedMedicineString = lstSuggestedMedicine.Items[i].ToString();
                    }
                    else
                    {
                        FetchSugestedMedicineString = FetchSugestedMedicineString + "," + lstSuggestedMedicine.Items[i].ToString();
                    }
                }

                if (DatagridName == "dataGridView1")
                {
                    string sql = "Insert into PatientMaster1 (PatientId,PatientName,DoctorId,DoctorsName,Diagnosis,Symptoms,SuggestedMedicines,PatientMedicine1,ConsultedDate1,IsDeleted)";

                    sql = sql + " values (" + PatientId + ",'" + txtPatientName.Text + "'," + DoctorId + ",'" + cmbDoctorsName.Text.ToString() + "','" + rtbDiagnosis.Text.Trim() + "','" + txtSymptoms.Text + "','" + FetchSugestedMedicineString + "','" + str + "','" + SubDate1 + "'," + 0 + ")";

                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (DatagridName == "dataGridView2")
                {
                    string sql = "Insert into PatientMaster2 (PatientId,PatientName,DoctorId,DoctorsName,Diagnosis,Symptoms,SuggestedMedicines,PatientMedicine2,ConsultedDate2,IsDeleted)";

                    sql = sql + " values (" + PatientId + ",'" + txtPatientName.Text + "'," + DoctorId + ",'" + cmbDoctorsName.Text.ToString() + "','" + rtbDiagnosis.Text.Trim() + "','" + txtSymptoms.Text + "','" + FetchSugestedMedicineString + "','" + str + "','" + SubDate2 + "'," + 0 + ")";

                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }

        }

        private int GeneratedRowId(bool NewRecord)
        {
            int GeneratedRowId = 1;

            string sql = "Select distinct(Count(PatientId)) as MaxValue from PatientMaster1";

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            DataSet ds = new DataSet();

            dadapter.Fill(ds, "PatientMaster"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (NewRecord == true)
            {
                if (Convert.ToInt32(ds.Tables[0].Rows[0]["MaxValue"]) == 0)
                {
                    GeneratedRowId = 1;

                    return GeneratedRowId;
                }
            }

            sql = "Select Max(PatientId) as MaxValue from PatientMaster1";

            SqlDataAdapter dadapter2 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            DataSet ds2 = new DataSet();

            dadapter2.Fill(ds2, "PatientMaster"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (NewRecord == true)
            {
                GeneratedRowId = Convert.ToInt32(ds2.Tables[0].Rows[0]["MaxValue"]) + 1;

                return GeneratedRowId;
            }
            else
            {
                GeneratedRowId = Convert.ToInt32(ds2.Tables[0].Rows[0]["MaxValue"]);

                return GeneratedRowId;
            }
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            objPatient.PatientId = GeneratedRowId(true);

            cmdAddNewRecord.Enabled = false;

            cmdAddNewRecord.BackColor = Color.Chocolate;

            cmdSaveNewRecord.Enabled = true;
            cmdAddNewRecord.Enabled = false;
            cmdCancelNewConsultation.Enabled = false;
            cmdAddSuggestedName.Enabled = true;
            cmdAddNewConsultation.Enabled = false;

            CmbPatientName.Enabled = false;

            txtPatientName.Text = "";
            txtSymptoms.Text = "";
            rtbDiagnosis.Text = "";
            chkIsDeleted.Checked = false;

            cmdCancelPatient.Enabled = true;

            txtPatientName.Focus();

            AddNewRecord = true;

            dtpConsultingDate1.Enabled = false;
            dtpConsultingDate1.Value = DateTime.Now;

            dtpConsultingDate2.Enabled = false;
            dtpConsultingDate2.Value = DateTime.Now;

            pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SunFlower");
            pbBachFlowers.Refresh();

        }

        private void AssignColourfulBachFlowerImages(int ColumnIndex)
        {
            if (ColumnIndex == -1)
            {
                return;
            }

            if (dataGridView1.Columns[ColumnIndex].HeaderText == "AGRIMONY")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Agrimony");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "ASPEN")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Aspen");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "BEECH")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Beech");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "CENTAURY")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Centaury");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "CERATO")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Cerato");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "CHERRYPLUM")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CherryPlum");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "CHESTNUTBUD")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chestnutbud");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "CHICORY")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chicory");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "CLEMATIS")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Clematis");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "CRABAPPLE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CrabApple");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "ELM")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Elm");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "GENTIAN")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gentian");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "GORSE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gorse");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "HEATHER")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Heather");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "HOLLY")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Holly");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "HONEYSUCKLE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HoneySuckle");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "HORNBEAM")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HornBeam");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "IMPATIENS")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Impatiens");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "LARCH")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Larch");
            }
            else if (dataGridView1.Columns[ColumnIndex].HeaderText == "MIMULUS")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Mimulus");
            }
        }

        private void AssignColourfulBachFlowerImagesSecondary(int ColumnIndex)
        {
            if (dataGridView2.Columns[ColumnIndex].HeaderText == "HEATHER")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Heather");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "HOLLY")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Holly");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "HONEYSUCKLE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HONEYSUCKLE");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "HORNBEAM")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HORNBEAM");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "IMPATIENTS")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("IMPATIENTS");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "LARCH")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("LARCH");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "MIMULUS")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("MIMULUS");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "MUSTARD")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("MUSTARD");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "OAK")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("OAK");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "OLIVE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("OLIVE");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "PINE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Pine");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "REDCHESTNUT")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RedChestnut");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "ROCKROSE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockRose");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "ROCKWATER")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockWater");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "SCLERANTHUS")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SCLERANTHUS");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "STAROFBETHLEHEM")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("StarOfBethlehem");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "SWEET CHESTNUT")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SweetChestnut");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "VERVAIN")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vervain");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "VINE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vine");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "WALNUT")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Walnut");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "WATERVIOLET")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WaterViolet");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "WHITECHESTNUT")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WhiteChestnut");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "WILDOAT")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildOat");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "WILDROSE")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildRose");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "WILLOW")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Willow");
            }
            else if (dataGridView2.Columns[ColumnIndex].HeaderText == "RESCUEREMEDY")
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RescueRemedy");
            }

        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            SaveProperValues();

            PopulateFlowerValues(true);

            cmdAddNewConsultation.Enabled = true;

            cmdAddNewRecord.BackColor = Color.LightBlue;

            AddNewDoctor = false;
        }
        private bool ControlDataValidation()
        {
            using (new BoldMessageBox(this))
            {
                if (txtPatientName.Text.ToString().Trim() == "")
                {
                    MessageBox.Show("Patient Name cannot be Blank.", "Validation", MessageBoxButtons.OK);
                    return false;
                }
                if (txtSymptoms.Text.ToString() == "")
                {
                    MessageBox.Show("Symptoms cannot be Blank.", "Validation", MessageBoxButtons.OK);
                    return false;
                }
                if (rtbDiagnosis.Text.ToString().Trim() == "")
                {
                    MessageBox.Show("Diagnosis Name cannot be Blank.", "Validation", MessageBoxButtons.OK);
                    return false;
                }

            }

            return true;
        }



        private void SaveProperValues()
        {
            bool AllowAdd = true;

            AllowAdd = ControlDataValidation();

            if (AllowAdd == false)
            {
                cmdAddNewRecord.Enabled = true;
                cmdSaveNewRecord.Enabled = true;
                cmdCancelNewConsultation.Enabled = false;
                return;
            }

            objPatient = new PATIENTMASTER();

            long DoctorId = (long)Convert.ToUInt64(cmbDoctorsName.SelectedValue.ToString());
            if (AddNewRecord == false)
            {
                //AddNewDoctor = true;

                objPatient.PatientId = GeneratePatientId(false);
            }
            else
            {
                //AddNewDoctor = false;

                objPatient.PatientId = GeneratePatientId(true);
            }
            objPatient.PatientName = txtPatientName.Text.ToString();
            objPatient.Diagnosis = rtbDiagnosis.Text.ToString().Trim();

            string FetchSugestedMedicineString = "";

            for (int i = 0; i < lstSuggestedMedicine.Items.Count; i++)
            {
                if (i == 0)
                {
                    FetchSugestedMedicineString = lstSuggestedMedicine.Items[i].ToString();
                }
                else
                {
                    FetchSugestedMedicineString = FetchSugestedMedicineString + "," + lstSuggestedMedicine.Items[i].ToString();
                }
            }

            objPatient.SuggestedMedicines = FetchSugestedMedicineString.Trim();

            objPatient.DoctorId = DoctorId;
            objPatient.DoctorsName = cmbDoctorsName.Text.ToString();
            objPatient.Symptoms = txtSymptoms.Text.ToString();

            SqlConnection connection = new SqlConnection(objConn.ReadConnectionString());

            connection.Open();

            if (AddNewRecord == true || AddNewDoctor == true)
            {
                using (var command = new SqlCommand("Insert into PatientMaster1 (PatientId,PatientName,Diagnosis,SuggestedMedicines,DoctorId,DoctorsName,Symptoms,ConsultedDate1,IsDeleted) values (@PatientId,@PatientName,@Diagnosis,@SuggestedMedicines,@DoctorId,@DoctorsName,@Symptoms,@ConsultedDate1,@IsDeleted)", connection))
                {
                    var param1 = new SqlParameter("@PatientId", SqlDbType.BigInt)
                    {
                        Value = objPatient.PatientId
                    };

                    command.Parameters.Add(param1);

                    var param2 = new SqlParameter("@PatientName", SqlDbType.VarChar)
                    {
                        Value = objPatient.PatientName
                    };

                    command.Parameters.Add(param2);

                    var param3 = new SqlParameter("@Diagnosis", SqlDbType.VarChar)
                    {
                        Value = objPatient.Diagnosis
                    };

                    command.Parameters.Add(param3);

                    var param4 = new SqlParameter("@SuggestedMedicines", SqlDbType.VarChar)
                    {
                        Value = FetchSugestedMedicineString
                    };

                    command.Parameters.Add(param4);

                    var param5 = new SqlParameter("@DoctorId", SqlDbType.Int)
                    {
                        Value = DoctorId
                    };

                    command.Parameters.Add(param5);

                    var param6 = new SqlParameter("@DoctorsName", SqlDbType.VarChar)
                    {
                        Value = objPatient.DoctorsName
                    };

                    command.Parameters.Add(param6);

                    var param7 = new SqlParameter("@Symptoms", SqlDbType.VarChar)
                    {
                        Value = txtSymptoms.Text
                    };

                    command.Parameters.Add(param7);

                    var param8 = new SqlParameter("@ConsultedDate1", SqlDbType.Date)
                    {
                        Value = dtpConsultingDate1.Text
                    };

                    command.Parameters.Add(param8);

                    var param9 = new SqlParameter("@IsDeleted", SqlDbType.Bit)
                    {
                        Value = 0
                    };

                    command.Parameters.Add(param9);

                    int rowsAffected = command.ExecuteNonQuery();
                }

                using (var command = new SqlCommand("Insert into PatientMaster2 (PatientId,PatientName,Diagnosis,SuggestedMedicines,DoctorId,DoctorsName,Symptoms,ConsultedDate2,IsDeleted) values (@PatientId,@PatientName,@Diagnosis,@SuggestedMedicines,@DoctorId,@DoctorsName,@Symptoms,@ConsultedDate2,@IsDeleted)", connection))
                {
                    var param1 = new SqlParameter("@PatientId", SqlDbType.BigInt)
                    {
                        Value = objPatient.PatientId
                    };

                    command.Parameters.Add(param1);

                    var param2 = new SqlParameter("@PatientName", SqlDbType.VarChar)
                    {
                        Value = objPatient.PatientName
                    };

                    command.Parameters.Add(param2);

                    var param3 = new SqlParameter("@Diagnosis", SqlDbType.VarChar)
                    {
                        Value = objPatient.Diagnosis
                    };

                    command.Parameters.Add(param3);

                    var param4 = new SqlParameter("@SuggestedMedicines", SqlDbType.VarChar)
                    {
                        Value = FetchSugestedMedicineString
                    };

                    command.Parameters.Add(param4);

                    var param5 = new SqlParameter("@DoctorId", SqlDbType.Int)
                    {
                        Value = DoctorId
                    };

                    command.Parameters.Add(param5);

                    var param6 = new SqlParameter("@DoctorsName", SqlDbType.VarChar)
                    {
                        Value = objPatient.DoctorsName
                    };

                    command.Parameters.Add(param6);

                    var param7 = new SqlParameter("@Symptoms", SqlDbType.VarChar)
                    {
                        Value = txtSymptoms.Text
                    };

                    command.Parameters.Add(param7);

                    var param8 = new SqlParameter("@ConsultedDate2", SqlDbType.Date)
                    {
                        Value = dtpConsultingDate2.Text
                    };

                    command.Parameters.Add(param8);

                    var param9 = new SqlParameter("@IsDeleted", SqlDbType.Bit)
                    {
                        Value = 0
                    };

                    command.Parameters.Add(param9);

                    int rowsAffected = command.ExecuteNonQuery();
                }

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("Patient Information is saved successfully.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            else
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    AssignMultiGridValues1();

                    ConstructXML("dataGridView1");

                }

                if (dataGridView2.Rows.Count > 0)
                {
                    AssignMultiGridValues2();

                    ConstructXML("dataGridView2");
                }


                if (dataGridView1.Rows.Count == 0 && dataGridView2.Rows.Count == 0)
                {
                    long PatientId = (long)Convert.ToUInt64(CmbPatientName.SelectedValue.ToString());

                    ObjectSerializedXMLUpdate(PatientId, "", "", DoctorId, dtpConsultingDate1.Value.ToString(), dtpConsultingDate2.Value.ToString(), "dataGridView1");

                    ObjectSerializedXMLUpdate(PatientId, "", "", DoctorId, dtpConsultingDate1.Value.ToString(), dtpConsultingDate2.Value.ToString(), "dataGridView2");
                }

                PopulateFlowerValues(true);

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
                    MessageBox.Show("Patient Information is saved successfully.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dataGridView1.Focus();

            }

        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            AssignColourfulBachFlowerImages(e.ColumnIndex);
        }

        private void dataGridView1_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (DeleteEntriesFlag == true)
            {
                DeleteEntriesFlag = false;

                dataGridView1.Focus();

                return;
            }

            AssignColourfulBachFlowerImages(e.ColumnIndex);

            if (oDateTimePicker != null)
            {
                dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = oDateTimePicker.Value.Hour.ToString() + " : " + oDateTimePicker.Value.Minute.ToString();

                oDateTimePicker.Visible = false;
            }
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            ColumnIndex = e.ColumnIndex;

            AssignColourfulBachFlowerImages(ColumnIndex);
        }

        private void dataGridView2_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            ColumnIndex = e.ColumnIndex;

            AssignColourfulBachFlowerImagesSecondary(ColumnIndex);
        }

        private void dataGridView2_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            AssignColourfulBachFlowerImagesSecondary(e.ColumnIndex);
        }



        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmdAddNewRecord.Enabled = true;

            cmbDoctorsName.Visible = true;

            cmbDoctorsName.Enabled = true;

            CmbPatientName.SelectedIndex = 0;

            if (dataGridView1.Rows.Count >= 1)
            {
                if (dataGridView1.Rows[dataGridView1.Rows.Count - 1].DefaultCellStyle.BackColor == Color.LightGreen)
                {
                    dataGridView1.Rows.Remove(dataGridView1.Rows[dataGridView1.Rows.Count - 1]);

                }

                cmdAddNewConsultation.Enabled = true;
            }

            if (dataGridView2.Rows.Count >= 1)
            {
                if (dataGridView2.Rows[dataGridView2.Rows.Count - 1].DefaultCellStyle.BackColor == Color.LightGreen)
                {
                    dataGridView2.Rows.Remove(dataGridView2.Rows[dataGridView2.Rows.Count - 1]);

                }

                cmdAddNewConsultation.Enabled = true;
            }

            cmdFirstRecord.Enabled = true;

            cmdNextRecord.Enabled = true;
        }



        private void cmdSelect2_Click(object sender, EventArgs e)
        {
            List<DOCTORMASTER> list = new List<DOCTORMASTER>();

            int RowIndex = dataGridView2.CurrentCell.RowIndex;

            // Assuming 'dataGridView2' is your DataGridView control
            // To get the header cell of the first column (index 0):
            DataGridViewColumnHeaderCell columnHeaderCell = dataGridView2.Columns[ColumnIndex].HeaderCell;

            // You can then access properties of the header cell, like its Value:
            string headerText = columnHeaderCell.Value.ToString();

            dataGridView2.Rows[RowIndex].Cells[dataGridView2.CurrentCell.ColumnIndex].Value = cmbHour.Text.Trim() + ":" + cmbMinute.Text.Trim();

            dataGridView2.CommitEdit(DataGridViewDataErrorContexts.Commit);

            DosageTime.ConsultedDate = dataGridView2.Rows[RowIndex].HeaderCell.Value.ToString();

            DosageTime.DosageList = new List<MedicineDosage>();

            MedicineDosage objMedDosage = new MedicineDosage();

            if (dataGridView2.Rows[RowIndex].Cells["MUSTARD"].Value == null || dataGridView2.Rows[RowIndex].Cells["MUSTARD"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "MUSTARD";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "MUSTARD";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["MUSTARD"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["OAK"].Value == null || dataGridView2.Rows[RowIndex].Cells["OAK"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "OAK";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "OAK";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["OAK"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["OLIVE"].Value == null || dataGridView2.Rows[RowIndex].Cells["OLIVE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "OLIVE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "OLIVE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["OLIVE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView2.Rows[RowIndex].Cells["PINE"].Value == null || dataGridView2.Rows[RowIndex].Cells["PINE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "PINE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "PINE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["PINE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView2.Rows[RowIndex].Cells["REDCHESTNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["REDCHESTNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "REDCHESTNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "REDCHESTNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["REDCHESTNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView2.Rows[RowIndex].Cells["ROCKROSE"].Value == null || dataGridView2.Rows[RowIndex].Cells["ROCKROSE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ROCKROSE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ROCKROSE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["ROCKROSE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["ROCKWATER"].Value == null || dataGridView2.Rows[RowIndex].Cells["ROCKWATER"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ROCKWATER";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ROCKWATER";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["ROCKWATER"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["SCLERANTHUS"].Value == null || dataGridView2.Rows[RowIndex].Cells["SCLERANTHUS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "SCLERANTHUS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "SCLERANTHUS";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["SCLERANTHUS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["STAROFBETHLEHEM"].Value == null || dataGridView2.Rows[RowIndex].Cells["STAROFBETHLEHEM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "STAROFBETHLEHEM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "STAROFBETHLEHEM";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["STAROFBETHLEHEM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["SWEETCHESTNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["SWEETCHESTNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "SWEETCHESTNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "SWEETCHESTNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["SWEETCHESTNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["VERVAIN"].Value == null || dataGridView2.Rows[RowIndex].Cells["VERVAIN"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "VERVAIN";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "VERVAIN";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["VERVAIN"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["VINE"].Value == null || dataGridView2.Rows[RowIndex].Cells["VINE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "VINE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "VINE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["VINE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WALNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["WALNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WALNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WALNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WALNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WATERVIOLET"].Value == null || dataGridView2.Rows[RowIndex].Cells["WATERVIOLET"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WATERVIOLET";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WATERVIOLET";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WATERVIOLET"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WHITECHESTNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["WHITECHESTNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WHITECHESTNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WHITECHESTNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WHITECHESTNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WILDOAT"].Value == null || dataGridView2.Rows[RowIndex].Cells["WILDOAT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WILDOAT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WILDOAT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WILDOAT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WILDROSE"].Value == null || dataGridView2.Rows[RowIndex].Cells["WILDROSE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WILDROSE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WILDROSE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WILDROSE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WILLOW"].Value == null || dataGridView2.Rows[RowIndex].Cells["WILLOW"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WILLOW";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WILLOW";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WILLOW"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["RESCUEREMEDY"].Value == null || dataGridView2.Rows[RowIndex].Cells["RESCUEREMEDY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "RESCUEREMEDY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "RESCUEREMEDY";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["RESCUEREMEDY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            ConstructXML("dataGridView2");

            AssignMultiGridValues1();

            ConstructXML("dataGridView1");

            CmbPatientName.SelectedIndex = CmbPatientName.FindStringExact(txtPatientName.Text);
        }

        public void AssignMultiGridValues2()
        {
            DosageTime.DosageList = new List<MedicineDosage>();

            MedicineDosage objMedDosage = new MedicineDosage();

            int RowIndex = dataGridView2.CurrentCell.RowIndex;

            if (dataGridView2.Rows[RowIndex].Cells["MUSTARD"].Value == null || dataGridView2.Rows[RowIndex].Cells["MUSTARD"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "MUSTARD";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "MUSTARD";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["MUSTARD"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["OAK"].Value == null || dataGridView2.Rows[RowIndex].Cells["OAK"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "OAK";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "OAK";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["OAK"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["OLIVE"].Value == null || dataGridView2.Rows[RowIndex].Cells["OLIVE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "OLIVE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "OLIVE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["OLIVE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView2.Rows[RowIndex].Cells["PINE"].Value == null || dataGridView2.Rows[RowIndex].Cells["PINE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "PINE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "PINE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["PINE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView2.Rows[RowIndex].Cells["REDCHESTNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["REDCHESTNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "REDCHESTNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "REDCHESTNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["REDCHESTNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView2.Rows[RowIndex].Cells["ROCKROSE"].Value == null || dataGridView2.Rows[RowIndex].Cells["ROCKROSE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ROCKROSE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ROCKROSE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["ROCKROSE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["ROCKWATER"].Value == null || dataGridView2.Rows[RowIndex].Cells["ROCKWATER"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ROCKWATER";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ROCKWATER";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["ROCKWATER"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["SCLERANTHUS"].Value == null || dataGridView2.Rows[RowIndex].Cells["SCLERANTHUS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "SCLERANTHUS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "SCLERANTHUS";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["SCLERANTHUS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["STAROFBETHLEHEM"].Value == null || dataGridView2.Rows[RowIndex].Cells["STAROFBETHLEHEM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "STAROFBETHLEHEM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "STAROFBETHLEHEM";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["STAROFBETHLEHEM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["SWEETCHESTNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["SWEETCHESTNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "SWEETCHESTNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "SWEETCHESTNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["SWEETCHESTNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["VERVAIN"].Value == null || dataGridView2.Rows[RowIndex].Cells["VERVAIN"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "VERVAIN";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "VERVAIN";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["VERVAIN"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["VINE"].Value == null || dataGridView2.Rows[RowIndex].Cells["VINE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "VINE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "VINE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["VINE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WALNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["WALNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WALNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WALNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WALNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WATERVIOLET"].Value == null || dataGridView2.Rows[RowIndex].Cells["WATERVIOLET"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WATERVIOLET";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WATERVIOLET";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WATERVIOLET"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WHITECHESTNUT"].Value == null || dataGridView2.Rows[RowIndex].Cells["WHITECHESTNUT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WHITECHESTNUT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WHITECHESTNUT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WHITECHESTNUT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WILDOAT"].Value == null || dataGridView2.Rows[RowIndex].Cells["WILDOAT"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WILDOAT";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WILDOAT";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WILDOAT"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WILDROSE"].Value == null || dataGridView2.Rows[RowIndex].Cells["WILDROSE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WILDROSE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WILDROSE";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WILDROSE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["WILLOW"].Value == null || dataGridView2.Rows[RowIndex].Cells["WILLOW"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "WILLOW";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "WILLOW";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["WILLOW"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView2.Rows[RowIndex].Cells["RESCUEREMEDY"].Value == null || dataGridView2.Rows[RowIndex].Cells["RESCUEREMEDY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "RESCUEREMEDY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "RESCUEREMEDY";
                objMedDosage.DosageTimeAssigned = dataGridView2.Rows[RowIndex].Cells["RESCUEREMEDY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
        }
        public void AssignMultiGridValues1()
        {
            int RowIndex = dataGridView1.CurrentCell.RowIndex;

            DosageTime.DosageList = new List<MedicineDosage>();

            MedicineDosage objMedDosage = new MedicineDosage();

            if (dataGridView1.Rows[RowIndex].Cells["AGRIMONY"].Value == null || dataGridView1.Rows[RowIndex].Cells["AGRIMONY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "AGRIMONY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "AGRIMONY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["AGRIMONY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["ASPEN"].Value == null || dataGridView1.Rows[RowIndex].Cells["ASPEN"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ASPEN";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ASPEN";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["ASPEN"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["BEECH"].Value == null || dataGridView1.Rows[RowIndex].Cells["BEECH"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "BEECH";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "BEECH";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["BEECH"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView1.Rows[RowIndex].Cells["CENTAURY"].Value == null || dataGridView1.Rows[RowIndex].Cells["CENTAURY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CENTAURY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CENTAURY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CENTAURY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView1.Rows[RowIndex].Cells["CERATO"].Value == null || dataGridView1.Rows[RowIndex].Cells["CERATO"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CERATO";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CERATO";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CERATO"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

            if (dataGridView1.Rows[RowIndex].Cells["CHERRYPLUM"].Value == null || dataGridView1.Rows[RowIndex].Cells["CHERRYPLUM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CHERRYPLUM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CHERRYPLUM";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CHERRYPLUM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CHESTNUTBUD"].Value == null || dataGridView1.Rows[RowIndex].Cells["CHESTNUTBUD"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CHESTNUTBUD";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CHESTNUTBUD";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CHESTNUTBUD"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CHICORY"].Value == null || dataGridView1.Rows[RowIndex].Cells["CHICORY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CHICORY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CHICORY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CHICORY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CLEMATIS"].Value == null || dataGridView1.Rows[RowIndex].Cells["CLEMATIS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CLEMATIS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CLEMATIS";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CLEMATIS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["CRABAPPLE"].Value == null || dataGridView1.Rows[RowIndex].Cells["CRABAPPLE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "CRABAPPLE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "CRABAPPLE";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["CRABAPPLE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["ELM"].Value == null || dataGridView1.Rows[RowIndex].Cells["ELM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "ELM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "ELM";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["ELM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["GENTIAN"].Value == null || dataGridView1.Rows[RowIndex].Cells["GENTIAN"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "GENTIAN";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "GENTIAN";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["GENTIAN"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["GORSE"].Value == null || dataGridView1.Rows[RowIndex].Cells["GORSE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "GORSE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "GORSE";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["GORSE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HEATHER"].Value == null || dataGridView1.Rows[RowIndex].Cells["HEATHER"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HEATHER";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HEATHER";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HEATHER"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HOLLY"].Value == null || dataGridView1.Rows[RowIndex].Cells["HOLLY"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HOLLY";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HOLLY";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HOLLY"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HONEYSUCKLE"].Value == null || dataGridView1.Rows[RowIndex].Cells["HONEYSUCKLE"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HONEYSUCKLE";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HONEYSUCKLE";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HONEYSUCKLE"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["HORNBEAM"].Value == null || dataGridView1.Rows[RowIndex].Cells["HORNBEAM"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "HORNBEAM";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "HORNBEAM";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["HORNBEAM"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["IMPATIENS"].Value == null || dataGridView1.Rows[RowIndex].Cells["IMPATIENS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "IMPATIENS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "IMPATIENS";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["IMPATIENS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["LARCH"].Value == null || dataGridView1.Rows[RowIndex].Cells["LARCH"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "LARCH";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "LARCH";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["LARCH"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }
            if (dataGridView1.Rows[RowIndex].Cells["MIMULUS"].Value == null || dataGridView1.Rows[RowIndex].Cells["MIMULUS"].Value.ToString() == "")
            {
                objMedDosage.MedicineName = "MIMULUS";
                objMedDosage.DosageTimeAssigned = "";
                DosageTime.DosageList.Add(objMedDosage);
            }
            else
            {
                objMedDosage.MedicineName = "MIMULUS";
                objMedDosage.DosageTimeAssigned = dataGridView1.Rows[RowIndex].Cells["MIMULUS"].Value.ToString();
                DosageTime.DosageList.Add(objMedDosage);
            }

        }

        private void cmdAddSuggestedName_Click(object sender, EventArgs e)
        {
            BACHFlowerSymptoms frm = new BACHFlowerSymptoms();

            frm.ShowDialog();

            lstSuggestedMedicine.Items.Add(objPatient.SuggestedMedicines.Trim());

        }

        private void cmdDeleteEntries1_Click(object sender, EventArgs e)
        {
            ClearEntriesFlag = true;

            if (dataGridView1.Rows.Count > 0)
            {
                int RowIndex = dataGridView1.CurrentCell.RowIndex;

                int ColumnIndex = dataGridView1.CurrentCell.ColumnIndex;

                dataGridView1.Rows[RowIndex].Cells[ColumnIndex].Value = "";

                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);

                dataGridView1.Refresh();

                AssignMultiGridValues1();

                ConstructXML("dataGridView1");

                PopulateFlowerValues(true);

                dataGridView1.Refresh();

                ClearEntriesFlag = false;
            }
        }

        private void cmdDeleteEntries2_Click(object sender, EventArgs e)
        {
            ClearEntriesFlag = true;

            if (dataGridView2.Rows.Count > 0)
            {
                int RowIndex = dataGridView2.CurrentCell.RowIndex;

                int ColumnIndex = dataGridView2.CurrentCell.ColumnIndex;

                dataGridView2.Rows[RowIndex].Cells[ColumnIndex].Value = "";

                dataGridView2.CommitEdit(DataGridViewDataErrorContexts.Commit);

                dataGridView2.Refresh();

                AssignMultiGridValues2();

                ConstructXML("dataGridView2");

                PopulateFlowerValues(true);

                dataGridView2.Refresh();

                ClearEntriesFlag = false;
            }
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {

        }

        private void cmdAddNewConsultation_Click(object sender, EventArgs e)
        {
            if (cmbDoctorsName.Text.Trim() == "")
            {
                cmdSelect1.Enabled = false;
                cmdSelect2.Enabled = false;
                cmdDeleteEntries1.Enabled = false;
                cmdDeleteEntries2.Enabled = false;
                return;
            }

            bool AllowAdd = true;

            AllowAdd = ControlDataValidation();

            if (AllowAdd == false)
            {
                cmdAddNewRecord.Enabled = true;
                cmdSaveNewRecord.Enabled = true;
                cmdCancelNewConsultation.Enabled = false;
                return;
            }
            dataGridView1.Rows.Add();

            if (dataGridView1.Rows.Count > 1)
            {
                answer1 = answer1.AddDays(1);
            }
            else
            {
                answer1 = Convert.ToDateTime(dtpConsultingDate1.Value);
            }
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Rows[dataGridView1.Rows.Count - 1].HeaderCell.Value = answer1.ToShortDateString();

                dataGridView1.Rows[dataGridView1.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightGreen;

                dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[0].Value = "0:0";

                dtpConsultingDate1.Text = answer1.ToShortDateString();
            }

            dataGridView2.Rows.Add();

            if (dataGridView2.Rows.Count > 1)
            {
                answer2 = answer2.AddDays(1);
            }
            else
            {
                answer2 = Convert.ToDateTime(dtpConsultingDate2.Value);
            }

            if (dataGridView2.Rows.Count > 0)
            {
                dataGridView2.Rows[dataGridView2.Rows.Count - 1].HeaderCell.Value = answer2.ToShortDateString();

                dataGridView2.Rows[dataGridView2.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightGreen;

                dataGridView2.Rows[dataGridView2.Rows.Count - 1].Cells[0].Value = "0:0";

                dtpConsultingDate2.Text = answer2.ToShortDateString();
            }

            //ObjectSerializedXMLGreenRowInsert(Convert.ToInt64(cmbDoctorsName.SelectedValue),DateInsert,answer.ToShortDateString());

            dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.RowCount - 1].Cells[0];

            dataGridView1.BeginEdit(true);

            dataGridView2.CurrentCell = dataGridView2.Rows[dataGridView2.RowCount - 1].Cells[0];

            dataGridView2.BeginEdit(true);

            cmdFirstRecord.Enabled = false;

            cmdNextRecord.Enabled = false;

            cmdPrevRecord.Enabled = false;

            cmdLastRecord.Enabled = false;

            cmdCancelNewConsultation.Enabled = true;

            cmdAddNewRecord.Enabled = false;

            cmdSelect1.Enabled = true;

            cmdSelect2.Enabled = true;

            cmdDeleteEntries1.Enabled = true;

            cmdDeleteEntries2.Enabled = true;
        }

        private void cmdSearchBookMaster_Click(object sender, EventArgs e)
        {

        }

        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 20)
            {

                //DataGridViewCheckBoxCell checkCell = this.dgvDoctorMaster.CurrentCell as DataGridViewCheckBoxCell;

                //if (cell != null && !cell.ReadOnly)
                {
                    //cell.Value = ((bool)cell.Value);

                    DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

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

                    this.dataGridView1.RefreshEdit();
                    this.dataGridView1.NotifyCurrentCellDirty(true);
                }
            }
        }

        private void dataGridView2_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 20)
            {
                // Ensure the event is for the correct column (replace "YourCheckBoxColumnName" with your actual column name or index)
                if (e.ColumnIndex == dataGridView2.Columns[20].Index)
                {
                    // Get the DataGridViewCheckBoxCell
                    DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)dataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    // Get the boolean value of the checkbox
                    bool isChecked = Convert.ToBoolean(checkCell.Value);

                    // Perform actions based on the checkbox state
                    if (isChecked && dataGridView2.Rows[e.RowIndex].DefaultCellStyle.BackColor != Color.LightGreen)
                    {
                        dataGridView2.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;

                    }
                    else if (isChecked == true)
                    {

                        CmbPatientName_SelectedIndexChanged(sender, e);

                        dataGridView2.RefreshEdit();

                    }
                    else if (isChecked == false)
                    {
                        dataGridView2.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 20)
            {
                // Ensure the event is for the correct column (replace "YourCheckBoxColumnName" with your actual column name or index)
                if (e.ColumnIndex == dataGridView1.Columns[20].Index)
                {
                    // Get the DataGridViewCheckBoxCell
                    DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    // Get the boolean value of the checkbox
                    bool isChecked = Convert.ToBoolean(checkCell.Value);

                    // Perform actions based on the checkbox state
                    if (isChecked && dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor != Color.LightGreen)
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;

                    }
                    else if (isChecked == true)
                    {

                        CmbPatientName_SelectedIndexChanged(sender, e);

                        dataGridView1.RefreshEdit();

                    }
                    else if (isChecked == false)
                    {
                        dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 20)
            {

                //DataGridViewCheckBoxCell checkCell = this.dgvDoctorMaster.CurrentCell as DataGridViewCheckBoxCell;

                //if (cell != null && !cell.ReadOnly)
                {
                    //cell.Value = ((bool)cell.Value);

                    DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)dataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex];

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

                    this.dataGridView2.RefreshEdit();
                    this.dataGridView2.NotifyCurrentCellDirty(true);
                }
            }
        }

        private void CmbPatientName_SelectedValueChanged(object sender, EventArgs e)
        {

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

        private void cmdCancelPatient_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdCancelPatient.Enabled == false)
            {
                // Set the background color to red
                cmdCancelPatient.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdCancelPatient.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dataGridView1.Columns[e.ColumnIndex].SortMode = DataGridViewColumnSortMode.NotSortable;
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

        private void cmdAddNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdAddNewRecord.Enabled == false)
            {
                // Set the background color to red
                cmdAddNewRecord.BackColor = System.Drawing.Color.MistyRose;

                cmdAddNewConsultation.Enabled = false;

                cmdCancelPatient.Enabled = false;


            }
            else
            {
                cmdCancelPatient.Enabled = true;

                cmdCancelPatient.Enabled = false;
                // Set the background color to a default or different color when enabled
                cmdAddNewRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
        }

        private void cmdFirstRecord_EnabledChanged(object sender, EventArgs e)
        {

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

        private void cmdLastRecord_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void lstSuggestedMedicine_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // Assuming your ListBox is named 'myListBox'
            if (lstSuggestedMedicine.SelectedIndex != -1) // Check if an item is actually selected
            {
                lstSuggestedMedicine.Items.RemoveAt(lstSuggestedMedicine.SelectedIndex);
            }
        }

        private void dataGridView1_CursorChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty && dataGridView1.CurrentCell is DataGridViewCheckBoxCell)
            {
                // Commit the edit immediately to trigger CellValueChanged
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void cmdCancelPatient_Click(object sender, EventArgs e)
        {
            cmdAddNewRecord.Enabled = true;

            CmbPatientName.Enabled = true;


        }

        private void cmdSelect1_EnabledChanged(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                cmdSelect1.Enabled = false;

            }
            else
            {
                cmdSelect1.Enabled = true;
            }
        }

        private void cmdSelect2_EnabledChanged(object sender, EventArgs e)
        {
            if (dataGridView2.Rows.Count == 0)
            {
                cmdSelect2.Enabled = false;
            }
            else
            {
                cmdSelect2.Enabled = true;
            }
        }

        private void dataGridView1_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                cmdSelect1.Enabled = false;

            }
            else
            {
                cmdSelect1.Enabled = true;
            }
        }

        private void dataGridView2_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (dataGridView2.Rows.Count == 0)
            {
                cmdSelect2.Enabled = false;
            }
            else
            {
                cmdSelect2.Enabled = true;
            }
        }

        private void dataGridView1_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                cmdSelect1.Enabled = false;

            }
            else
            {
                cmdSelect1.Enabled = true;
            }
        }

        private void dataGridView2_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (dataGridView2.Rows.Count == 0)
            {
                cmdSelect2.Enabled = false;
            }
            else
            {
                cmdSelect2.Enabled = true;
            }
        }

        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Rows[e.RowIndex].HeaderCell.Value != null)
            {
                dtpConsultingDate1.Text = dataGridView1.Rows[e.RowIndex].HeaderCell.Value.ToString();
            }
        }

        private void dataGridView2_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.Rows[e.RowIndex].HeaderCell.Value != null)
            {
                dtpConsultingDate2.Text = dataGridView2.Rows[e.RowIndex].HeaderCell.Value.ToString();
            }
        }

        private void cmdCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdGeneratePrescription_Click(object sender, EventArgs e)
        {

            List<MedicinePrescription> medicines1 = new List<MedicinePrescription>();

            DateTime ConsultedDate = Convert.ToDateTime(dtpConsultingDate1.Value.ToString());

            DateTime DateRange = ConsultedDate.AddDays(6);

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    if (dataGridView1.Rows[i].Cells[j].Value != null)
                    {
                        if (dataGridView1.Rows[i].Cells[j].Value.ToString() != "")
                        {
                            string MedicineName = dataGridView1.Columns[j].HeaderText.ToString();

                            string DosageTime = dataGridView1.Rows[i].Cells[j].Value.ToString();

                            if (ConsultedDate < DateRange)
                            {
                                MedicinePrescription medicines = new MedicinePrescription(MedicineName, DosageTime, Convert.ToDateTime(ConsultedDate.ToShortDateString())); // Declares an array to hold 3 Car objects

                                if (medicines.MedicineNamePublic != "Is Deleted" && Convert.ToDateTime(medicines.ConsultedDatePublic.ToShortDateString()) <= Convert.ToDateTime(DateRange.ToShortDateString()))
                                {
                                    medicines1.Add(medicines);

                                }
                            }

                        }
                    }
                }

                ConsultedDate = ConsultedDate.AddDays(1);
            }

            ConsultedDate = Convert.ToDateTime(dtpConsultingDate1.Value.ToString());

            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView2.Columns.Count; j++)
                {
                    if (dataGridView2.Rows[i].Cells[j].Value != null)
                    {
                        if (dataGridView2.Rows[i].Cells[j].Value.ToString() != "")
                        {
                            string MedicineName = dataGridView2.Columns[j].HeaderText.ToString();

                            string DosageTime = dataGridView2.Rows[i].Cells[j].Value.ToString();

                            if (ConsultedDate < DateRange)
                            {
                                MedicinePrescription medicines = new MedicinePrescription(MedicineName, DosageTime, Convert.ToDateTime(ConsultedDate.ToShortDateString()));

                                if (medicines.MedicineNamePublic != "Is Deleted" && Convert.ToDateTime(medicines.ConsultedDatePublic.ToShortDateString()) <= Convert.ToDateTime(DateRange.ToShortDateString()))
                                {
                                    medicines1.Add(medicines);

                                }
                            }

                        }
                    }
                }

                ConsultedDate = ConsultedDate.AddDays(1);
            }

            GeneratePrescription(medicines1);
        }

        private void GeneratePrescription(List<MedicinePrescription> medicines)
        {

            //List<MedicinePrescription> UniqueMedicine = medicines.GroupBy(p => p.ConsultedDatePublic)
            //                                     .Select(g => g.First())
            //                                     .ToList();

            //IEnumerable<MedicinePrescription> distinctMedicine = medicines.Distinct().ToList();

            //for (int i = 0; i < UniqueMedicine.Count; i++)
            //{
            //    IEnumerable<MedicinePrescription> medicines1 = distinctMedicine.Where(p => p.ConsultedDatePublic == UniqueMedicine[i].ConsultedDatePublic);

            //}

            CreateDocument(CmbPatientName.Text.ToString(), medicines);

        }

        private void CreateDocument(string PatientName, List<MedicinePrescription> medicines)
        {
            try
            {
                //Create an instance for word app
                Microsoft.Office.Interop.Word.Application winword = new Microsoft.Office.Interop.Word.Application();

                //Set animation status for word application
                winword.ShowAnimation = false;

                //Set status for word application is to be visible or not.
                winword.Visible = false;

                //Create a missing variable for missing value
                object missing = System.Reflection.Missing.Value;

                //Create a new document
                Microsoft.Office.Interop.Word.Document document = winword.Documents.Add(ref missing, ref missing, ref missing, ref missing);

                // Set page orientation.
                document.PageSetup.Orientation = WdOrientation.wdOrientLandscape;

                //Add header into the document
                foreach (Microsoft.Office.Interop.Word.Section section in document.Sections)
                {
                    Microsoft.Office.Interop.Word.Range headerRange = section.Headers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
                    headerRange.Fields.Add(headerRange, Microsoft.Office.Interop.Word.WdFieldType.wdFieldPage);
                    headerRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    headerRange.Font.Color = WdColor.wdColorBrown;
                    headerRange.Font.Size = 12;
                    headerRange.Font.Bold = 1;
                    headerRange.Text = "PatientName Name - " + PatientName.ToString();
                }

                //Add the footers into the document
                foreach (Microsoft.Office.Interop.Word.Section wordSection in document.Sections)
                {
                    Microsoft.Office.Interop.Word.Range footerRange = wordSection.Footers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
                    footerRange.Font.Color = WdColor.wdColorBrown;
                    footerRange.Font.Size = 10;
                    footerRange.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    footerRange.Text = "Design Patterns Using C# - Educational Example";
                }

                //adding text to document
                document.Content.SetRange(0, 6);

                string Para1 = ""; // "ORDER NUMBER : " + cmbOrderNumber.Text + "                                                                        Selling Date - " + dtpSellingDate.Value.ToShortDateString() + Environment.NewLine;
                Para1 = Para1 + "DEMO HOMEOPATHY CLINIC " + Environment.NewLine + "DOCTORS NAME" + Environment.NewLine + cmbDoctorsName.Text.ToString() + Environment.NewLine + "Mobile Number : 0000000000" + Environment.NewLine;
                document.Content.Text = Para1;
                document.Content.Font.Color = WdColor.wdColorBrown;
                document.Content.Font.Bold = 1;

                //Add paragraph with Heading 2 style
                Microsoft.Office.Interop.Word.Paragraph para2 = document.Content.Paragraphs.Add(ref missing);
                object styleHeading2 = "Heading 2";
                para2.Range.set_Style(ref styleHeading2);
                para2.Range.Text = "BACH FLOWER REMEDIES PURCHASED";
                para2.Range.Font.Size = 11;
                para2.Range.Font.Bold = 1;
                para2.Range.Font.Color = WdColor.wdColorBrown;
                para2.Range.Font.Name = "Arial";
                para2.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

                //rng.Select();
                para2.Range.InsertParagraphAfter();

                List<MedicinePrescription> UniqueMedicine = medicines.OrderBy(p => p.MedicineNamePublic).ToList().Distinct().ToList();

                List<MedicinePrescription> distinctdates = medicines
                .GroupBy(p => new { p.ConsultedDatePublic }) // Group by relevant properties
                .Select(g => g.First()) // Select the first item from each group
                .ToList();

                List<MedicinePrescription> distinctmedicineList = UniqueMedicine.ToList();


                List<MedicinePrescription> distinctMedicine = UniqueMedicine
                                               .GroupBy(p => new { p.MedicineNamePublic }) // Group by relevant properties
                                               .Select(g => g.First()) // Select the first item from each group
                                               .ToList();

                //Create a 5X5 table and insert some dummy record
                Table firstTable = document.Tables.Add(para2.Range, distinctMedicine.Count + 1, distinctdates.Count + 1, ref missing, ref missing);

                firstTable.Borders.Enable = 1;

                //int m = 0;

                //Row row = firstTable.Rows;

                foreach (Row row in firstTable.Rows)
                {
                    int m = 0;

                    foreach (Cell cell in row.Cells)
                    {

                        //Header row

                        if (cell.RowIndex == 1)
                        {
                            if (m == 0)
                            {
                                cell.Range.Text = "Medicine Name";
                            }
                            if (m == 1 && m <= distinctdates.Count)
                            {
                                cell.Range.Text = distinctdates[m - 1].ConsultedDatePublic.ToShortDateString();
                            }
                            if (m == 2 && m <= distinctdates.Count)
                            {
                                cell.Range.Text = distinctdates[m - 1].ConsultedDatePublic.ToShortDateString();
                            }
                            if (m == 3 && m <= distinctdates.Count)
                            {
                                cell.Range.Text = distinctdates[m - 1].ConsultedDatePublic.ToShortDateString();
                            }
                            if (m == 4 && m <= distinctdates.Count)
                            {
                                cell.Range.Text = distinctdates[m - 1].ConsultedDatePublic.ToShortDateString();

                            }
                            if (m == 5 && m <= distinctdates.Count)
                            {
                                cell.Range.Text = distinctdates[m - 1].ConsultedDatePublic.ToShortDateString();
                            }

                            cell.Range.Font.Bold = 1;
                            //other format properties goes here
                            cell.Range.Font.Name = "verdana";
                            cell.Range.Font.Size = 10;
                            //cell.Range.Font.ColorIndex = WdColorIndex.wdGray25;                            
                            cell.Shading.BackgroundPatternColor = WdColor.wdColorGray25;
                            //Center alignment for the Header cells
                            cell.VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                            cell.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

                            m++;

                            if (m > 5)
                            {
                                goto Fix2;
                            }
                        }


                    }

                }

            Fix2:;

                foreach (Column col in firstTable.Columns)
                {
                    int RowIndex = 0;

                    foreach (Row Rowcell in firstTable.Rows)
                    {
                        if (col.Index == 1)
                        {
                            firstTable.Rows[Rowcell.Index + 1].Cells[col.Index].Range.Text = distinctMedicine[RowIndex].MedicineNamePublic.ToString();

                            RowIndex++;

                            if (distinctMedicine.Count == RowIndex)
                            {
                                goto Fix3;
                            }

                        }
                    }

                }

            Fix3:

                for (int j = 0; j < distinctMedicine.Count; j++)
                {
                    for (int i = 1; i <= distinctdates.Count; i++)
                    {
                        if (i == 1)
                        {

                            string targetDate = distinctdates[0].ConsultedDatePublic.ToShortDateString();

                            List<MedicinePrescription> filteredDosageTime = UniqueMedicine
                                .Where(medicine => medicine.ConsultedDatePublic.ToShortDateString() == targetDate && medicine.MedicineNamePublic == distinctMedicine[j].MedicineNamePublic.ToString())
                                .ToList(); // Convert the result back to a List if needed

                            if (filteredDosageTime.Count > 0)
                            {
                                firstTable.Rows[j + 2].Cells[i + 1].Range.Text = filteredDosageTime[0].DosageTimePublic.ToString();
                            }


                        }

                        if (i == 2)
                        {

                            string targetDate = distinctdates[1].ConsultedDatePublic.ToShortDateString();

                            List<MedicinePrescription> filteredDosageTime = UniqueMedicine
                                .Where(medicine => medicine.ConsultedDatePublic.ToShortDateString() == targetDate && medicine.MedicineNamePublic == distinctMedicine[j].MedicineNamePublic.ToString())
                                .ToList(); // Convert the result back to a List if needed

                            if (filteredDosageTime.Count > 0)
                            {
                                firstTable.Rows[j + 2].Cells[i + 1].Range.Text = filteredDosageTime[0].DosageTimePublic.ToString();
                            }

                        }
                        if (i == 3)
                        {

                            string targetDate = distinctdates[2].ConsultedDatePublic.ToShortDateString();

                            List<MedicinePrescription> filteredDosageTime = UniqueMedicine
                                .Where(medicine => medicine.ConsultedDatePublic.ToShortDateString() == targetDate && medicine.MedicineNamePublic == distinctMedicine[j].MedicineNamePublic.ToString())
                                .ToList(); // Convert the result back to a List if needed

                            if (filteredDosageTime.Count > 0)
                            {
                                firstTable.Rows[j + 2].Cells[i + 1].Range.Text = filteredDosageTime[0].DosageTimePublic.ToString();
                            }

                        }

                        if (i == 4)
                        {

                            string targetDate = distinctdates[3].ConsultedDatePublic.ToShortDateString();

                            List<MedicinePrescription> filteredDosageTime = UniqueMedicine
                                .Where(medicine => medicine.ConsultedDatePublic.ToShortDateString() == targetDate && medicine.MedicineNamePublic == distinctMedicine[j].MedicineNamePublic.ToString())
                                .ToList(); // Convert the result back to a List if needed

                            if (filteredDosageTime.Count > 0)
                            {
                                firstTable.Rows[j + 2].Cells[i + 1].Range.Text = filteredDosageTime[0].DosageTimePublic.ToString();
                            }

                        }

                        if (i == 5)
                        {

                            string targetDate = distinctdates[4].ConsultedDatePublic.ToShortDateString();

                            List<MedicinePrescription> filteredDosageTime = UniqueMedicine
                                .Where(medicine => medicine.ConsultedDatePublic.ToShortDateString() == targetDate && medicine.MedicineNamePublic == distinctMedicine[j].MedicineNamePublic.ToString())
                                .ToList(); // Convert the result back to a List if needed

                            if (filteredDosageTime.Count > 0)
                            {
                                firstTable.Rows[j + 2].Cells[i + 1].Range.Text = filteredDosageTime[0].DosageTimePublic.ToString();
                            }

                        }
                    }


                }

                //Save the document
                object filename = CompanionPaths.GetOutputFile("BachFlower", PatientName + ".docx");

                document.SpellingChecked = true;
                document.ShowSpellingErrors = false;
                document.SaveAs2(ref filename);
                document.Close(ref missing, ref missing, ref missing);
                document = null;
                winword.Quit(ref missing, ref missing, ref missing);
                winword = null;

                using (new BoldMessageBox(this))
                {
                    MessageBox.Show("Report is generated Successfully.          ");
                }

                System.Diagnostics.Process.Start(filename.ToString());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                GC.Collect();

            }
        }


        private void cmbDoctorsName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDoctorsName.SelectedItem != null)
            {

                txtPatientName.Text = CmbPatientName.Text;

                if (ComboPopulateFlag == true || CmbPatientName.SelectedItem == null)
                {
                    if (dataGridView1.Rows.Count > 0)
                    {
                        cmdSelect1.Enabled = true;
                        cmdDeleteEntries1.Enabled = true;
                        cmdAddNewConsultation.Enabled = true;
                    }
                    else if (dataGridView1.Rows.Count == 0)
                    {
                        cmdSelect1.Enabled = false;
                        cmdDeleteEntries1.Enabled = false;
                        cmdAddNewConsultation.Enabled = true;
                        cmdGeneratePrescription.Enabled = false;
                    }
                    if (dataGridView2.Rows.Count > 0)
                    {
                        cmdSelect2.Enabled = true;
                        cmdDeleteEntries2.Enabled = true;
                        cmdAddNewConsultation.Enabled = true;
                    }
                    else if (dataGridView2.Rows.Count == 0)
                    {
                        cmdSelect2.Enabled = false;
                        cmdDeleteEntries2.Enabled = false;
                        cmdAddNewConsultation.Enabled = true;
                        cmdGeneratePrescription.Enabled = false;
                    }

                    goto EscapeFix;
                }

                dataGridView1.Rows.Clear();

                dataGridView2.Rows.Clear();

                cmdSaveNewRecord.Enabled = true;

                cmdFirstRecord.Enabled = true;

                cmdNextRecord.Enabled = true;

                cmdPrevRecord.Enabled = true;

                cmdLastRecord.Enabled = true;

                int selectedKey = ((KeyValuePair<int, string>)CmbPatientName.SelectedItem).Key;

                string sql = " SELECT Distinct PatientId,PatientName,DoctorId,DoctorsName,ConsultedDate1 FROM PatientMaster1 order by PatientId,DoctorId,ConsultedDate1";

                dsPopulateGrid = new DataSet();

                SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sql

                DateTime HeaderCell1 = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[0]["ConsultedDate1"].ToString());

                string HeaderCellValue = HeaderCell1.ToShortDateString();

                answer1 = Convert.ToDateTime(HeaderCellValue);

                //DateTime HeaderCell = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[selectedKey - 1]["ConsultedDate"].ToString());

                DateTime SubDate = Convert.ToDateTime(answer1);

                string subs = SubDate.Year.ToString() + "-" + SubDate.Month.ToString() + "-" + SubDate.Day.ToString();

                sql = " Select * from PatientMaster1 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

                dsPopulateGrid = new DataSet();

                dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                dadapter.Fill(dsPopulateGrid, "PatientDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

                try
                {

                    if (dsPopulateGrid.Tables[0].Rows.Count == 0)
                    {
                        //txtPatientName.Text = "";

                        //cmbDoctorsName.Text = "";

                        dtpConsultingDate1.Text = DateTime.Now.ToString();

                        dtpConsultingDate2.Text = DateTime.Now.ToString();

                        txtSymptoms.Text = "";

                        rtbDiagnosis.Text = "";

                        lstSuggestedMedicine.Items.Clear();

                        cmdAddNewConsultation.Enabled = false;

                        cmdSaveNewRecord.Enabled = true;

                        //AddNewRecord = true;

                        AddNewDoctor = true;

                        goto EscapeFix;
                    }
                }
                catch (Exception ex)
                {

                }
                if (dsPopulateGrid.Tables[0].Rows.Count > 0)
                {
                    cmdAddNewConsultation.Enabled = true;

                    txtPatientName.Text = dsPopulateGrid.Tables[0].Rows[0]["PatientName"].ToString();

                    cmbDoctorsName.Text = dsPopulateGrid.Tables[0].Rows[0]["DoctorsName"].ToString();

                    dtpConsultingDate1.Text = dsPopulateGrid.Tables[0].Rows[0]["ConsultedDate1"].ToString();

                    txtSymptoms.Text = dsPopulateGrid.Tables[0].Rows[0]["Symptoms"].ToString();

                    rtbDiagnosis.Text = dsPopulateGrid.Tables[0].Rows[0]["Diagnosis"].ToString();

                    lstSuggestedMedicine.Items.Clear();

                    string SuggestedMedicines = dsPopulateGrid.Tables[0].Rows[0]["SuggestedMedicines"].ToString();

                    if (SuggestedMedicines.Split(',').Length > 0)
                    {
                        for (int i = 0; i < SuggestedMedicines.Split(',').Length; i++)
                        {
                            lstSuggestedMedicine.Items.Add(SuggestedMedicines.Split(',')[i].ToString().Trim());
                        }
                    }


                    //DataSet dsFilteredValues = new DataSet();
                    Boolean Escape1 = false;

                    Boolean Escape2 = false;

                    if (dsPopulateGrid.Tables[0].Rows[0]["PatientMedicine1"].ToString() == "")
                    {
                        dataGridView1.Rows.Clear();
                        cmdSelect1.Enabled = false;
                        cmdDeleteEntries1.Enabled = false;

                        Escape1 = true;
                    }

                    //if (dsPopulateGrid2.Tables[0].Rows[0]["PatientMedicine2"].ToString() == "")
                    //{
                    //    dataGridView2.Rows.Clear();
                    //    cmdSelect2.Enabled = false;
                    //    cmdDeleteEntries2.Enabled = false;
                    //    Escape2 = true;
                    //}

                    if (Escape1 == true)
                    {
                        goto EscapeFix;
                    }

                    dataGridView1.Rows.Clear();

                    cmdSelect1.Enabled = false;

                    cmdDeleteEntries1.Enabled = false;

                    cmdDeleteEntries2.Enabled = false;

                    sql = "Select PatientMedicine1,ConsultedDate1 from PatientMaster1 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

                    DataSet PopulateDoctorMaster = new DataSet();

                    SqlDataAdapter dadapter1 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                    dadapter1.Fill(dsPopulateGrid, "PatientMaster");

                    for (int k = 0; k < dsPopulateGrid.Tables[0].Rows.Count; k++)
                    {

                        if (dsPopulateGrid.Tables[0].Rows[k]["PatientMedicine1"].ToString() == "")
                        {
                            continue;
                        }

                        DateTime HeaderCell2 = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[k]["ConsultedDate1"].ToString());

                        string HeaderCellValue2 = HeaderCell2.ToShortDateString();

                        answer2 = Convert.ToDateTime(HeaderCellValue2);

                        dataGridView1.Rows.Add();

                        dataGridView1.Rows[k].HeaderCell.Value = HeaderCellValue2.ToString();

                        DataSet dsFillGrid = new DataSet();

                        StringReader sr2 = new StringReader(dsPopulateGrid.Tables[0].Rows[k]["PatientMedicine1"].ToString());

                        dsFillGrid.ReadXml(sr2);

                        dataGridView1.Rows[k].Cells[0].Value = dsFillGrid.Tables[0].Rows[0]["AGRIMONY"].ToString();

                        dataGridView1.Rows[k].Cells[1].Value = dsFillGrid.Tables[0].Rows[0]["ASPEN"].ToString();

                        dataGridView1.Rows[k].Cells[2].Value = dsFillGrid.Tables[0].Rows[0]["BEECH"].ToString();

                        dataGridView1.Rows[k].Cells[3].Value = dsFillGrid.Tables[0].Rows[0]["CENTAURY"].ToString();

                        dataGridView1.Rows[k].Cells[4].Value = dsFillGrid.Tables[0].Rows[0]["CERATO"].ToString();

                        dataGridView1.Rows[k].Cells[5].Value = dsFillGrid.Tables[0].Rows[0]["CHERRYPLUM"].ToString();

                        dataGridView1.Rows[k].Cells[6].Value = dsFillGrid.Tables[0].Rows[0]["CHESTNUTBUD"].ToString();

                        dataGridView1.Rows[k].Cells[7].Value = dsFillGrid.Tables[0].Rows[0]["CHICORY"].ToString();

                        dataGridView1.Rows[k].Cells[8].Value = dsFillGrid.Tables[0].Rows[0]["CLEMATIS"].ToString();

                        dataGridView1.Rows[k].Cells[9].Value = dsFillGrid.Tables[0].Rows[0]["CRABAPPLE"].ToString();

                        dataGridView1.Rows[k].Cells[10].Value = dsFillGrid.Tables[0].Rows[0]["ELM"].ToString();

                        dataGridView1.Rows[k].Cells[11].Value = dsFillGrid.Tables[0].Rows[0]["GENTIAN"].ToString();

                        dataGridView1.Rows[k].Cells[12].Value = dsFillGrid.Tables[0].Rows[0]["GORSE"].ToString();

                        dataGridView1.Rows[k].Cells[13].Value = dsFillGrid.Tables[0].Rows[0]["HEATHER"].ToString();

                        dataGridView1.Rows[k].Cells[14].Value = dsFillGrid.Tables[0].Rows[0]["HOLLY"].ToString();

                        dataGridView1.Rows[k].Cells[15].Value = dsFillGrid.Tables[0].Rows[0]["HONEYSUCKLE"].ToString();

                        dataGridView1.Rows[k].Cells[16].Value = dsFillGrid.Tables[0].Rows[0]["HORNBEAM"].ToString();

                        dataGridView1.Rows[k].Cells[17].Value = dsFillGrid.Tables[0].Rows[0]["IMPATIENS"].ToString();

                        dataGridView1.Rows[k].Cells[18].Value = dsFillGrid.Tables[0].Rows[0]["LARCH"].ToString();

                        dataGridView1.Rows[k].Cells[19].Value = dsFillGrid.Tables[0].Rows[0]["MIMULUS"].ToString();

                        if (dsPopulateGrid.Tables[0].Rows[k]["IsDeleted"].ToString() == "False")
                        {
                            dataGridView1.Rows[k].DefaultCellStyle.BackColor = Color.White;

                            dataGridView1.Rows[k].Cells[20].Value = "false";
                        }
                        else if (dsPopulateGrid.Tables[0].Rows[k]["IsDeleted"].ToString() == "True" && dataGridView1.Rows[k].DefaultCellStyle.BackColor != Color.LightGreen)
                        {
                            dataGridView1.Rows[k].DefaultCellStyle.BackColor = Color.Red;

                            dataGridView1.Rows[k].Cells[20].Value = "true";

                        }

                    }

                    //JumpStatement:;

                    sql = " Select * from PatientMaster2 where PatientId = " + selectedKey + " and DoctorId = " + cmbDoctorsName.SelectedValue + "";

                    DataSet PopulateDoctorMaster2 = new DataSet();

                    SqlDataAdapter dadapter2 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

                    dadapter2.Fill(PopulateDoctorMaster2, "PatientMaster");

                    if (PopulateDoctorMaster2.Tables[0].Rows.Count > 0)
                    {

                        txtPatientName.Text = PopulateDoctorMaster2.Tables[0].Rows[0]["PatientName"].ToString();

                        cmbDoctorsName.Text = PopulateDoctorMaster2.Tables[0].Rows[0]["DoctorsName"].ToString();

                        dtpConsultingDate2.Text = PopulateDoctorMaster2.Tables[0].Rows[0]["ConsultedDate2"].ToString();

                        txtSymptoms.Text = PopulateDoctorMaster2.Tables[0].Rows[0]["Symptoms"].ToString();

                        rtbDiagnosis.Text = PopulateDoctorMaster2.Tables[0].Rows[0]["Diagnosis"].ToString();

                        lstSuggestedMedicine.Items.Clear();

                        SuggestedMedicines = PopulateDoctorMaster2.Tables[0].Rows[0]["SuggestedMedicines"].ToString();

                        lstSuggestedMedicine.Items.Clear();

                        if (SuggestedMedicines.Split(',').Length > 0)
                        {
                            for (int i = 0; i < SuggestedMedicines.Split(',').Length; i++)
                            {
                                lstSuggestedMedicine.Items.Add(SuggestedMedicines.Split(',')[i].ToString().Trim());
                            }
                        }
                    }
                    for (int m = 0; m < PopulateDoctorMaster2.Tables[0].Rows.Count; m++)
                    {
                        if (PopulateDoctorMaster2.Tables[0].Rows[m]["PatientMedicine2"].ToString() == "")
                        {
                            continue;
                        }

                        StringReader sr3 = new StringReader(PopulateDoctorMaster2.Tables[0].Rows[m]["PatientMedicine2"].ToString());

                        DateTime HeaderCell3 = Convert.ToDateTime(PopulateDoctorMaster2.Tables[0].Rows[m]["ConsultedDate2"].ToString());

                        string HeaderCellValue3 = HeaderCell3.ToShortDateString();

                        answer2 = Convert.ToDateTime(HeaderCellValue3);

                        dataGridView2.Rows.Add();

                        dataGridView2.Rows[m].HeaderCell.Value = HeaderCellValue3.ToString();

                        DataSet dsFillGrid = new DataSet();

                        dsFillGrid.ReadXml(sr3);

                        dataGridView2.Rows[m].Cells[0].Value = dsFillGrid.Tables[0].Rows[0]["OAK"].ToString();
                        dataGridView2.Rows[m].Cells[1].Value = dsFillGrid.Tables[0].Rows[0]["OLIVE"].ToString();
                        dataGridView2.Rows[m].Cells[2].Value = dsFillGrid.Tables[0].Rows[0]["PINE"].ToString();
                        dataGridView2.Rows[m].Cells[3].Value = dsFillGrid.Tables[0].Rows[0]["REDCHESTNUT"].ToString();
                        dataGridView2.Rows[m].Cells[4].Value = dsFillGrid.Tables[0].Rows[0]["ROCKROSE"].ToString();
                        dataGridView2.Rows[m].Cells[5].Value = dsFillGrid.Tables[0].Rows[0]["ROCKWATER"].ToString();
                        dataGridView2.Rows[m].Cells[6].Value = dsFillGrid.Tables[0].Rows[0]["SCLERANTHUS"].ToString();
                        dataGridView2.Rows[m].Cells[7].Value = dsFillGrid.Tables[0].Rows[0]["STAROFBETHLEHEM"].ToString();
                        dataGridView2.Rows[m].Cells[8].Value = dsFillGrid.Tables[0].Rows[0]["SWEETCHESTNUT"].ToString();
                        dataGridView2.Rows[m].Cells[9].Value = dsFillGrid.Tables[0].Rows[0]["VERVAIN"].ToString();
                        dataGridView2.Rows[m].Cells[10].Value = dsFillGrid.Tables[0].Rows[0]["VINE"].ToString();
                        dataGridView2.Rows[m].Cells[11].Value = dsFillGrid.Tables[0].Rows[0]["WALNUT"].ToString();
                        dataGridView2.Rows[m].Cells[12].Value = dsFillGrid.Tables[0].Rows[0]["WATERVIOLET"].ToString();
                        dataGridView2.Rows[m].Cells[13].Value = dsFillGrid.Tables[0].Rows[0]["WHITECHESTNUT"].ToString();
                        dataGridView2.Rows[m].Cells[14].Value = dsFillGrid.Tables[0].Rows[0]["WILDOAT"].ToString();
                        dataGridView2.Rows[m].Cells[15].Value = dsFillGrid.Tables[0].Rows[0]["WILDROSE"].ToString();
                        dataGridView2.Rows[m].Cells[16].Value = dsFillGrid.Tables[0].Rows[0]["WILLOW"].ToString();
                        dataGridView2.Rows[m].Cells[17].Value = dsFillGrid.Tables[0].Rows[0]["RESCUEREMEDY"].ToString();

                        if (PopulateDoctorMaster2.Tables[0].Rows[m]["IsDeleted"].ToString() == "False")
                        {
                            dataGridView2.Rows[m].DefaultCellStyle.BackColor = Color.White;

                            dataGridView2.Rows[m].Cells[18].Value = "false";
                        }
                        else if (PopulateDoctorMaster2.Tables[0].Rows[m]["IsDeleted"].ToString() == "True" && dataGridView2.Rows[m].DefaultCellStyle.BackColor != Color.LightGreen)
                        {
                            dataGridView2.Rows[m].DefaultCellStyle.BackColor = Color.Red;

                            dataGridView2.Rows[m].Cells[18].Value = "true";

                        }

                    }

                    cmdDeleteEntries1.Enabled = true;

                    cmdDeleteEntries2.Enabled = true;
                }

            EscapeFix:;

            }

        }


    }


}

    




  






