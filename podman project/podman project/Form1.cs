namespace podman_project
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
                textBox1.ForeColor = colorDialog.Color;

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void fontselect_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = textBox1.Font;
            if (fontDialog.ShowDialog() == DialogResult.OK)
                textBox1.Font = fontDialog.Font;
        }

        private void picselect_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "IMAGE FILES | *.JPG;*.JPEG;*.PNG;*.BMP;*.GIF";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
