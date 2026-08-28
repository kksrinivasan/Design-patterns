using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BACHFLOWERXML
{
    public partial class frmAddFlowerMedicine : Form
    {
        public static string FlowerMedicineName;
        public frmAddFlowerMedicine()
        {
            InitializeComponent();
        }

        private void frmAddFlowerMedicine_Load(object sender, EventArgs e)
        {
            cmbSymptomsExplained.Items.Add("Agrimony - mental torture behind a cheerful face");

            cmbSymptomsExplained.Items.Add("Aspen – fear of unknown things");

            cmbSymptomsExplained.Items.Add("Beech – intolerance");

            cmbSymptomsExplained.Items.Add("Centaury – the inability to say ‘no'");

            cmbSymptomsExplained.Items.Add("Cerato – lack of trust in one’s own decisions");

            cmbSymptomsExplained.Items.Add("Cherry Plum – fear of the mind giving way");

            cmbSymptomsExplained.Items.Add("Chestnut Bud – failure to learn from mistakes");

            cmbSymptomsExplained.Items.Add("Chicory – selfish, possessive love");

            cmbSymptomsExplained.Items.Add("Clematis – dreaming of the future without working in the present");

            cmbSymptomsExplained.Items.Add("Crab Apple – the cleansing remedy, also for not liking something about ourselves");

            cmbSymptomsExplained.Items.Add("Elm – overwhelmed by responsibility");

            cmbSymptomsExplained.Items.Add("Gentian – discouragement after a setback");

            cmbSymptomsExplained.Items.Add("Gorse – hopelessness and despair");

            cmbSymptomsExplained.Items.Add("Heather – talkative self - concern and being self - centred");

            cmbSymptomsExplained.Items.Add("Holly – hatred, envy and jealousy");

            cmbSymptomsExplained.Items.Add("Honeysuckle – living in the past");

            cmbSymptomsExplained.Items.Add("Hornbeam – tiredness at the thought of doing something");

            cmbSymptomsExplained.Items.Add("Impatiens – impatience");

            cmbSymptomsExplained.Items.Add("Larch – lack of confidence");

            cmbSymptomsExplained.Items.Add("Mimulus – fear of known things");

            cmbSymptomsExplained.Items.Add("Mustard – deep gloom for no reason");

            cmbSymptomsExplained.Items.Add("Oak – the plodder who keeps going past the point");

            cmbSymptomsExplained.Items.Add("Olive – exhaustion following mental or physical effort");

            cmbSymptomsExplained.Items.Add("Pine – guilt");

            cmbSymptomsExplained.Items.Add("Rescue Remedy – over - concern for the welfare of loved ones");

            cmbSymptomsExplained.Items.Add("Red Chestnut – over - concern for the welfare of loved ones");

            cmbSymptomsExplained.Items.Add("Rock Rose – terror and fright");

            cmbSymptomsExplained.Items.Add("Rock Water – self - denial, rigidity and self - repression");

            cmbSymptomsExplained.Items.Add("Scleranthus – inability to choose between alternatives");

            cmbSymptomsExplained.Items.Add("Star of Bethlehem – shock");

            cmbSymptomsExplained.Items.Add("Sweet Chestnut – extreme mental anguish");

            cmbSymptomsExplained.Items.Add("Vervain – over - enthusiasm");

            cmbSymptomsExplained.Items.Add("Vine – dominance and inflexibility");

            cmbSymptomsExplained.Items.Add("Walnut – protection from change and unwanted influences");

            cmbSymptomsExplained.Items.Add("Water Violet – quiet self - reliance leading to isolation");

            cmbSymptomsExplained.Items.Add("White Chestnut – unwanted thoughts and mental arguments");

            cmbSymptomsExplained.Items.Add("Wild Oat – uncertainty over one’s direction in life");

            cmbSymptomsExplained.Items.Add("Wild Rose – drifting, resignation, apathy");

            cmbSymptomsExplained.Items.Add("Willow – self - pity and resentment");

            cmbSymptomsExplained.Items.Add("RESCUE REMEDY");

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

            cmbFlowerName.Items.Add("Elm");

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

            cmbFlowerName.Items.Add("RescueRemedy");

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

            cmbSymptomsExplained.SelectedIndex = 0;

            cmbFlowerName.SelectedIndex = 0;
           
        }

        private void cmbSymptomsExplained_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void AssignColourfulBachFlowerImages()
        {
            if (cmbFlowerName.SelectedIndex == 0)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Agrimony");
            }
            if (cmbFlowerName.SelectedIndex == 1)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Aspen");
            }
            if (cmbFlowerName.SelectedIndex == 2)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Beech");
            }
            if (cmbFlowerName.SelectedIndex == 3)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Centaury");
            }
            if (cmbFlowerName.SelectedIndex == 4)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Cerato");
            }
            if (cmbFlowerName.SelectedIndex == 5)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CherryPlum");
            }
            if (cmbFlowerName.SelectedIndex == 6)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chestnutbud");
            }
            if (cmbFlowerName.SelectedIndex == 7)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chicory");
            }
            if (cmbFlowerName.SelectedIndex == 8)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Clematis");
            }
            if (cmbFlowerName.SelectedIndex == 9)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CrabApple");
            }
            if (cmbFlowerName.SelectedIndex == 10)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Elm");
            }
            if (cmbFlowerName.SelectedIndex == 11)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gentian");
            }
            if (cmbFlowerName.SelectedIndex == 12)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gorse");
            }
            if (cmbFlowerName.SelectedIndex == 13)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Heather");
            }
            if (cmbFlowerName.SelectedIndex == 14)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Holly");
            }
            if (cmbFlowerName.SelectedIndex == 15)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HoneySuckle");
            }
            if (cmbFlowerName.SelectedIndex == 16)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HornBeam");
            }
            if (cmbFlowerName.SelectedIndex == 17)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Impatients");
            }
            if (cmbFlowerName.SelectedIndex == 18)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Larch");
            }
            if (cmbFlowerName.SelectedIndex == 19)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Mimulus");
            }

            if (cmbFlowerName.SelectedIndex == 20)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("MUSTARD");
            }
            if (cmbFlowerName.SelectedIndex == 21)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("OAK");
            }
            if (cmbFlowerName.SelectedIndex == 22)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("OLIVE");
            }
            if (cmbFlowerName.SelectedIndex == 23)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Pine");
            }
            if (cmbFlowerName.SelectedIndex == 24)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RedChestnut");
            }
            if (cmbFlowerName.SelectedIndex == 25)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockRose");
            }
            if (cmbFlowerName.SelectedIndex == 26)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockWater");
            }
            if (cmbFlowerName.SelectedIndex == 27)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SCLERANTHUS");
            }
            if (cmbFlowerName.SelectedIndex == 28)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("StarOfBethlehem");
            }
            if (cmbFlowerName.SelectedIndex == 29)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SweetChestnut");
            }
            if (cmbFlowerName.SelectedIndex == 30)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vervain");
            }
            if (cmbFlowerName.SelectedIndex == 31)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vine");
            }
            if (cmbFlowerName.SelectedIndex == 32)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Walnut");
            }
            if (cmbFlowerName.SelectedIndex == 33)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WaterViolet");
            }
            if (cmbFlowerName.SelectedIndex == 34)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WhiteChestnut");
            }
            if (cmbFlowerName.SelectedIndex == 35)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildOat");
            }
            if (cmbFlowerName.SelectedIndex == 36)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildRose");
            }
            if (cmbFlowerName.SelectedIndex == 37)
            {
                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Willow");
            }
            if (cmbFlowerName.SelectedIndex >= 38)
            {
                pbBachFlowers.Image = null;

                pbBachFlowers.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RescueRemedy");
            }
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
            AssignColourfulBachFlowerImages();
        }
    }
}

