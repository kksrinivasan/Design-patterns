using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BACHFLOWERXML
{
    public partial class frmFlowerCollection1 : Form
    {
        public frmFlowerCollection1()
        {
            InitializeComponent();
        }

        private void pbBachFlowers_Paint(object sender, PaintEventArgs e)
        {
            

        }

        private void frmFlowerCollection_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Agrimony");

            pictureBox2.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Aspen");

            pictureBox3.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Beech");

            pictureBox4.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Centaury");

            pictureBox5.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Cerato");

            pictureBox6.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CherryPlum");

            pictureBox7.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chestnutbud");

            pictureBox8.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Chicory");

            pictureBox9.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Clematis");

            pictureBox10.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("CrabApple");

            pictureBox11.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Elm");
            
            pictureBox12.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gentian");

            pictureBox13.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Gorse");

            pictureBox14.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Heather");

            pictureBox15.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Holly");

            pictureBox16.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("HoneySuckle");

            pictureBox17.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Hornbeam");

            pictureBox18.Image = BACHFLOWERXML.BachFlowerImageProvider.CreateThumbnail("Impatients");

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "The original external reference PDF was not supplied with the source code.",
                "Companion note");
        }
    }
}
