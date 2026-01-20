namespace SaturationModifier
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
            btnLoadImage = new Button();
            picResult = new PictureBox();
            picOriginal = new PictureBox();
            orgLabel = new Label();
            resLabel = new Label();
            groupBox1 = new GroupBox();
            rbAsm = new RadioButton();
            rbCpp = new RadioButton();
            satLabel = new Label();
            tbSaturation = new TrackBar();
            thrLabel = new Label();
            numThreads = new NumericUpDown();
            btnStart = new Button();
            progressBar = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbSaturation).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numThreads).BeginInit();
            SuspendLayout();
            // 
            // btnLoadImage
            // 
            btnLoadImage.BackColor = SystemColors.ButtonFace;
            btnLoadImage.Location = new Point(18, 257);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(175, 32);
            btnLoadImage.TabIndex = 0;
            btnLoadImage.Text = "Wczytaj Obraz";
            btnLoadImage.UseVisualStyleBackColor = false;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // picResult
            // 
            picResult.BorderStyle = BorderStyle.FixedSingle;
            picResult.Location = new Point(18, 396);
            picResult.Name = "picResult";
            picResult.Size = new Size(722, 421);
            picResult.TabIndex = 1;
            picResult.TabStop = false;
            picResult.Click += picResult_Click;
            // 
            // picOriginal
            // 
            picOriginal.BorderStyle = BorderStyle.FixedSingle;
            picOriginal.Location = new Point(212, 27);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(528, 300);
            picOriginal.TabIndex = 2;
            picOriginal.TabStop = false;
            // 
            // orgLabel
            // 
            orgLabel.AutoSize = true;
            orgLabel.Location = new Point(212, 9);
            orgLabel.Name = "orgLabel";
            orgLabel.Size = new Size(49, 15);
            orgLabel.TabIndex = 3;
            orgLabel.Text = "Orginał:";
            orgLabel.Click += orgLabel_Click;
            // 
            // resLabel
            // 
            resLabel.AutoSize = true;
            resLabel.Location = new Point(18, 378);
            resLabel.Name = "resLabel";
            resLabel.Size = new Size(43, 15);
            resLabel.TabIndex = 4;
            resLabel.Text = "Wynik:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbAsm);
            groupBox1.Controls.Add(rbCpp);
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(181, 82);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Wersja algorytmu";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // rbAsm
            // 
            rbAsm.AutoSize = true;
            rbAsm.Location = new Point(6, 47);
            rbAsm.Name = "rbAsm";
            rbAsm.Size = new Size(73, 19);
            rbAsm.TabIndex = 1;
            rbAsm.TabStop = true;
            rbAsm.Text = "ASM DLL";
            rbAsm.UseVisualStyleBackColor = true;
            // 
            // rbCpp
            // 
            rbCpp.AutoSize = true;
            rbCpp.Location = new Point(6, 22);
            rbCpp.Name = "rbCpp";
            rbCpp.Size = new Size(72, 19);
            rbCpp.TabIndex = 0;
            rbCpp.TabStop = true;
            rbCpp.Text = "C++ DLL";
            rbCpp.UseVisualStyleBackColor = true;
            // 
            // satLabel
            // 
            satLabel.AutoSize = true;
            satLabel.Location = new Point(18, 125);
            satLabel.Name = "satLabel";
            satLabel.Size = new Size(123, 15);
            satLabel.TabIndex = 6;
            satLabel.Text = "Stopień nasycenia (%)";
            // 
            // tbSaturation
            // 
            tbSaturation.Location = new Point(12, 143);
            tbSaturation.Name = "tbSaturation";
            tbSaturation.Size = new Size(194, 45);
            tbSaturation.TabIndex = 7;
            // 
            // thrLabel
            // 
            thrLabel.AutoSize = true;
            thrLabel.Location = new Point(18, 191);
            thrLabel.Name = "thrLabel";
            thrLabel.Size = new Size(84, 15);
            thrLabel.TabIndex = 8;
            thrLabel.Text = "Liczba wątków";
            // 
            // numThreads
            // 
            numThreads.Location = new Point(18, 209);
            numThreads.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            numThreads.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThreads.Name = "numThreads";
            numThreads.Size = new Size(175, 23);
            numThreads.TabIndex = 9;
            numThreads.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.ButtonFace;
            btnStart.Location = new Point(18, 295);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(175, 32);
            btnStart.TabIndex = 10;
            btnStart.Text = "Przetwarzaj";
            btnStart.UseVisualStyleBackColor = false;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(18, 342);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(722, 22);
            progressBar.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.Control;
            ClientSize = new Size(747, 829);
            Controls.Add(progressBar);
            Controls.Add(btnStart);
            Controls.Add(numThreads);
            Controls.Add(thrLabel);
            Controls.Add(tbSaturation);
            Controls.Add(satLabel);
            Controls.Add(groupBox1);
            Controls.Add(resLabel);
            Controls.Add(orgLabel);
            Controls.Add(picOriginal);
            Controls.Add(picResult);
            Controls.Add(btnLoadImage);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Form1";
            Text = "SaturationModifier";
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbSaturation).EndInit();
            ((System.ComponentModel.ISupportInitialize)numThreads).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoadImage;
        private PictureBox picResult;
        private PictureBox picOriginal;
        private Label orgLabel;
        private Label resLabel;
        private GroupBox groupBox1;
        private RadioButton rbAsm;
        private RadioButton rbCpp;
        private Label satLabel;
        private TrackBar tbSaturation;
        private Label thrLabel;
        private NumericUpDown numThreads;
        private Button btnStart;
        private ProgressBar progressBar;
    }
}
