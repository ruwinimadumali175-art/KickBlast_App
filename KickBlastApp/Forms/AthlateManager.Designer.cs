namespace KickBlastApp.Forms
{
    partial class AthlateManager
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtID = new TextBox();
            txtName = new TextBox();
            txtContactNo = new TextBox();
            radBeg = new RadioButton();
            radInm = new RadioButton();
            radElite = new RadioButton();
            spiWeight = new NumericUpDown();
            lblComCat = new Label();
            spiCoach = new NumericUpDown();
            tickCompetitions = new CheckBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            listBox1 = new ListBox();
            panel1 = new Panel();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)spiWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spiCoach).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 81);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 114);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 147);
            label3.Name = "label3";
            label3.Size = new Size(71, 15);
            label3.TabIndex = 0;
            label3.Text = "Contact No.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 180);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 0;
            label4.Text = "Training Plan";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 213);
            label5.Name = "label5";
            label5.Size = new Size(88, 15);
            label5.TabIndex = 0;
            label5.Text = "Current Weight";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 246);
            label6.Name = "label6";
            label6.Size = new Size(126, 15);
            label6.TabIndex = 0;
            label6.Text = "Competitoin Catogory";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(41, 279);
            label7.Name = "label7";
            label7.Size = new Size(132, 15);
            label7.TabIndex = 0;
            label7.Text = "Private Coaching Hours";
            // 
            // txtID
            // 
            txtID.Enabled = false;
            txtID.Location = new Point(225, 73);
            txtID.Name = "txtID";
            txtID.Size = new Size(191, 23);
            txtID.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Location = new Point(225, 108);
            txtName.Name = "txtName";
            txtName.Size = new Size(294, 23);
            txtName.TabIndex = 1;
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(225, 143);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(294, 23);
            txtContactNo.TabIndex = 1;
            // 
            // radBeg
            // 
            radBeg.AutoSize = true;
            radBeg.Location = new Point(225, 178);
            radBeg.Name = "radBeg";
            radBeg.Size = new Size(72, 19);
            radBeg.TabIndex = 2;
            radBeg.TabStop = true;
            radBeg.Text = "Beginner";
            radBeg.UseVisualStyleBackColor = true;
            radBeg.CheckedChanged += radBeg_CheckedChanged;
            // 
            // radInm
            // 
            radInm.AutoSize = true;
            radInm.Location = new Point(338, 178);
            radInm.Name = "radInm";
            radInm.Size = new Size(92, 19);
            radInm.TabIndex = 2;
            radInm.TabStop = true;
            radInm.Text = "Intermediate";
            radInm.UseVisualStyleBackColor = true;
            radInm.CheckedChanged += radInm_CheckedChanged;
            // 
            // radElite
            // 
            radElite.AutoSize = true;
            radElite.Location = new Point(471, 178);
            radElite.Name = "radElite";
            radElite.Size = new Size(47, 19);
            radElite.TabIndex = 2;
            radElite.TabStop = true;
            radElite.Text = "Elite";
            radElite.UseVisualStyleBackColor = true;
            radElite.CheckedChanged += radElite_CheckedChanged;
            // 
            // spiWeight
            // 
            spiWeight.Location = new Point(225, 209);
            spiWeight.Name = "spiWeight";
            spiWeight.Size = new Size(294, 23);
            spiWeight.TabIndex = 3;
            // 
            // lblComCat
            // 
            lblComCat.AutoSize = true;
            lblComCat.Location = new Point(225, 244);
            lblComCat.Name = "lblComCat";
            lblComCat.Size = new Size(126, 15);
            lblComCat.TabIndex = 0;
            lblComCat.Text = "Competitoin Catogory";
            // 
            // spiCoach
            // 
            spiCoach.Location = new Point(225, 271);
            spiCoach.Name = "spiCoach";
            spiCoach.Size = new Size(294, 23);
            spiCoach.TabIndex = 3;
            // 
            // tickCompetitions
            // 
            tickCompetitions.AutoSize = true;
            tickCompetitions.Location = new Point(225, 310);
            tickCompetitions.Name = "tickCompetitions";
            tickCompetitions.Size = new Size(122, 19);
            tickCompetitions.TabIndex = 4;
            tickCompetitions.Text = "Join Competitoins";
            tickCompetitions.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom;
            button1.Location = new Point(37, 445);
            button1.Name = "button1";
            button1.Size = new Size(95, 29);
            button1.TabIndex = 5;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom;
            button2.Location = new Point(225, 445);
            button2.Name = "button2";
            button2.Size = new Size(95, 29);
            button2.TabIndex = 5;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Bottom;
            button3.Location = new Point(413, 445);
            button3.Name = "button3";
            button3.Size = new Size(95, 29);
            button3.TabIndex = 5;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(422, 73);
            button4.Name = "button4";
            button4.Size = new Size(96, 24);
            button4.TabIndex = 6;
            button4.Text = "Edit";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(1, 2);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(122, 529);
            listBox1.TabIndex = 7;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            panel1.Controls.Add(txtID);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(tickCompetitions);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(spiCoach);
            panel1.Controls.Add(lblComCat);
            panel1.Controls.Add(spiWeight);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(radElite);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(radInm);
            panel1.Controls.Add(txtContactNo);
            panel1.Controls.Add(radBeg);
            panel1.Location = new Point(185, 12);
            panel1.MaximumSize = new Size(564, 10000);
            panel1.MinimumSize = new Size(564, 504);
            panel1.Name = "panel1";
            panel1.Size = new Size(564, 504);
            panel1.TabIndex = 8;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(97, 16);
            label8.Name = "label8";
            label8.Size = new Size(365, 32);
            label8.TabIndex = 0;
            label8.Text = "KickBlast Judo Club Registration";
            // 
            // AthlateManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 527);
            Controls.Add(panel1);
            Controls.Add(listBox1);
            Name = "AthlateManager";
            Text = "AthlateManager";
            ((System.ComponentModel.ISupportInitialize)spiWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)spiCoach).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtID;
        private TextBox txtName;
        private TextBox txtContactNo;
        private RadioButton radBeg;
        private RadioButton radInm;
        private RadioButton radElite;
        private NumericUpDown spiWeight;
        private Label lblComCat;
        private NumericUpDown spiCoach;
        private CheckBox tickCompetitions;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private ListBox listBox1;
        private Panel panel1;
        private Label label8;
    }
}