namespace _5_Window
{
    partial class frmWindow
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
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            txtH = new TextBox();
            txtW = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lblPrice = new Label();
            label6 = new Label();
            rbt3 = new RadioButton();
            rbt2 = new RadioButton();
            rbt1 = new RadioButton();
            groupBox3 = new GroupBox();
            chkShip = new CheckBox();
            chkPod = new CheckBox();
            label7 = new Label();
            lblSum = new Label();
            btnCalc = new Button();
            btnExit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtH);
            groupBox1.Controls.Add(txtW);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(247, 119);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Розмір вікна:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(190, 78);
            label4.Name = "label4";
            label4.Size = new Size(28, 21);
            label4.TabIndex = 5;
            label4.Text = "см";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(190, 38);
            label3.Name = "label3";
            label3.Size = new Size(28, 21);
            label3.TabIndex = 4;
            label3.Text = "см";
            // 
            // txtH
            // 
            txtH.Location = new Point(84, 75);
            txtH.Name = "txtH";
            txtH.Size = new Size(100, 29);
            txtH.TabIndex = 3;
            // 
            // txtW
            // 
            txtW.Location = new Point(84, 35);
            txtW.Name = "txtW";
            txtW.Size = new Size(100, 29);
            txtW.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 78);
            label2.Name = "label2";
            label2.Size = new Size(62, 21);
            label2.TabIndex = 1;
            label2.Text = "Висота:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 38);
            label1.Name = "label1";
            label1.Size = new Size(72, 21);
            label1.TabIndex = 0;
            label1.Text = "Ширина:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblPrice);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(rbt3);
            groupBox2.Controls.Add(rbt2);
            groupBox2.Controls.Add(rbt1);
            groupBox2.Location = new Point(277, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 190);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Склопакет";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(128, 144);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(65, 21);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "350 грн";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 143);
            label6.Name = "label6";
            label6.Size = new Size(103, 21);
            label6.TabIndex = 3;
            label6.Text = "Ціна за кв. м:";
            // 
            // rbt3
            // 
            rbt3.AutoSize = true;
            rbt3.Location = new Point(15, 94);
            rbt3.Name = "rbt3";
            rbt3.Size = new Size(168, 25);
            rbt3.TabIndex = 2;
            rbt3.Text = "Енергозберігаючий";
            rbt3.UseVisualStyleBackColor = true;
            rbt3.CheckedChanged += rbt3_CheckedChanged;
            // 
            // rbt2
            // 
            rbt2.AutoSize = true;
            rbt2.Location = new Point(15, 59);
            rbt2.Name = "rbt2";
            rbt2.Size = new Size(127, 25);
            rbt2.TabIndex = 1;
            rbt2.Text = "Двокамерний";
            rbt2.UseVisualStyleBackColor = true;
            rbt2.CheckedChanged += rbt2_CheckedChanged;
            // 
            // rbt1
            // 
            rbt1.AutoSize = true;
            rbt1.Checked = true;
            rbt1.Location = new Point(15, 28);
            rbt1.Name = "rbt1";
            rbt1.Size = new Size(138, 25);
            rbt1.TabIndex = 0;
            rbt1.TabStop = true;
            rbt1.Text = "Однокамерний";
            rbt1.UseVisualStyleBackColor = true;
            rbt1.CheckedChanged += rbt1_CheckedChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chkShip);
            groupBox3.Controls.Add(chkPod);
            groupBox3.Location = new Point(12, 137);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(247, 144);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // chkShip
            // 
            chkShip.AutoSize = true;
            chkShip.Checked = true;
            chkShip.CheckState = CheckState.Checked;
            chkShip.Location = new Point(6, 94);
            chkShip.Name = "chkShip";
            chkShip.Size = new Size(95, 25);
            chkShip.TabIndex = 1;
            chkShip.Text = "Доставка";
            chkShip.UseVisualStyleBackColor = true;
            // 
            // chkPod
            // 
            chkPod.Checked = true;
            chkPod.CheckState = CheckState.Checked;
            chkPod.Location = new Point(6, 18);
            chkPod.Name = "chkPod";
            chkPod.Size = new Size(109, 49);
            chkPod.TabIndex = 0;
            chkPod.Text = "Підвіконня";
            chkPod.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(277, 214);
            label7.Name = "label7";
            label7.Size = new Size(72, 21);
            label7.TabIndex = 3;
            label7.Text = "Вартість:";
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Location = new Point(367, 214);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(0, 21);
            lblSum.TabIndex = 4;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(274, 252);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(103, 29);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "Розрахунок";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(405, 252);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 29);
            btnExit.TabIndex = 5;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmWindow
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 630);
            Controls.Add(btnExit);
            Controls.Add(btnCalc);
            Controls.Add(lblSum);
            Controls.Add(label7);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            Name = "frmWindow";
            Text = "Склопакет";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox txtW;
        private Label label2;
        private Label label1;
        private GroupBox groupBox3;
        private Label label4;
        private Label label3;
        private TextBox txtH;
        private RadioButton rbt3;
        private RadioButton rbt2;
        private RadioButton rbt1;
        private CheckBox chkShip;
        private CheckBox chkPod;
        private Label lblPrice;
        private Label label6;
        private Label label7;
        private Label lblSum;
        private Button btnCalc;
        private Button btnExit;
    }
}
