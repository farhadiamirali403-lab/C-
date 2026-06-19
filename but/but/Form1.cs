using Microsoft.VisualBasic;

namespace but
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            button1.BackColor = Color.Red;
        }

        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            button1.BackColor = Color.Blue;
            MessageBox.Show("به برنامه خوش امدید"," welcom message",MessageBoxButtons.OK,MessageBoxIcon.Information,MessageBoxDefaultButton.Button1);

        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            button1.BackColor = Color.Red;
        }

        private void button1_MouseDown_1(object sender, MouseEventArgs e)
        {
            button1.BackColor = Color.Red;
        }
    }
}
