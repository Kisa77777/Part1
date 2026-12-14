namespace Part2_MVC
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
            labelA = new Label();
            labelB = new Label();
            labelC = new Label();
            textBoxA = new TextBox();
            textBoxB = new TextBox();
            textBoxC = new TextBox();
            numericA = new NumericUpDown();
            numericB = new NumericUpDown();
            numericC = new NumericUpDown();
            trackBarA = new TrackBar();
            trackBarB = new TrackBar();
            trackBarC = new TrackBar();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarC).BeginInit();
            SuspendLayout();
            // 
            // labelA
            // 
            labelA.BackColor = Color.MistyRose;
            labelA.Font = new Font("Segoe UI", 20F);
            labelA.Location = new Point(170, 90);
            labelA.Name = "labelA";
            labelA.Size = new Size(40, 40);
            labelA.TabIndex = 0;
            labelA.Text = "A";
            labelA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelB
            // 
            labelB.BackColor = Color.PapayaWhip;
            labelB.Font = new Font("Segoe UI", 20F);
            labelB.Location = new Point(386, 90);
            labelB.Name = "labelB";
            labelB.Size = new Size(40, 40);
            labelB.TabIndex = 1;
            labelB.Text = "B";
            labelB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelC
            // 
            labelC.BackColor = Color.PaleGreen;
            labelC.Font = new Font("Segoe UI", 20F);
            labelC.Location = new Point(602, 90);
            labelC.Name = "labelC";
            labelC.Size = new Size(40, 40);
            labelC.TabIndex = 2;
            labelC.Text = "C";
            labelC.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxA
            // 
            textBoxA.BackColor = Color.MistyRose;
            textBoxA.Location = new Point(135, 147);
            textBoxA.Name = "textBoxA";
            textBoxA.Size = new Size(120, 23);
            textBoxA.TabIndex = 3;
            textBoxA.Text = "20";
            // 
            // textBoxB
            // 
            textBoxB.BackColor = Color.PapayaWhip;
            textBoxB.Location = new Point(346, 147);
            textBoxB.Name = "textBoxB";
            textBoxB.Size = new Size(120, 23);
            textBoxB.TabIndex = 4;
            textBoxB.Text = "40";
            // 
            // textBoxC
            // 
            textBoxC.BackColor = Color.PaleGreen;
            textBoxC.Location = new Point(564, 147);
            textBoxC.Name = "textBoxC";
            textBoxC.Size = new Size(120, 23);
            textBoxC.TabIndex = 5;
            textBoxC.Text = "60";
            // 
            // numericA
            // 
            numericA.BackColor = Color.MistyRose;
            numericA.Location = new Point(135, 185);
            numericA.Name = "numericA";
            numericA.Size = new Size(120, 23);
            numericA.TabIndex = 6;
            numericA.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // numericB
            // 
            numericB.BackColor = Color.BlanchedAlmond;
            numericB.Location = new Point(346, 185);
            numericB.Name = "numericB";
            numericB.Size = new Size(120, 23);
            numericB.TabIndex = 7;
            numericB.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // numericC
            // 
            numericC.BackColor = Color.PaleGreen;
            numericC.Location = new Point(564, 185);
            numericC.Name = "numericC";
            numericC.Size = new Size(120, 23);
            numericC.TabIndex = 8;
            numericC.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // trackBarA
            // 
            trackBarA.Location = new Point(135, 230);
            trackBarA.Maximum = 100;
            trackBarA.Name = "trackBarA";
            trackBarA.Size = new Size(120, 45);
            trackBarA.TabIndex = 9;
            trackBarA.Value = 20;
            // 
            // trackBarB
            // 
            trackBarB.Location = new Point(346, 230);
            trackBarB.Maximum = 100;
            trackBarB.Name = "trackBarB";
            trackBarB.Size = new Size(120, 45);
            trackBarB.TabIndex = 10;
            trackBarB.Value = 40;
            // 
            // trackBarC
            // 
            trackBarC.Location = new Point(564, 230);
            trackBarC.Maximum = 100;
            trackBarC.Name = "trackBarC";
            trackBarC.Size = new Size(120, 45);
            trackBarC.TabIndex = 11;
            trackBarC.Value = 60;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F);
            label1.Location = new Point(264, 85);
            label1.Name = "label1";
            label1.Size = new Size(64, 45);
            label1.TabIndex = 12;
            label1.Text = "<=";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F);
            label2.Location = new Point(476, 85);
            label2.Name = "label2";
            label2.Size = new Size(64, 45);
            label2.TabIndex = 13;
            label2.Text = "<=";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 361);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(trackBarC);
            Controls.Add(trackBarB);
            Controls.Add(trackBarA);
            Controls.Add(numericC);
            Controls.Add(numericB);
            Controls.Add(numericA);
            Controls.Add(textBoxC);
            Controls.Add(textBoxB);
            Controls.Add(textBoxA);
            Controls.Add(labelC);
            Controls.Add(labelB);
            Controls.Add(labelA);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MVC";
            ((System.ComponentModel.ISupportInitialize)numericA).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericC).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarA).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarB).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelA;
        private Label labelB;
        private Label labelC;
        private TextBox textBoxA;
        private TextBox textBoxB;
        private TextBox textBoxC;
        private NumericUpDown numericA;
        private NumericUpDown numericB;
        private NumericUpDown numericC;
        private TrackBar trackBarA;
        private TrackBar trackBarB;
        private TrackBar trackBarC;
        private Label label1;
        private Label label2;
    }
}
