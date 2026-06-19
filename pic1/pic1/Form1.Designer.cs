namespace pic1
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
            btnprev = new Button();
            btnzoomin = new Button();
            btnzoomout = new Button();
            btnnext = new Button();
            picsample = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picsample).BeginInit();
            SuspendLayout();
            // 
            // btnprev
            // 
            btnprev.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnprev.Location = new Point(12, 12);
            btnprev.Name = "btnprev";
            btnprev.Size = new Size(132, 66);
            btnprev.TabIndex = 0;
            btnprev.Text = "<==";
            btnprev.UseVisualStyleBackColor = true;
            btnprev.Click += button1_Click;
            // 
            // btnzoomin
            // 
            btnzoomin.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnzoomin.Location = new Point(299, 12);
            btnzoomin.Name = "btnzoomin";
            btnzoomin.Size = new Size(88, 66);
            btnzoomin.TabIndex = 1;
            btnzoomin.Text = "+";
            btnzoomin.UseVisualStyleBackColor = true;
            btnzoomin.Click += button2_Click;
            // 
            // btnzoomout
            // 
            btnzoomout.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnzoomout.Location = new Point(393, 12);
            btnzoomout.Name = "btnzoomout";
            btnzoomout.Size = new Size(88, 66);
            btnzoomout.TabIndex = 2;
            btnzoomout.Text = "-";
            btnzoomout.UseVisualStyleBackColor = true;
            btnzoomout.Click += btnzoomout_Click;
            // 
            // btnnext
            // 
            btnnext.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnnext.Location = new Point(656, 12);
            btnnext.Name = "btnnext";
            btnnext.Size = new Size(132, 66);
            btnnext.TabIndex = 3;
            btnnext.Text = "==>";
            btnnext.UseVisualStyleBackColor = true;
            btnnext.Click += btnnext_Click;
            // 
            // picsample
            // 
            picsample.Image = Properties.Resources._2;
            picsample.Location = new Point(180, 114);
            picsample.Name = "picsample";
            picsample.Size = new Size(434, 280);
            picsample.SizeMode = PictureBoxSizeMode.StretchImage;
            picsample.TabIndex = 4;
            picsample.TabStop = false;
            picsample.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(picsample);
            Controls.Add(btnnext);
            Controls.Add(btnzoomout);
            Controls.Add(btnzoomin);
            Controls.Add(btnprev);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picsample).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnprev;
        private Button btnzoomin;
        private Button btnzoomout;
        private Button btnnext;
        private PictureBox picsample;
    }
}
