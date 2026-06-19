namespace hrakat_moues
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
            pictureBox2 = new PictureBox();
            picright = new PictureBox();
            picmiddle = new PictureBox();
            picleft = new PictureBox();
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picright).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picmiddle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picleft).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Gray;
            pictureBox2.Location = new Point(70, 242);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(233, 140);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // picright
            // 
            picright.BackColor = Color.Gray;
            picright.Location = new Point(70, 108);
            picright.Name = "picright";
            picright.Size = new Size(93, 105);
            picright.TabIndex = 2;
            picright.TabStop = false;
            // 
            // picmiddle
            // 
            picmiddle.BackColor = Color.Gray;
            picmiddle.Location = new Point(169, 108);
            picmiddle.Name = "picmiddle";
            picmiddle.Size = new Size(35, 105);
            picmiddle.TabIndex = 3;
            picmiddle.TabStop = false;
            // 
            // picleft
            // 
            picleft.BackColor = Color.Gray;
            picleft.Location = new Point(210, 108);
            picleft.Name = "picleft";
            picleft.Size = new Size(93, 105);
            picleft.TabIndex = 4;
            picleft.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Location = new Point(484, 242);
            panel1.Name = "panel1";
            panel1.Size = new Size(223, 140);
            panel1.TabIndex = 5;
            panel1.Paint += panel1_Paint;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseMove += panel1_MouseMove;
            panel1.MouseUp += panel1_MouseUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(538, 182);
            label1.Name = "label1";
            label1.Size = new Size(169, 31);
            label1.TabIndex = 6;
            label1.Text = "پنل حرکت ماوس";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Location = new Point(174, 317);
            label2.Name = "label2";
            label2.Size = new Size(30, 20);
            label2.TabIndex = 7;
            label2.Text = "👆";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(picleft);
            Controls.Add(picmiddle);
            Controls.Add(picright);
            Controls.Add(pictureBox2);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picright).EndInit();
            ((System.ComponentModel.ISupportInitialize)picmiddle).EndInit();
            ((System.ComponentModel.ISupportInitialize)picleft).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox2;
        private PictureBox picright;
        private PictureBox picmiddle;
        private PictureBox picleft;
        private Panel panel1;
        private Label label1;
        private Label label2;
    }
}
