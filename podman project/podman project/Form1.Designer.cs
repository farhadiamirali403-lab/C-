namespace podman_project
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            colorselect = new Button();
            fontselect = new Button();
            picselect = new Button();
            exit = new Button();
            textBox1 = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            colorDialog1 = new ColorDialog();
            fontDialog1 = new FontDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(535, 347);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // colorselect
            // 
            colorselect.BackColor = SystemColors.ActiveCaption;
            colorselect.FlatStyle = FlatStyle.System;
            colorselect.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colorselect.Location = new Point(663, 394);
            colorselect.Name = "colorselect";
            colorselect.Size = new Size(151, 65);
            colorselect.TabIndex = 1;
            colorselect.Text = "انتخاب رنگ";
            colorselect.UseVisualStyleBackColor = false;
            colorselect.Click += button1_Click;
            // 
            // fontselect
            // 
            fontselect.BackColor = SystemColors.ActiveCaption;
            fontselect.FlatStyle = FlatStyle.System;
            fontselect.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fontselect.Location = new Point(462, 394);
            fontselect.Name = "fontselect";
            fontselect.Size = new Size(146, 65);
            fontselect.TabIndex = 2;
            fontselect.Text = "انتخاب قلم";
            fontselect.UseVisualStyleBackColor = false;
            fontselect.Click += fontselect_Click;
            // 
            // picselect
            // 
            picselect.BackColor = SystemColors.ActiveCaption;
            picselect.FlatStyle = FlatStyle.System;
            picselect.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            picselect.Location = new Point(242, 394);
            picselect.Name = "picselect";
            picselect.Size = new Size(146, 65);
            picselect.TabIndex = 3;
            picselect.Text = "انتخاب عکس";
            picselect.UseVisualStyleBackColor = false;
            picselect.Click += picselect_Click;
            // 
            // exit
            // 
            exit.BackColor = SystemColors.ActiveCaption;
            exit.FlatStyle = FlatStyle.System;
            exit.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exit.Location = new Point(29, 394);
            exit.Name = "exit";
            exit.Size = new Size(148, 65);
            exit.TabIndex = 4;
            exit.Text = "خروج";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.MediumSeaGreen;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(558, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(261, 275);
            textBox1.TabIndex = 5;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(831, 478);
            Controls.Add(textBox1);
            Controls.Add(exit);
            Controls.Add(picselect);
            Controls.Add(fontselect);
            Controls.Add(colorselect);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "برنامه ایران من ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button colorselect;
        private Button fontselect;
        private Button picselect;
        private Button exit;
        private TextBox textBox1;
        private OpenFileDialog openFileDialog1;
        private ColorDialog colorDialog1;
        private FontDialog fontDialog1;
    }
}
