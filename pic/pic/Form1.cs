namespace pic
{
    public partial class Form1 : Form
    {
        int i = 1;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnzoomin_Click(object sender, EventArgs e)
        {
            picsample.Width += 20;
            picsample.Height += 20;
            picsample.Left = (this.Width - picsample.Width) / 2;
            picsample.Top = (this.Height - picsample.Height) / 2;
        }

        private void btnzoomout_Click(object sender, EventArgs e)
        {
            picsample.Width -= 20;
            picsample.Height -= 20;
            picsample.Left = (this.Width - picsample.Width) / 2;
            picsample.Top = (this.Height - picsample.Height) / 2;
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            
            string path = i.ToString() + ".jpg";
            picsample.ImageLocation = path;
            i++;
            if (i == 6)
            {
                i = 1;
            }

        }
    }
}
