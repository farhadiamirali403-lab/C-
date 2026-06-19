using System;
using System.Drawing;
using System.Windows.Forms;

namespace login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

           
            label2.Click += label2_Click_1;

           
            textBox2.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (username == "admin" && password == "1234")
            {
                label4.Text = "ورود موفق";
                label4.ForeColor = Color.Green;
            }
            else
            {
                label4.Text = "ورود ناموفق - اطلاعات اشتباه";
                label4.ForeColor = Color.Red;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
          
            label4.Text = "";
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
         
            label4.Text = "";
        }

       
        private void label2_Click_1(object sender, EventArgs e)
        {
           
        }

        
        private void label4_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}