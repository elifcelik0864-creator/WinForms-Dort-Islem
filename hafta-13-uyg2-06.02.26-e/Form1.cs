using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta_13_uyg2_06._02._26_e
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        int sayi1, sayi2, sonuc;


        private void button1_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToInt32(textBox1.Text);//textbox içindeki texti inte çevir.
            sayi2 = Convert.ToInt32(textBox2.Text);

            sonuc = sayi1 + sayi2;//İşlem yapıyor.

            textBox3.Text=sonuc.ToString();//sonucu stringe çevirip yazıyor.
        }

        private void button2_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToInt32(textBox1.Text);//textbox içindeki texti inte çevir.
            sayi2 = Convert.ToInt32(textBox2.Text);

            sonuc = sayi1 - sayi2;//İşlem yapıyor.

            textBox3.Text = sonuc.ToString();//sonucu stringe çevirip yazıyor.
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToInt32(textBox1.Text);//textbox içindeki texti inte çevir.
            sayi2 = Convert.ToInt32(textBox2.Text);

            sonuc = sayi1 * sayi2;//İşlem yapıyor.

            textBox3.Text = sonuc.ToString();//sonucu stringe çevirip yazıyor.
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToInt32(textBox1.Text);//textbox içindeki texti inte çevir.
            sayi2 = Convert.ToInt32(textBox2.Text);

            sonuc = sayi1 / sayi2;//İşlem yapıyor.

            textBox3.Text = sonuc.ToString();//sonucu stringe çevirip yazıyor.
        }
    }
}
