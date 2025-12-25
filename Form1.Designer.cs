namespace KalkulatorSederhana
{
    partial class KalkulatorSederhana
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
            textTemp = new TextBox();
            textUtama = new TextBox();
            btnC = new Button();
            btnHapus = new Button();
            btnCE = new Button();
            btnKali = new Button();
            btnBagi = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btn7 = new Button();
            btnKurang = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn4 = new Button();
            btnTambah = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn1 = new Button();
            btnSD = new Button();
            btn0 = new Button();
            btnPM = new Button();
            btnKoma = new Button();
            SuspendLayout();
            // 
            // textTemp
            // 
            textTemp.BackColor = SystemColors.Control;
            textTemp.BorderStyle = BorderStyle.None;
            textTemp.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textTemp.ForeColor = SystemColors.WindowFrame;
            textTemp.Location = new Point(12, 12);
            textTemp.Name = "textTemp";
            textTemp.ReadOnly = true;
            textTemp.Size = new Size(549, 32);
            textTemp.TabIndex = 0;
            textTemp.TextAlign = HorizontalAlignment.Right;
            // 
            // textUtama
            // 
            textUtama.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textUtama.Location = new Point(17, 64);
            textUtama.Name = "textUtama";
            textUtama.ReadOnly = true;
            textUtama.Size = new Size(549, 55);
            textUtama.TabIndex = 1;
            textUtama.TextAlign = HorizontalAlignment.Right;
            // 
            // btnC
            // 
            btnC.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnC.ForeColor = Color.FromArgb(0, 192, 192);
            btnC.Location = new Point(21, 145);
            btnC.Name = "btnC";
            btnC.Size = new Size(111, 69);
            btnC.TabIndex = 2;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += btnC_Click;
            // 
            // btnHapus
            // 
            btnHapus.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = Color.FromArgb(0, 192, 192);
            btnHapus.Location = new Point(310, 145);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(111, 69);
            btnHapus.TabIndex = 3;
            btnHapus.Text = "<";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnCE
            // 
            btnCE.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCE.ForeColor = Color.FromArgb(0, 192, 192);
            btnCE.Location = new Point(165, 145);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(111, 69);
            btnCE.TabIndex = 4;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = true;
            btnCE.Click += btnCE_Click;
            // 
            // btnKali
            // 
            btnKali.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKali.ForeColor = Color.FromArgb(0, 192, 192);
            btnKali.Location = new Point(450, 145);
            btnKali.Name = "btnKali";
            btnKali.Size = new Size(111, 69);
            btnKali.TabIndex = 5;
            btnKali.Text = "X";
            btnKali.UseVisualStyleBackColor = true;
            btnKali.Click += btnOperator_Click;
            // 
            // btnBagi
            // 
            btnBagi.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBagi.ForeColor = Color.FromArgb(0, 192, 192);
            btnBagi.Location = new Point(450, 220);
            btnBagi.Name = "btnBagi";
            btnBagi.Size = new Size(111, 69);
            btnBagi.TabIndex = 9;
            btnBagi.Text = ":";
            btnBagi.UseVisualStyleBackColor = true;
            btnBagi.Click += btnOperator_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn8.Location = new Point(165, 220);
            btn8.Name = "btn8";
            btn8.Size = new Size(111, 69);
            btn8.TabIndex = 8;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btnAngka_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn9.Location = new Point(310, 220);
            btn9.Name = "btn9";
            btn9.Size = new Size(111, 69);
            btn9.TabIndex = 7;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btnAngka_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn7.Location = new Point(21, 220);
            btn7.Name = "btn7";
            btn7.Size = new Size(111, 69);
            btn7.TabIndex = 6;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btnAngka_Click;
            // 
            // btnKurang
            // 
            btnKurang.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKurang.ForeColor = Color.FromArgb(0, 192, 192);
            btnKurang.Location = new Point(450, 295);
            btnKurang.Name = "btnKurang";
            btnKurang.Size = new Size(111, 69);
            btnKurang.TabIndex = 13;
            btnKurang.Text = "-";
            btnKurang.UseVisualStyleBackColor = true;
            btnKurang.Click += btnOperator_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn5.Location = new Point(165, 295);
            btn5.Name = "btn5";
            btn5.Size = new Size(111, 69);
            btn5.TabIndex = 12;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btnAngka_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn6.Location = new Point(310, 295);
            btn6.Name = "btn6";
            btn6.Size = new Size(111, 69);
            btn6.TabIndex = 11;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btnAngka_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn4.Location = new Point(21, 295);
            btn4.Name = "btn4";
            btn4.Size = new Size(111, 69);
            btn4.TabIndex = 10;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btnAngka_Click;
            // 
            // btnTambah
            // 
            btnTambah.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.FromArgb(0, 192, 192);
            btnTambah.Location = new Point(450, 370);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(111, 69);
            btnTambah.TabIndex = 17;
            btnTambah.Text = "+";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnOperator_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn2.Location = new Point(165, 370);
            btn2.Name = "btn2";
            btn2.Size = new Size(111, 69);
            btn2.TabIndex = 16;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btnAngka_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn3.Location = new Point(310, 370);
            btn3.Name = "btn3";
            btn3.Size = new Size(111, 69);
            btn3.TabIndex = 15;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btnAngka_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(21, 370);
            btn1.Name = "btn1";
            btn1.Size = new Size(111, 69);
            btn1.TabIndex = 14;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btnAngka_Click;
            // 
            // btnSD
            // 
            btnSD.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSD.ForeColor = Color.FromArgb(0, 192, 192);
            btnSD.Location = new Point(450, 445);
            btnSD.Name = "btnSD";
            btnSD.Size = new Size(111, 69);
            btnSD.TabIndex = 21;
            btnSD.Text = "=";
            btnSD.UseVisualStyleBackColor = true;
            btnSD.Click += btnOperator_Click;
            // 
            // btn0
            // 
            btn0.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn0.Location = new Point(165, 445);
            btn0.Name = "btn0";
            btn0.Size = new Size(111, 69);
            btn0.TabIndex = 20;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += btnAngka_Click;
            // 
            // btnPM
            // 
            btnPM.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPM.Location = new Point(310, 445);
            btnPM.Name = "btnPM";
            btnPM.Size = new Size(111, 69);
            btnPM.TabIndex = 19;
            btnPM.Text = "+/-";
            btnPM.UseVisualStyleBackColor = true;
            btnPM.Click += btnPM_Click;
            // 
            // btnKoma
            // 
            btnKoma.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKoma.Location = new Point(21, 445);
            btnKoma.Name = "btnKoma";
            btnKoma.Size = new Size(111, 69);
            btnKoma.TabIndex = 18;
            btnKoma.Text = ",";
            btnKoma.UseVisualStyleBackColor = true;
            btnKoma.Click += btnKoma_Click;
            // 
            // KalkulatorSederhana
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 545);
            Controls.Add(btnSD);
            Controls.Add(btn0);
            Controls.Add(btnPM);
            Controls.Add(btnKoma);
            Controls.Add(btnTambah);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btn1);
            Controls.Add(btnKurang);
            Controls.Add(btn5);
            Controls.Add(btn6);
            Controls.Add(btn4);
            Controls.Add(btnBagi);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btn7);
            Controls.Add(btnKali);
            Controls.Add(btnCE);
            Controls.Add(btnHapus);
            Controls.Add(btnC);
            Controls.Add(textUtama);
            Controls.Add(textTemp);
            Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "KalkulatorSederhana";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KalkulatorSederhana";
            Load += KalkulatorSederhana_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textTemp;
        private TextBox textUtama;
        private Button btnC;
        private Button btnHapus;
        private Button btnCE;
        private Button btnKali;
        private Button btnBagi;
        private Button btn8;
        private Button btn9;
        private Button btn7;
        private Button btnKurang;
        private Button btn5;
        private Button btn6;
        private Button btn4;
        private Button btnTambah;
        private Button btn2;
        private Button btn3;
        private Button btn1;
        private Button btnSD;
        private Button btn0;
        private Button btnPM;
        private Button btnKoma;
    }
}
