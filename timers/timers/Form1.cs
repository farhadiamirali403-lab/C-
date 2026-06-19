namespace timers
{
    public partial class Form1 : Form
    {
        int second, minute;
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            second += 1;
            if (second == 60)
            {
                second = 0;
                minute += 1;
            }
            lblsecond.Text = second.ToString();
            lblminute.Text = minute.ToString();
        }

        private void lblsecond_Click(object sender, EventArgs e)
        {

        }

        private void start_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }

        private void end_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
