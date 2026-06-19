namespace mashin_hesab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, res;
            num1 = double.Parse(txt1.Text);
            num2 = double.Parse(txt2.Text);
            res = num1 * num2;
            txt3.Text = res.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, res;
            num1 = double.Parse(txt1.Text);
            num2 = double.Parse(txt2.Text);
            res = num1 + num2;
            txt3.Text = res.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, res;
            
            num1 = double.Parse(txt1.Text);
            num2 = double.Parse(txt2.Text);
            res = num1 - num2;
            txt3.Text = res.ToString();

     
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            double num1, num2, num3, res;
            
            num1 = double.Parse(txt1.Text);
            num2 = double.Parse(txt2.Text);
            
            if (num2 == 0)
            {
                txt3.Text = "خطا";
                
            }
            else
            {
                res = num1 / num2;
                txt3.Text = res.ToString();
            }
            

            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {


            txt1.Text = "";
            txt2.Text = "";
            txt3.Text = "";
        }
    }
}

