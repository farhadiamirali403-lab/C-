namespace pic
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
            picsample = new PictureBox();
            btnprev = new Button();
            btnnext = new Button();
            btnzoomout = new Button();
            btnzoomin = new Button();
            ((System.ComponentModel.ISupportInitialize)picsample).BeginInit();
            SuspendLayout();
            // 
            // picsample
            // 
            picsample.BackgroundImageLayout = ImageLayout.None;
            picsample.ErrorImage = null;
            picsample.Image = (Image)resources.GetObject("picsample.Image");
            picsample.Location = new Point(147, 77);
            picsample.Name = "picsample";
            picsample.Size = new Size(520, 336);
            picsample.SizeMode = PictureBoxSizeMode.StretchImage;
            picsample.TabIndex = 0;
            picsample.TabStop = false;
            picsample.UseWaitCursor = true;
            // 
            // btnprev
            // 
            btnprev.Font = new Font("Segoe UI Black", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnprev.Location = new Point(12, 12);
            btnprev.Name = "btnprev";
            btnprev.Size = new Size(131, 59);
            btnprev.TabIndex = 1;
            btnprev.Text = "<==";
            btnprev.UseVisualStyleBackColor = true;
            // 
            // btnnext
            // 
            btnnext.Font = new Font("Segoe UI Black", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnnext.Location = new Point(657, 12);
            btnnext.Name = "btnnext";
            btnnext.Size = new Size(131, 59);
            btnnext.TabIndex = 2;
            btnnext.Text = "==>";
            btnnext.UseVisualStyleBackColor = true;
            btnnext.Click += btnnext_Click;
            // 
            // btnzoomout
            // 
            btnzoomout.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnzoomout.Location = new Point(404, 12);
            btnzoomout.Name = "btnzoomout";
            btnzoomout.Size = new Size(83, 59);
            btnzoomout.TabIndex = 3;
            btnzoomout.Text = "-";
            btnzoomout.UseVisualStyleBackColor = true;
            btnzoomout.Click += btnzoomout_Click;
            // 
            // btnzoomin
            // 
            btnzoomin.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnzoomin.Location = new Point(306, 12);
            btnzoomin.Name = "btnzoomin";
            btnzoomin.Size = new Size(83, 59);
            btnzoomin.TabIndex = 4;
            btnzoomin.Text = "+";
            btnzoomin.UseVisualStyleBackColor = true;
            btnzoomin.Click += btnzoomin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnzoomin);
            Controls.Add(btnzoomout);
            Controls.Add(btnnext);
            Controls.Add(btnprev);
            Controls.Add(picsample);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picsample).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picsample;
        private Button btnprev;
        private Button btnnext;
        private Button btnzoomout;
        private Button btnzoomin;
    }
}
