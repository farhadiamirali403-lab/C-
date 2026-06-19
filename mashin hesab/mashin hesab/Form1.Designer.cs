namespace mashin_hesab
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
            txt1 = new TextBox();
            txt2 = new TextBox();
            txt3 = new TextBox();
            label1 = new Label();
            zarb = new Button();
            manfi = new Button();
            tagsem = new Button();
            jam = new Button();
            clear = new Button();
            exit = new Button();
            SuspendLayout();
            // 
            // txt1
            // 
            txt1.BackColor = SystemColors.ScrollBar;
            txt1.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(txt1, "txt1");
            txt1.Name = "txt1";
            txt1.TextChanged += textBox1_TextChanged;
            // 
            // txt2
            // 
            txt2.BackColor = SystemColors.ActiveBorder;
            txt2.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(txt2, "txt2");
            txt2.Name = "txt2";
            txt2.TextChanged += textBox2_TextChanged;
            // 
            // txt3
            // 
            txt3.BackColor = SystemColors.ActiveBorder;
            txt3.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(txt3, "txt3");
            txt3.Name = "txt3";
            txt3.TextChanged += textBox3_TextChanged;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            label1.Click += label1_Click;
            // 
            // zarb
            // 
            zarb.BackColor = SystemColors.ActiveCaption;
            resources.ApplyResources(zarb, "zarb");
            zarb.Name = "zarb";
            zarb.UseVisualStyleBackColor = false;
            zarb.Click += button1_Click;
            // 
            // manfi
            // 
            manfi.BackColor = SystemColors.ActiveCaption;
            resources.ApplyResources(manfi, "manfi");
            manfi.Name = "manfi";
            manfi.UseVisualStyleBackColor = false;
            manfi.Click += button2_Click;
            // 
            // tagsem
            // 
            tagsem.BackColor = SystemColors.ActiveCaption;
            resources.ApplyResources(tagsem, "tagsem");
            tagsem.Name = "tagsem";
            tagsem.UseVisualStyleBackColor = false;
            tagsem.Click += button3_Click;
            // 
            // jam
            // 
            jam.BackColor = SystemColors.ActiveCaption;
            resources.ApplyResources(jam, "jam");
            jam.Name = "jam";
            jam.UseVisualStyleBackColor = false;
            jam.Click += button4_Click;
            // 
            // clear
            // 
            clear.BackColor = SystemColors.ActiveCaptionText;
            resources.ApplyResources(clear, "clear");
            clear.ForeColor = SystemColors.ActiveBorder;
            clear.Name = "clear";
            clear.UseVisualStyleBackColor = false;
            clear.Click += button5_Click;
            // 
            // exit
            // 
            exit.BackColor = SystemColors.ActiveCaptionText;
            resources.ApplyResources(exit, "exit");
            exit.Cursor = Cursors.Hand;
            exit.ForeColor = SystemColors.ActiveBorder;
            exit.Name = "exit";
            exit.UseVisualStyleBackColor = false;
            exit.Click += button6_Click;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGray;
            Controls.Add(exit);
            Controls.Add(clear);
            Controls.Add(jam);
            Controls.Add(tagsem);
            Controls.Add(manfi);
            Controls.Add(zarb);
            Controls.Add(label1);
            Controls.Add(txt3);
            Controls.Add(txt2);
            Controls.Add(txt1);
            Name = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt1;
        private TextBox txt2;
        private TextBox txt3;
        private Label label1;
        private Button zarb;
        private Button manfi;
        private Button tagsem;
        private Button jam;
        private Button clear;
        private Button exit;
    }
}
