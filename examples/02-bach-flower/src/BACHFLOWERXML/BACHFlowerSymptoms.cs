using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using BACHFLOWERXML;
using BACHFLOWERXML.BaseClassFiles;

namespace BACHNewConsultation
{
    public partial class BACHFlowerSymptoms : Form
    {

        public static string FlowerMedicineName;
        public BACHFlowerSymptoms()
        {
            InitializeComponent();
        }

        private void cmbSymptoms_SelectedIndexChanged(object sender, EventArgs e)
        {

            AssignColourfulBachFlowerImages();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbSymptoms.Items.Add("Agrimony - mental torture behind a cheerful face");

            cmbSymptoms.Items.Add("Aspen – fear of unknown things");

            cmbSymptoms.Items.Add("Beech – intolerance");

            cmbSymptoms.Items.Add("Centaury – the inability to say ‘no'");

            cmbSymptoms.Items.Add("Cerato – lack of trust in one’s own decisions");

            cmbSymptoms.Items.Add("Cherry Plum – fear of the mind giving way");

            cmbSymptoms.Items.Add("Chestnut Bud – failure to learn from mistakes");

            cmbSymptoms.Items.Add("Chicory – selfish, possessive love");

            cmbSymptoms.Items.Add("Clematis – dreaming of the future without working in the present");

            cmbSymptoms.Items.Add("Crab Apple – the cleansing remedy, also for not liking something about ourselves");

            cmbSymptoms.Items.Add("Elm – overwhelmed by responsibility");

            cmbSymptoms.Items.Add("Gentian – discouragement after a setback");

            cmbSymptoms.Items.Add("Gorse – hopelessness and despair");

            cmbSymptoms.Items.Add("Heather – talkative self - concern and being self - centred");

            cmbSymptoms.Items.Add("Holly – hatred, envy and jealousy");

            cmbSymptoms.Items.Add("Honeysuckle – living in the past");

            cmbSymptoms.Items.Add("Hornbeam – tiredness at the thought of doing something");

            cmbSymptoms.Items.Add("Impatiens – impatience");

            cmbSymptoms.Items.Add("Larch – lack of confidence");

            cmbSymptoms.Items.Add("Mimulus – fear of known things");

            cmbSymptoms.Items.Add("Mustard – deep gloom for no reason");

            cmbSymptoms.Items.Add("Oak – the plodder who keeps going past the point");

            cmbSymptoms.Items.Add("Olive – exhaustion following mental or physical effort");

            cmbSymptoms.Items.Add("Pine – guilt");

            cmbSymptoms.Items.Add("Red Chestnut – over - concern for the welfare of loved ones");

            cmbSymptoms.Items.Add("Rock Rose – terror and fright");

            cmbSymptoms.Items.Add("Rock Water – self - denial, rigidity and self - repression");

            cmbSymptoms.Items.Add("Scleranthus – inability to choose between alternatives");

            cmbSymptoms.Items.Add("Star of Bethlehem – shock");

            cmbSymptoms.Items.Add("Sweet Chestnut – extreme mental anguish");

            cmbSymptoms.Items.Add("Vervain – over - enthusiasm");

            cmbSymptoms.Items.Add("Vine – dominance and inflexibility");

            cmbSymptoms.Items.Add("Walnut – protection from change and unwanted influences");

            cmbSymptoms.Items.Add("Water Violet – quiet self - reliance leading to isolation");

            cmbSymptoms.Items.Add("White Chestnut – unwanted thoughts and mental arguments");

            cmbSymptoms.Items.Add("Wild Oat – uncertainty over one’s direction in life");

            cmbSymptoms.Items.Add("Wild Rose – drifting, resignation, apathy");

            cmbSymptoms.Items.Add("Willow – self - pity and resentment");

            cmbSymptoms.Items.Add("RESCUE REMEDY");

            cmbSymptoms.SelectedIndex = 0;

            cmbFlowerName.Items.Add("Agrimony");

            cmbFlowerName.Items.Add("Aspen");

            cmbFlowerName.Items.Add("Beech");

            cmbFlowerName.Items.Add("Centaury");

            cmbFlowerName.Items.Add("Cerato");

            cmbFlowerName.Items.Add("Cherry Plum");

            cmbFlowerName.Items.Add("Chestnut Bud");

            cmbFlowerName.Items.Add("Chicory");

            cmbFlowerName.Items.Add("Clematis");

            cmbFlowerName.Items.Add("Crab Apple");

            cmbSymptoms.Items.Add("Elm");

            cmbFlowerName.Items.Add("Gentian");

            cmbFlowerName.Items.Add("Gorse");

            cmbFlowerName.Items.Add("Heather");

            cmbFlowerName.Items.Add("Holly");

            cmbFlowerName.Items.Add("Honeysuckle");

            cmbFlowerName.Items.Add("Hornbeam");

            cmbFlowerName.Items.Add("Impatiens");

            cmbFlowerName.Items.Add("Larch");

            cmbFlowerName.Items.Add("Mimulus");

            cmbFlowerName.Items.Add("Mustard");

            cmbFlowerName.Items.Add("Oak");

            cmbFlowerName.Items.Add("Olive");

            cmbFlowerName.Items.Add("Pine");

            cmbFlowerName.Items.Add("Red Chestnut");

            cmbFlowerName.Items.Add("Rock Rose");

            cmbFlowerName.Items.Add("Rock Water");

            cmbFlowerName.Items.Add("Scleranthus");

            cmbFlowerName.Items.Add("Star of Bethlehem");

            cmbFlowerName.Items.Add("Sweet Chestnut");

            cmbFlowerName.Items.Add("Vervain");

            cmbFlowerName.Items.Add("Vine");

            cmbFlowerName.Items.Add("Walnut");

            cmbFlowerName.Items.Add("Water Violet");

            cmbFlowerName.Items.Add("White Chestnut");

            cmbFlowerName.Items.Add("Wild Oat");

            cmbFlowerName.Items.Add("Wild Rose");

            cmbFlowerName.Items.Add("Willow");

            cmbFlowerName.Items.Add("RESCUE REMEDY");

            cmbFlowerName.SelectedIndex = 0;    
           
        }

