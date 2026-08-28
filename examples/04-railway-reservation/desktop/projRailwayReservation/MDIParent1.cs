using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projRailwayReservation
{
    public partial class MDIParent1 : Form
    {
        private int childFormNumber = 0;

        public MDIParent1()
        {
            InitializeComponent();
        }

        
        private void trainMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrainMaster frm = new frmTrainMaster();
            frm.ShowDialog();
        }

        

        private void passengerMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
         
        }

        private void stationMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStationMaster frm = new frmStationMaster();

            frm.ShowDialog();
        }
        private void TrainStationMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrainStation frmTrainStation = new frmTrainStation();
            frmTrainStation.ShowDialog();
        }

        private void tpTrainSchedule_Click(object sender, EventArgs e)
        {
            frmTrainStationSheduleInfo frm = new frmTrainStationSheduleInfo();
            frm.ShowDialog();
        }

        private void passengerMasterToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmTrainPassengerInfo frm = new frmTrainPassengerInfo();
            frm.ShowDialog();
        }

        private void seatMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrainBooking frm = new frmTrainBooking();
            frm.ShowDialog();
        }

        

        private void MDIParent1_Load(object sender, EventArgs e)
        {

        }

        private void SeatingMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSeatMaster frm = new frmSeatMaster();
            frm.ShowDialog();
        }

        private void trainToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrainsPlyingReport frm = new frmTrainsPlyingReport();
            frm.ShowDialog();
        }

        private void trainStationReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConsolidatedStation frm = new frmConsolidatedStation();
            frm.ShowDialog();
        }

        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            frmTrainScheduleReport frm = new frmTrainScheduleReport();
            frm.ShowDialog();
        }

        private void trainScheduleReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrainBookingReport frm = new frmTrainBookingReport();
            frm.ShowDialog();
        }

        private void trainSeaReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrainSeatReport frm = new frmTrainSeatReport();
            frm.ShowDialog();
        }

        private void trainPassengerReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TrainPassengerReport frm = new TrainPassengerReport();
            frm.ShowDialog();
        }
    }
}
