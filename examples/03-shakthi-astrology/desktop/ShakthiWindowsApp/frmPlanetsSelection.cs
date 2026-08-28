using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    public partial class frmPlanetsSelection : Form
    {
        public Boolean IsSurianEnabled;
        public Boolean IsBudhanEnabled;
        public Boolean IsSukiranEnabled;
        public Boolean IsChandiranEnabled;
        public Boolean IsChevvaiEnabled;
        public Boolean IsGuruEnabled;
        public Boolean IsSaniEnabled;
        public Boolean IsRahuEnabled;
        public Boolean IsKetuEnabled;
        public Boolean IsLagnamEnabled;
        public Boolean GlobalSurianEnabled;
        public Boolean GlobalBudhanEnabled;
        public Boolean GlobalSukiranEnabled;
        public Boolean GlobalChandiranEnabled;
        public Boolean GlobalChevvaiEnabled;
        public Boolean GlobalGuruEnabled;
        public Boolean GlobalSaniEnabled;
        public Boolean GlobalRahuEnabled;
        public Boolean GlobalKetuEnabled;
        public Boolean GlobalLagnamEnabled;

        public Boolean IsLoadFlag;

        public frmPlanetsSelection()
        {
            InitializeComponent();
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdOK_Click(object sender, EventArgs e)
        {
            bool AllTrue = true;
            if (chkSurian.Checked == true)
            {
                IsSurianEnabled = true;
            }
            else
            {
                IsSurianEnabled = false;
                AllTrue = false;
            }
            if (chkBudhan.Checked == true)
            {
                IsBudhanEnabled = true;
            }
            else
            {
                IsBudhanEnabled = false;
                AllTrue = false;
            }
            if (chkSukiran.Checked == true)
            {
                IsSukiranEnabled = true;
            }
            else
            {
                IsSukiranEnabled = false;
                AllTrue = false;
            }
            if (chkChandiran.Checked == true)
            {
                IsChandiranEnabled = true;
            }
            else
            {
                IsChandiranEnabled = false;
                AllTrue = false;
            }
            if (chkChevvai.Checked == true)
            {
                IsChevvaiEnabled = true;
            }
            else
            {
                IsChevvaiEnabled = false;
                AllTrue = false;
            }
            if (chkGuru.Checked == true)
            {
                IsGuruEnabled = true;
            }
            else
            {
                IsGuruEnabled = false;
                AllTrue = false;
            }
            if (chkSani.Checked == true)
            {
                IsSaniEnabled = true;
            }
            else
            {
                IsSaniEnabled = false;
                AllTrue = false;
            }
            if (chkRahu.Checked == true)
            {
                IsRahuEnabled = true;
            }
            else
            {
                IsRahuEnabled = false;
                AllTrue = false;
            }
            if (chkKetu.Checked == true)
            {
                IsKetuEnabled = true;
            }
            else
            {
                IsKetuEnabled = false;
                AllTrue = false;
            }
            if (chkIsLagnam.Checked == true)
            {
                IsLagnamEnabled = true;
            }
            else
            {
                IsLagnamEnabled = false;
            }
            if (AllTrue == true)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "All Planets cannot be selected in the same house.", "House and Planets Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            this.Close();
        }

        private void frmPlanetsSelection_Load(object sender, EventArgs e)
        {
            IsLoadFlag = true;
            chkRahu.CheckedChanged -= chkRahu_CheckedChanged;
            chkRahu.Checked = false;
            chkRahu.CheckedChanged += chkRahu_CheckedChanged;

            chkKetu.CheckedChanged -= chkKetu_CheckedChanged;
            chkKetu.Checked = false;
            chkKetu.CheckedChanged += chkKetu_CheckedChanged;

            chkSurian.CheckedChanged -= chkSurian_CheckedChanged;
            chkSurian.Checked = false;
            chkSurian.CheckedChanged += chkSurian_CheckedChanged;

            chkBudhan.CheckedChanged -= chkBudhan_CheckedChanged;
            chkBudhan.Checked = false;
            chkBudhan.CheckedChanged += chkBudhan_CheckedChanged;

            chkSukiran.CheckedChanged -= chkSukiran_CheckedChanged;
            chkSukiran.Checked = false;
            chkSukiran.CheckedChanged += chkSukiran_CheckedChanged;

            chkChandiran.CheckedChanged -= chkChandiran_CheckedChanged;
            chkChandiran.Checked = false;
            chkChandiran.CheckedChanged += chkChandiran_CheckedChanged;

            chkChevvai.CheckedChanged -= chkChevvai_CheckedChanged;
            chkChevvai.Checked = false;
            chkChevvai.CheckedChanged += chkChevvai_CheckedChanged;

            chkGuru.CheckedChanged -= chkGuru_CheckedChanged;
            chkGuru.Checked = false;
            chkGuru.CheckedChanged += chkGuru_CheckedChanged;

            chkSani.CheckedChanged -= chkSani_CheckedChanged;
            chkSani.Checked = false;
            chkSani.CheckedChanged += chkSani_CheckedChanged;

            chkIsLagnam.CheckedChanged -= chkIsLagnam_CheckedChanged;
            chkIsLagnam.Checked = false;
            chkIsLagnam.CheckedChanged += chkIsLagnam_CheckedChanged;

            if (IsSurianEnabled == true)
            {
                chkSurian.Checked = true;
            }
            else
            {
                chkSurian.Checked = false;
            }
            if (IsBudhanEnabled == true)
            {
                chkBudhan.Checked = true;
            }
            else
            {
                chkBudhan.Checked = false;
            }
            if (IsSukiranEnabled == true)
            {
                chkSukiran.Checked = true;
            }
            else
            {
                chkSukiran.Checked = false;
            }
            if (IsChandiranEnabled == true)
            {
                chkChandiran.Checked = true;
            }
            else
            {
                chkChandiran.Checked = false;
            }
            if (IsChevvaiEnabled== true)
            {
                chkChevvai.Checked = true;
            }
            else
            {
                chkChevvai.Checked = false;
            }
            if (IsGuruEnabled == true)
            {
                chkGuru.Checked = true;
            }
            else
            {
                chkGuru.Checked = false;
            }
            if (IsSaniEnabled == true)
            {
                chkSani.Checked = true;
            }
            else
            {
                chkSani.Checked = false;
            }
            if (IsRahuEnabled == true)
            {
                chkRahu.Checked = true;
            }
            else
            {
                chkRahu.Checked = false;
            }
            if (IsKetuEnabled == true)
            {
                chkKetu.Checked = true;
            }
            else
            {
                chkKetu.Checked = false;
            }
            if (IsLagnamEnabled == true)
            {
                chkIsLagnam.Checked = true;
            }
            else
            {
                chkIsLagnam.Checked = false;
            }

            IsLoadFlag = false;
        }

        private void chkSurian_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalSurianEnabled == true && IsLoadFlag == false && IsSurianEnabled == false)
            {
                MessageBox.Show(this,"This Planet is already selected in some other house. Kindly uncheck the same and select here.","Validation",MessageBoxButtons.OK,MessageBoxIcon.Information);
                chkSurian.CheckedChanged -= chkSurian_CheckedChanged;
                chkSurian.Checked = false;
                chkSurian.CheckedChanged += chkSurian_CheckedChanged;
            }
            else if (chkSurian.Checked == true)
            {
                GlobalSurianEnabled = true;
            }
            if (chkSurian.Checked == false && IsSurianEnabled == true)
            {
                GlobalSurianEnabled = false;
            }
        }

        private void chkBudhan_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalBudhanEnabled == true && IsLoadFlag == false && IsBudhanEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkBudhan.CheckedChanged -= chkBudhan_CheckedChanged;
                chkBudhan.Checked = false;
                chkBudhan.CheckedChanged += chkBudhan_CheckedChanged;
            }
            else if (chkBudhan.Checked == true)
            {
                GlobalBudhanEnabled = true;
            }
            if (chkBudhan.Checked == false && IsBudhanEnabled == true)
            {
                GlobalBudhanEnabled = false;
            }
        }

        private void chkSukiran_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalSukiranEnabled == true && IsLoadFlag == false && IsSukiranEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkSukiran.CheckedChanged -= chkSukiran_CheckedChanged;
                chkSukiran.Checked = false;
                chkSukiran.CheckedChanged += chkSukiran_CheckedChanged;
            }
            else if (chkSukiran.Checked == true)
            {
                GlobalSukiranEnabled = true;
            }
            if (chkSukiran.Checked == false && IsSukiranEnabled == true)
            {
                GlobalSukiranEnabled = false;
            }
        }

        private void chkChandiran_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalChandiranEnabled == true && IsLoadFlag == false && IsChandiranEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkChandiran.CheckedChanged -= chkChandiran_CheckedChanged;
                chkChandiran.Checked = false;
                chkChandiran.CheckedChanged += chkChandiran_CheckedChanged;
            }
            else if (chkChandiran.Checked == true)
            {
                GlobalChandiranEnabled = true;
            }
            if (chkChandiran.Checked == false && IsChandiranEnabled == true)
            {
                GlobalChandiranEnabled = false;
            }
        }

        private void chkChevvai_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalChevvaiEnabled == true && IsLoadFlag == false && IsChevvaiEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkChevvai.CheckedChanged -= chkChevvai_CheckedChanged;
                chkChevvai.Checked = false;
                chkChevvai.CheckedChanged += chkChevvai_CheckedChanged;
            }
            else if (chkChevvai.Checked == true)
            {
                GlobalChevvaiEnabled = true;
            }
            if (chkChevvai.Checked == false && IsChevvaiEnabled == true)
            {
                GlobalChevvaiEnabled = false;
            }
        }

        private void chkGuru_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalGuruEnabled == true && IsLoadFlag == false && IsGuruEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkGuru.CheckedChanged -= chkGuru_CheckedChanged;
                chkGuru.Checked = false;
                chkGuru.CheckedChanged += chkGuru_CheckedChanged;
            }
            else if (chkGuru.Checked == true)
            {
                GlobalGuruEnabled = true;
            }
            if (chkGuru.Checked == false && IsGuruEnabled == true)
            {
                GlobalGuruEnabled = false;
            }
        }

        private void chkSani_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalSaniEnabled == true && IsLoadFlag == false && IsSaniEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkSani.CheckedChanged -= chkSani_CheckedChanged;
                chkSani.Checked = false;
                chkSani.CheckedChanged += chkSani_CheckedChanged;
            }
            else if (chkSani.Checked == true)
            {
                GlobalSaniEnabled = true;
            }
            if (chkSani.Checked == false && IsSaniEnabled == true)
            {
                GlobalSaniEnabled = false;
            }
        }

        private void chkRahu_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalRahuEnabled == true && IsLoadFlag == false && IsRahuEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkRahu.CheckedChanged -= chkRahu_CheckedChanged;
                chkRahu.Checked = false;
                chkRahu.CheckedChanged += chkRahu_CheckedChanged;
            }
            else if (chkRahu.Checked == true)
            {
                GlobalRahuEnabled = true;
                GlobalKetuEnabled = true;
            }
            if (chkRahu.Checked == false && IsRahuEnabled == true)
            {
                GlobalRahuEnabled = false;
                GlobalKetuEnabled = false;
            }
        }

        private void chkKetu_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalKetuEnabled == true && IsLoadFlag == false && IsKetuEnabled == false)
            {
                MessageBox.Show(this, "This Planet is already selected in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkKetu.CheckedChanged -= chkKetu_CheckedChanged;
                chkKetu.Checked = false;
                chkKetu.CheckedChanged += chkKetu_CheckedChanged;
            }
            else if (chkKetu.Checked == true)
            {
                GlobalKetuEnabled = true;
                GlobalRahuEnabled = true;
            }
            if (chkKetu.Checked == false && IsKetuEnabled == true)
            {
                GlobalKetuEnabled = false;
                GlobalRahuEnabled = false;
            }
        }

        private void chkIsLagnam_CheckedChanged(object sender, EventArgs e)
        {
            if (GlobalLagnamEnabled == true && IsLoadFlag == false && IsLagnamEnabled == false)
            {
                MessageBox.Show(this, "Lagnam is already assigned in some other house. Kindly uncheck the same and select here.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chkIsLagnam.CheckedChanged -= chkIsLagnam_CheckedChanged;
                chkIsLagnam.Checked = false;
                chkIsLagnam.CheckedChanged += chkIsLagnam_CheckedChanged;
            }
            else if (chkIsLagnam.Checked == true)
            {
                GlobalLagnamEnabled = true;
            }
            if (chkIsLagnam.Checked == false && IsLagnamEnabled == true)
            {
                GlobalLagnamEnabled = false;
            }
        }
    }
}
