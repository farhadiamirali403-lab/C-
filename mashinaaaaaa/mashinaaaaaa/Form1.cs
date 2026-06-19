namespace mashinaaaaaa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {



        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Left += 20;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            timer1.Enabled = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            timer1.Enabled = false;
            if ((pictureBox1.Right + 100 > pictureBox2.Left) && (pictureBox1.Right < pictureBox2.Left))
                MessageBox.Show("افرین تو برنده شدی");
            else
                MessageBox.Show("متاسفانه بازنده شدی");
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            timer1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
