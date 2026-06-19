namespace timer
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnstart = new Button();
            btnstop = new Button();
            piccar = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            btnre = new Button();
            ((System.ComponentModel.ISupportInitialize)piccar).BeginInit();
            SuspendLayout();
            // 
            // btnstart
            // 
            btnstart.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic);
            btnstart.Location = new Point(661, 12);
            btnstart.Name = "btnstart";
            btnstart.Size = new Size(110, 49);
            btnstart.TabIndex = 0;
            btnstart.Text = "حرکت";
            btnstart.UseVisualStyleBackColor = true;
            btnstart.Click += btnstart_Click;
            // 
            // btnstop
            // 
            btnstop.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic);
            btnstop.Location = new Point(37, 12);
            btnstop.Name = "btnstop";
            btnstop.Size = new Size(110, 49);
            btnstop.TabIndex = 1;
            btnstop.Text = "توقف";
            btnstop.UseVisualStyleBackColor = true;
            btnstop.Click += btnstop_Click;
            // 
            // piccar
            // 
            piccar.Image = (Image)resources.GetObject("piccar.Image");
            piccar.Location = new Point(22, 82);
            piccar.Name = "piccar";
            piccar.Size = new Size(153, 113);
            piccar.SizeMode = PictureBoxSizeMode.StretchImage;
            piccar.TabIndex = 2;
            piccar.TabStop = false;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // timer2
            // 
            timer2.Tick += timer2_Tick;
            // 
            // btnre
            // 
            btnre.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnre.Location = new Point(359, 12);
            btnre.Name = "btnre";
            btnre.Size = new Size(110, 49);
            btnre.TabIndex = 3;
            btnre.Text = "برگشت";
            btnre.UseVisualStyleBackColor = true;
            btnre.Click += btnre_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 197);
            Controls.Add(btnre);
            Controls.Add(piccar);
            Controls.Add(btnstop);
            Controls.Add(btnstart);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)piccar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnstart;
        private Button btnstop;
        private PictureBox piccar;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private Button btnre;
    }
}
