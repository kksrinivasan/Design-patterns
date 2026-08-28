using BACHFLOWERXML.BaseClassFiles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BACHFLOWERXML
{
    public partial class frmAppointmentMaster : Form
    {
        public static string HourValue;

        public static string MinuteValue;

        public static string Specializaion;

        public static string DoctorsName;

        public static string AppointmentDate;

        public Boolean ComboPopulateFlag;

        public DataSet dsPopulateGrid = new DataSet();

        public APPOINTMENTMASTER objAppointment = new APPOINTMENTMASTER();

        public FileReader objConn = new FileReader();
        public frmAppointmentMaster()
        {
            InitializeComponent();
        }

        private void frmAppointmentMaster_Load(object sender, EventArgs e)
        {
            cmbHour.Enabled = false;

            cmbMinute.Enabled = false;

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

            if (HourValue != null)
            {
                cmbHour.Text = HourValue.ToString();

                cmbMinute.Text = MinuteValue.ToString();
            }

            //Code to be changed

            txtDoctorsName.Text = DoctorsName.ToString();

            txtSpecialization.Text = Specializaion.ToString();

            txtDoctorsName.ReadOnly = true;

            txtSpecialization.ReadOnly = true;

            txtDoctorFees.Text = "500";

            PopulateFlowerValues();

            dgvAppointmentMaster.Columns.Add("DoctorsName", "DoctorsName");
            dgvAppointmentMaster.Columns.Add("PatientName", "PatientName");
            dgvAppointmentMaster.Columns.Add("DoctorFees", "DoctorFees");
            dgvAppointmentMaster.Columns.Add("AppointmentDate", "AppointmentDate");
            dgvAppointmentMaster.Columns.Add("AppointmentSlot", "AppointmentSlot");

            // Auto-resize a specific column
            dgvAppointmentMaster.AutoResizeColumn(0, DataGridViewAutoSizeColumnMode.AllCells);

            dgvAppointmentMaster.AutoResizeColumn(1, DataGridViewAutoSizeColumnMode.AllCells);

            dgvAppointmentMaster.AutoResizeColumn(2, DataGridViewAutoSizeColumnMode.AllCells);

            dgvAppointmentMaster.AutoResizeColumn(3, DataGridViewAutoSizeColumnMode.AllCells);

            dgvAppointmentMaster.AutoResizeColumn(4, DataGridViewAutoSizeColumnMode.AllCells);

            // Auto-resize all columns
            dgvAppointmentMaster.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            PopulateGrid();
            
            cmdSaveNewRecord.Enabled = false;

            dtpAppointmentDate.Enabled = false;

            dtpAppointmentDate.Value = Convert.ToDateTime(AppointmentDate.ToString());

        }

        private void PopulateGrid()
        {
            string sql = " SELECT * FROM AppointmentMaster order by AppointmentId";

            dsPopulateGrid = new DataSet();

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            dgvAppointmentMaster.Rows.Clear();

            for (int i = 0; i < dsPopulateGrid.Tables[0].Rows.Count; i++)
            {
                dgvAppointmentMaster.Rows.Add();

                dgvAppointmentMaster.Rows[i].HeaderCell.Value = dsPopulateGrid.Tables[0].Rows[i]["AppointmentId"].ToString();

                dgvAppointmentMaster.Rows[i].HeaderCell.Style.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Pixel);

                dgvAppointmentMaster.Rows[i].Cells["DoctorsName"].Value = dsPopulateGrid.Tables[0].Rows[i]["DoctorsName"].ToString();

                dgvAppointmentMaster.Rows[i].Cells["PatientName"].Value = dsPopulateGrid.Tables[0].Rows[i]["PatientName"].ToString();

                double DoctorsFees = Convert.ToDouble(dsPopulateGrid.Tables[0].Rows[i]["DoctorFees"].ToString());
                double roundedValue = Math.Round(DoctorsFees, 0); // Rounds to nearest whole number
                string formattedValue = roundedValue.ToString(); // Result: "123"

                dgvAppointmentMaster.Rows[i].Cells["DoctorFees"].Value = formattedValue;

                DateTime AppointmentDate = Convert.ToDateTime(dsPopulateGrid.Tables[0].Rows[i]["AppointmentDate"]);

                string formattedDate = AppointmentDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

                dgvAppointmentMaster.Rows[i].Cells["AppointmentDate"].Value = formattedDate.ToString();

                dgvAppointmentMaster.Rows[i].Cells["AppointmentSlot"].Value = dsPopulateGrid.Tables[0].Rows[i]["AppointmentSlot"].ToString();
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pnlScroll_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdRealignment_Click(object sender, EventArgs e)
        {
            //dgvDoctorMaster.Columns[e.ColumnIndex].DisplayIndex = 0;

            //dgvDoctorMaster.Columns[e.ColumnIndex].SortMode = DataGridViewColumnSortMode.Automatic;
        }

        private void dgvAppointmentMaster_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvAppointmentMaster.Columns[e.ColumnIndex].SortMode = DataGridViewColumnSortMode.Automatic;
        }

        private void PopulateFlowerValues()
        {
            if (dsPopulateGrid.Tables.Count > 0)
            {
                dsPopulateGrid.Tables[0].Rows.Clear();
            }

            string sql = " SELECT * FROM PatientMaster1 order by PatientId";

            dsPopulateGrid = new DataSet();

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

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

                //CmbPatientName.SelectedIndexChanged += CmbPatientName_SelectedIndexChanged;

                ComboPopulateFlag = false;

                //UpdateChildGrids();

            }

        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            objAppointment.AppointmentId = GeneratedAppointmentId(true);
            objAppointment.DoctorsName = txtDoctorsName.Text.ToString();
            objAppointment.PatientId = CmbPatientName.SelectedIndex + 1;
            objAppointment.PatientName = CmbPatientName.Text.ToString();

            //double myDouble = 123.456;
            //double roundedValue = Math.Round(myDouble, 0); // Rounds to nearest whole number
            //string formattedValue = roundedValue.ToString(); // Result: "123"

            objAppointment.DoctorsFees = Convert.ToDouble(txtDoctorFees.Text.ToString());
            double roundedValue = Math.Round(objAppointment.DoctorsFees, 0); // Rounds to nearest whole number
            string formattedValue = roundedValue.ToString(); // Result: "123"

            DateTime AppointmentDate = Convert.ToDateTime(dtpAppointmentDate.Value.ToShortDateString());

            string formattedDate = AppointmentDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

            objAppointment.AppointmentDate = formattedDate.ToString();
            objAppointment.AppointmentSlot = cmbHour.Text.ToString() + ":" +cmbMinute.Text.ToString();
            objAppointment.IsDeleted = false;

            dgvAppointmentMaster.Rows.Add();

            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].HeaderCell.Value = objAppointment.AppointmentId.ToString();

            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].Cells["DoctorsName"].Value = objAppointment.DoctorsName;
            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].Cells["PatientName"].Value = objAppointment.PatientName;
            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].Cells["DoctorFees"].Value = formattedValue;
            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].Cells["AppointmentDate"].Value = objAppointment.AppointmentDate;
            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].Cells["AppointmentSlot"].Value = objAppointment.AppointmentSlot;
            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightGreen;

            // Auto-size a specific column to fit its header content
            dgvAppointmentMaster.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dgvAppointmentMaster.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dgvAppointmentMaster.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dgvAppointmentMaster.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dgvAppointmentMaster.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            
            // Auto-size all columns to fill the available space proportionally
            dgvAppointmentMaster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].HeaderCell.Style.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Pixel);

            cmdAddNewRecord.Enabled = false;

            cmdSaveNewRecord.Enabled = true;
        }

        private void dgvAppointmentMaster_ColumnHeadersBorderStyleChanged(object sender, EventArgs e)
        {

        }

        private void dgvAppointmentMaster_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvAppointmentMaster.Columns[e.ColumnIndex].DisplayIndex = 0;
        }

        private int GeneratedAppointmentId(bool NewRecord)
        {
            int GeneratedAppointmentId = 1;

            string sql = "Select Max(AppointmentId) as MaxValue from AppointmentMaster";

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            DataSet ds = new DataSet();

            dadapter.Fill(ds, "AppointmentMaster"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (NewRecord == true)
            {
                if (ds.Tables[0].Rows[0]["MaxValue"].ToString() == "")
                {
                    GeneratedAppointmentId = 1;

                    return GeneratedAppointmentId;
                }
                if (Convert.ToInt32(ds.Tables[0].Rows[0]["MaxValue"]) == 0)
                {
                    GeneratedAppointmentId = 1;

                    return GeneratedAppointmentId;
                }
            }

            sql = "Select Max(AppointmentId) as MaxValue from AppointmentMaster";

            SqlDataAdapter dadapter2 = new SqlDataAdapter(sql, objConn.ReadConnectionString());

            DataSet ds2 = new DataSet();

            dadapter2.Fill(ds2, "AppointmentMaster"); // Filling the DataSet with the records returned by SQL statemetns written in sqldataadapte

            if (NewRecord == true)
            {
                GeneratedAppointmentId = Convert.ToInt32(ds2.Tables[0].Rows[0]["MaxValue"]) + 1;

                return GeneratedAppointmentId;
            }

            return GeneratedAppointmentId;
        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (dgvAppointmentMaster.SelectedRows.Count == 0) { return; }

            objAppointment.AppointmentId = Convert.ToInt32(GeneratedAppointmentId(true));

            SaveProperValues();

            cmdAddNewRecord.Enabled = true;

            dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].DefaultCellStyle.BackColor = Color.White;

            //PopulateFlowerValues();

            //cmdAddNewFlower.Enabled = true;

            //cmdAddNewRecord.BackColor = Color.Green;
        }

        private void SaveProperValues()
        {

            SqlConnection connection = new SqlConnection(objConn.ReadConnectionString());

            connection.Open();

            using (var command = new SqlCommand("Insert into AppointmentMaster (AppointmentId,DoctorsName,AppointmentSlot,DoctorFees,AppointmentDate,PatientName,IsDeleted) values (@AppointmentId,@DoctorsName,@AppointmentSlot,@DoctorFees,@AppointmentDate,@PatientName,@IsDeleted)", connection))
            {
                var param1 = new SqlParameter("@AppointmentId", SqlDbType.BigInt)
                {
                    Value = objAppointment.AppointmentId
                };

                command.Parameters.Add(param1);

                var param2 = new SqlParameter("@DoctorsName", SqlDbType.VarChar)
                {
                    Value = objAppointment.DoctorsName
                };

                command.Parameters.Add(param2);

                var param3 = new SqlParameter("@AppointmentSlot", SqlDbType.VarChar)
                {
                    Value = objAppointment.AppointmentSlot
                };

                command.Parameters.Add(param3);

                var param4 = new SqlParameter("@DoctorFees", SqlDbType.VarChar)
                {
                    Value = objAppointment.DoctorsFees
                };

                command.Parameters.Add(param4);

                var param5 = new SqlParameter("@AppointmentDate", SqlDbType.Date)
                {
                    Value = objAppointment.AppointmentDate
                };

                command.Parameters.Add(param5);

                var param6 = new SqlParameter("@PatientName", SqlDbType.VarChar)
                {
                    Value = objAppointment.PatientName
                };

                command.Parameters.Add(param6);

                var param7 = new SqlParameter("@IsDeleted", SqlDbType.Bit)
                {
                    Value = objAppointment.IsDeleted
                };

                command.Parameters.Add(param7);
                
                int rowsAffected = command.ExecuteNonQuery();
            
            }


            using (new BoldMessageBox(this))
            {
                MessageBox.Show("Appointment Information is saved successfully.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            
        }

        private void cmdDeleteAppointment_Click(object sender, EventArgs e)
        {
            if (dgvAppointmentMaster.Rows.Count == 0)
            {
                return;
            }

            string sql = "Delete from AppointmentMaster where AppointmentId = " + dgvAppointmentMaster.Rows[dgvAppointmentMaster.CurrentRow.Index].HeaderCell.Value + "";

            SqlConnection connection = new SqlConnection(objConn.ReadConnectionString());

            connection.Open();

            using (var DeleteCommand = new SqlCommand(sql, connection))
            {
                DeleteCommand.ExecuteNonQuery();
            }

            //dgvAppointmentMaster.Rows.RemoveAt(dgvAppointmentMaster.CurrentRow.Index);

            //UpdateAndRegenerateAppointmentIdValues(Convert.ToInt32(dgvAppointmentMaster.Rows[dgvAppointmentMaster.CurrentRow.Index].HeaderCell.Value));

            UpdateAndRegenerateAppointmentIdValues();

            PopulateGrid();

            cmdAddNewRecord.Enabled = true;

        }

        private void UpdateAndRegenerateAppointmentIdValues()
        {
            string sql = "SELECT ROW_NUMBER() OVER(ORDER BY AppointmentId ASC) AS ID, AppointmentId FROM APPOINTMENTMASTER ORDER BY ID";

            SqlConnection connection = new SqlConnection(objConn.ReadConnectionString());

            connection.Open();

            dsPopulateGrid = new DataSet();

            SqlDataAdapter dadapter = new SqlDataAdapter(sql, connection);

            dadapter.Fill(dsPopulateGrid, "FlowerDetails"); 

            for (int i = 0; i < dsPopulateGrid.Tables[0].Rows.Count; i++)
            {
                sql = "update AppointmentMaster set AppointmentId = " + dsPopulateGrid.Tables[0].Rows[i]["ID"] + " where AppointmentId = " + dsPopulateGrid.Tables[0].Rows[i]["AppointmentId"] + "";

                using (var cmd = new SqlCommand(sql, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                sql = "SELECT ROW_NUMBER() OVER(ORDER BY AppointmentId ASC) AS ID, AppointmentId FROM APPOINTMENTMASTER ORDER BY ID";

                dsPopulateGrid = new DataSet();

                dadapter = new SqlDataAdapter(sql, connection);

                dadapter.Fill(dsPopulateGrid, "FlowerDetails");

            }
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            if (dgvAppointmentMaster.RowCount > 0)
            {
                dgvAppointmentMaster.CurrentCell = dgvAppointmentMaster.Rows[0].Cells[0];
            }
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            if (dgvAppointmentMaster.CurrentCell != null)
            {
                int currentRowIndex = dgvAppointmentMaster.CurrentCell.RowIndex;
                if (currentRowIndex < dgvAppointmentMaster.Rows.Count - 1) // Check if not the last row
                {
                    dgvAppointmentMaster.CurrentCell = dgvAppointmentMaster.Rows[currentRowIndex + 1].Cells[0];
                }
            }
        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {
            if (dgvAppointmentMaster.CurrentCell != null)
            {
                int currentRowIndex = dgvAppointmentMaster.CurrentCell.RowIndex;
                if (currentRowIndex > 0)
                {
                    // Set the CurrentCell to the first cell of the previous row
                    dgvAppointmentMaster.CurrentCell = dgvAppointmentMaster.Rows[currentRowIndex - 1].Cells[0];
                }
            }
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            // Assuming your DataGridView is named 'dataGridView1'

            if (dgvAppointmentMaster.RowCount > 0)
            {
                // Set the FirstDisplayedScrollingRowIndex to the index of the last row.
                // RowCount - 1 gives the index of the last row (since indexes are 0-based).
                dgvAppointmentMaster.CurrentCell = dgvAppointmentMaster.Rows[dgvAppointmentMaster.Rows.Count - 1].Cells[0];
            }
        }

        private void cmdAddNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdAddNewRecord.Enabled == false)
            {
                // Set the background color to red
                cmdAddNewRecord.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdAddNewRecord.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }

        }

        private void cmdDeleteAppointment_EnabledChanged(object sender, EventArgs e)
        {
            // Check if the button is disabled
            if (cmdDeleteAppointment.Enabled == false) 
            {
                // Set the background color to red
                cmdDeleteAppointment.BackColor = System.Drawing.Color.MistyRose;
            }
            else
            {
                // Set the background color to a default or different color when enabled
                cmdDeleteAppointment.BackColor = System.Drawing.Color.LightBlue; // Or any other default color
            }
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
    }
}
