namespace timer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnstart_Click(object sender, EventArgs e)
        {

            timer1.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = 1000; i >= 5; i -= 5)
            {
                timer1.Interval = i;
            }
            piccar.Left += 10;

            if (piccar.Left + piccar.Width + 40 > this.Width)
            {
                timer1.Enabled = false;

            }

        }

        private void btnstop_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            timer2.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnre_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            timer2.Enabled = true;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

            if (this.Width - piccar.Left > this.Width)
            {
                timer2.Enabled = false;

            }

            for (int i = 100; i >= 5; i -= 5)
            {
                timer2.Interval = i;
            }
            piccar.Left -= 10;

            



            timer1.Enabled = false;
            timer2.Enabled = true;




        }
    }
}
