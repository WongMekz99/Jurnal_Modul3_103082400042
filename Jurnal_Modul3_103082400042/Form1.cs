using System;
using System.Drawing;
using System.Windows.Forms;

namespace Jurnal_Modul3_103082400042
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban benar";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban salah";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban salah";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label2.Text = "Jawaban salah";
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}