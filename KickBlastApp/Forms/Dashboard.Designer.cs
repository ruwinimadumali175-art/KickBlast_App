namespace KickBlastApp.Forms
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            panel1 = new Panel();
            button4 = new Button();
            panel2 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(98, 210, 162);
            button1.Location = new Point(0, 160);
            button1.Margin = new Padding(0);
            button1.Name = "button1";
            button1.Size = new Size(166, 26);
            button1.TabIndex = 0;
            button1.Text = "Athlate Manager";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button2.BackColor = Color.FromArgb(98, 210, 162);
            button2.Location = new Point(0, 186);
            button2.Margin = new Padding(0);
            button2.Name = "button2";
            button2.Size = new Size(166, 26);
            button2.TabIndex = 0;
            button2.Text = "Payment Manager";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button3.BackColor = Color.FromArgb(98, 210, 162);
            button3.Location = new Point(0, 212);
            button3.Margin = new Padding(0);
            button3.Name = "button3";
            button3.Size = new Size(166, 26);
            button3.TabIndex = 1;
            button3.Text = "Report";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.FromArgb(157, 243, 196);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button2);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(166, 466);
            panel1.TabIndex = 2;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button4.BackColor = Color.FromArgb(255, 128, 128);
            button4.Location = new Point(0, 440);
            button4.Name = "button4";
            button4.Size = new Size(166, 23);
            button4.TabIndex = 2;
            button4.Text = "Exit";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources.CaptureDel;
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Location = new Point(12, 19);
            panel2.Name = "panel2";
            panel2.Size = new Size(139, 123);
            panel2.TabIndex = 0;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(215, 251, 232);
            ClientSize = new Size(800, 463);
            Controls.Add(panel1);
            Name = "Dashboard";
            Text = "Dashboard";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Panel panel1;
        private Panel panel2;
        private Button button4;
    }
}