using _20220305048_BlueDock_V2.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using _20220305048_BlueDock_V2.DAL;
namespace _20220305048_BlueDock_V2
{
    public partial class YatForm : Form
    {
        public YatForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {



            try
            {
                using (var db = new MarinaContext())
                
                {
                    var yeniYat = new Yacht
                    {
                        Name = textBox1.Text,
                        Captain = textBox2.Text,
                        Length = double.Parse(textBox3.Text)
                    };

                    db.Yachts.Add(yeniYat);
                    db.SaveChanges();

                    MessageBox.Show(textBox1.Text + " başarıyla veritabanına eklendi!", "Kayıt Başarılı");


                    textBox1.Clear(); textBox2.Clear(); textBox3.Clear();
                }
                using (var db = new MarinaContext())
                {
                    dataGridView1.DataSource = db.Yachts.ToList();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
               
            }
        }

        private void YatForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
