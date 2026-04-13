using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _20220305048_BlueDock_V2
{
    public partial class İskeleForm : Form
    {
        public İskeleForm()
        {
            InitializeComponent();
        }

        private void Iskele1_Basildi(object sender, EventArgs e)
        {
            if (button1.BackColor == Color.Lime || button1.BackColor == Color.Green)
            {
                button1.BackColor = Color.Red;
                MessageBox.Show("İskele 1 rezerve edildi ve doldu!");
            }
            else
            {
                button1.BackColor = Color.Lime;
                MessageBox.Show("İskele 1 boşaltıldı, tekrar müsait.");
            }
        }

        private void Iskele2_Basildi(object sender, EventArgs e)
        {
            if (button2.BackColor == Color.Lime || button2.BackColor == Color.Green)
            {
                button2.BackColor = Color.Red;
                MessageBox.Show("İskele 2 rezerve edildi ve doldu!");
            }
            else
            {
                button2.BackColor = Color.Lime;
                MessageBox.Show("İskele 2 boşaltıldı, tekrar müsait.");
            }
        }

        private void Iskele3_Basildi(object sender, EventArgs e)
        {
            if (button3.BackColor == Color.Lime || button3.BackColor == Color.Green)
            {
                button3.BackColor = Color.Red;
                MessageBox.Show("İskele 3 rezerve edildi ve doldu!");
            }
            else
            {
                button3.BackColor = Color.Lime;
                MessageBox.Show("İskele 3 boşaltıldı, tekrar müsait.");
            }
        }

        private void Iskele4_Basildi(object sender, EventArgs e)
        {
            if (button4.BackColor == Color.Lime || button4.BackColor == Color.Green)
            {
                button4.BackColor = Color.Red;
                MessageBox.Show("İskele 4 rezerve edildi ve doldu!");
            }
            else
            {
                button4.BackColor = Color.Lime;
                MessageBox.Show("İskele 4 boşaltıldı, tekrar müsait.");
            }
        }

        private void Iskele5_Basildi(object sender, EventArgs e)
        {
            if (button5.BackColor == Color.Lime || button5.BackColor == Color.Green)
            {
                button5.BackColor = Color.Red;
                MessageBox.Show("İskele 5 rezerve edildi ve doldu!");
            }
            else
            {
                button5.BackColor = Color.Lime;
                MessageBox.Show("İskele 5 boşaltıldı, tekrar müsait.");
            }
        }
    }
}