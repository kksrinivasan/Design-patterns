using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BACHFLOWERXML;

namespace projBachFlowerFacade
{
    public partial class frmMDI : Form
    {
        public frmMDI()
        {
            InitializeComponent();
        }

        private void cmdPatientMaster_Click(object sender, EventArgs e)
        {
            frmPatientMaster frmPatientMaster = new frmPatientMaster();

            frmPatientMaster.ShowDialog();
        }

        private void cmdDoctorMaster_Click(object sender, EventArgs e)
        {
            BACHDoctorsMaster frm = new BACHDoctorsMaster();
            
            frm.ShowDialog();
        }

        private void cmdSymptomsAndPrescription_Click(object sender, EventArgs e)
        {
            frmAddFlowerMedicine frm = new frmAddFlowerMedicine();

            frm.ShowDialog();
        }

        private void frmMDI_Load(object sender, EventArgs e)
        {

        }

        private void cmdMedicineAndPrescription_Click(object sender, EventArgs e)
        {
            
        }
    }
}
