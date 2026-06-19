namespace timers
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
            timer1 = new System.Windows.Forms.Timer(components);
            start = new Button();
            end = new Button();
            exit = new Button();
            lblminute = new Label();
            label2 = new Label();
            lblsecond = new Label();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // start
            // 
            start.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold);
            start.Location = new Point(551, 125);
            start.Name = "start";
            start.Size = new Size(237, 73);
            start.TabIndex = 0;
            start.Text = "شروع";
            start.UseVisualStyleBackColor = true;
            start.Click += start_Click;
            // 
            // end
            // 
            end.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold);
            end.Location = new Point(295, 125);
            end.Name = "end";
            end.Size = new Size(237, 73);
            end.TabIndex = 1;
            end.Text = "توقف";
            end.UseVisualStyleBackColor = true;
            end.Click += end_Click;
            // 
            // exit
            // 
            exit.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold);
            exit.Location = new Point(35, 125);
            exit.Name = "exit";
            exit.Size = new Size(237, 73);
            exit.TabIndex = 2;
            exit.Text = "خروج";
            exit.UseVisualStyleBackColor = true;
            exit.Click += exit_Click;
            // 
            // lblminute
            // 
            lblminute.AutoSize = true;
            lblminute.Font = new Font("Unispace", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblminute.Location = new Point(250, 9);
            lblminute.Name = "lblminute";
            lblminute.Size = new Size(138, 96);
            lblminute.TabIndex = 3;
            lblminute.Text = "00";
            lblminute.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 25.8000011F, FontStyle.Bold);
            label2.Location = new Point(376, 24);
            label2.Name = "label2";
            label2.Size = new Size(39, 60);
            label2.TabIndex = 4;
            label2.Text = ":";
            label2.Click += label2_Click;
            // 
            // lblsecond
            // 
            lblsecond.AutoSize = true;
            lblsecond.Font = new Font("Unispace", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsecond.Location = new Point(408, 9);
            lblsecond.Name = "lblsecond";
            lblsecond.Size = new Size(138, 96);
            lblsecond.TabIndex = 5;
            lblsecond.Text = "00";
            lblsecond.Click += lblsecond_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 210);
            Controls.Add(lblsecond);
            Controls.Add(label2);
            Controls.Add(lblminute);
            Controls.Add(exit);
            Controls.Add(end);
            Controls.Add(start);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Button start;
        private Button end;
        private Button exit;
        private Label lblminute;
        private Label label2;
        private Label lblsecond;
    }
}