        private void AssignColourfulBachFlowerImages()
        {

            if (cmbSymptoms.SelectedIndex == 0)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Agrimony");
            }
            if (cmbSymptoms.SelectedIndex == 1)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Aspen");
            }
            if (cmbSymptoms.SelectedIndex == 2)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Beech");
            }
            if (cmbSymptoms.SelectedIndex == 3)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Centaury");
            }
            if (cmbSymptoms.SelectedIndex == 4)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Cerato");
            }
            if (cmbSymptoms.SelectedIndex == 5)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CherryPlum");
            }
            if (cmbSymptoms.SelectedIndex == 6)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chestnutbud");
            }
            if (cmbSymptoms.SelectedIndex == 7)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chicory");
            }
            if (cmbSymptoms.SelectedIndex == 8)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Clematis");
            }
            if (cmbSymptoms.SelectedIndex == 9)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CrabApple");
            }
            if (cmbSymptoms.SelectedIndex == 10)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Elm");
            }
            if (cmbSymptoms.SelectedIndex == 11)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gentian");
            }
            if (cmbSymptoms.SelectedIndex == 12)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gorse");
            }
            if (cmbSymptoms.SelectedIndex == 13)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Heather");
            }
            if (cmbSymptoms.SelectedIndex == 14)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Holly");
            }
            if (cmbSymptoms.SelectedIndex == 15)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HoneySuckle");
            }
            if (cmbSymptoms.SelectedIndex == 16)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HornBeam");
            }
            if (cmbSymptoms.SelectedIndex == 17)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Impatients");
            }
            if (cmbSymptoms.SelectedIndex == 18)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Larch");
            }
            if (cmbSymptoms.SelectedIndex == 19)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Mimulus");
            }

            if (cmbSymptoms.SelectedIndex == 20)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("MUSTARD");
            }
            if (cmbSymptoms.SelectedIndex == 21)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("OAK");
            }
            if (cmbSymptoms.SelectedIndex == 22)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("OLIVE");
            }
            if (cmbSymptoms.SelectedIndex == 23)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Pine");
            }
            if (cmbSymptoms.SelectedIndex == 24)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RedChestnut");
            }
            if (cmbSymptoms.SelectedIndex == 25)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockRose");
            }
            if (cmbSymptoms.SelectedIndex == 26)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockWater");
            }
            if (cmbSymptoms.SelectedIndex == 27)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SCLERANTHUS");
            }
            if (cmbSymptoms.SelectedIndex == 28)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("StarOfBethlehem");
            }
            if (cmbSymptoms.SelectedIndex == 29)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SweetChestnut");
            }
            if (cmbSymptoms.SelectedIndex == 30)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vervain");
            }
            if (cmbSymptoms.SelectedIndex == 31)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vine");
            }
            if (cmbSymptoms.SelectedIndex == 32)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Walnut");
            }
            if (cmbSymptoms.SelectedIndex == 33)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WaterViolet");
            }
            if (cmbSymptoms.SelectedIndex == 34)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WhiteChestnut");
            }
            if (cmbSymptoms.SelectedIndex == 35)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildOat");
            }
            if (cmbSymptoms.SelectedIndex == 36)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildRose");
            }
            if (cmbSymptoms.SelectedIndex == 37)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Willow");
            }
            if (cmbSymptoms.SelectedIndex == 38)
            {
                pbBachFlowers.Image = null;

                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RescueRemedy");
            }

        }

        private void cmbFlower_SelectedIndexChanged(object sender, EventArgs e)
        {
               //cmbSymptoms.SelectedIndex = cmbFlower.SelectedIndex;
        }

        private void cmdSelectFlowerMedicine_Click(object sender, EventArgs e)
        {
            FlowerMedicineName = cmbFlowerName.Text.ToString();

            frmPatientMaster.objPatient.SuggestedMedicines = FlowerMedicineName.Trim();

            frmPatientMaster.FlowerMedicineName = FlowerMedicineName;

            this.Close();
        }

        private void cmbFlowerName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
