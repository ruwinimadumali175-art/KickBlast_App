namespace KickBlastx.Core.UI
{
    partial class PaymentWindow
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
            lblID = new Label();
            lblName = new Label();
            lblComCat = new Label();
            label11 = new Label();
            lblWeight = new Label();
            label9 = new Label();
            lblPlan = new Label();
            label1 = new Label();
            panel1 = new Panel();
            LblTotal = new Label();
            label29 = new Label();
            lblPlanType = new Label();
            label32 = new Label();
            LblTotalComp = new Label();
            label26 = new Label();
            lblComp = new Label();
            label28 = new Label();
            LblTotTution = new Label();
            label21 = new Label();
            lblTutMonth = new Label();
            label23 = new Label();
            lblTotPlanFee = new Label();
            lblPlanPrice = new Label();
            label17 = new Label();
            label18 = new Label();
            label13 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            button1 = new Button();
            listBox1 = new ListBox();
            label2 = new Label();
            lblCoach = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(127, 56);
            lblID.Name = "lblID";
            lblID.Size = new Size(18, 15);
            lblID.TabIndex = 13;
            lblID.Text = "ID";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Times New Roman", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblName.Location = new Point(127, 9);
            lblName.Name = "lblName";
            lblName.Size = new Size(187, 31);
            lblName.TabIndex = 14;
            lblName.Text = "Select a Record";
            // 
            // lblComCat
            // 
            lblComCat.AutoSize = true;
            lblComCat.Location = new Point(289, 101);
            lblComCat.Name = "lblComCat";
            lblComCat.Size = new Size(12, 15);
            lblComCat.TabIndex = 22;
            lblComCat.Text = "-";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(127, 101);
            label11.Name = "label11";
            label11.Size = new Size(126, 15);
            label11.TabIndex = 21;
            label11.Text = "Competition Catogory";
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(289, 76);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(19, 15);
            lblWeight.TabIndex = 20;
            lblWeight.Text = "00";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(127, 76);
            label9.Name = "label9";
            label9.Size = new Size(45, 15);
            label9.TabIndex = 19;
            label9.Text = "Weight";
            // 
            // lblPlan
            // 
            lblPlan.AutoSize = true;
            lblPlan.Location = new Point(127, 40);
            lblPlan.Name = "lblPlan";
            lblPlan.Size = new Size(30, 15);
            lblPlan.TabIndex = 18;
            lblPlan.Text = "Plan";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(127, 128);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 23;
            label1.Text = "Inonovoice";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(LblTotal);
            panel1.Controls.Add(label29);
            panel1.Controls.Add(lblPlanType);
            panel1.Controls.Add(label32);
            panel1.Controls.Add(LblTotalComp);
            panel1.Controls.Add(label26);
            panel1.Controls.Add(lblComp);
            panel1.Controls.Add(label28);
            panel1.Controls.Add(LblTotTution);
            panel1.Controls.Add(label21);
            panel1.Controls.Add(lblTutMonth);
            panel1.Controls.Add(label23);
            panel1.Controls.Add(lblTotPlanFee);
            panel1.Controls.Add(lblPlanPrice);
            panel1.Controls.Add(label17);
            panel1.Controls.Add(label18);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(127, 146);
            panel1.Name = "panel1";
            panel1.Size = new Size(669, 152);
            panel1.TabIndex = 24;
            panel1.Paint += panel1_Paint;
            // 
            // LblTotal
            // 
            LblTotal.AutoSize = true;
            LblTotal.Location = new Point(521, 112);
            LblTotal.Name = "LblTotal";
            LblTotal.RightToLeft = RightToLeft.Yes;
            LblTotal.Size = new Size(28, 15);
            LblTotal.TabIndex = 48;
            LblTotal.Text = "0.00";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(416, 112);
            label29.Name = "label29";
            label29.Size = new Size(32, 15);
            label29.TabIndex = 47;
            label29.Text = "Total";
            // 
            // lblPlanType
            // 
            lblPlanType.AutoSize = true;
            lblPlanType.Location = new Point(161, 36);
            lblPlanType.Name = "lblPlanType";
            lblPlanType.Size = new Size(12, 15);
            lblPlanType.TabIndex = 46;
            lblPlanType.Text = "-";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new Point(161, 11);
            label32.Name = "label32";
            label32.Size = new Size(31, 15);
            label32.TabIndex = 45;
            label32.Text = "Type";
            // 
            // LblTotalComp
            // 
            LblTotalComp.AutoSize = true;
            LblTotalComp.Location = new Point(521, 88);
            LblTotalComp.Name = "LblTotalComp";
            LblTotalComp.RightToLeft = RightToLeft.Yes;
            LblTotalComp.Size = new Size(28, 15);
            LblTotalComp.TabIndex = 44;
            LblTotalComp.Text = "0.00";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(408, 88);
            label26.Name = "label26";
            label26.RightToLeft = RightToLeft.Yes;
            label26.Size = new Size(40, 15);
            label26.TabIndex = 42;
            label26.Text = "220.00";
            // 
            // lblComp
            // 
            lblComp.AutoSize = true;
            lblComp.Location = new Point(257, 88);
            lblComp.Name = "lblComp";
            lblComp.Size = new Size(23, 15);
            lblComp.TabIndex = 41;
            lblComp.Text = "No";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(6, 88);
            label28.Name = "label28";
            label28.Size = new Size(74, 15);
            label28.TabIndex = 40;
            label28.Text = "Competition";
            // 
            // LblTotTution
            // 
            LblTotTution.AutoSize = true;
            LblTotTution.Location = new Point(521, 63);
            LblTotTution.Name = "LblTotTution";
            LblTotTution.RightToLeft = RightToLeft.Yes;
            LblTotTution.Size = new Size(28, 15);
            LblTotTution.TabIndex = 39;
            LblTotTution.Text = "0.00";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(414, 63);
            label21.Name = "label21";
            label21.RightToLeft = RightToLeft.Yes;
            label21.Size = new Size(34, 15);
            label21.TabIndex = 37;
            label21.Text = "90.50";
            // 
            // lblTutMonth
            // 
            lblTutMonth.AutoSize = true;
            lblTutMonth.Location = new Point(257, 63);
            lblTutMonth.Name = "lblTutMonth";
            lblTutMonth.Size = new Size(12, 15);
            lblTutMonth.TabIndex = 36;
            lblTutMonth.Text = "-";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(6, 63);
            label23.Name = "label23";
            label23.Size = new Size(83, 15);
            label23.TabIndex = 35;
            label23.Text = "Private Tuition";
            // 
            // lblTotPlanFee
            // 
            lblTotPlanFee.AutoSize = true;
            lblTotPlanFee.Location = new Point(521, 36);
            lblTotPlanFee.Name = "lblTotPlanFee";
            lblTotPlanFee.RightToLeft = RightToLeft.Yes;
            lblTotPlanFee.Size = new Size(28, 15);
            lblTotPlanFee.TabIndex = 34;
            lblTotPlanFee.Text = "0.00";
            // 
            // lblPlanPrice
            // 
            lblPlanPrice.AutoSize = true;
            lblPlanPrice.Location = new Point(423, 36);
            lblPlanPrice.Name = "lblPlanPrice";
            lblPlanPrice.RightToLeft = RightToLeft.Yes;
            lblPlanPrice.Size = new Size(12, 15);
            lblPlanPrice.TabIndex = 32;
            lblPlanPrice.Text = "-";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(257, 36);
            label17.Name = "label17";
            label17.Size = new Size(13, 15);
            label17.TabIndex = 31;
            label17.Text = "1";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(6, 36);
            label18.Name = "label18";
            label18.Size = new Size(95, 15);
            label18.TabIndex = 30;
            label18.Text = "Membership Fee";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(521, 11);
            label13.Name = "label13";
            label13.Size = new Size(32, 15);
            label13.TabIndex = 29;
            label13.Text = "Total";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(390, 11);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 27;
            label6.Text = "Unit Price";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(257, 11);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 26;
            label5.Text = "Amount";
            label5.Click += label5_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 11);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 25;
            label3.Text = "Item";
            label3.Click += label3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(676, 307);
            button1.Name = "button1";
            button1.Size = new Size(117, 25);
            button1.TabIndex = 25;
            button1.Text = "Pay";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBox1.BackColor = Color.FromArgb(215, 251, 232);
            listBox1.BorderStyle = BorderStyle.None;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Items.AddRange(new object[] { "Athlate 1", "Athlate 2", "Athlate 3", "Athlate 4" });
            listBox1.Location = new Point(2, 3);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(119, 330);
            listBox1.TabIndex = 26;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(418, 76);
            label2.Name = "label2";
            label2.Size = new Size(145, 15);
            label2.TabIndex = 23;
            label2.Text = "private Coaching for week";
            // 
            // lblCoach
            // 
            lblCoach.AutoSize = true;
            lblCoach.Location = new Point(591, 76);
            lblCoach.Name = "lblCoach";
            lblCoach.Size = new Size(13, 15);
            lblCoach.TabIndex = 23;
            lblCoach.Text = "0";
            // 
            // PaymentWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(800, 337);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(panel1);
            Controls.Add(lblCoach);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblID);
            Controls.Add(lblName);
            Controls.Add(lblComCat);
            Controls.Add(label11);
            Controls.Add(lblWeight);
            Controls.Add(label9);
            Controls.Add(lblPlan);
            Name = "PaymentWindow";
            Text = "PaymentWindow";
            Load += PaymentWindow_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private Label lblName;
        private Label lblComCat;
        private Label label11;
        private Label lblWeight;
        private Label label9;
        private Label lblPlan;
        private Label label1;
        private Panel panel1;
        private Label label13;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label lblPlanType;
        private Label label32;
        private Label LblTotalComp;
        private Label label25;
        private Label label26;
        private Label lblComp;
        private Label label28;
        private Label LblTotTution;
        private Label label20;
        private Label label21;
        private Label lblTutMonth;
        private Label label23;
        private Label lblTotPlanFee;
        private Label label15;
        private Label lblPlanPrice;
        private Label label17;
        private Label label18;
        private Label label29;
        private Label LblTotal;
        private Button button1;
        private ListBox listBox1;
        private Label label2;
        private Label lblCoach;
    }
}