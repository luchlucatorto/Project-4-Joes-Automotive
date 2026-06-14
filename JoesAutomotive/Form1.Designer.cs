namespace JoesAutomotive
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
            groupBox1 = new GroupBox();
            chkLube = new CheckBox();
            chkOil = new CheckBox();
            groupBox2 = new GroupBox();
            chkTransmission = new CheckBox();
            chkRadiator = new CheckBox();
            groupBox3 = new GroupBox();
            chkInspection = new CheckBox();
            chkTire = new CheckBox();
            chkMuffler = new CheckBox();
            groupBox4 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            txtLabor = new TextBox();
            txtParts = new TextBox();
            groupBox5 = new GroupBox();
            lblServiceLabor = new Label();
            lblParts = new Label();
            lblTotal = new Label();
            lblTax = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkLube);
            groupBox1.Controls.Add(chkOil);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(182, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Oil and Lube";
            // 
            // chkLube
            // 
            chkLube.AutoSize = true;
            chkLube.Location = new Point(19, 61);
            chkLube.Name = "chkLube";
            chkLube.Size = new Size(102, 19);
            chkLube.TabIndex = 1;
            chkLube.Text = "Lube Job ($40)";
            chkLube.UseVisualStyleBackColor = true;
            // 
            // chkOil
            // 
            chkOil.AutoSize = true;
            chkOil.Location = new Point(19, 36);
            chkOil.Name = "chkOil";
            chkOil.Size = new Size(114, 19);
            chkOil.TabIndex = 0;
            chkOil.Text = "Oil Change ($50)";
            chkOil.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkTransmission);
            groupBox2.Controls.Add(chkRadiator);
            groupBox2.Location = new Point(200, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(202, 100);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Flushes";
            // 
            // chkTransmission
            // 
            chkTransmission.AutoSize = true;
            chkTransmission.Location = new Point(19, 61);
            chkTransmission.Name = "chkTransmission";
            chkTransmission.Size = new Size(160, 19);
            chkTransmission.TabIndex = 1;
            chkTransmission.Text = "Transmission Flush ($120)";
            chkTransmission.UseVisualStyleBackColor = true;
            // 
            // chkRadiator
            // 
            chkRadiator.AutoSize = true;
            chkRadiator.Location = new Point(19, 36);
            chkRadiator.Name = "chkRadiator";
            chkRadiator.Size = new Size(136, 19);
            chkRadiator.TabIndex = 0;
            chkRadiator.Text = "Radiator Flush ($100)";
            chkRadiator.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chkInspection);
            groupBox3.Controls.Add(chkTire);
            groupBox3.Controls.Add(chkMuffler);
            groupBox3.Location = new Point(12, 118);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(182, 110);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Misc";
            // 
            // chkInspection
            // 
            chkInspection.AutoSize = true;
            chkInspection.Location = new Point(19, 25);
            chkInspection.Name = "chkInspection";
            chkInspection.Size = new Size(110, 19);
            chkInspection.TabIndex = 2;
            chkInspection.Text = "Inspection ($35)";
            chkInspection.UseVisualStyleBackColor = true;
            // 
            // chkTire
            // 
            chkTire.AutoSize = true;
            chkTire.Location = new Point(19, 75);
            chkTire.Name = "chkTire";
            chkTire.Size = new Size(122, 19);
            chkTire.TabIndex = 1;
            chkTire.Text = "Tire Rotation ($25)";
            chkTire.UseVisualStyleBackColor = true;
            // 
            // chkMuffler
            // 
            chkMuffler.AutoSize = true;
            chkMuffler.Location = new Point(19, 50);
            chkMuffler.Name = "chkMuffler";
            chkMuffler.Size = new Size(144, 19);
            chkMuffler.TabIndex = 0;
            chkMuffler.Text = "Replace Muffler ($150)";
            chkMuffler.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label2);
            groupBox4.Controls.Add(label1);
            groupBox4.Controls.Add(txtLabor);
            groupBox4.Controls.Add(txtParts);
            groupBox4.Location = new Point(202, 118);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(200, 110);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Parts and Labor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 57);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 3;
            label2.Text = "Labor (Hours):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 29);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 2;
            label1.Text = "Parts:";
            // 
            // txtLabor
            // 
            txtLabor.Location = new Point(94, 54);
            txtLabor.Name = "txtLabor";
            txtLabor.Size = new Size(100, 23);
            txtLabor.TabIndex = 1;
            // 
            // txtParts
            // 
            txtParts.Location = new Point(94, 25);
            txtParts.Name = "txtParts";
            txtParts.Size = new Size(100, 23);
            txtParts.TabIndex = 0;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(lblServiceLabor);
            groupBox5.Controls.Add(lblParts);
            groupBox5.Controls.Add(lblTotal);
            groupBox5.Controls.Add(lblTax);
            groupBox5.Controls.Add(label6);
            groupBox5.Controls.Add(label5);
            groupBox5.Controls.Add(label4);
            groupBox5.Controls.Add(label3);
            groupBox5.Location = new Point(12, 234);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(390, 170);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Summary";
            // 
            // lblServiceLabor
            // 
            lblServiceLabor.BorderStyle = BorderStyle.FixedSingle;
            lblServiceLabor.Location = new Point(188, 47);
            lblServiceLabor.Name = "lblServiceLabor";
            lblServiceLabor.Size = new Size(100, 23);
            lblServiceLabor.TabIndex = 12;
            lblServiceLabor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblParts
            // 
            lblParts.BorderStyle = BorderStyle.FixedSingle;
            lblParts.Location = new Point(188, 76);
            lblParts.Name = "lblParts";
            lblParts.Size = new Size(100, 23);
            lblParts.TabIndex = 11;
            lblParts.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Location = new Point(188, 134);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(100, 23);
            lblTotal.TabIndex = 10;
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTax
            // 
            lblTax.BorderStyle = BorderStyle.FixedSingle;
            lblTax.Location = new Point(188, 105);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(100, 23);
            lblTax.TabIndex = 9;
            lblTax.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(121, 138);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 8;
            label6.Text = "Total Fees:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(101, 109);
            label5.Name = "label5";
            label5.Size = new Size(81, 15);
            label5.TabIndex = 7;
            label5.Text = "Tax (on parts):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(146, 80);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 6;
            label4.Text = "Parts:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(79, 51);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 5;
            label3.Text = "Service and Labor:";
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(91, 410);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(172, 410);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(252, 410);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(419, 443);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Joe's Automotive";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private CheckBox chkLube;
        private CheckBox chkOil;
        private GroupBox groupBox2;
        private CheckBox chkTransmission;
        private CheckBox chkRadiator;
        private GroupBox groupBox3;
        private CheckBox chkInspection;
        private CheckBox chkTire;
        private CheckBox chkMuffler;
        private GroupBox groupBox4;
        private TextBox txtLabor;
        private TextBox txtParts;
        private Label label2;
        private Label label1;
        private GroupBox groupBox5;
        private Label lblTax;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lblTotal;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
        private Label label8;
        private Label lblParts;
        private Label lblServiceLabor;
    }
}
