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
    public partial class frmFlowerCollection2 : Form
    {
        public frmFlowerCollection2()
        {
            InitializeComponent();
        }

        private void frmFlowerCollection2_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Larch");

            pictureBox2.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Mimulus");

            pictureBox3.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Mustard");

            pictureBox4.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Oak");

            pictureBox5.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Olive");

            pictureBox6.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Pine");

            pictureBox7.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Redchestnut");

            pictureBox8.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RescueRemedy");

            pictureBox9.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockRose");

            pictureBox10.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("RockWater");

            pictureBox11.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Scleranthus");

            pictureBox12.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("StarofBethlehem");

            pictureBox13.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("SweetChestnut");

            pictureBox14.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vervain");

            pictureBox15.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Vine");

            pictureBox16.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Walnut");

            pictureBox17.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WaterViolet");

            pictureBox18.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WhiteChestnut");

            pictureBox19.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildOat");

            pictureBox20.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("WildRose");

            pictureBox21.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Willow");
        }
    }
}
