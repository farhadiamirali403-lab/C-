namespace emtahanpoodman3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            exitbtn = new Button();
            selpicbtn = new Button();
            selfontbtn = new Button();
            selcolorbtn = new Button();
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            colorDialog1 = new ColorDialog();
            fontDialog1 = new FontDialog();
            cmbPhotos = new ComboBox();
            tarahbtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // exitbtn
            // 
            exitbtn.BackColor = Color.DarkSalmon;
            exitbtn.Font = new Font("Garamond", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exitbtn.ForeColor = Color.Black;
            exitbtn.Location = new Point(35, 376);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(121, 46);
            exitbtn.TabIndex = 0;
            exitbtn.Text = "خروج";
            exitbtn.UseVisualStyleBackColor = false;
            exitbtn.Click += button1_Click;
            // 
            // selpicbtn
            // 
            selpicbtn.BackColor = Color.DarkSalmon;
            selpicbtn.Font = new Font("Garamond", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selpicbtn.ForeColor = Color.Black;
            selpicbtn.Location = new Point(185, 376);
            selpicbtn.Name = "selpicbtn";
            selpicbtn.Size = new Size(145, 46);
            selpicbtn.TabIndex = 1;
            selpicbtn.Text = "انتخاب عکس";
            selpicbtn.UseVisualStyleBackColor = false;
            selpicbtn.Click += button2_Click;
            // 
            // selfontbtn
            // 
            selfontbtn.BackColor = Color.DarkSalmon;
            selfontbtn.Font = new Font("Garamond", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selfontbtn.ForeColor = Color.Black;
            selfontbtn.Location = new Point(365, 376);
            selfontbtn.Name = "selfontbtn";
            selfontbtn.Size = new Size(126, 46);
            selfontbtn.TabIndex = 2;
            selfontbtn.Text = "انتخاب قلم";
            selfontbtn.UseVisualStyleBackColor = false;
            selfontbtn.Click += selfontbtn_Click;
            // 
            // selcolorbtn
            // 
            selcolorbtn.BackColor = Color.DarkSalmon;
            selcolorbtn.Font = new Font("Garamond", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selcolorbtn.ForeColor = Color.Black;
            selcolorbtn.Location = new Point(515, 376);
            selcolorbtn.Name = "selcolorbtn";
            selcolorbtn.Size = new Size(140, 46);
            selcolorbtn.TabIndex = 3;
            selcolorbtn.Text = "انتخاب رنگ";
            selcolorbtn.UseVisualStyleBackColor = false;
            selcolorbtn.Click += button4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(465, 327);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ActiveCaption;
            textBox1.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(515, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(329, 283);
            textBox1.TabIndex = 5;
            textBox1.TextAlign = HorizontalAlignment.Right;
            // 
            // cmbPhotos
            // 
            cmbPhotos.BackColor = SystemColors.Info;
            cmbPhotos.FormattingEnabled = true;
            cmbPhotos.Location = new Point(666, 311);
            cmbPhotos.Name = "cmbPhotos";
            cmbPhotos.RightToLeft = RightToLeft.Yes;
            cmbPhotos.Size = new Size(178, 28);
            cmbPhotos.TabIndex = 6;
            cmbPhotos.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // tarahbtn
            // 
            tarahbtn.BackColor = Color.DarkSalmon;
            tarahbtn.Font = new Font("Garamond", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tarahbtn.ForeColor = Color.Black;
            tarahbtn.Location = new Point(691, 376);
            tarahbtn.Name = "tarahbtn";
            tarahbtn.Size = new Size(140, 46);
            tarahbtn.TabIndex = 7;
            tarahbtn.Text = "طراح";
            tarahbtn.UseVisualStyleBackColor = false;
            tarahbtn.Click += button1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(891, 450);
            Controls.Add(tarahbtn);
            Controls.Add(cmbPhotos);
            Controls.Add(textBox1);
            Controls.Add(pictureBox1);
            Controls.Add(selcolorbtn);
            Controls.Add(selfontbtn);
            Controls.Add(selpicbtn);
            Controls.Add(exitbtn);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitbtn;
        private Button selpicbtn;
        private Button selfontbtn;
        private Button selcolorbtn;
        private PictureBox pictureBox1;
        private TextBox textBox1;
        private ColorDialog colorDialog1;
        private FontDialog fontDialog1;
        private ComboBox cmbPhotos;
        private Button tarahbtn;
    }
}
