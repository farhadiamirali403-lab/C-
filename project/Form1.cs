using System.Windows.Forms;

namespace emtahanpoodman3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (cmbPhotos.SelectedIndex >= 0)
            {

                int photoNumber = cmbPhotos.SelectedIndex + 1;

                pictureBox1.ImageLocation = photoNumber + ".jpg";


                switch (photoNumber)
                {
                    case 1:
                        textBox1.Text = "دریاچه قو از جاذبه‌های محبوب رامسر است که با فضای سرسبز، قوهای سفید و محیطی آرام، مکانی مناسب برای پیاده‌روی و عکاسی به شمار می‌رود.";
                        break;

                    case 2:
                        textBox1.Text = "گرسماسر منطقه‌ای ییلاقی در رامسر است که در پاییز با طبیعت رنگارنگ و هوای خنک، منظره‌ای تماشایی و دل‌انگیز دارد.";
                        break;

                    case 3:
                        textBox1.Text = "جنگل دالخانی از بکرترین دیدنی‌های رامسر است که در زمستان با مه غلیظ، درختان پوشیده از برف و سکوت دل‌نشین، منظره‌ای متفاوت و تماشایی خلق می‌کند.";
                        break;

                    case 4:
                        textBox1.Text = "دهستان جنت رودبار از بهترین مناطق دیدنی رامسر در تابستان است که با طبیعت سرسبز، هوای خنک و چشم‌انداز کوهستانی، مقصدی دل‌پذیر برای گردش و استراحت به شمار می‌رود.";
                        break;

                    case 5:
                        textBox1.Text = "غار گرگر لوکا یکی از جاذبه‌های طبیعی و دیدنی رامسر است که با فضای اسرارآمیز و ساختار سنگی خاص خود، تجربه‌ای متفاوت برای علاقه‌مندان به طبیعت‌گردی رقم می‌زند. ";
                        break;

                    case 6:
                        textBox1.Text = "سد میجران یکی از بکرترین چشم‌اندازهای رامسر است که با آب زلال، جنگل‌های سرسبز اطراف و سکوت دل‌نشین طبیعت، فضایی آرام و تماشایی برای گردشگران فراهم می‌کند.";
                        break;

                    case 7:
                        textBox1.Text = "قلعه مارکوه دژی تاریخی بر فراز ارتفاعات رامسر است که با چشم‌اندازی وسیع به دریا و جنگل، یکی از دیدنی‌ترین آثار تاریخی این منطقه به شمار می‌رود.";
                        break;

                    case 8:
                        textBox1.Text = "پارک آبی رامسر جایی هیجان‌انگیز برای تفریح و سرگرمی است که با سرسره‌ها و امکانات متنوع، تجربه‌ای شاد و پرانرژی برای خانواده‌ها و گردشگران فراهم می‌کند.";
                        break;

                    case 9:
                        textBox1.Text = "پلاژهای رامسر با ساحل‌های زیبا و آرام، مکانی ایده‌آل برای استراحت، آبتنی و لذت بردن از نسیم دریا به شمار می‌روند.";
                        break;


                    case 10:
                        textBox1.Text = "مرکز خرید آرامش، پاساژی مدرن و مجلل در رامسر است که تجربه‌ای راحت و لذت‌بخش از خرید با تنوع برندها و امکانات رفاهی فراهم می‌کند.";
                        break;
                }
            }
            else
            {
                MessageBox.Show("لطفاً یک گزینه انتخاب کنید!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.ForeColor = colorDialog1.Color;
            }
        }

        private void selfontbtn_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Font = fontDialog1.Font;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbPhotos.Items.Clear(); 
            for (int i = 1; i <= 10; i++)
            {
                cmbPhotos.Items.Add("عکس شماره " + i);
            }
            cmbPhotos.SelectedIndex = 0;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            tarahbtn.BackColor = Color.Red;
            MessageBox.Show("😀 طراح : متخصص امیر علی فرهادی");
        }
    }
}
