namespace OOP_LabWork15
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TabPage tabPage7;

        private System.Windows.Forms.TextBox txtX1;
        private System.Windows.Forms.TextBox txtY1;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Label lblResult1;

        private System.Windows.Forms.TextBox txtR1;
        private System.Windows.Forms.TextBox txtR2;
        private System.Windows.Forms.TextBox txtR3;
        private System.Windows.Forms.Button btnResistance;
        private System.Windows.Forms.Label lblResistance;

        private System.Windows.Forms.TextBox txtX2;
        private System.Windows.Forms.TextBox txtY2;
        private System.Windows.Forms.TextBox txtT;
        private System.Windows.Forms.TextBox txtN;
        private System.Windows.Forms.Button btnCheckPoint;
        private System.Windows.Forms.Label lblLogic;

        private System.Windows.Forms.TextBox txtX0;
        private System.Windows.Forms.TextBox txtY0;
        private System.Windows.Forms.TextBox txtXc;
        private System.Windows.Forms.TextBox txtYc;
        private System.Windows.Forms.TextBox txtRadius;
        private System.Windows.Forms.Button btnCircle;
        private System.Windows.Forms.Label lblCircle;

        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.Button btnReverse;
        private System.Windows.Forms.Label lblReverse;

        private System.Windows.Forms.TextBox txtTargetX;
        private System.Windows.Forms.TextBox txtArray;
        private System.Windows.Forms.Button btnArray;
        private System.Windows.Forms.Label lblArray;

        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Button btnCountLetters;
        private System.Windows.Forms.Label lblLetters;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.tabPage7 = new System.Windows.Forms.TabPage();

            this.txtX1 = new System.Windows.Forms.TextBox();
            this.txtY1 = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.lblResult1 = new System.Windows.Forms.Label();

            this.txtR1 = new System.Windows.Forms.TextBox();
            this.txtR2 = new System.Windows.Forms.TextBox();
            this.txtR3 = new System.Windows.Forms.TextBox();
            this.btnResistance = new System.Windows.Forms.Button();
            this.lblResistance = new System.Windows.Forms.Label();

            this.txtX2 = new System.Windows.Forms.TextBox();
            this.txtY2 = new System.Windows.Forms.TextBox();
            this.txtT = new System.Windows.Forms.TextBox();
            this.txtN = new System.Windows.Forms.TextBox();
            this.btnCheckPoint = new System.Windows.Forms.Button();
            this.lblLogic = new System.Windows.Forms.Label();

            this.txtX0 = new System.Windows.Forms.TextBox();
            this.txtY0 = new System.Windows.Forms.TextBox();
            this.txtXc = new System.Windows.Forms.TextBox();
            this.txtYc = new System.Windows.Forms.TextBox();
            this.txtRadius = new System.Windows.Forms.TextBox();
            this.btnCircle = new System.Windows.Forms.Button();
            this.lblCircle = new System.Windows.Forms.Label();

            this.txtNumber = new System.Windows.Forms.TextBox();
            this.btnReverse = new System.Windows.Forms.Button();
            this.lblReverse = new System.Windows.Forms.Label();

            this.txtTargetX = new System.Windows.Forms.TextBox();
            this.txtArray = new System.Windows.Forms.TextBox();
            this.btnArray = new System.Windows.Forms.Button();
            this.lblArray = new System.Windows.Forms.Label();

            this.txtText = new System.Windows.Forms.TextBox();
            this.btnCountLetters = new System.Windows.Forms.Button();
            this.lblLetters = new System.Windows.Forms.Label();

            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tabPage7.SuspendLayout();
            this.SuspendLayout();

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lab 15 Variant 3";

            // tabControl1
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Controls.Add(this.tabPage7);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(950, 620);

            // tabPage1
            this.tabPage1.Text = "Formula";
            this.tabPage1.Controls.Add(new System.Windows.Forms.Label() { Text = "x:", Left = 30, Top = 30, Width = 25 });
            this.tabPage1.Controls.Add(this.txtX1);
            this.tabPage1.Controls.Add(new System.Windows.Forms.Label() { Text = "y:", Left = 30, Top = 70, Width = 25 });
            this.tabPage1.Controls.Add(this.txtY1);
            this.tabPage1.Controls.Add(this.btnCalc);
            this.tabPage1.Controls.Add(this.lblResult1);

            this.txtX1.Location = new System.Drawing.Point(70, 27);
            this.txtX1.Size = new System.Drawing.Size(150, 23);

            this.txtY1.Location = new System.Drawing.Point(70, 67);
            this.txtY1.Size = new System.Drawing.Size(150, 23);

            this.btnCalc.Location = new System.Drawing.Point(70, 110);
            this.btnCalc.Size = new System.Drawing.Size(150, 35);
            this.btnCalc.Text = "Обчислити";
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);

            this.lblResult1.Location = new System.Drawing.Point(30, 170);
            this.lblResult1.Size = new System.Drawing.Size(600, 40);
            this.lblResult1.Text = "Результат:";

            // tabPage2
            this.tabPage2.Text = "Resistance";
            this.tabPage2.Controls.Add(new System.Windows.Forms.Label() { Text = "R1:", Left = 30, Top = 30, Width = 30 });
            this.tabPage2.Controls.Add(this.txtR1);
            this.tabPage2.Controls.Add(new System.Windows.Forms.Label() { Text = "R2:", Left = 30, Top = 70, Width = 30 });
            this.tabPage2.Controls.Add(this.txtR2);
            this.tabPage2.Controls.Add(new System.Windows.Forms.Label() { Text = "R3:", Left = 30, Top = 110, Width = 30 });
            this.tabPage2.Controls.Add(this.txtR3);
            this.tabPage2.Controls.Add(this.btnResistance);
            this.tabPage2.Controls.Add(this.lblResistance);

            this.txtR1.Location = new System.Drawing.Point(70, 27);
            this.txtR1.Size = new System.Drawing.Size(150, 23);

            this.txtR2.Location = new System.Drawing.Point(70, 67);
            this.txtR2.Size = new System.Drawing.Size(150, 23);

            this.txtR3.Location = new System.Drawing.Point(70, 107);
            this.txtR3.Size = new System.Drawing.Size(150, 23);

            this.btnResistance.Location = new System.Drawing.Point(70, 150);
            this.btnResistance.Size = new System.Drawing.Size(150, 35);
            this.btnResistance.Text = "Знайти опір";
            this.btnResistance.Click += new System.EventHandler(this.btnResistance_Click);

            this.lblResistance.Location = new System.Drawing.Point(30, 210);
            this.lblResistance.Size = new System.Drawing.Size(500, 40);
            this.lblResistance.Text = "Результат";

            // tabPage3
            this.tabPage3.Text = "Logical";
            this.tabPage3.Controls.Add(new System.Windows.Forms.Label() { Text = "x:", Left = 30, Top = 30, Width = 25 });
            this.tabPage3.Controls.Add(this.txtX2);
            this.tabPage3.Controls.Add(new System.Windows.Forms.Label() { Text = "y:", Left = 30, Top = 70, Width = 25 });
            this.tabPage3.Controls.Add(this.txtY2);
            this.tabPage3.Controls.Add(new System.Windows.Forms.Label() { Text = "t:", Left = 30, Top = 110, Width = 25 });
            this.tabPage3.Controls.Add(this.txtT);
            this.tabPage3.Controls.Add(new System.Windows.Forms.Label() { Text = "n:", Left = 30, Top = 150, Width = 25 });
            this.tabPage3.Controls.Add(this.txtN);
            this.tabPage3.Controls.Add(this.btnCheckPoint);
            this.tabPage3.Controls.Add(this.lblLogic);

            this.txtX2.Location = new System.Drawing.Point(70, 27);
            this.txtX2.Size = new System.Drawing.Size(150, 23);

            this.txtY2.Location = new System.Drawing.Point(70, 67);
            this.txtY2.Size = new System.Drawing.Size(150, 23);

            this.txtT.Location = new System.Drawing.Point(70, 107);
            this.txtT.Size = new System.Drawing.Size(150, 23);

            this.txtN.Location = new System.Drawing.Point(70, 147);
            this.txtN.Size = new System.Drawing.Size(150, 23);

            this.btnCheckPoint.Location = new System.Drawing.Point(70, 190);
            this.btnCheckPoint.Size = new System.Drawing.Size(170, 35);
            this.btnCheckPoint.Text = "Перевірити";
            this.btnCheckPoint.Click += new System.EventHandler(this.btnCheckPoint_Click);

            this.lblLogic.Location = new System.Drawing.Point(30, 250);
            this.lblLogic.Size = new System.Drawing.Size(650, 60);
            this.lblLogic.Text = "Результат";

            // tabPage4
            this.tabPage4.Text = "Circle";
            this.tabPage4.Controls.Add(new System.Windows.Forms.Label() { Text = "x0:", Left = 30, Top = 30, Width = 40 });
            this.tabPage4.Controls.Add(this.txtX0);
            this.tabPage4.Controls.Add(new System.Windows.Forms.Label() { Text = "y0:", Left = 30, Top = 70, Width = 40 });
            this.tabPage4.Controls.Add(this.txtY0);
            this.tabPage4.Controls.Add(new System.Windows.Forms.Label() { Text = "x1:", Left = 30, Top = 110, Width = 40 });
            this.tabPage4.Controls.Add(this.txtXc);
            this.tabPage4.Controls.Add(new System.Windows.Forms.Label() { Text = "y1:", Left = 30, Top = 150, Width = 40 });
            this.tabPage4.Controls.Add(this.txtYc);
            this.tabPage4.Controls.Add(new System.Windows.Forms.Label() { Text = "R:", Left = 30, Top = 190, Width = 40 });
            this.tabPage4.Controls.Add(this.txtRadius);
            this.tabPage4.Controls.Add(this.btnCircle);
            this.tabPage4.Controls.Add(this.lblCircle);

            this.txtX0.Location = new System.Drawing.Point(80, 27);
            this.txtX0.Size = new System.Drawing.Size(150, 23);

            this.txtY0.Location = new System.Drawing.Point(80, 67);
            this.txtY0.Size = new System.Drawing.Size(150, 23);

            this.txtXc.Location = new System.Drawing.Point(80, 107);
            this.txtXc.Size = new System.Drawing.Size(150, 23);

            this.txtYc.Location = new System.Drawing.Point(80, 147);
            this.txtYc.Size = new System.Drawing.Size(150, 23);

            this.txtRadius.Location = new System.Drawing.Point(80, 187);
            this.txtRadius.Size = new System.Drawing.Size(150, 23);

            this.btnCircle.Location = new System.Drawing.Point(80, 230);
            this.btnCircle.Size = new System.Drawing.Size(190, 35);
            this.btnCircle.Text = "Визначити положення";
            this.btnCircle.Click += new System.EventHandler(this.btnCircle_Click);

            this.lblCircle.Location = new System.Drawing.Point(30, 290);
            this.lblCircle.Size = new System.Drawing.Size(500, 50);
            this.lblCircle.Text = "Результат";

            // tabPage5
            this.tabPage5.Text = "Reverse";
            this.tabPage5.Controls.Add(new System.Windows.Forms.Label() { Text = "n:", Left = 30, Top = 30, Width = 25 });
            this.tabPage5.Controls.Add(this.txtNumber);
            this.tabPage5.Controls.Add(this.btnReverse);
            this.tabPage5.Controls.Add(this.lblReverse);

            this.txtNumber.Location = new System.Drawing.Point(70, 27);
            this.txtNumber.Size = new System.Drawing.Size(180, 23);

            this.btnReverse.Location = new System.Drawing.Point(70, 70);
            this.btnReverse.Size = new System.Drawing.Size(180, 35);
            this.btnReverse.Text = "Перевернути число";
            this.btnReverse.Click += new System.EventHandler(this.btnReverse_Click);

            this.lblReverse.Location = new System.Drawing.Point(30, 130);
            this.lblReverse.Size = new System.Drawing.Size(600, 50);
            this.lblReverse.Text = "Результат";

            // tabPage6
            this.tabPage6.Text = "Array";
            this.tabPage6.Controls.Add(new System.Windows.Forms.Label() { Text = "x:", Left = 30, Top = 30, Width = 25 });
            this.tabPage6.Controls.Add(this.txtTargetX);
            this.tabPage6.Controls.Add(new System.Windows.Forms.Label() { Text = "A[n]:", Left = 30, Top = 70, Width = 45 });
            this.tabPage6.Controls.Add(this.txtArray);
            this.tabPage6.Controls.Add(this.btnArray);
            this.tabPage6.Controls.Add(this.lblArray);

            this.txtTargetX.Location = new System.Drawing.Point(80, 27);
            this.txtTargetX.Size = new System.Drawing.Size(150, 23);

            this.txtArray.Location = new System.Drawing.Point(80, 67);
            this.txtArray.Size = new System.Drawing.Size(500, 23);

            this.btnArray.Location = new System.Drawing.Point(80, 110);
            this.btnArray.Size = new System.Drawing.Size(220, 35);
            this.btnArray.Text = "Знайти пару елементів";
            this.btnArray.Click += new System.EventHandler(this.btnArray_Click);

            this.lblArray.Location = new System.Drawing.Point(30, 170);
            this.lblArray.Size = new System.Drawing.Size(650, 100);
            this.lblArray.Text = "Результат";

            // tabPage7
            this.tabPage7.Text = "Text";
            this.tabPage7.Controls.Add(new System.Windows.Forms.Label() { Text = "Рядок:", Left = 30, Top = 30, Width = 60 });
            this.tabPage7.Controls.Add(this.txtText);
            this.tabPage7.Controls.Add(this.btnCountLetters);
            this.tabPage7.Controls.Add(this.lblLetters);

            this.txtText.Location = new System.Drawing.Point(30, 60);
            this.txtText.Multiline = true;
            this.txtText.Size = new System.Drawing.Size(500, 120);

            this.btnCountLetters.Location = new System.Drawing.Point(30, 200);
            this.btnCountLetters.Size = new System.Drawing.Size(180, 35);
            this.btnCountLetters.Text = "Порахувати букви";
            this.btnCountLetters.Click += new System.EventHandler(this.btnCountLetters_Click);

            this.lblLetters.Location = new System.Drawing.Point(30, 260);
            this.lblLetters.Size = new System.Drawing.Size(300, 90);
            this.lblLetters.Text = "Результат";

            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            this.tabPage7.ResumeLayout(false);
            this.tabPage7.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}