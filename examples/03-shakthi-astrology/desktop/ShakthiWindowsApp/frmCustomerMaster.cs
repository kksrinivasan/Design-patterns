using System;
using System.Data;
using System.IO;
using System.Reflection;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShakthiWindowsApp
{
    public partial class frmCustomerMaster : Form
    {
        clsConnectionPooling objConn = new clsConnectionPooling();
        public SqlConnection conn = new SqlConnection();

        frmPlanetsSelection frm;

        public Color DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
        public Color DeletionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));

        private int GlobalComboIndex;

        public static string PassedCustomerId;
        public string Planets;
        public string GlobalPlanets;
        public string CoinedCaption;

        private DataSet dsCustomerEnquiryMaster;
        private DataSet dsEnquiryIdgenerated;
        private DataSet dsNavamsamMaster;
        private DataSet dsPalmChartMaster;
        private DataSet dsCustomerIdgenerated;
        private DataSet dsCustomerMaster;
        private DataSet dsRasiMaster;
        public DataRow drCustomerMaster;

        private bool CustomerComboPopulateFlag;
        private bool SaveReleaseFlag;
        private bool RepopulateFlag;
        private bool OldPrevButtonState;
        private bool OldNextButtonState;

        private string AddCustomerName;
        private string CustomerIdInsert;
        private string CustomerId;
        private string CustomerIdGenerated;
        private string ApplicationNo;
        private string CustomerName;
        private string DateOfRegistration;
        private string CustomerAddress;
        private string MaleOrFemale;
        private string MarriedOrUnmarried;
        private string MobileNo;
        private string HusbandName;
        private string DateOfBirth;
        private string PlaceOfBirth;
        private string Rasi;
        private string CurrentDasa;
        private string Star;
        private string Padam;
        private string Note;
        private string HourOfBirth;
        private string MinOfBirth;
        private string EmailAddress;
        private string FatherName;
        private string MotherName;
        private string Lagnam;
        private string MarriageDate;
        private string PlaceOfConsultation;
        private string DasaBalancePlanet;
        private string DasaBalanceYear;
        private string DasaBalanceMonth;
        private string DasaBalanceDays;
        private string AMOrPM;

        public frmCustomerMaster()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void ClearAmsamRahuCaption()
        {
            string[] House1Caption = cmdAmsamHouse1.Text.ToString().Split('\n');
            string AssignedCaption = "";
            for (int i = 0; i < House1Caption.Length; i++)
            {
                if (House1Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House1Caption[i].ToString();
                }
            }
            cmdAmsamHouse1.Text = AssignedCaption;
            cmdAmsamHouse1.Text = cmdAmsamHouse1.Text.Trim();

            string[] House2Caption = cmdAmsamHouse2.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House2Caption.Length; i++)
            {
                if (House2Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House2Caption[i].ToString();
                }
            }
            cmdAmsamHouse2.Text = AssignedCaption;
            cmdAmsamHouse2.Text = cmdAmsamHouse2.Text.Trim();

            string[] House3Caption = cmdAmsamHouse3.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House3Caption.Length; i++)
            {
                if (House3Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House3Caption[i].ToString();
                }
            }
            cmdAmsamHouse3.Text = AssignedCaption;
            cmdAmsamHouse3.Text = cmdAmsamHouse3.Text.Trim();

            string[] House4Caption = cmdAmsamHouse4.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House4Caption.Length; i++)
            {
                if (House4Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House4Caption[i].ToString();
                }
            }
            cmdAmsamHouse4.Text = AssignedCaption;
            cmdAmsamHouse4.Text = cmdAmsamHouse4.Text.Trim();

            string[] House5Caption = cmdAmsamHouse5.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House5Caption.Length; i++)
            {
                if (House5Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House5Caption[i].ToString();
                }
            }
            cmdAmsamHouse5.Text = AssignedCaption;
            cmdAmsamHouse5.Text = cmdAmsamHouse5.Text.Trim();

            string[] House6Caption = cmdAmsamHouse6.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House6Caption.Length; i++)
            {
                if (House6Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House6Caption[i].ToString();
                }
            }
            cmdAmsamHouse6.Text = AssignedCaption;
            cmdAmsamHouse6.Text = cmdAmsamHouse6.Text.Trim();

            string[] House7Caption = cmdAmsamHouse7.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House7Caption.Length; i++)
            {
                if (House7Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House7Caption[i].ToString();
                }
            }
            cmdAmsamHouse7.Text = AssignedCaption;
            cmdAmsamHouse7.Text = cmdAmsamHouse7.Text.Trim();

            string[] House8Caption = cmdAmsamHouse8.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House8Caption.Length; i++)
            {
                if (House8Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House8Caption[i].ToString();
                }
            }
            cmdAmsamHouse8.Text = AssignedCaption;
            cmdAmsamHouse8.Text = cmdAmsamHouse8.Text.Trim();

            string[] House9Caption = cmdAmsamHouse9.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House9Caption.Length; i++)
            {
                if (House9Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House9Caption[i].ToString();
                }
            }
            cmdAmsamHouse9.Text = AssignedCaption;
            cmdAmsamHouse9.Text = cmdAmsamHouse9.Text.Trim();

            string[] House10Caption = cmdAmsamHouse10.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House10Caption.Length; i++)
            {
                if (House10Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House10Caption[i].ToString();
                }
            }
            cmdAmsamHouse10.Text = AssignedCaption;
            cmdAmsamHouse10.Text = cmdAmsamHouse10.Text.Trim();

            string[] House11Caption = cmdAmsamHouse11.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House11Caption.Length; i++)
            {
                if (House11Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House11Caption[i].ToString();
                }
            }
            cmdAmsamHouse11.Text = AssignedCaption;
            cmdAmsamHouse11.Text = cmdAmsamHouse11.Text.Trim();

            string[] House12Caption = cmdAmsamHouse12.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House12Caption.Length; i++)
            {
                if (House12Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House12Caption[i].ToString();
                }
            }
            cmdAmsamHouse12.Text = AssignedCaption;
            cmdAmsamHouse12.Text = cmdAmsamHouse12.Text.Trim();
        }

        private void ClearAmsamKetuCaption()
        {
            string[] House1Caption = cmdAmsamHouse1.Text.ToString().Split('\n');
            string AssignedCaption = "";
            for (int i = 0; i < House1Caption.Length; i++)
            {
                if (House1Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House1Caption[i].ToString();
                }
            }
            cmdAmsamHouse1.Text = AssignedCaption;
            cmdAmsamHouse1.Text = cmdAmsamHouse1.Text.Trim();

            string[] House2Caption = cmdAmsamHouse2.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House2Caption.Length; i++)
            {
                if (House2Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House2Caption[i].ToString();
                }
            }
            cmdAmsamHouse2.Text = AssignedCaption;
            cmdAmsamHouse2.Text = cmdAmsamHouse2.Text.Trim();

            string[] House3Caption = cmdAmsamHouse3.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House3Caption.Length; i++)
            {
                if (House3Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House3Caption[i].ToString();
                }
            }
            cmdAmsamHouse3.Text = AssignedCaption;
            cmdAmsamHouse3.Text = cmdAmsamHouse3.Text.Trim();

            string[] House4Caption = cmdAmsamHouse4.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House4Caption.Length; i++)
            {
                if (House4Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House4Caption[i].ToString();
                }
            }
            cmdAmsamHouse4.Text = AssignedCaption;
            cmdAmsamHouse4.Text = cmdAmsamHouse4.Text.Trim();

            string[] House5Caption = cmdAmsamHouse5.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House5Caption.Length; i++)
            {
                if (House5Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House5Caption[i].ToString();
                }
            }
            cmdAmsamHouse5.Text = AssignedCaption;
            cmdAmsamHouse5.Text = cmdAmsamHouse5.Text.Trim();

            string[] House6Caption = cmdAmsamHouse6.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House6Caption.Length; i++)
            {
                if (House6Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House6Caption[i].ToString();
                }
            }
            cmdAmsamHouse6.Text = AssignedCaption;
            cmdAmsamHouse6.Text = cmdAmsamHouse6.Text.Trim();

            string[] House7Caption = cmdAmsamHouse7.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House7Caption.Length; i++)
            {
                if (House7Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House7Caption[i].ToString();
                }
            }
            cmdAmsamHouse7.Text = AssignedCaption;
            cmdAmsamHouse7.Text = cmdAmsamHouse7.Text.Trim();

            string[] House8Caption = cmdAmsamHouse8.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House8Caption.Length; i++)
            {
                if (House8Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House8Caption[i].ToString();
                }
            }
            cmdAmsamHouse8.Text = AssignedCaption;
            cmdAmsamHouse8.Text = cmdAmsamHouse8.Text.Trim();

            string[] House9Caption = cmdAmsamHouse9.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House9Caption.Length; i++)
            {
                if (House9Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House9Caption[i].ToString();
                }
            }
            cmdAmsamHouse9.Text = AssignedCaption;
            cmdAmsamHouse9.Text = cmdAmsamHouse9.Text.Trim();

            string[] House10Caption = cmdAmsamHouse10.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House10Caption.Length; i++)
            {
                if (House10Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House10Caption[i].ToString();
                }
            }
            cmdAmsamHouse10.Text = AssignedCaption;
            cmdAmsamHouse10.Text = cmdAmsamHouse10.Text.Trim();

            string[] House11Caption = cmdAmsamHouse11.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House11Caption.Length; i++)
            {
                if (House11Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House11Caption[i].ToString();
                }
            }
            cmdAmsamHouse11.Text = AssignedCaption;
            cmdAmsamHouse11.Text = cmdAmsamHouse11.Text.Trim();

            string[] House12Caption = cmdAmsamHouse12.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House12Caption.Length; i++)
            {
                if (House12Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House12Caption[i].ToString();
                }
            }
            cmdAmsamHouse12.Text = AssignedCaption;
            cmdAmsamHouse12.Text = cmdAmsamHouse12.Text.Trim();
        }

        private void ClearRahuCaption()
        {
            string[] House1Caption = cmdHouse1.Text.ToString().Split('\n');
            string AssignedCaption = "";
            for (int i = 0; i < House1Caption.Length; i++)
            {
                if (House1Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House1Caption[i].ToString();
                }
            }
            cmdHouse1.Text = AssignedCaption;
            cmdHouse1.Text = cmdHouse1.Text.Trim();

            string[] House2Caption = cmdHouse2.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House2Caption.Length; i++)
            {
                if (House2Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House2Caption[i].ToString() ;
                }
            }
            cmdHouse2.Text = AssignedCaption;
            cmdHouse2.Text = cmdHouse2.Text.Trim();

            string[] House3Caption = cmdHouse3.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House3Caption.Length; i++)
            {
                if (House3Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House3Caption[i].ToString() ;
                }
            }
            cmdHouse3.Text = AssignedCaption;
            cmdHouse3.Text = cmdHouse3.Text.Trim();

            string[] House4Caption = cmdHouse4.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House4Caption.Length; i++)
            {
                if (House4Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House4Caption[i].ToString() ;
                }
            }
            cmdHouse4.Text = AssignedCaption;
            cmdHouse4.Text = cmdHouse4.Text.Trim();

            string[] House5Caption = cmdHouse5.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House5Caption.Length; i++)
            {
                if (House5Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House5Caption[i].ToString() ;
                }
            }
            cmdHouse5.Text = AssignedCaption;
            cmdHouse5.Text = cmdHouse5.Text.Trim();

            string[] House6Caption = cmdHouse6.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House6Caption.Length; i++)
            {
                if (House6Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House6Caption[i].ToString() ;
                }
            }
            cmdHouse6.Text = AssignedCaption;
            cmdHouse6.Text = cmdHouse6.Text.Trim();

            string[] House7Caption = cmdHouse7.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House7Caption.Length; i++)
            {
                if (House7Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House7Caption[i].ToString() ;
                }
            }
            cmdHouse7.Text = AssignedCaption;
            cmdHouse7.Text = cmdHouse7.Text.Trim();

            string[] House8Caption = cmdHouse8.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House8Caption.Length; i++)
            {
                if (House8Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House8Caption[i].ToString() ;
                }
            }
            cmdHouse8.Text = AssignedCaption;
            cmdHouse8.Text = cmdHouse8.Text.Trim();

            string[] House9Caption = cmdHouse9.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House9Caption.Length; i++)
            {
                if (House9Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House9Caption[i].ToString() ;
                }
            }
            cmdHouse9.Text = AssignedCaption;
            cmdHouse9.Text = cmdHouse9.Text.Trim();

            string[] House10Caption = cmdHouse10.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House10Caption.Length; i++)
            {
                if (House10Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House10Caption[i].ToString() ;
                }
            }
            cmdHouse10.Text = AssignedCaption;
            cmdHouse10.Text = cmdHouse10.Text.Trim();

            string[] House11Caption = cmdHouse11.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House11Caption.Length; i++)
            {
                if (House11Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House11Caption[i].ToString() ;
                }
            }
            cmdHouse11.Text = AssignedCaption;
            cmdHouse11.Text = cmdHouse11.Text.Trim();

            string[] House12Caption = cmdHouse12.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House12Caption.Length; i++)
            {
                if (House12Caption[i].ToString().Contains("RAHU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House12Caption[i].ToString() ;
                }
            }
            cmdHouse12.Text = AssignedCaption;
            cmdHouse12.Text = cmdHouse12.Text.Trim();
        }

        private void ClearKetuCaption()
        {
            string[] House1Caption = cmdHouse1.Text.ToString().Split('\n');
            string AssignedCaption = "";
            for (int i = 0; i < House1Caption.Length; i++)
            {
                if (House1Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House1Caption[i].ToString() ;
                }
            }
            cmdHouse1.Text = AssignedCaption;
            cmdHouse1.Text = cmdHouse1.Text.Trim();

            string[] House2Caption = cmdHouse2.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House2Caption.Length; i++)
            {
                if (House2Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House2Caption[i].ToString() ;
                }
            }
            cmdHouse2.Text = AssignedCaption;
            cmdHouse2.Text = cmdHouse2.Text.Trim();

            string[] House3Caption = cmdHouse3.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House3Caption.Length; i++)
            {
                if (House3Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House3Caption[i].ToString() ;
                }
            }
            cmdHouse3.Text = AssignedCaption;
            cmdHouse3.Text = cmdHouse3.Text.Trim();

            string[] House4Caption = cmdHouse4.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House4Caption.Length; i++)
            {
                if (House4Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House4Caption[i].ToString() ;
                }
            }
            cmdHouse4.Text = AssignedCaption;
            cmdHouse4.Text = cmdHouse4.Text.Trim();

            string[] House5Caption = cmdHouse5.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House5Caption.Length; i++)
            {
                if (House5Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House5Caption[i].ToString() ;
                }
            }
            cmdHouse5.Text = AssignedCaption;
            cmdHouse5.Text = cmdHouse5.Text.Trim();

            string[] House6Caption = cmdHouse6.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House6Caption.Length; i++)
            {
                if (House6Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House6Caption[i].ToString() ;
                }
            }
            cmdHouse6.Text = AssignedCaption;
            cmdHouse6.Text = cmdHouse6.Text.Trim();

            string[] House7Caption = cmdHouse7.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House7Caption.Length; i++)
            {
                if (House7Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House7Caption[i].ToString() ;
                }
            }
            cmdHouse7.Text = AssignedCaption;
            cmdHouse7.Text = cmdHouse7.Text.Trim();

            string[] House8Caption = cmdHouse8.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House8Caption.Length; i++)
            {
                if (House8Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House8Caption[i].ToString() ;
                }
            }
            cmdHouse8.Text = AssignedCaption;
            cmdHouse8.Text = cmdHouse8.Text.Trim();

            string[] House9Caption = cmdHouse9.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House9Caption.Length; i++)
            {
                if (House9Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House9Caption[i].ToString() ;
                }
            }
            cmdHouse9.Text = AssignedCaption;
            cmdHouse9.Text = cmdHouse9.Text.Trim();

            string[] House10Caption = cmdHouse10.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House10Caption.Length; i++)
            {
                if (House10Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House10Caption[i].ToString() ;
                }
            }
            cmdHouse10.Text = AssignedCaption;
            cmdHouse10.Text = cmdHouse10.Text.Trim();

            string[] House11Caption = cmdHouse11.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House11Caption.Length; i++)
            {
                if (House11Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House11Caption[i].ToString() ;
                }
            }
            cmdHouse11.Text = AssignedCaption;
            cmdHouse11.Text = cmdHouse11.Text.Trim();

            string[] House12Caption = cmdHouse12.Text.ToString().Split('\n');
            AssignedCaption = "";
            for (int i = 0; i < House12Caption.Length; i++)
            {
                if (House12Caption[i].ToString().Contains("KETU") == false)
                {
                    AssignedCaption = AssignedCaption + '\n' + House12Caption[i].ToString() ;
                }
            }
            cmdHouse12.Text = AssignedCaption;
            cmdHouse12.Text = cmdHouse12.Text.Trim();
        }

        private void frmCustomerMaster_Load(object sender, EventArgs e)
        {
            cmbAMPM.Items.Add("AM");
            cmbAMPM.Items.Add("PM");
            cmbStar.Items.Add("Ashwini");
            cmbStar.Items.Add("Bharani");
            cmbStar.Items.Add("Krittika");
            cmbStar.Items.Add("Rohini");
            cmbStar.Items.Add("Mrigashirsha");
            cmbStar.Items.Add("Arudra");
            cmbStar.Items.Add("Punarvasu");
            cmbStar.Items.Add("Pushya");
            cmbStar.Items.Add("Ashlesha");
            cmbStar.Items.Add("Magha");
            cmbStar.Items.Add("Purva Phalguni");
            cmbStar.Items.Add("Uttara Phalguni");
            cmbStar.Items.Add("Hasta");
            cmbStar.Items.Add("Chitira");
            cmbStar.Items.Add("Swathi");
            cmbStar.Items.Add("Vishaka");
            cmbStar.Items.Add("Anuradha");
            cmbStar.Items.Add("Jyeshtha");
            cmbStar.Items.Add("Mulam");
            cmbStar.Items.Add("Purva Ashadha");
            cmbStar.Items.Add("Uttara Ashadha");
            cmbStar.Items.Add("Sravana");
            cmbStar.Items.Add("Dhanishta");
            cmbStar.Items.Add("Shatabhisha");
            cmbStar.Items.Add("Purva Bhadrapada");
            cmbStar.Items.Add("Uttara Bhadrapada");
            cmbStar.Items.Add("Revati");
            cmbStar.Items.Add("Abhijit");

            cmbDasaBalancePlanet.Items.Add("Surian");
            cmbDasaBalancePlanet.Items.Add("Budhan");
            cmbDasaBalancePlanet.Items.Add("Sukiran");
            cmbDasaBalancePlanet.Items.Add("Chandiran");
            cmbDasaBalancePlanet.Items.Add("Chevvai");
            cmbDasaBalancePlanet.Items.Add("Guru");
            cmbDasaBalancePlanet.Items.Add("Sani");
            cmbDasaBalancePlanet.Items.Add("Rahu");
            cmbDasaBalancePlanet.Items.Add("Ketu");

            cmbDasaBalancePlanet.SelectedIndex = 0;
            cmbStar.SelectedIndex = 0;
            cmbAMPM.SelectedIndex = 0;
            cmdHouse1.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse2.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse3.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse4.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse5.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse6.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse7.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse8.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse9.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse10.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse11.BackColor = Color.FromArgb(192, 192, 255);
            cmdHouse12.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse1.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse12.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse11.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse10.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse9.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse8.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse7.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse6.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse5.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse4.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse3.BackColor = Color.FromArgb(192, 192, 255);
            cmdAmsamHouse2.BackColor = Color.FromArgb(192, 192, 255);

            drCustomerMaster = GetCustomer(true, "", "All");
            if (drCustomerMaster != null)
            {
                CustomerComboPopulateFlag = true;
                cmbCustomerId.DataSource = dsCustomerMaster;
                cmbApplicationNo.DataSource = dsCustomerMaster;
                cmbCustomerName.DataSource = dsCustomerMaster;
                PopulateCustomerCombo();
                CustomerComboPopulateFlag = false;
                cmbCustomerName.SelectedIndex = 0;
                cmdSaveNewRecord.Enabled = true;
                cmdSearchCustomer.Enabled = true;
                txtCustomerId.Enabled = false;
                cmbCustomerId.Focus();
            }
            else
            {
                cmdAddNewRecord_Click(sender, e);
                cmdSaveNewRecord.Enabled = true;
                cmdDeleteRecord.Enabled = false;
                cmdSearchCustomer.Enabled = false;
            }
            OldPrevButtonState = false;
            OldNextButtonState = true;            
        }

        private void PopulateCustomerCombo()
        {
            cmbCustomerId.DisplayMember = "CustomerMaster.CustomerId";
            cmbCustomerId.ValueMember = "CustomerMaster.CustomerId";
            cmbCustomerId.SelectedValue = "CustomerMaster.CustomerId";

            cmbCustomerName.DisplayMember = "CustomerMaster.CustomerName";
            cmbCustomerName.ValueMember = "CustomerMaster.CustomerId";
            cmbCustomerName.SelectedValue = "CustomerMaster.CustomerId";

            cmbApplicationNo.DisplayMember = "CustomerMaster.ApplicationNo";
            cmbApplicationNo.ValueMember = "CustomerMaster.CustomerId";
            cmbApplicationNo.SelectedValue = "CustomerMaster.CustomerId";
        }
        public DataRow GetCustomer(bool GetAllRecord, string CustomerId, string RecordIndex)
        {
            dsCustomerMaster = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtFirst = new DataTable();
            DataTable dtLast = new DataTable();
            conn = objConn.OpenConnection();
            string sql;
            using (conn)
            {
                if (GetAllRecord == false)
                {
                    sql = "select * from CustomerMaster where CustomerId = '" + CustomerId + "' order by CustomerId";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                            if (dt.Rows.Count == 0)
                            {
                                pnlScroll.Enabled = false;
                                return null;
                            }
                            else
                            {
                                pnlScroll.Enabled = true;
                            }
                            DataColumn[] dc;
                            dc = new DataColumn[1];
                            dc[0] = dt.Rows[0].Table.Columns["CustomerId"];
                            dt.PrimaryKey = dc;
                            conn.Close();
                        }
                    }
                    return dt.Rows[0];
                }
                else
                {
                    sql = "select * from CustomerMaster order by CustomerId";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            //conn.Open();
                            SqlCommand cmdAll = new SqlCommand(sql, conn);
                            SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                            adapter.Fill(dt);
                            adapterAll.Fill(dsCustomerMaster, "CustomerMaster");
                            if (dt.Rows.Count == 0)
                            {
                                pnlScroll.Enabled = false;
                                return null;
                            }
                            else
                            {
                                pnlScroll.Enabled = true;
                            }
                            DataColumn[] dc;
                            dc = new DataColumn[1];
                            dc[0] = dt.Rows[0].Table.Columns["CustomerId"];
                            dt.PrimaryKey = dc;
                            conn.Close();
                        }
                    }
                    return dt.Rows[0];
                }

            }

        }


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private bool ShowPlanetForm()
        {
            frm = new frmPlanetsSelection();
            frm.IsSurianEnabled = false;
            frm.IsBudhanEnabled = false;
            frm.IsSukiranEnabled = false;
            frm.IsChandiranEnabled = false;
            frm.IsChevvaiEnabled = false;
            frm.IsGuruEnabled = false;
            frm.IsSaniEnabled = false;               
            frm.IsRahuEnabled = false;
            frm.IsKetuEnabled = false;
            frm.IsLagnamEnabled = false;
            string[] PlanetsCollection = Planets.Split('\n');
            for (int i = 0; i < PlanetsCollection.Length; i++)
            {
                if (PlanetsCollection[i].ToString() == "SURIYAN")
                {
                    frm.IsSurianEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "BUDHAN")
                {
                    frm.IsBudhanEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "SUKIRAN")
                {
                    frm.IsSukiranEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "CHANDIRAN")
                {
                    frm.IsChandiranEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "CHEVVAI")
                {
                    frm.IsChevvaiEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "GURU")
                {
                    frm.IsGuruEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "SANI")
                {
                    frm.IsSaniEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "RAHU")
                {
                    frm.IsRahuEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "KETU")
                {
                    frm.IsKetuEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "LAGNAM")
                {
                    frm.IsLagnamEnabled = true;
                }
            }
            PlanetsCollection = GlobalPlanets.Split('\n');
            for (int i = 0; i < PlanetsCollection.Length; i++)
            {
                if (PlanetsCollection[i].ToString() == "SURIYAN")
                {
                    frm.GlobalSurianEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "BUDHAN")
                {
                    frm.GlobalBudhanEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "SUKIRAN")
                {
                    frm.GlobalSukiranEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "CHANDIRAN")
                {
                    frm.GlobalChandiranEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "CHEVVAI")
                {
                    frm.GlobalChevvaiEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "GURU")
                {
                    frm.GlobalGuruEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "SANI")
                {
                    frm.GlobalSaniEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "RAHU")
                {
                    frm.GlobalRahuEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "KETU")
                {
                    frm.GlobalKetuEnabled = true;
                }
                if (PlanetsCollection[i].ToString() == "LAGNAM")
                {
                    frm.GlobalLagnamEnabled = true;
                }
            }
            frm.ShowDialog();
            if (frm.IsSurianEnabled == true)
            {
                CoinedCaption = "SURIYAN" + '\n';
            }
            if (frm.IsBudhanEnabled == true)
            {
                CoinedCaption = CoinedCaption + "BUDHAN" + '\n';
            }
            if (frm.IsSukiranEnabled == true)
            {
                CoinedCaption = CoinedCaption + "SUKIRAN" + '\n';
            }
            if (frm.IsChandiranEnabled == true)
            {
                CoinedCaption = CoinedCaption + "CHANDIRAN" + '\n';
            }
            if (frm.IsChevvaiEnabled == true)
            {
                CoinedCaption = CoinedCaption + "CHEVVAI" + '\n';
            }
            if (frm.IsGuruEnabled == true)
            {
                CoinedCaption = CoinedCaption + "GURU" + '\n';
            }
            if (frm.IsSaniEnabled == true)
            {
                CoinedCaption = CoinedCaption + "SANI" + '\n';
            }
            if (frm.IsRahuEnabled == true)
            {
                CoinedCaption = CoinedCaption + "RAHU" + '\n';
            }
            if (frm.IsKetuEnabled == true)
            {
                CoinedCaption = CoinedCaption + "KETU" + '\n';
            }
            if (frm.IsLagnamEnabled == true)
            {
                CoinedCaption = CoinedCaption + "LAGNAM" + '\n';
                return true;
            }
            else
            {
                return false;
            }
        }
        private void AssignGlobalVariables(int HouseIndex)
        {
            if (HouseIndex == 1)
            {
                GlobalPlanets = cmdHouse2.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 2)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 3)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 4)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 5)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 6)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 7)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 8)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 9)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 10)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 11)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n' + cmdHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 12)
            {
                GlobalPlanets = cmdHouse1.Text.ToString() + '\n' + cmdHouse3.Text.ToString() + '\n' + cmdHouse4.Text.ToString() + '\n' + cmdHouse5.Text.ToString() + '\n' + cmdHouse6.Text.ToString() + '\n' + cmdHouse7.Text.ToString() + '\n' + cmdHouse8.Text.ToString() + '\n' + cmdHouse2.Text.ToString() + '\n' + cmdHouse10.Text.ToString() + '\n' + cmdHouse11.Text.ToString() + '\n' + cmdHouse9.Text.ToString() + '\n';
            }
        }
        private void AssignAmsamGlobalVariables(int HouseIndex)
        {
            if (HouseIndex == 1)
            {
                GlobalPlanets = cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 2)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 3)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 4)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 5)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 6)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 7)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 8)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 9)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 10)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 11)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n' + cmdAmsamHouse12.Text.ToString() + '\n';
            }
            else if (HouseIndex == 12)
            {
                GlobalPlanets = cmdAmsamHouse1.Text.ToString() + '\n' + cmdAmsamHouse3.Text.ToString() + '\n' + cmdAmsamHouse4.Text.ToString() + '\n' + cmdAmsamHouse5.Text.ToString() + '\n' + cmdAmsamHouse6.Text.ToString() + '\n' + cmdAmsamHouse7.Text.ToString() + '\n' + cmdAmsamHouse8.Text.ToString() + '\n' + cmdAmsamHouse2.Text.ToString() + '\n' + cmdAmsamHouse10.Text.ToString() + '\n' + cmdAmsamHouse11.Text.ToString() + '\n' + cmdAmsamHouse9.Text.ToString() + '\n';
            }
        }
        private void cmdHouse1_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse1.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse1.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(1);
            Planets = cmdHouse1.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse1.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse1.Image = null;
            }
            cmdHouse1.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse1.Text = CoinedCaption;
                if (cmdHouse7.Text.Contains("KETU")  == false)
                {
                    cmdHouse7.Text = cmdHouse7.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse1.Text = CoinedCaption;
                if (cmdHouse7.Text.Contains("RAHU") == false)
                {
                    cmdHouse7.Text = cmdHouse7.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse1.Text = cmdHouse1.Text.Trim();
        }

        private void cmdHouse2_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse2.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse2.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(2);
            Planets = cmdHouse2.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse2.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse2.Image = null;
            }
            cmdHouse2.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse2.Text = CoinedCaption;
                if (cmdHouse8.Text.Contains("KETU") == false)
                {
                    cmdHouse8.Text = cmdHouse8.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse2.Text = CoinedCaption;
                if (cmdHouse8.Text.Contains("RAHU") == false)
                {
                    cmdHouse8.Text = cmdHouse8.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse2.Text = cmdHouse2.Text.Trim();
        }

        private void cmdHouse3_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse3.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse3.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(3);
            Planets = cmdHouse3.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse3.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse3.Image = null;
            }
            cmdHouse3.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse3.Text = CoinedCaption;
                if (cmdHouse9.Text.Contains("KETU") == false)
                {
                    cmdHouse9.Text = cmdHouse9.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse3.Text = CoinedCaption;
                if (cmdHouse9.Text.Contains("RAHU") == false)
                {
                    cmdHouse9.Text = cmdHouse9.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse3.Text = cmdHouse3.Text.Trim();
        }

        private void cmdHouse4_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse4.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse4.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(4);
            Planets = cmdHouse4.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse4.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse4.Image = null;
            }
            cmdHouse4.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse4.Text = CoinedCaption;
                if (cmdHouse10.Text.Contains("KETU") == false)
                {
                    cmdHouse10.Text = cmdHouse10.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse4.Text = CoinedCaption;
                if (cmdHouse10.Text.Contains("RAHU") == false)
                {
                    cmdHouse10.Text = cmdHouse10.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse4.Text = cmdHouse4.Text.Trim();
        }

        private void cmdHouse5_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse5.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse5.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(5);
            Planets = cmdHouse5.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse5.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse5.Image = null;
            }
            cmdHouse5.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse5.Text = CoinedCaption;
                if (cmdHouse11.Text.Contains("KETU") == false)
                {
                    cmdHouse11.Text = cmdHouse11.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse5.Text = CoinedCaption;
                if (cmdHouse11.Text.Contains("RAHU") == false)
                {
                    cmdHouse11.Text = cmdHouse11.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse5.Text = cmdHouse5.Text.Trim();
        }

        private void cmdHouse6_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse6.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse6.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(6);
            Planets = cmdHouse6.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse6.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse6.Image = null;
            }
            cmdHouse6.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse6.Text = CoinedCaption;
                if (cmdHouse12.Text.Contains("KETU") == false)
                {
                    cmdHouse12.Text = cmdHouse12.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse6.Text = CoinedCaption;
                if (cmdHouse12.Text.Contains("RAHU") == false)
                {
                    cmdHouse12.Text = cmdHouse12.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse6.Text = cmdHouse6.Text.Trim();
        }

        private void cmdHouse7_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse7.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse7.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(7);
            Planets = cmdHouse7.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse7.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse7.Image = null;
            }
            cmdHouse7.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse7.Text = CoinedCaption;
                if (cmdHouse1.Text.Contains("KETU") == false)
                {
                    cmdHouse1.Text = cmdHouse1.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse7.Text = CoinedCaption;
                if (cmdHouse1.Text.Contains("RAHU") == false)
                {
                    cmdHouse1.Text = cmdHouse1.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse7.Text = cmdHouse7.Text.Trim();
        }

        private void cmdHouse8_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse8.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse8.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(8);
            Planets = cmdHouse8.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse8.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse8.Image = null;
            }
            cmdHouse8.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse8.Text = CoinedCaption;
                if (cmdHouse2.Text.Contains("KETU") == false)
                {
                    cmdHouse2.Text = cmdHouse2.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse8.Text = CoinedCaption;
                if (cmdHouse2.Text.Contains("RAHU") == false)
                {
                    cmdHouse2.Text = cmdHouse2.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse8.Text = cmdHouse8.Text.Trim();
        }

        private void cmdHouse9_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse9.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse9.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(9);
            Planets = cmdHouse9.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse9.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse9.Image = null;
            }
            cmdHouse9.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse9.Text = CoinedCaption;
                if (cmdHouse3.Text.Contains("KETU") == false)
                {
                    cmdHouse3.Text = cmdHouse3.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse9.Text = CoinedCaption;
                if (cmdHouse3.Text.Contains("RAHU") == false)
                {
                    cmdHouse3.Text = cmdHouse3.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse9.Text = cmdHouse9.Text.Trim();
        }

        private void cmdHouse10_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse10.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse10.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(10);
            Planets = cmdHouse10.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse10.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse10.Image = null;
            }
            cmdHouse10.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse10.Text = CoinedCaption;
                if (cmdHouse4.Text.Contains("KETU") == false)
                {
                    cmdHouse4.Text = cmdHouse4.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse10.Text = CoinedCaption;
                if (cmdHouse4.Text.Contains("RAHU") == false)
                {
                    cmdHouse4.Text = cmdHouse4.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse10.Text = cmdHouse10.Text.Trim();
        }

        private void cmdHouse11_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse11.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse11.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(11);
            Planets = cmdHouse11.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse11.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse11.Image = null;
            }
            cmdHouse11.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse11.Text = CoinedCaption;
                if (cmdHouse5.Text.Contains("KETU") == false)
                {
                    cmdHouse5.Text = cmdHouse5.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse11.Text = CoinedCaption;
                if (cmdHouse5.Text.Contains("RAHU") == false)
                {
                    cmdHouse5.Text = cmdHouse5.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse11.Text = cmdHouse11.Text.Trim();
        }

        private void cmdHouse12_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdHouse12.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdHouse12.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignGlobalVariables(12);
            Planets = cmdHouse12.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdHouse12.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdHouse12.Image = null;
            }
            cmdHouse12.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse12.Text = CoinedCaption;
                if (cmdHouse6.Text.Contains("KETU") == false)
                {
                    cmdHouse6.Text = cmdHouse6.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
                cmdHouse12.Text = CoinedCaption;
                if (cmdHouse6.Text.Contains("RAHU") == false)
                {
                    cmdHouse6.Text = cmdHouse6.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearRahuCaption();
                ClearKetuCaption();
            }
            cmdHouse12.Text = cmdHouse12.Text.Trim();
        }

        private void cmdAmsamHouse1_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse1.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse1.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(1);
            Planets = cmdAmsamHouse1.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse1.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse1.Image = null;
            }
            cmdAmsamHouse1.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse1.Text = CoinedCaption;
                if (cmdAmsamHouse7.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse7.Text = cmdAmsamHouse7.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse1.Text = CoinedCaption;
                if (cmdAmsamHouse7.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse7.Text = cmdAmsamHouse7.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse1.Text = cmdAmsamHouse1.Text.Trim();
        }

        private void cmdAmsamHouse2_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse2.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse2.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(2);
            Planets = cmdAmsamHouse2.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse2.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse2.Image = null;
            }
            cmdAmsamHouse2.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse2.Text = CoinedCaption;
                if (cmdAmsamHouse8.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse8.Text = cmdAmsamHouse8.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse2.Text = CoinedCaption;
                if (cmdAmsamHouse8.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse8.Text = cmdAmsamHouse8.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse2.Text = cmdAmsamHouse2.Text.Trim();
        }

        private void cmdAmsamHouse3_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse3.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse3.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(3);
            Planets = cmdAmsamHouse3.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse3.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse3.Image = null;
            }
            cmdAmsamHouse3.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse3.Text = CoinedCaption;
                if (cmdAmsamHouse9.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse9.Text = cmdAmsamHouse9.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse3.Text = CoinedCaption;
                if (cmdAmsamHouse9.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse9.Text = cmdAmsamHouse9.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse3.Text = cmdAmsamHouse3.Text.Trim();
        }

        private void cmdAmsamHouse4_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse4.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse4.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(4);
            Planets = cmdAmsamHouse4.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse4.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse4.Image = null;
            }
            cmdAmsamHouse4.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse4.Text = CoinedCaption;
                if (cmdAmsamHouse10.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse10.Text = cmdAmsamHouse10.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse4.Text = CoinedCaption;
                if (cmdAmsamHouse10.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse10.Text = cmdAmsamHouse10.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse4.Text = cmdAmsamHouse4.Text.Trim();
        }

        private void cmdAmsamHouse5_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse5.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse5.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(5);
            Planets = cmdAmsamHouse5.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse5.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse5.Image = null;
            }
            cmdAmsamHouse5.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse5.Text = CoinedCaption;
                if (cmdAmsamHouse11.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse11.Text = cmdAmsamHouse11.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse5.Text = CoinedCaption;
                if (cmdAmsamHouse11.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse11.Text = cmdAmsamHouse11.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse5.Text = cmdAmsamHouse5.Text.Trim();
        }

        private void cmdAmsamHouse6_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse6.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse6.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(6);
            Planets = cmdAmsamHouse6.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse6.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse6.Image = null;
            }
            cmdAmsamHouse6.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse6.Text = CoinedCaption;
                if (cmdAmsamHouse12.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse12.Text = cmdAmsamHouse12.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse6.Text = CoinedCaption;
                if (cmdAmsamHouse12.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse12.Text = cmdAmsamHouse12.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse6.Text = cmdAmsamHouse6.Text.Trim();
        }

        private void cmdAmsamHouse7_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse7.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse7.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(7);
            Planets = cmdAmsamHouse7.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse7.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse7.Image = null;
            }
            cmdAmsamHouse7.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse7.Text = CoinedCaption;
                if (cmdAmsamHouse1.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse1.Text = cmdAmsamHouse1.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse7.Text = CoinedCaption;
                if (cmdAmsamHouse1.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse1.Text = cmdAmsamHouse1.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse7.Text = cmdAmsamHouse7.Text.Trim();
        }

        private void cmdAmsamHouse8_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse8.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse8.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(8);
            Planets = cmdAmsamHouse8.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse8.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse8.Image = null;
            }
            cmdAmsamHouse8.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse8.Text = CoinedCaption;
                if (cmdAmsamHouse2.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse2.Text = cmdAmsamHouse2.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse8.Text = CoinedCaption;
                if (cmdAmsamHouse2.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse2.Text = cmdAmsamHouse2.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse8.Text = cmdAmsamHouse8.Text.Trim();
        }

        private void cmdAmsamHouse9_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse9.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse9.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(9);
            Planets = cmdAmsamHouse9.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse9.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse9.Image = null;
            }
            cmdAmsamHouse9.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse9.Text = CoinedCaption;
                if (cmdAmsamHouse3.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse3.Text = cmdAmsamHouse3.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse9.Text = CoinedCaption;
                if (cmdAmsamHouse3.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse3.Text = cmdAmsamHouse3.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse9.Text = cmdAmsamHouse9.Text.Trim();
        }

        private void cmdAmsamHouse10_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse10.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse10.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(10);
            Planets = cmdAmsamHouse10.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse10.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse10.Image = null;
            }
            cmdAmsamHouse10.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse10.Text = CoinedCaption;
                if (cmdAmsamHouse4.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse4.Text = cmdAmsamHouse4.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse10.Text = CoinedCaption;
                if (cmdAmsamHouse4.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse4.Text = cmdAmsamHouse4.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse10.Text = cmdAmsamHouse10.Text.Trim();
        }

        private void cmdAmsamHouse11_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse11.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse11.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(11);
            Planets = cmdAmsamHouse11.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse11.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse11.Image = null;
            }
            cmdAmsamHouse11.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse11.Text = CoinedCaption;
                if (cmdAmsamHouse5.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse5.Text = cmdAmsamHouse5.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse11.Text = CoinedCaption;
                if (cmdAmsamHouse5.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse5.Text = cmdAmsamHouse5.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse11.Text = cmdAmsamHouse11.Text.Trim();
        }

        private void cmdAmsamHouse12_Click(object sender, EventArgs e)
        {
            bool IsRahuFlag = false;
            bool IsKetuFlag = false;
            if (cmdAmsamHouse12.Text.Contains("RAHU") == true)
            {
                IsRahuFlag = true;
            }
            if (cmdAmsamHouse12.Text.Contains("KETU") == true)
            {
                IsKetuFlag = true;
            }
            AssignAmsamGlobalVariables(12);
            Planets = cmdAmsamHouse12.Text.ToString();
            CoinedCaption = "";
            if (ShowPlanetForm() == true)
            {
                cmdAmsamHouse12.Image = ShakthiImageProvider.LoadLagnam();
            }
            else
            {
                cmdAmsamHouse12.Image = null;
            }
            cmdAmsamHouse12.Text = CoinedCaption;
            //frmPlanetsSelection frm = new frmPlanetsSelection();
            if (CoinedCaption.Contains("RAHU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse12.Text = CoinedCaption;
                if (cmdAmsamHouse6.Text.Contains("KETU") == false)
                {
                    cmdAmsamHouse6.Text = cmdAmsamHouse6.Text + '\n' + "KETU" + '\n';
                    frm.GlobalKetuEnabled = true;
                }
            }
            else if (IsRahuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            if (CoinedCaption.Contains("KETU") == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
                cmdAmsamHouse12.Text = CoinedCaption;
                if (cmdAmsamHouse6.Text.Contains("RAHU") == false)
                {
                    cmdAmsamHouse6.Text = cmdAmsamHouse6.Text + '\n' + "RAHU" + '\n';
                    frm.GlobalRahuEnabled = true;
                }
            }
            else if (IsKetuFlag == true)
            {
                ClearAmsamRahuCaption();
                ClearAmsamKetuCaption();
            }
            cmdAmsamHouse12.Text = cmdAmsamHouse12.Text.Trim();
        }

        public static bool IsPhoneNumber(string number)
        {
            if (number.Length == 11 && number.StartsWith("0") == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsValidEmail(string EmailId)
        {
            try
            {
                MailAddress m = new MailAddress(EmailId);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }

        }

        private bool ValidateCustomerDetails()
        {
            if (txtApplicationNo.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Application No cannot be Empty.", "Application No Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtApplicationNo.Focus();
                    return false;
                }
            }
            else if (txtCustomerName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Customer Name cannot be Empty.", "Customer Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCustomerName.Focus();
                    return false;
                }
            }
            else if (rtbAddress.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Address cannot be Empty.", "Address Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    rtbAddress.Focus();
                    return false;
                }
            }
            else if (txtMobileNo.Text.Trim() != "" && IsPhoneNumber(txtMobileNo.Text) == false)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Mobile Numer is not Valid.", "Mobile Number Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMobileNo.Focus();
                    return false;
                }

            }
            else if (txtHourOfBirth.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Hour of Birth cannot be Empty.", "Hour of Birth Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHourOfBirth.Focus();
                    return false;
                }
            }
            else if (Convert.ToInt16(txtHourOfBirth.Text.Trim()) > 12)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Hour of Birth cannot be greater than Twelve.", "Hour of Birth Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHourOfBirth.Focus();
                    return false;
                }
            }
            else if (txtMinOfBirth.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Minute of Birth cannot be Empty.", "Minute Of Birth Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMinOfBirth.Focus();
                    return false;
                }
            }
            else if (Convert.ToInt16(txtMinOfBirth.Text.Trim()) > 59)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Minute of Birth cannot be greater than Fifty Nine.", "Minute Of Birth Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMinOfBirth.Focus();
                    return false;
                }
            }
            else if (txtPlaceOfBirth.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Place of Birth cannot be Empty.", "Place of Birth Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPlaceOfBirth.Focus();
                    return false;
                }
            }
            else if (txtFatherName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Father Name cannot be Empty.", "Father Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFatherName.Focus();
                    return false;
                }
            }
            else if (txtMotherName.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Mother Name cannot be Empty.", "Mother Name Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMotherName.Focus();
                    return false;
                }
            }
            else if (txtRasi.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Rasi Details cannot be Empty.", "Rasi Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRasi.Focus();
                    return false;
                }
            }
            else if (txtPadam.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Padam Details cannot be Empty.", "Padam Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPadam.Focus();
                    return false;
                }
            }
            else if (txtCurrentDasa.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Current Dasa Details cannot be Empty.", "Current Dasa Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCurrentDasa.Focus();
                    return false;
                }
            }
            else if (txtLagnam.Text.Trim() == "")
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Lagnam Details cannot be Empty.", "Lagnam Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtLagnam.Focus();
                    return false;
                }
            }
            else if (txtEmailAddress.Text.Trim() != "" && IsValidEmail(txtEmailAddress.Text) == false)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Email Id is not Valid.", "Email Address Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmailAddress.Focus();
                    return false;
                }

            }
            else if (txtDasaBalanceYear.Text.Trim() != "" && Convert.ToInt16(txtDasaBalanceYear.Text.ToString()) > 20)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Year Dasa Balance cannt be greater than Twenty.", "Email Address Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDasaBalanceYear.Focus();
                    return false;
                }

            }
            else if (txtDasaBalanceYear.Text.Trim() != "" && Convert.ToInt16(txtDasaBalanceYear.Text.ToString()) > 20)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Year Dasa Balance Year Cannot be greater than Twenty.", "Dasa Balance Year Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDasaBalanceYear.Focus();
                    return false;
                }

            }
            else if (txtDasaBalanceMonth.Text.Trim() != "" && Convert.ToInt16(txtDasaBalanceMonth.Text.ToString()) > 12)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Year Dasa Balance Month Cannot be greater than Twelve.", "Dasa Balance Month Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDasaBalanceYear.Focus();
                    return false;
                }

            }
            else if (txtDasaBalanceDays.Text.Trim() != "" && Convert.ToInt16(txtDasaBalanceDays.Text.ToString()) > 31)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Year Dasa Balance Days Cannot be greater than Thirty one.", "Dasa Balance Days Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDasaBalanceYear.Focus();
                    return false;
                }

            }
            return true;
        }
        private void GatherCustomerDetails()
        {
            CustomerId = txtCustomerId.Text.ToString();
            ApplicationNo = txtApplicationNo.Text.ToString();
            CustomerName = txtCustomerName.Text.ToString();
            DateOfRegistration = dtpDateOfRegistration.Value.ToShortDateString();
            CustomerAddress = rtbAddress.Text.ToString();
            if (optMale.Checked == true)
            {
                MaleOrFemale = "Male";
            }
            else if (optFemale.Checked == true)
            {
                MaleOrFemale = "Female";
            }
            if (optMarried.Checked == true)
            {
                MarriedOrUnmarried = "Married";
            }
            else if (optUnmarried.Checked == true)
            {
                MarriedOrUnmarried = "Unmarried";
            }
            MobileNo = txtMobileNo.Text.ToString();
            HusbandName = txtHusbandName.Text.ToString();

            DateOfBirth = dtpDateOfBirth.Value.Date.ToShortDateString();
            if (dtpDateOfMarriage.Enabled == false)
            {
                MarriageDate = null;
            }
            else
            {
                MarriageDate = dtpDateOfMarriage.Value.Date.ToShortDateString();
            }
            DateOfRegistration = dtpDateOfRegistration.Value.Date.ToShortDateString();
            PlaceOfBirth = txtPlaceOfBirth.Text.ToString();
            Rasi = txtRasi.Text.ToString();
            CurrentDasa = txtCurrentDasa.Text.ToString();
            Star = cmbStar.Text.ToString();
            AMOrPM = cmbAMPM.Text.ToString();
            Padam = txtPadam.Text.ToString();
            Note = rtbNote.Text.ToString();
            HourOfBirth = txtHourOfBirth.Text.Trim();
            MinOfBirth = txtMinOfBirth.Text.Trim();
            EmailAddress = txtEmailAddress.Text.Trim();
            FatherName = txtFatherName.Text.Trim();
            MotherName = txtMotherName.Text.Trim();
            Lagnam = txtLagnam.Text.Trim();
            if (optMylapore.Checked == true)
            {
                PlaceOfConsultation = "Location B";
            }
            else if (optWashermenpet.Checked == true)
            {
                PlaceOfConsultation = "Location A";
            }
            DasaBalancePlanet = cmbDasaBalancePlanet.Text;
            DasaBalanceYear = txtDasaBalanceYear.Text.Trim();
            DasaBalanceMonth = txtDasaBalanceMonth.Text.Trim();
            DasaBalanceDays = txtDasaBalanceDays.Text.Trim();
        }

        private long FetchMaxCustomerIdGenerated()
        {
            dsCustomerIdgenerated = new DataSet();
            string sql = "Select Max(CustomerIdGenerated) from CustomerMaster";
            conn = objConn.OpenConnection();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dsCustomerIdgenerated, "CustomerMaster");
                }
            }
            if (dsCustomerIdgenerated.Tables[0].Rows.Count > 0)
            {
                if (dsCustomerIdgenerated.Tables[0].Rows[0][0].ToString() != "")
                {
                    return Convert.ToInt64(dsCustomerIdgenerated.Tables[0].Rows[0][0].ToString()) + 1;
                }
                else
                {
                    return 1;
                }
            }
            return 1;
        }

        private long FetchMaxEnquiryIdGenerated()
        {
            dsEnquiryIdgenerated = new DataSet();
            string sql = "Select Max(EnquiryIdGenerated) from CustomerEnquiryMaster";
            conn = objConn.OpenConnection();
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dsEnquiryIdgenerated, "CustomerEnquiryMaster");
                }
            }
            if (dsEnquiryIdgenerated.Tables[0].Rows.Count > 0)
            {
                if (dsEnquiryIdgenerated.Tables[0].Rows[0][0].ToString() != "")
                {
                    return Convert.ToInt64(dsEnquiryIdgenerated.Tables[0].Rows[0][0].ToString()) + 1;
                }
                else
                {
                    return 1;
                }
            }
            return 1;
        }

        private void SaveCustomerDetails(bool IsNewRecord)
        {
            string InsertSQL = "";
            string UpdateSQL = "";
            string ValueSQL = "";
            SqlTransaction transaction;

            GatherCustomerDetails();
            DateTime TimeOfBirth = DateTime.Now;
            //CustomerAddress = CustomerAddress.Replace('\n', ' ');

            if (cmbAMPM.Text == "AM")
            {
                TimeOfBirth = Convert.ToDateTime(HourOfBirth + ":" + MinOfBirth + " AM");
            }
            else if (cmbAMPM.Text == "PM")
            {
                TimeOfBirth = Convert.ToDateTime(HourOfBirth+ ":" + MinOfBirth + " PM");
            }

            string time = TimeOfBirth.ToString("HH:mm");

            if (IsNewRecord == true)
            {
                long CustomerIdGenerated = FetchMaxCustomerIdGenerated();
                string CustomerIdInsert = "CUST" + CustomerIdGenerated.ToString();

                InsertSQL = "Insert into CustomerMaster (CustomerId,CustomerIdGenerated,ApplicationNo,DateOfRegistration,CustomerName,Gender,Address,MobileNo,BirthDate,";
                InsertSQL = InsertSQL + "TimeOfBirth,HourOfBirth,MinOfBirth,AMOrPM,PlaceOfBirth,MarriageDate,MarriedOrUnmarried,FatherName,HusbandName,MotherName,Rasi,Star,Padam,Lagnam,CurrentDasa,EmailAddress,Note,PlaceOfConsultation,DasaBalancePlanet,DasaBalanceYear,DasaBalanceMonth,DasaBalanceDays) Values ";

                ValueSQL = "( '" + CustomerIdInsert + "','" + CustomerIdGenerated + "','" + ApplicationNo + "','" + DateOfRegistration + "','" + CustomerName + "','" + MaleOrFemale + "','" + CustomerAddress + "','" + MobileNo + "','" + DateOfBirth + "',";
                ValueSQL = ValueSQL + "'" + time.ToString() + "','" + HourOfBirth + "','" + MinOfBirth + "','" + cmbAMPM.Text.ToString() + "','" + PlaceOfBirth + "','" + MarriageDate + "','" + MarriedOrUnmarried + "','" + FatherName + "','" + HusbandName + "','" + MotherName + "','" + Rasi + "',";
                ValueSQL = ValueSQL + "'" + Star + "','" + Padam + "','" + Lagnam + "','" + CurrentDasa + "','" + EmailAddress + "','" + Note + "','" + PlaceOfConsultation + "','" + DasaBalancePlanet + "','" + DasaBalanceYear + "','" + DasaBalanceMonth + "','" + DasaBalanceDays + "')";
                InsertSQL = InsertSQL + ValueSQL;

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
                AddCustomerName = CustomerName;
                CustomerId = CustomerIdInsert;
                UpdateRasiDetails(CustomerIdInsert);
                UpdateNavamsamDetails(CustomerIdInsert);
                UpdatePalmReadingDetails(CustomerIdInsert);
            }
            else if (IsNewRecord == false)
            {
                UpdateSQL = "Update CustomerMaster set CustomerName = '" + CustomerName + "',";
                UpdateSQL = UpdateSQL + "ApplicationNo = '" + ApplicationNo + "',";
                UpdateSQL = UpdateSQL + "Gender = '" + MaleOrFemale + "',";
                UpdateSQL = UpdateSQL + "Address = '" + CustomerAddress + "',";
                UpdateSQL = UpdateSQL + "MobileNo = '" + MobileNo + "',";
                UpdateSQL = UpdateSQL + "BirthDate = '" + DateOfBirth + "',";
                UpdateSQL = UpdateSQL + "TimeOfBirth = '" + time + "',";
                UpdateSQL = UpdateSQL + "PlaceOfBirth = '" + PlaceOfBirth + "',";
                UpdateSQL = UpdateSQL + "MarriedOrUnmarried = '" + MarriedOrUnmarried + "',";
                UpdateSQL = UpdateSQL + "FatherName = '" + FatherName + "',";
                UpdateSQL = UpdateSQL + "HusbandName = '" + HusbandName + "',";
                UpdateSQL = UpdateSQL + "MotherName = '" + MotherName + "',";
                UpdateSQL = UpdateSQL + "Rasi = '" + Rasi + "',";
                UpdateSQL = UpdateSQL + "Star = '" + Star + "',";
                UpdateSQL = UpdateSQL + "AMOrPM = '" + AMOrPM + "',";
                UpdateSQL = UpdateSQL + "Padam = '" + Padam + "',";
                UpdateSQL = UpdateSQL + "Lagnam = '" + Lagnam + "',";
                UpdateSQL = UpdateSQL + "CurrentDasa = '" + CurrentDasa + "',";
                UpdateSQL = UpdateSQL + "EmailAddress = '" + EmailAddress + "',";
                UpdateSQL = UpdateSQL + "MarriageDate= '" + MarriageDate + "',";
                UpdateSQL = UpdateSQL + "PlaceOfConsultation = '" + PlaceOfConsultation + "',";
                UpdateSQL = UpdateSQL + "DasaBalancePlanet = '" + DasaBalancePlanet + "',";
                UpdateSQL = UpdateSQL + "DasaBalanceYear = '" + DasaBalanceYear + "',";
                UpdateSQL = UpdateSQL + "DasaBalanceMonth = '" + DasaBalanceMonth + "',";
                UpdateSQL = UpdateSQL + "DasaBalanceDays = '" + DasaBalanceDays + "'";
                UpdateSQL = UpdateSQL + " Where CustomerId = '" + cmbCustomerId.SelectedValue.ToString().Trim() + "'";

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
                AddCustomerName = CustomerName;
                UpdateRasiDetails(cmbCustomerId.SelectedValue.ToString().Trim());
                UpdateNavamsamDetails(cmbCustomerId.SelectedValue.ToString().Trim());
                UpdatePalmReadingDetails(cmbCustomerId.SelectedValue.ToString().Trim());
            }

        }
        private void UpdatePalmReadingDetails(string ParamCustomerId)
        {
            SqlTransaction transaction;
            string SuriyanDegree;
            string ChandiranDegree;
            string BudhanDegree;
            string SukiranDegree;
            string ChevvaiDegree;
            string GuruDegree;
            string SaniDegree;
            string RahuDegree;
            string KetuDegree;
            SuriyanDegree = txtPalmSuriyan.Text.Trim();
            ChandiranDegree = txtPalmChandiran.Text.Trim();
            BudhanDegree = txtPalmBudhan.Text.Trim();
            SukiranDegree = txtPalmSukiran.Text.Trim();
            ChevvaiDegree = txtPalmChevvai.Text.Trim();
            GuruDegree = txtPalmGuru.Text.Trim();
            SaniDegree = txtPalmSani.Text.Trim();
            RahuDegree = txtPalmRahu.Text.Trim();
            KetuDegree = txtPalmKetu.Text.Trim();

            string DeleteSQL = "Delete from PalmChartMaster where CustomerId = '" + ParamCustomerId + "'";

            conn = objConn.OpenConnection();
            transaction = conn.BeginTransaction();
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }

            string InsertSQL = "INSERT INTO[dbo].[PalmChartMaster]([CustomerId],[Suriyan],[Budhan],[Sukiran],[Chandiran],[Chevvai],[Guru],[Sani],[Rahu],[Ketu]) VALUES";
            InsertSQL = InsertSQL + "( '" + ParamCustomerId + "','" + SuriyanDegree + "','" + BudhanDegree + "','" + SukiranDegree + "','" + ChandiranDegree + "','" + ChevvaiDegree + "','" + GuruDegree + "','" + SaniDegree + "','" + RahuDegree + "','" + KetuDegree + "')";
            conn = objConn.OpenConnection();
            transaction = conn.BeginTransaction();
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }

            //using (new BoldMessageBox(this))
            //{
            //    MessageBox.Show(this, "The Palm Chart Details are Updated Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtCustomerName.Focus();
            //}
        }
        private void cmdSaveNewRecord_Click(object sender, EventArgs e)
        {
            if (ValidateCustomerDetails() == true)
            {
                if (cmdAddNewRecord.Enabled == true)
                {
                    SaveCustomerDetails(false);
                }
                else
                {
                    SaveCustomerDetails(true);
                }
                RepopulateFlag = true;
                CustomerComboPopulateFlag = true;
                RepopulateSavedValues();
                RepopulateFlag = false;
                cmdAddNewRecord.Enabled = true;
                cmdCancelNewRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = true;
                cmdDeleteRecord.Enabled = true;
                cmdFirstRecord.Enabled = true;
                cmdLastRecord.Enabled = true;
                cmdSearchCustomer.Enabled = true;
                CustomerComboPopulateFlag = false;
                cmbCustomerName.SelectedValue = CustomerId;
                cmbCustomerName_SelectedIndexChanged(sender, e);
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "The Customer Details are saved Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCustomerName.Focus();
                }
            }
        }

        private void RepopulateSavedValues()
        {
            drCustomerMaster = GetCustomer(true, "All", "");
            cmbCustomerName.DataSource = dsCustomerMaster;
            cmbCustomerId.DataSource = dsCustomerMaster;
            cmbApplicationNo.DataSource = dsCustomerMaster;
            PopulateCustomerCombo();
        }

        private void txtMobileNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)) e.Handled = true;         //Just Digits
            if (e.KeyChar == (char)8) e.Handled = false;            //Allow Backspace
            if (e.KeyChar == (char)13) e.Handled = false;  //Allow Enter     
        }

        private void cmdFirstRecord_Click(object sender, EventArgs e)
        {
            cmbCustomerId.Visible = true;
            cmbCustomerName.Enabled = true;
            cmbApplicationNo.Enabled = true;
            cmbCustomerId.SelectedIndex = 0;
            cmdPrevRecord.Enabled = false;
        }

        private void cmdNextRecord_Click(object sender, EventArgs e)
        {
            cmbCustomerId.Enabled = true;
            cmbCustomerId.Visible = true;
            if (cmbCustomerId.Items.Count > 1)
            {
                cmbCustomerId.SelectedIndex = cmbCustomerId.SelectedIndex + 1;
                if (cmbCustomerId.SelectedIndex == cmbCustomerId.Items.Count - 1)
                {
                    cmdNextRecord.Enabled = false;
                }
            }
        }

        private void cmdPrevRecord_Click(object sender, EventArgs e)
        {
            cmbCustomerId.Enabled = true;
            cmbCustomerId.Visible = true;
            if (cmbCustomerId.Items.Count > 1)
            {
                cmbCustomerId.SelectedIndex = cmbCustomerId.SelectedIndex - 1;
                if (cmbCustomerId.SelectedIndex == 0)
                {
                    cmdPrevRecord.Enabled = false;
                }
            }
        }

        private void cmdLastRecord_Click(object sender, EventArgs e)
        {
            cmbCustomerId.Enabled = true;
            cmbCustomerId.Visible = true;
            cmbCustomerId.SelectedIndex = cmbCustomerId.Items.Count - 1;
            cmdNextRecord.Enabled = false;
        }

        private void AssignValuesToAllControls()
        {
            ClearControls();
            CustomerId = drCustomerMaster["CustomerId"].ToString(); 
            ApplicationNo = drCustomerMaster["ApplicationNo"].ToString();
            CustomerName = drCustomerMaster["CustomerName"].ToString();
            DateOfRegistration = drCustomerMaster["DateOfRegistration"].ToString();
            CustomerAddress = drCustomerMaster["Address"].ToString();
            if (drCustomerMaster["Gender"].ToString() == "Male")
            {
                MaleOrFemale = "Male";
            }
            else if (drCustomerMaster["Gender"].ToString() == "Female")
            {
                MaleOrFemale = "Female";
            }
            if (drCustomerMaster["MarriedOrUnmarried"].ToString() == "Married")
            {
                MarriedOrUnmarried = "Married";
            }
            else if (drCustomerMaster["MarriedOrUnmarried"].ToString() == "Unmarried")
            {
                MarriedOrUnmarried = "Unmarried";
            }
            AMOrPM = drCustomerMaster["AmOrPM"].ToString();
            MobileNo = drCustomerMaster["MobileNo"].ToString();
            HusbandName = drCustomerMaster["HusbandName"].ToString();
            DateOfBirth = drCustomerMaster["BirthDate"].ToString();
            PlaceOfBirth = drCustomerMaster["PlaceOfBirth"].ToString();
            Rasi = drCustomerMaster["Rasi"].ToString();
            CurrentDasa = drCustomerMaster["CurrentDasa"].ToString();
            Star = drCustomerMaster["Star"].ToString();
            Padam = drCustomerMaster["Padam"].ToString();
            Note = drCustomerMaster["Note"].ToString();
            HourOfBirth = drCustomerMaster["HourOfBirth"].ToString();
            MinOfBirth = drCustomerMaster["MinOfBirth"].ToString();
            EmailAddress = drCustomerMaster["EmailAddress"].ToString();
            FatherName = drCustomerMaster["FatherName"].ToString();
            MotherName = drCustomerMaster["MotherName"].ToString();
            Lagnam = drCustomerMaster["Lagnam"].ToString();
            MarriageDate = drCustomerMaster["MarriageDate"].ToString();
            PlaceOfConsultation = drCustomerMaster["PlaceOfConsultation"].ToString();
            DasaBalancePlanet = drCustomerMaster["DasaBalancePlanet"].ToString();
            DasaBalanceYear = drCustomerMaster["DasaBalanceYear"].ToString();
            DasaBalanceMonth = drCustomerMaster["DasaBalanceMonth"].ToString();
            DasaBalanceDays = drCustomerMaster["DasaBalanceDays"].ToString();

            txtCustomerId.Text = CustomerId;
            txtApplicationNo.Text = ApplicationNo;
            txtCustomerName.Text = CustomerName;
            CustomerComboPopulateFlag = true;
            cmbCustomerId.Visible = true;
            cmbCustomerName.Visible = true;
            cmbApplicationNo.Visible = true;
            cmbCustomerId.SelectedValue = CustomerId;
            cmbCustomerName.SelectedValue = CustomerId;
            cmbApplicationNo.SelectedValue = CustomerId;
            CustomerComboPopulateFlag = false;
            dtpDateOfRegistration.Value = Convert.ToDateTime(DateOfRegistration);
            rtbAddress.Text = CustomerAddress;
            if (MaleOrFemale == "Male")
            {
                optMale.Checked = true;
            }
            else if (MaleOrFemale == "Female")
            {
                optFemale.Checked = true;
            }
            if (MarriedOrUnmarried == "Married")
            {
                optMarried.Checked = true;
            }
            else if (MarriedOrUnmarried == "Unmarried")
            {
                optUnmarried.Checked = true;
            }
            txtMobileNo.Text = MobileNo;
            txtHusbandName.Text = HusbandName;
            dtpDateOfBirth.Value = Convert.ToDateTime(DateOfBirth);
            txtPlaceOfBirth.Text = PlaceOfBirth;
            txtRasi.Text = Rasi;
            txtCurrentDasa.Text = CurrentDasa;
            for (int i = 0; i < cmbStar.Items.Count; i ++)
            {
                if (cmbStar.Items[i].ToString() == Star.ToString())
                {
                    cmbStar.SelectedIndex = i;
                    break;
                }
            }
            for (int i = 0; i < cmbAMPM.Items.Count; i++)
            {
                if (cmbAMPM.Items[i].ToString() == AMOrPM.ToString())
                {
                    cmbAMPM.SelectedIndex = i;
                    break;
                }
            }
            txtPadam.Text = Padam;
            rtbNote.Text = Note;
            txtHourOfBirth.Text = HourOfBirth;
            txtMinOfBirth.Text = MinOfBirth;
            txtEmailAddress.Text = EmailAddress;
            txtFatherName.Text = FatherName;
            txtMotherName.Text = MotherName;
            txtLagnam.Text = Lagnam;
            PopulateRasiMaster();
            PopulateNavamsamMaster();
            PopulatePalmReadingDetails();
            PopulateEnquiryDetails();
            cmdAddDetails.Enabled = true;
            if (MarriedOrUnmarried == "Married")
            {
                dtpDateOfMarriage.Value = Convert.ToDateTime(MarriageDate);
            }
            else
            {
                dtpDateOfMarriage.Enabled = false;
                dtpDateOfMarriage.Format = DateTimePickerFormat.Custom;
                dtpDateOfMarriage.CustomFormat = " ";
            }
            if (PlaceOfConsultation == "Location B")
            {
                optMylapore.Checked = true;
            }
            else if (PlaceOfConsultation == "Location A")
            {
                optWashermenpet.Checked = true;
            }
            for (int i = 0; i < cmbDasaBalancePlanet.Items.Count; i++)
            {
                if (cmbDasaBalancePlanet.Items[i].ToString() == DasaBalancePlanet.ToString())
                {
                    cmbDasaBalancePlanet.SelectedIndex = i;
                    break;
                }
            }
            txtDasaBalanceYear.Text = DasaBalanceYear;
            txtDasaBalanceMonth.Text = DasaBalanceMonth;
            txtDasaBalanceDays.Text = DasaBalanceDays;
            BindDataGridView();
        }
        private void PopulateEnquiryDetails()
        {
            dsCustomerEnquiryMaster = new DataSet();
            conn = objConn.OpenConnection();
            string sql = "select * from CustomerEnquiryMaster where CustomerId = '" + CustomerId + "'";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    //conn.Open();
                    SqlCommand cmdAll = new SqlCommand(sql, conn);
                    SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                    adapterAll.Fill(dsCustomerEnquiryMaster, "CustomerEnquiryMaster");
                    conn.Close();
                }
            }

            dgvEnquiryDetails.AutoGenerateColumns = true;
            dgvEnquiryDetails.DataSource = dsCustomerEnquiryMaster; // dataset
            dgvEnquiryDetails.DataMember = "CustomerEnquiryMaster"; // table name you need to show
        }
        private void PopulatePalmReadingDetails()
        {
            dsPalmChartMaster = new DataSet();
            conn = objConn.OpenConnection();
            string sql = "select * from PalmChartMaster where CustomerId = '" + CustomerId + "'";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    //conn.Open();
                    SqlCommand cmdAll = new SqlCommand(sql, conn);
                    SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                    adapterAll.Fill(dsPalmChartMaster, "PalmChartMaster");
                    conn.Close();
                }
            }
            if (dsPalmChartMaster.Tables[0].Rows.Count > 0)
            {
                txtPalmSuriyan.Text = dsPalmChartMaster.Tables[0].Rows[0]["Suriyan"].ToString();
                txtPalmChandiran.Text = dsPalmChartMaster.Tables[0].Rows[0]["Chandiran"].ToString();
                txtPalmBudhan.Text = dsPalmChartMaster.Tables[0].Rows[0]["Budhan"].ToString();
                txtPalmSukiran.Text = dsPalmChartMaster.Tables[0].Rows[0]["Sukiran"].ToString();
                txtPalmChevvai.Text = dsPalmChartMaster.Tables[0].Rows[0]["Chevvai"].ToString();
                txtPalmGuru.Text = dsPalmChartMaster.Tables[0].Rows[0]["Guru"].ToString();
                txtPalmSani.Text = dsPalmChartMaster.Tables[0].Rows[0]["Sani"].ToString();
                txtPalmRahu.Text = dsPalmChartMaster.Tables[0].Rows[0]["Rahu"].ToString();
                txtPalmKetu.Text = dsPalmChartMaster.Tables[0].Rows[0]["Ketu"].ToString();
            }
        }
        private void PopulateNavamsamMaster()
        {
            dsNavamsamMaster = new DataSet();
            conn = objConn.OpenConnection();
            string sql = "select * from NavamsamMaster where CustomerId = '" + CustomerId + "'";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    //conn.Open();
                    SqlCommand cmdAll = new SqlCommand(sql, conn);
                    SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                    adapterAll.Fill(dsNavamsamMaster, "RasiMaster");
                    conn.Close();
                }
            }
            for (int i = 1; i <= 12; i++)
            {
                AssignNavamsamCaption(i);
            }
        }
        private void PopulateRasiMaster()
        {
            dsRasiMaster = new DataSet();
            conn = objConn.OpenConnection();
            string sql = "select * from RasiMaster where CustomerId = '" + CustomerId + "'";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    //conn.Open();
                    SqlCommand cmdAll = new SqlCommand(sql, conn);
                    SqlDataAdapter adapterAll = new SqlDataAdapter(cmdAll);
                    adapterAll.Fill(dsRasiMaster, "RasiMaster");
                    conn.Close();
                }
            }
            for (int i = 1; i <= 12; i++)
            {
                AssignCaption(i);
            }
        }
        private void AssignNavamsamCaption(int HouseNo)
        {
            int LagnamNo = 0;
            string Caption = "";
            DataRow[] result = dsNavamsamMaster.Tables[0].Select("HouseNo = " + HouseNo);
            foreach (DataRow row in result)
            {
                if (row.ItemArray[2].ToString() == "True")
                {
                    Caption = "SURIYAN" + '\n';
                }
                if (row.ItemArray[3].ToString() == "True")
                {
                    Caption = Caption + "BUDHAN" + '\n';
                }
                if (row.ItemArray[4].ToString() == "True")
                {
                    Caption = Caption + "SUKIRAN" + '\n';
                }
                if (row.ItemArray[5].ToString() == "True")
                {
                    Caption = Caption + "CHANDIRAN" + '\n';
                }
                if (row.ItemArray[6].ToString() == "True")
                {
                    Caption = Caption + "CHEVVAI" + '\n';
                }
                if (row.ItemArray[7].ToString() == "True")
                {
                    Caption = Caption + "GURU" + '\n';
                }
                if (row.ItemArray[8].ToString() == "True")
                {
                    Caption = Caption + "SANI" + '\n';
                }
                if (row.ItemArray[9].ToString() == "True")
                {
                    Caption = Caption + "RAHU" + '\n';
                }
                if (row.ItemArray[10].ToString() == "True")
                {
                    Caption = Caption + "KETU" + '\n';
                }
                if (row.ItemArray[11].ToString() == "True")
                {
                    Caption = Caption + "LAGNAM" + '\n';
                    LagnamNo = HouseNo;
                }
            }
            if (HouseNo == 1)
            {
                cmdAmsamHouse1.Text = Caption;
            }
            if (HouseNo == 2)
            {
                cmdAmsamHouse2.Text = Caption;
            }
            if (HouseNo == 3)
            {
                cmdAmsamHouse3.Text = Caption;
            }
            if (HouseNo == 4)
            {
                cmdAmsamHouse4.Text = Caption;
            }
            if (HouseNo == 5)
            {
                cmdAmsamHouse5.Text = Caption;
            }
            if (HouseNo == 6)
            {
                cmdAmsamHouse6.Text = Caption;
            }
            if (HouseNo == 7)
            {
                cmdAmsamHouse7.Text = Caption;
            }
            if (HouseNo == 8)
            {
                cmdAmsamHouse8.Text = Caption;
            }
            if (HouseNo == 9)
            {
                cmdAmsamHouse9.Text = Caption;
            }
            if (HouseNo == 10)
            {
                cmdAmsamHouse10.Text = Caption;
            }
            if (HouseNo == 11)
            {
                cmdAmsamHouse11.Text = Caption;
            }
            if (HouseNo == 12)
            {
                cmdAmsamHouse12.Text = Caption;
            }

            if (LagnamNo == 1)
            {
                cmdAmsamHouse1.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 2)
            {
                cmdAmsamHouse2.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 3)
            {
                cmdAmsamHouse3.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 4)
            {
                cmdAmsamHouse4.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 5)
            {
                cmdAmsamHouse5.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 6)
            {
                cmdAmsamHouse6.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 7)
            {
                cmdAmsamHouse7.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 8)
            {
                cmdAmsamHouse8.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 9)
            {
                cmdAmsamHouse9.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 10)
            {
                cmdAmsamHouse10.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 11)
            {
                cmdAmsamHouse11.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 12)
            {
                cmdAmsamHouse12.Image = ShakthiImageProvider.LoadLagnam();
            }
        }
        private void AssignCaption(int HouseNo)
        {
            int LagnamNo = 0;
            string Caption = "";
            DataRow[] result = dsRasiMaster.Tables[0].Select("HouseNo = " + HouseNo);
            foreach (DataRow row in result)
            {
                if (row.ItemArray[2].ToString() == "True")
                {
                    Caption = "SURIYAN" + '\n';
                }
                if (row.ItemArray[3].ToString() == "True")
                {
                    Caption = Caption + "BUDHAN" + '\n';
                }
                if (row.ItemArray[4].ToString() == "True")
                {
                    Caption = Caption + "SUKIRAN" + '\n';
                }
                if (row.ItemArray[5].ToString() == "True")
                {
                    Caption = Caption + "CHANDIRAN" + '\n';
                }
                if (row.ItemArray[6].ToString() == "True")
                {
                    Caption = Caption + "CHEVVAI" + '\n';
                }
                if (row.ItemArray[7].ToString() == "True")
                {
                    Caption = Caption + "GURU" + '\n';
                }
                if (row.ItemArray[8].ToString() == "True")
                {
                    Caption = Caption + "SANI" + '\n';
                }
                if (row.ItemArray[9].ToString() == "True")
                {
                    Caption = Caption + "RAHU" + '\n';
                }
                if (row.ItemArray[10].ToString() == "True")
                {
                    Caption = Caption + "KETU" + '\n';
                }
                if (row.ItemArray[11].ToString() == "True")
                {
                    Caption = Caption + "LAGNAM" + '\n';
                    LagnamNo = HouseNo;
                }
            }
            if (HouseNo == 1)
            {
                cmdHouse1.Text = Caption;
            }
            if (HouseNo == 2)
            {
                cmdHouse2.Text = Caption;
            }
            if (HouseNo == 3)
            {
                cmdHouse3.Text = Caption;
            }
            if (HouseNo == 4)
            {
                cmdHouse4.Text = Caption;
            }
            if (HouseNo == 5)
            {
                cmdHouse5.Text = Caption;
            }
            if (HouseNo == 6)
            {
                cmdHouse6.Text = Caption;
            }
            if (HouseNo == 7)
            {
                cmdHouse7.Text = Caption;
            }
            if (HouseNo == 8)
            {
                cmdHouse8.Text = Caption;
            }
            if (HouseNo == 9)
            {
                cmdHouse9.Text = Caption;
            }
            if (HouseNo == 10)
            {
                cmdHouse10.Text = Caption;
            }
            if (HouseNo == 11)
            {
                cmdHouse11.Text = Caption;
            }
            if (HouseNo == 12)
            {
                cmdHouse12.Text = Caption;
            }

            if (LagnamNo == 1)
            {
                cmdHouse1.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 2)
            {
                cmdHouse2.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 3)
            {
                cmdHouse3.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 4)
            {
                cmdHouse4.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 5)
            {
                cmdHouse5.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 6)
            {
                cmdHouse6.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 7)
            {
                cmdHouse7.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 8)
            {
                cmdHouse8.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 9)
            {
                cmdHouse9.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 10)
            {
                cmdHouse10.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 11)
            {
                cmdHouse11.Image = ShakthiImageProvider.LoadLagnam();
            }
            if (LagnamNo == 12)
            {
                cmdHouse12.Image = ShakthiImageProvider.LoadLagnam();
            }
        }
        private void UpdateNavamsamDetails(string ParamCustomerId)
        {
            SqlTransaction transaction;

            string DeleteSQL = "Delete from NavamsamMaster where CustomerId = '" + ParamCustomerId + "'";
            conn = objConn.OpenConnection();
            transaction = conn.BeginTransaction();
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }

            string[] House1Det = cmdAmsamHouse1.Text.ToString().Trim().Split('\n');

            if (House1Det.Length > 0 && House1Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 1 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House1Det.Length; i++)
                {
                    if (i < House1Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House1Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House1Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 1";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House2Det = cmdAmsamHouse2.Text.ToString().Trim().Split('\n');
            if (House2Det.Length > 0 && House2Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 2 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House2Det.Length; i++)
                {
                    if (i < House2Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House2Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House2Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 2";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House3Det = cmdAmsamHouse3.Text.ToString().Trim().Split('\n');
            if (House3Det.Length > 0 && House3Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 3 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House3Det.Length; i++)
                {
                    if (i < House3Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House3Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House3Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 3";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House4Det = cmdAmsamHouse4.Text.ToString().Trim().Split('\n');
            if (House4Det.Length > 0 && House4Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 4 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House4Det.Length; i++)
                {
                    if (i < House4Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House4Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House4Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 4";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House5Det = cmdAmsamHouse5.Text.ToString().Trim().Split('\n');
            if (House5Det.Length > 0 && House5Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 5 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House5Det.Length; i++)
                {
                    if (i < House5Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House5Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House5Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 5";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House6Det = cmdAmsamHouse6.Text.ToString().Trim().Split('\n');
            if (House6Det.Length > 0 && House6Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 6 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House6Det.Length; i++)
                {
                    if (i < House6Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House6Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House6Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 6";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House7Det = cmdAmsamHouse7.Text.ToString().Trim().Split('\n');
            if (House7Det.Length > 0 && House7Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 7 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House7Det.Length; i++)
                {
                    if (i < House7Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House7Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House7Det[i].ToString() + " = 1  where CustomerId = '" + ParamCustomerId + "' and HouseNo = 7";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House8Det = cmdAmsamHouse8.Text.ToString().Trim().Split('\n');
            if (House8Det.Length > 0 && House8Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 8 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House8Det.Length; i++)
                {
                    if (i < House8Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House8Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House8Det[i].ToString() + " = 1  where CustomerId = '" + ParamCustomerId + "' and HouseNo = 8";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House9Det = cmdAmsamHouse9.Text.ToString().Trim().Split('\n');
            if (House9Det.Length > 0 && House9Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 9 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House9Det.Length; i++)
                {
                    if (i < House9Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House9Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House9Det[i].ToString() + " = 1  where CustomerId = '" + ParamCustomerId + "' and HouseNo = 9";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House10Det = cmdAmsamHouse10.Text.ToString().Trim().Split('\n');
            if (House10Det.Length > 0 && House10Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 10 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House10Det.Length; i++)
                {
                    if (i < House10Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House10Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House10Det[i].ToString() + " = 1  where CustomerId = '" + ParamCustomerId + "' and HouseNo = 10";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House11Det = cmdAmsamHouse11.Text.ToString().Trim().Split('\n');
            if (House11Det.Length > 0 && House11Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 11 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House11Det.Length; i++)
                {
                    if (i < House11Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House11Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House11Det[i].ToString() + " = 1  where CustomerId = '" + ParamCustomerId + "' and HouseNo = 11";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House12Det = cmdAmsamHouse12.Text.ToString().Trim().Split('\n');
            if (House12Det.Length > 0 && House12Det[0] != "")
            {
                string InsertSQL = "Insert into NavamsamMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 12 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update NavamsamMaster set ";
                for (int i = 0; i < House12Det.Length; i++)
                {
                    if (i < House12Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House12Det[i].ToString() + " = 1, ";
                    }
                    else
                    {
                        UpdateSQL = UpdateSQL + House12Det[i].ToString() + " = 1  where CustomerId = '" + ParamCustomerId + "' and HouseNo = 12";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }
        }

        private void UpdateRasiDetails(string ParamCustomerId)
        {
            SqlTransaction transaction;

            string DeleteSQL = "Delete from RasiMaster where CustomerId = '" + ParamCustomerId  + "'";
            conn = objConn.OpenConnection();
            transaction = conn.BeginTransaction();
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }

            string[] House1Det = cmdHouse1.Text.ToString().Trim().Split('\n');

            if (House1Det.Length > 0 && House1Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 1 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House1Det.Length; i++)
                {
                    if (i < House1Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House1Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House1Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House1Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 1";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House2Det = cmdHouse2.Text.ToString().Trim().Split('\n');
            if (House2Det.Length > 0 && House2Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 2 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House2Det.Length; i++)
                {
                    if (i < House2Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House2Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House2Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House2Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 2";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House3Det = cmdHouse3.Text.ToString().Trim().Split('\n');
            if (House3Det.Length > 0 && House3Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 3 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House3Det.Length; i++)
                {
                    if (i < House3Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House3Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House3Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House3Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 3";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House4Det = cmdHouse4.Text.ToString().Trim().Split('\n');
            if (House4Det.Length > 0 && House4Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 4 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House4Det.Length; i++)
                {
                    if (i < House4Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House4Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House4Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House4Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 4";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House5Det = cmdHouse5.Text.ToString().Trim().Split('\n');
            if (House5Det.Length > 0 && House5Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 5 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House5Det.Length; i++)
                {
                    if (i < House5Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House5Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House5Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House5Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 5";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House6Det = cmdHouse6.Text.ToString().Trim().Split('\n');
            if (House6Det.Length > 0 && House6Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 6 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House6Det.Length; i++)
                {
                    if (i < House6Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House6Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House6Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House6Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 6";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House7Det = cmdHouse7.Text.ToString().Trim().Split('\n');
            if (House7Det.Length > 0 && House7Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 7 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House7Det.Length; i++)
                {
                    if (i < House7Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House7Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House7Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House7Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 7";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House8Det = cmdHouse8.Text.ToString().Trim().Split('\n');
            if (House8Det.Length > 0 && House8Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 8 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House8Det.Length; i++)
                {
                    if (i < House8Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House8Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House8Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House8Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 8";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House9Det = cmdHouse9.Text.ToString().Trim().Split('\n');
            if (House9Det.Length > 0 && House9Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 9 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House9Det.Length; i++)
                {
                    if (i < House9Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House9Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House9Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House9Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 9";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House10Det = cmdHouse10.Text.ToString().Trim().Split('\n');
            if (House10Det.Length > 0 && House10Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 10 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House10Det.Length; i++)
                {
                    if (i < House10Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House10Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House10Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House10Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 10";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House11Det = cmdHouse11.Text.ToString().Trim().Split('\n');
            if (House11Det.Length > 0 && House11Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 11 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House11Det.Length; i++)
                {
                    if (i < House11Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House11Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House11Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House11Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 11";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }

            string[] House12Det = cmdHouse12.Text.ToString().Trim().Split('\n');
            if (House12Det.Length > 0 && House12Det[0] != "")
            {
                string InsertSQL = "Insert into RasiMaster (CustomerId,HouseNo) values ('" + ParamCustomerId + "','" + 12 + "')";
                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(InsertSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }

                string UpdateSQL = "Update RasiMaster set ";
                for (int i = 0; i < House12Det.Length; i++)
                {
                    if (i < House12Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House12Det[i].ToString() + " = 1, ";
                    }
                    else if (i == House12Det.Length - 1)
                    {
                        UpdateSQL = UpdateSQL + House12Det[i].ToString() + " = 1 where CustomerId = '" + ParamCustomerId + "' and HouseNo = 12";
                    }
                }

                conn = objConn.OpenConnection();
                transaction = conn.BeginTransaction();
                using (conn)
                {
                    using (SqlCommand cmd = new SqlCommand(UpdateSQL, conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        conn.Close();
                    }
                }
            }
        }

        private void ClearControls()
        {
            txtCustomerId.Text = "";
            txtApplicationNo.Text = "";
            txtCustomerName.Text = "";
            dtpDateOfRegistration.Value = DateTime.Now;
            rtbAddress.Text = "";
            optMale.Checked = true;
            optUnmarried.Checked = true;
            optWashermenpet.Checked = true;
            txtMobileNo.Text = "";
            txtHusbandName.Text = "";
            dtpDateOfBirth.Value = DateTime.Now;
            txtPlaceOfBirth.Text = "";
            txtRasi.Text = "";
            txtCurrentDasa.Text = "";
            cmbStar.SelectedIndex = 0;
            cmbAMPM.SelectedIndex = 0;
            txtPadam.Text = "";
            rtbNote.Text = "";
            txtHourOfBirth.Text = "";
            txtMinOfBirth.Text = "";

            txtEmailAddress.Text = "";
            txtFatherName.Text = "";
            txtMotherName.Text = "";
            txtLagnam.Text = "";

            txtDasaBalanceDays.Text = "0";
            txtDasaBalanceMonth.Text = "0";
            txtDasaBalanceYear.Text = "0";

            dtpDateOfMarriage.Enabled = false;
            dtpDateOfMarriage.Format = DateTimePickerFormat.Custom;
            dtpDateOfMarriage.CustomFormat = " ";

            ClearRasiDetails();
            ClearNavamsamDetails();
            ClearPalmReadingDetails();
            ClearEnquiryDetails();
            cmdAddDetails.Enabled = false;
        }

        private void ClearRasiDetails()
        {
            cmdHouse1.Text = "";
            cmdHouse2.Text = "";
            cmdHouse3.Text = "";
            cmdHouse4.Text = "";
            cmdHouse5.Text = "";
            cmdHouse6.Text = "";
            cmdHouse7.Text = "";
            cmdHouse8.Text = "";
            cmdHouse9.Text = "";
            cmdHouse10.Text = "";
            cmdHouse11.Text = "";
            cmdHouse12.Text = "";

            cmdHouse1.Image = null;
            cmdHouse2.Image = null;
            cmdHouse3.Image = null;
            cmdHouse4.Image = null;
            cmdHouse5.Image = null;
            cmdHouse6.Image = null;
            cmdHouse7.Image = null;
            cmdHouse8.Image = null;
            cmdHouse9.Image = null;
            cmdHouse10.Image = null;
            cmdHouse11.Image = null;
            cmdHouse12.Image = null;
        }
        private void ClearNavamsamDetails()
        {
            cmdAmsamHouse1.Text = "";
            cmdAmsamHouse2.Text = "";
            cmdAmsamHouse3.Text = "";
            cmdAmsamHouse4.Text = "";
            cmdAmsamHouse5.Text = "";
            cmdAmsamHouse6.Text = "";
            cmdAmsamHouse7.Text = "";
            cmdAmsamHouse8.Text = "";
            cmdAmsamHouse9.Text = "";
            cmdAmsamHouse10.Text = "";
            cmdAmsamHouse11.Text = "";
            cmdAmsamHouse12.Text = "";

            cmdAmsamHouse1.Image = null;
            cmdAmsamHouse2.Image = null;
            cmdAmsamHouse3.Image = null;
            cmdAmsamHouse4.Image = null;
            cmdAmsamHouse5.Image = null;
            cmdAmsamHouse6.Image = null;
            cmdAmsamHouse7.Image = null;
            cmdAmsamHouse8.Image = null;
            cmdAmsamHouse9.Image = null;
            cmdAmsamHouse10.Image = null;
            cmdAmsamHouse11.Image = null;
            cmdAmsamHouse12.Image = null;

        }
        private void ClearPalmReadingDetails()
        {
            txtPalmSuriyan.Text = "";
            txtPalmSukiran.Text = "";
            txtPalmBudhan.Text = "";
            txtPalmChandiran.Text = "";
            txtPalmChevvai.Text = "";
            txtPalmGuru.Text = "";
            txtPalmSani.Text = "";
            txtPalmRahu.Text = "";
            txtPalmKetu.Text = "";
        }
        private void ClearEnquiryDetails()
        {
            dgvEnquiryDetails.DataSource = null;
            dgvEnquiryDetails.Refresh();
        }

        private void cmdAddNewRecord_Click(object sender, EventArgs e)
        {
            cmbApplicationNo.Visible = false;
            cmbCustomerId.Visible = false;
            cmbCustomerName.Visible = false;
            cmdCancelNewRecord.Enabled = true;
            cmdDeleteRecord.Enabled = false;
            cmdAddNewRecord.Enabled = false;
            cmdSaveNewRecord.Enabled = true;
            ClearControls();
            txtCustomerName.Select();
            txtCustomerName.Focus();
        }

        private void cmdAddNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdAddNewRecord.Enabled == false)
            {
                cmdAddNewRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdAddNewRecord.BackColor = DefaultColor;
            }
        }

        private void cmdCancelNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdCancelNewRecord.Enabled == false)
            {
                cmdCancelNewRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdCancelNewRecord.BackColor = DefaultColor;
            }
        }

        private void cmdDeleteRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdDeleteRecord.Enabled == false)
            {
                cmdDeleteRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdDeleteRecord.BackColor = DefaultColor;
            }
        }

        private void cmdSaveNewRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdSaveNewRecord.Enabled == false)
            {
                cmdSaveNewRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdSaveNewRecord.BackColor = DefaultColor;
            }
        }

        private void cmdFirstRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdFirstRecord.Enabled == false)
            {
                cmdFirstRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdFirstRecord.BackColor = DefaultColor;
            }
        }

        private void cmdNextRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdNextRecord.Enabled == false)
            {
                cmdNextRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdNextRecord.BackColor = DefaultColor;
            }
        }

        private void cmdPrevRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdPrevRecord.Enabled == false)
            {
                cmdPrevRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdPrevRecord.BackColor = DefaultColor;
            }
        }

        private void cmdLastRecord_EnabledChanged(object sender, EventArgs e)
        {
            if (cmdLastRecord.Enabled == false)
            {
                cmdLastRecord.BackColor = DeletionColor;
            }
            else
            {
                cmdLastRecord.BackColor = DefaultColor;
            }
        }

        private void cmdDeleteRecord_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction;
            using (new BoldMessageBox(this))
            {
                if (MessageBox.Show(this, "Do you Wish to Delete this Customer Information along with Enquiry Details?", "Deletion Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    string DeleteSQL = "Delete from CustomerMaster where CustomerId = '" + cmbCustomerId.SelectedValue.ToString() + "'";
                    conn = objConn.OpenConnection();
                    transaction = conn.BeginTransaction();
                    using (conn)
                    {
                        using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                            transaction.Commit();
                            conn.Close();
                        }
                    }

                    DeleteSQL = "Delete from RasiMaster where CustomerId = '" + cmbCustomerId.SelectedValue.ToString() + "'";
                    conn = objConn.OpenConnection();
                    transaction = conn.BeginTransaction();
                    using (conn)
                    {
                        using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                            transaction.Commit();
                            conn.Close();
                        }
                    }

                    DeleteSQL = "Delete from NavamsamMaster where CustomerId = '" + cmbCustomerId.SelectedValue.ToString() + "'";
                    conn = objConn.OpenConnection();
                    transaction = conn.BeginTransaction();
                    using (conn)
                    {
                        using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                            transaction.Commit();
                            conn.Close();
                        }
                    }

                    DeleteSQL = "Delete from PalmChartMaster where CustomerId = '" + cmbCustomerId.SelectedValue.ToString() + "'";
                    conn = objConn.OpenConnection();
                    transaction = conn.BeginTransaction();
                    using (conn)
                    {
                        using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                            transaction.Commit();
                            conn.Close();
                        }
                    }

                    DeleteSQL = "Delete from CustomerEnquiryMaster where CustomerId = '" + cmbCustomerId.SelectedValue.ToString() + "'";
                    conn = objConn.OpenConnection();
                    transaction = conn.BeginTransaction();
                    using (conn)
                    {
                        using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                            transaction.Commit();
                            conn.Close();
                        }
                    }
                    drCustomerMaster = GetCustomer(true, "", "All");
                    if (drCustomerMaster != null)
                    {
                        CustomerComboPopulateFlag = true;
                        cmbCustomerId.DataSource = dsCustomerMaster;
                        cmbApplicationNo.DataSource = dsCustomerMaster;
                        cmbCustomerName.DataSource = dsCustomerMaster;
                        PopulateCustomerCombo();
                        CustomerComboPopulateFlag = false;
                        cmbCustomerName.SelectedIndex = 0;
                        cmdSaveNewRecord.Enabled = true;
                    }
                    else
                    {
                        cmdAddNewRecord_Click(sender, e);
                        cmdSaveNewRecord.Enabled = true;
                        cmdDeleteRecord.Enabled = false;
                    }

                    using (new BoldMessageBox(this))
                    {
                        MessageBox.Show(this, "The Customer Details are Deleted Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cmbCustomerName.Focus();
                    }
                }

            }
            
        }

        private void cmdCancelNewRecord_Click(object sender, EventArgs e)
        {
            cmdDeleteRecord.Enabled = true;
            cmbCustomerName.Enabled = true;
            cmbCustomerName.Visible = true;
            cmbApplicationNo.Visible = true;
            cmbApplicationNo.Enabled = true;
            cmbCustomerId.Enabled = true;
            cmbCustomerId.Visible = true;
            cmdCancelNewRecord.Enabled = false;
            cmdAddNewRecord.Enabled = true;
            CustomerComboPopulateFlag = false;
            txtCustomerName.Text = "";

            if (cmbCustomerName.Items.Count > 0)
            {
                cmbCustomerName_SelectedIndexChanged(sender, e);
                cmdDeleteRecord.Enabled = true;
                cmdSaveNewRecord.Enabled = true;
            }
            else
            {
                cmdDeleteRecord.Enabled = false;
                cmdSaveNewRecord.Enabled = false;
            }

            cmdFirstRecord.Enabled = true;
            cmdLastRecord.Enabled = true;
            cmdPrevRecord.Enabled = OldPrevButtonState;
            cmdNextRecord.Enabled = OldNextButtonState;
            cmdFirstRecord.Focus();
        }

        private void cmbApplicationNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            if (CustomerComboPopulateFlag == false && SaveReleaseFlag == false && cmbApplicationNo.SelectedValue != null)
            {
                string sql = "Select CustomerName from CustomerMaster where ApplicationNo = '" + cmbApplicationNo.Text.ToString() + "'";
                conn = objConn.OpenConnection();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("ApplicationNo", ApplicationNo);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                        DataColumn[] dc;
                        dc = new DataColumn[1];
                        dc[0] = dt.Rows[0].Table.Columns["CustomerName"];
                        dt.PrimaryKey = dc;
                        conn.Close();
                    }
                }
                CustomerName = dt.Rows[0][0].ToString();
                cmbCustomerName.SelectedValue = cmbApplicationNo.SelectedValue.ToString();
            }
        }

        private void cmbCustomerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomerComboPopulateFlag == false && SaveReleaseFlag == false && RepopulateFlag == false)
            {
                if (cmbCustomerName.SelectedValue != null)
                {
                    drCustomerMaster = GetCustomer(false, cmbCustomerName.SelectedValue.ToString(), "None");
                    if (drCustomerMaster != null)
                    {
                        AssignValuesToAllControls();
                    }
                    if (cmbCustomerName.Visible == true)
                    {
                        GlobalComboIndex = cmbCustomerName.SelectedIndex;
                        if (GlobalComboIndex == 0)
                        {
                            cmdPrevRecord.Enabled = false;
                            cmdNextRecord.Enabled = true;
                        }
                        else if (GlobalComboIndex == cmbCustomerName.Items.Count - 1)
                        {
                            cmdNextRecord.Enabled = false;
                            cmdPrevRecord.Enabled = true;
                        }
                        else
                        {
                            cmdPrevRecord.Enabled = true;
                            cmdNextRecord.Enabled = true;
                        }
                    }
                }
            }
        }

        private void txtApplicationNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                dtpDateOfRegistration.Focus();
            }
        }

        private void txtCustomerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtApplicationNo.Focus();
            }
        }

        private void dtpDateOfRegistration_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                rtbAddress.Focus();
            }
        }

        private void rtbAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void optMale_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                optMarried.Focus();
            }
        }

        private void optFemale_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                optMarried.Focus();
            }
        }

        private void optMarried_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtMobileNo.Focus();
            }
        }

        private void optUnmarried_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtMobileNo.Focus();
            }
        }

        private void txtMobileNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtHusbandName.Focus();
            }
        }

        private void txtHusbandName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                dtpDateOfBirth.Focus();
            }
        }

        private void dtpDateOfBirth_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtRasi.Focus();
            }
        }

        private void txtRasi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtHourOfBirth.Focus();
            }
        }

        private void txtHourOfBirth_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtMinOfBirth.Focus();
            }
        }

        private void txtMinOfBirth_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                cmbAMPM.Focus();
            }
        }

        private void cmbAMPM_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtLagnam.Focus();
            }
        }

        private void txtLagnam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtPlaceOfBirth.Focus();
            }
        }

        private void txtPlaceOfBirth_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtCurrentDasa.Focus();
            }
        }

        private void txtCurrentDasa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtFatherName.Focus();
            }
        }

        private void txtFatherName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                rtbNote.Focus();
            }
        }

        private void rtbNote_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void rtbNote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtMotherName.Focus();
            }
        }

        private void txtMotherName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                cmbStar.Focus();
            }
        }

        private void cmbStar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtPadam.Focus();
            }
        }

        private void txtPadam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 222)
            {
                e.SuppressKeyPress = true;
            }
            else if (e.KeyValue == 13)
            {
                txtEmailAddress.Focus();
            }
        }

        private void cmbStar_KeyPress(object sender, KeyPressEventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            cb.DroppedDown = true;
            string strFindStr = "";
            if (e.KeyChar == (char)8)
            {
                if (cb.SelectionStart <= 1)
                {
                    cb.Text = "";
                    return;
                }

                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text.Substring(0, cb.Text.Length - 1);
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart - 1);
            }
            else
            {
                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text + e.KeyChar;
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart) + e.KeyChar;
            }
            int intIdx = -1;
            // Search the string in the ComboBox list.
            intIdx = cb.FindString(strFindStr);
            if (intIdx != -1)
            {
                cb.SelectedText = "";
                CustomerComboPopulateFlag = true;
                cb.SelectedIndex = intIdx;
                CustomerComboPopulateFlag = false;
                cb.SelectionStart = strFindStr.Length;
                cb.SelectionLength = cb.Text.Length;
                e.Handled = true;
            }
            else
                e.Handled = true;
        }

        private void cmbCustomerName_KeyPress(object sender, KeyPressEventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            cb.DroppedDown = true;
            string strFindStr = "";
            if (e.KeyChar == (char)8)
            {
                if (cb.SelectionStart <= 1)
                {
                    cb.Text = "";
                    return;
                }

                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text.Substring(0, cb.Text.Length - 1);
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart - 1);
            }
            else
            {
                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text + e.KeyChar;
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart) + e.KeyChar;
            }
            int intIdx = -1;
            // Search the string in the ComboBox list.
            intIdx = cb.FindString(strFindStr);
            if (intIdx != -1)
            {
                cb.SelectedText = "";
                CustomerComboPopulateFlag = true;
                cb.SelectedIndex = intIdx;
                CustomerComboPopulateFlag = false;
                cb.SelectionStart = strFindStr.Length;
                cb.SelectionLength = cb.Text.Length;
                e.Handled = true;
            }
            else
                e.Handled = true;
        }

        private void cmdAddDetails_Click(object sender, EventArgs e)
        {
            frmAddDetails frm = new frmAddDetails();
            long EnquiryIdGenerated = FetchMaxEnquiryIdGenerated();
            string EnquiryIdInsert = "ENQ" + EnquiryIdGenerated.ToString();
            frm.CustomerId = cmbCustomerId.SelectedValue.ToString().Trim();
            frm.EnquiryId = EnquiryIdInsert.ToString();
            frm.EnquiryIdGenerated = EnquiryIdGenerated;
            frm.IsNewDetail = true;
            frm.ShowDialog();
            PopulateEnquiryDetails();
            BindDataGridView();
        }

        private void txtPalmSuriyan_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmSuriyan.Text + ch, out x))
            {
                e.Handled = true;
            }


        }

        private void txtHourOfBirth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)) e.Handled = true;         //Just Digits
            if (e.KeyChar == (char)8) e.Handled = false;            //Allow Backspace
            if (e.KeyChar == (char)13) e.Handled = false;  //Allow Enter     
        }

        private void txtMinOfBirth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)) e.Handled = true;         //Just Digits
            if (e.KeyChar == (char)8) e.Handled = false;            //Allow Backspace
            if (e.KeyChar == (char)13) e.Handled = false;  //Allow Enter     
        }

        private void dgvEnquiryDetails_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            frmAddDetails frm = new frmAddDetails();
            frm.CustomerId = cmbCustomerId.SelectedValue.ToString().Trim();
            frm.EnquiryId = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[1].Value.ToString();
            frm.DateOfConsultaion = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[2].Value.ToString();
            frm.HourOfConsultation = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[3].Value.ToString();
            frm.MinOfConsultation = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[4].Value.ToString();
            frm.AMOrPM = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[5].Value.ToString();
            frm.EnquiryClassification = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[7].Value.ToString();
            frm.RemediesPrescribed = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[8].Value.ToString();
            frm.OtherComments = dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[9].Value.ToString();
            frm.EnquiryIdGenerated = Convert.ToInt64(dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[10].Value.ToString());
            frm.IsNewDetail = false;
            frm.ShowDialog();
            PopulateEnquiryDetails();
        }

        private void cmbCustomerId_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            if (CustomerComboPopulateFlag == false && SaveReleaseFlag == false && cmbCustomerId.SelectedValue != null)
            {
                string sql = "Select CustomerName from CustomerMaster where CustomerId = '" + cmbCustomerId.Text.ToString() + "'";
                conn = objConn.OpenConnection();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("CustomerId", CustomerId);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                        DataColumn[] dc;
                        dc = new DataColumn[1];
                        dc[0] = dt.Rows[0].Table.Columns["CustomerName"];
                        dt.PrimaryKey = dc;
                        conn.Close();
                    }
                }
                CustomerName = dt.Rows[0][0].ToString();
                cmbCustomerName.SelectedValue = cmbCustomerId.SelectedValue.ToString();
            }

        }

        private void BindDataGridView()
        {
            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[4] {new DataColumn("col1", typeof(string)),
            new DataColumn("col2", typeof(string)),
            new DataColumn("col3",typeof(string)),
            new DataColumn("col4",typeof(string))});
            //dt.Rows.Add("Shakthi Jothidam : ", "Location A and Location B", "Example : ", "Educational demonstration.");
            dt.Rows.Add("Name With Initial : ", txtCustomerName.Text.Trim(), "Customer Id : ", txtCustomerId.Text.Trim());
            dt.Rows.Add("Application No : ", txtApplicationNo.Text.Trim(), "Date Of Registration : ", dtpDateOfRegistration.Text.Trim());
            if (optMale.Checked == true && optMarried.Checked == true)
            {
                dt.Rows.Add("Male or Female : ", "Male", "Married or Unmarried : ", "Married");
            }
            if (optMale.Checked == false && optMarried.Checked == true)
            {
                dt.Rows.Add("Male or Female : ", "Female", "Married or Unmarried : ", "Married");
            }
            if (optMale.Checked == true && optMarried.Checked == false)
            {
                dt.Rows.Add("Male or Female : ", "Male", "Married or Unmarried : ", "UnMarried");
            }
            if (optMale.Checked == false && optMarried.Checked == false)
            {
                dt.Rows.Add("Male or Female : ", "Female", "Married or Unmarried : ", "UnMarried");
            }
            dt.Rows.Add("Date Of Marriage : ", dtpDateOfMarriage.Text.Trim(), "Date of Birth: ", dtpDateOfBirth.Text.Trim());
            dt.Rows.Add("Address : ", rtbAddress.Text.Trim(), "Email Addr : ", txtEmailAddress.Text.Trim());
            dt.Rows.Add("Husband Name : ", txtHusbandName.Text.Trim(), "Mobile No : ", txtMobileNo.Text.Trim());
            dt.Rows.Add("Rasi : ", txtRasi.Text.Trim(), "Time of Birth: ", txtHourOfBirth.Text.Trim() + ":" + txtMinOfBirth.Text.Trim() + " " + cmbAMPM.Text.Trim());
            dt.Rows.Add("Lagnam : ", txtLagnam.Text.Trim(), "Place of Birth : ", txtPlaceOfBirth.Text.Trim());
            dt.Rows.Add("Current Dasa : ", txtCurrentDasa.Text.Trim(), "Father Name : ", txtFatherName.Text.Trim());
            dt.Rows.Add("Note : ", rtbNote.Text.Trim(), "Mother Name : ", txtMotherName.Text.Trim());
            dt.Rows.Add("Star : ", cmbStar.Text.Trim(), "Padam : ", txtPadam.Text.Trim());
            dt.Rows.Add("Dasa Balance : ", cmbDasaBalancePlanet.Text.Trim(),"Dasa Balance Year : ", txtDasaBalanceYear.Text.Trim());
            dt.Rows.Add("Dasa Balance Month : ", txtDasaBalanceMonth.Text.Trim(), "Dasa Balance Days : ", txtDasaBalanceDays.Text.Trim());
            int NoOfRows = 0;
            for (int i = 0; i < dgvEnquiryDetails.Rows.Count - 1; i++)
            {
                if (NoOfRows == 3)
                {
                    break;
                }
                dt.Rows.Add("Enquiry Date : ", String.Format("{0:ddd, MMM d, yyyy}", Convert.ToDateTime(dgvEnquiryDetails.Rows[i].Cells[2].Value.ToString())), "Purpose of Enquiry : ", dgvEnquiryDetails.Rows[i].Cells[7].Value.ToString());
                NoOfRows++;
            }
            this.dgvCustomerDetails.DataSource = dt;
            //System.Drawing.Font fnt = new System.Drawing.Font(FontFamily.GenericSansSerif, 15.0f,FontStyle.Bold);
            //dgvCustomerDetails.Rows[0].DefaultCellStyle.Font = fnt;
            //dgvCustomerDetails.Rows[0].DefaultCellStyle.ForeColor = Color.Blue;
            //dgvCustomerDetails.Refresh();
            dgvCustomerDetails.Columns[0].Width = 150;
            dgvCustomerDetails.Columns[1].Width = 150;
            dgvCustomerDetails.Columns[2].Width = 210;
            dgvCustomerDetails.Columns[3].Width = 210;
            dgvCustomerDetails.CellBorderStyle = DataGridViewCellBorderStyle.None;

            ////Creating iTextSharp Table from the DataTable data
            //PdfPTable pdfTable = new PdfPTable(dgvCustomerDetails.ColumnCount);
            //pdfTable.DefaultCell.Padding = 3;
            //pdfTable.WidthPercentage = 100;
            //pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;
            //pdfTable.DefaultCell.BorderWidth = 0;


            //Adding Header row
            //foreach (DataGridViewColumn column in dgvCustomerDetails.Columns)
            //{
            //    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
            //    cell.BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240);
            //    cell.BorderWidth = 0;
            //    pdfTable.AddCell(cell);
            //}

            //Adding DataRow
            //foreach (DataGridViewRow row in dgvCustomerDetails.Rows)
            //{
            //    foreach (DataGridViewCell cell in row.Cells)
            //    {
            //        if (cell.Value != null)
            //        {
            //            pdfTable.AddCell(cell.Value.ToString());
            //        }
            //    }
            //}

            ////Exporting to PDF
            //if (!Directory.Exists(folderPath))
            //{
            //    Directory.CreateDirectory(folderPath);
            //}
            //using (FileStream stream = new FileStream(folderPath + "DataGridViewExport.pdf", FileMode.Create))
            //{
            //    Document pdfDoc = new Document(PageSize.A2, 10f, 10f, 10f, 0f);
            //    PdfWriter.GetInstance(pdfDoc, stream);
            //    pdfDoc.Open();
            //    pdfDoc.Add(pdfTable);
            //    pdfDoc.Close();
            //    stream.Close();
            //}

        }

        private void cmdExport_Click(object sender, EventArgs e)
        {
            string outputPath = CompanionPaths.GetOutputFile(
                "ShakthiAstrology",
                CompanionPaths.SanitizeFileName(txtCustomerName.Text.Trim()) + ".pdf");

            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }
            //// Create and open a document
            //Document doc = new Document();
            //doc.Open();
            //string text1 = "Name With Initial : " + txtCustomerName.Text.Trim() + "            Customer Id : " + txtCustomerId.Text.Trim();
            //string text2 = "Application No    : " + txtApplicationNo.Text.Trim() + "                          Date Of Registration : " + dtpDateOfRegistration.Text.Trim();
            //doc.Add(new Paragraph(text1, FontFactory.GetFont("Arial", 12, 1)));
            //doc.Add(new Paragraph(text2, FontFactory.GetFont("Arial", 12, 1)));
            //doc.Close();

            Document doc = new Document(iTextSharp.text.PageSize.LETTER, 10, 10, 42, 35);
            PdfWriter.GetInstance(doc, new FileStream(outputPath, FileMode.CreateNew));
            doc.Open();//Open Document to write


            //Paragraph paragraph = new Paragraph("data Exported From DataGridview!");

            //Create table by setting table value

            PdfPTable t1 = new PdfPTable(4);
            t1.DefaultCell.Border = 0;
            t1.HorizontalAlignment = 0;
            t1.TotalWidth = 600f;
            t1.LockedWidth = true;
            t1.SetWidths(new float[] { 110f, 150f, 110f, 150f });

            DataTable dt = (DataTable)dgvCustomerDetails.DataSource;

            //Create Table Header

            //Cell cid = new Cell("ID");
            //Cell cname = new Cell("Name");

            //t1.AddCell(cid);
            //t1.AddCell(cname);

            //Adding DataRow
            foreach (DataGridViewRow row in dgvCustomerDetails.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null)
                    {
                        if (cell.Value.ToString().Contains("Address") == false)
                        {
                            t1.DefaultCell.MinimumHeight = 20f;
                            t1.DefaultCell.FixedHeight = 30f;
                        }
                        else
                        {
                            t1.DefaultCell.MinimumHeight = 40f;
                            t1.DefaultCell.FixedHeight = 70f;
                        }
                        if (cell.Value.ToString().Contains("Note") == true)
                        {
                            t1.DefaultCell.MinimumHeight = 40f;
                            t1.DefaultCell.FixedHeight = 70f;
                        }
                        t1.AddCell(cell.Value.ToString());
                    }
                }
            }

            //var docTitle = new Paragraph("Shakthi Jothidam: Location A and Location B: Educational demonstration.");
            //var titleFont = FontFactory.GetFont("Courier", 18, BaseColor.BLUE);
            //docTitle.Font = titleFont;
            //doc.Add(docTitle);

            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 255));
            Paragraph paragraph = new Paragraph("Shakthi Jothidam: Location A and Location B: Educational demonstration.",myFont);
            
            //Paragraph myParagraph = new Paragraph("MyField", myFont);

            //string imageURL = Server.MapPath(".") + "/image2.jpg";

            string titleImagePath = Path.Combine(Application.StartupPath, "Resources", "ShakthiTitle.jpg");
            iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(titleImagePath);

            //Resize image depend upon your need

            jpg.ScaleToFit(140f, 120f);

            //Give space before image

            jpg.SpacingBefore = 10f;

            //Give some space after the image

            jpg.SpacingAfter = 1f;

            jpg.Alignment = Element.ALIGN_LEFT;

            Paragraph p1 = new Paragraph("                                                    ");

            doc.Add(jpg);

            doc.Add(paragraph);

            doc.Add(p1);

            doc.Add(t1);
            
            doc.Close(); //Close document

            CompanionPaths.OpenFile(outputPath);
            //MessageBox.Show("PDF Created!");
        }

        private void optMarried_CheckedChanged(object sender, EventArgs e)
        {
            dtpDateOfMarriage.Enabled = true;
            dtpDateOfMarriage.Format = DateTimePickerFormat.Long;
        }

        private void optUnmarried_CheckedChanged(object sender, EventArgs e)
        {
            dtpDateOfMarriage.Enabled = false;
            dtpDateOfMarriage.Format = DateTimePickerFormat.Custom;
            dtpDateOfMarriage.CustomFormat = " ";
        }

        private void txtPalmChandiran_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmChandiran.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void txtPalmGuru_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmGuru.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void txtPalmRahu_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmRahu.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void txtPalmBudhan_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmBudhan.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void txtPalmSukiran_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmSukiran.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void txtPalmKetu_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmKetu.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void txtPalmSani_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmSani.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void txtPalmChevvai_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            decimal x;
            if (ch == (char)Keys.Back)
            {
                e.Handled = false;
            }
            else if (!char.IsDigit(ch) && ch != '.' || !Decimal.TryParse(txtPalmChevvai.Text + ch, out x))
            {
                e.Handled = true;
            }

        }

        private void cmdSearchCustomer_Click(object sender, EventArgs e)
        {
            frmCustomerSearch frm = new frmCustomerSearch();
            frm.ShowDialog();
            if (PassedCustomerId != "" && PassedCustomerId != null)
            {
                cmbCustomerId.SelectedValue = PassedCustomerId;
            }
        }

        private void cmbDasaBalancePlanet_KeyPress(object sender, KeyPressEventArgs e)
        {
            ComboBox cb = (ComboBox)sender;
            cb.DroppedDown = true;
            string strFindStr = "";
            if (e.KeyChar == (char)8)
            {
                if (cb.SelectionStart <= 1)
                {
                    cb.Text = "";
                    return;
                }

                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text.Substring(0, cb.Text.Length - 1);
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart - 1);
            }
            else
            {
                if (cb.SelectionLength == 0)
                    strFindStr = cb.Text + e.KeyChar;
                else
                    strFindStr = cb.Text.Substring(0, cb.SelectionStart) + e.KeyChar;
            }
            int intIdx = -1;
            // Search the string in the ComboBox list.
            intIdx = cb.FindString(strFindStr);
            if (intIdx != -1)
            {
                cb.SelectedText = "";
                CustomerComboPopulateFlag = true;
                cb.SelectedIndex = intIdx;
                CustomerComboPopulateFlag = false;
                cb.SelectionStart = strFindStr.Length;
                cb.SelectionLength = cb.Text.Length;
                e.Handled = true;
            }
            else
                e.Handled = true;
        }

        private void txtDasaBalanceYear_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }

        }

        private void txtDasaBalanceMonth_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtDasaBalanceMonth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtDasaBalanceDays_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void cmdDeleteDetails_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction;
            string DeleteSQL = "Delete from CustomerEnquiryMaster where CustomerId = '" + dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[0].Value.ToString()  + "' and EnquiryId = '" + dgvEnquiryDetails.Rows[dgvEnquiryDetails.CurrentRow.Index].Cells[1].Value.ToString() + "'";

            conn = objConn.OpenConnection();
            transaction = conn.BeginTransaction();
            using (conn)
            {
                using (SqlCommand cmd = new SqlCommand(DeleteSQL, conn, transaction))
                {
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    conn.Close();
                }
            }

            PopulateEnquiryDetails();

            using (new BoldMessageBox(this))
            {
                MessageBox.Show(this, "The Customer Enquiry Details are Deleted Successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCustomerName.Focus();
            }
        }

        private void cmdFixAppointment_Click(object sender, EventArgs e)
        {
            if (txtMobileNo.Text.Trim() == "" || IsPhoneNumber(txtMobileNo.Text) == false)
            {
                using (new BoldMessageBox(this))
                {
                    MessageBox.Show(this, "Kindly enter a valid mobile number for fixing appointment.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMobileNo.Focus();
                    return;
                }
            }

            frmSendSMS frm = new frmSendSMS();
            frm.CustomerId = cmbCustomerId.SelectedValue.ToString();
            frm.MobileNo = txtMobileNo.Text.Trim();
            frm.Message = txtCustomerName.Text.Trim() + " Your appointment is fixed on : ";
            frm.ShowDialog();

        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }
    }
    
}
