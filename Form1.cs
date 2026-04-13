using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _20220305048_BlueDock_V2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void button1_Click_1(object sender, EventArgs e)
        {
            YatForm yatSayfasi = new YatForm();
            yatSayfasi.Show();
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            İskeleForm iskeleSayfasi = new İskeleForm();
            iskeleSayfasi.Show();
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            
            RaporForm raporSayfasi = new RaporForm();
            raporSayfasi.Show();
        }
    }
}