namespace hrakat_moues
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {



        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            label2.Location = e.Location;
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                picright.BackColor = Color.Black;
            else if (e.Button == MouseButtons.Middle)
                picmiddle.BackColor = Color.Black;
            else if (e.Button == MouseButtons.Right)
                picleft.BackColor = Color.Black;
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
                picright.BackColor = Color.Gray;
                picmiddle.BackColor = Color.Gray;
                picleft.BackColor = Color.Gray;
        }
    }
}