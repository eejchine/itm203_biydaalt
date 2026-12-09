namespace BIY_DAALT
{
    partial class FormTulaan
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
            components = new System.ComponentModel.Container();
            picTalbar = new PictureBox();
            lstLog = new ListBox();
            btnDovtloh = new Button();
            btnHuchtei = new Button();
            btnHamgaalah = new Button();
            btnEm = new Button();
            btnButsah = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picTalbar).BeginInit();
            SuspendLayout();
            // 
            // picTalbar
            // 
            picTalbar.BackColor = Color.FromArgb(38, 33, 60);
            picTalbar.Location = new Point(20, 52);
            picTalbar.Name = "picTalbar";
            picTalbar.Size = new Size(840, 330);
            picTalbar.TabIndex = 0;
            picTalbar.TabStop = false;
            picTalbar.Click += picTalbar_Click;
            picTalbar.Paint += picTalbar_Paint;
            // 
            // lstLog
            // 
            lstLog.BackColor = Color.FromArgb(38, 33, 60);
            lstLog.BorderStyle = BorderStyle.None;
            lstLog.Font = new Font("Segoe UI", 11F);
            lstLog.ForeColor = Color.White;
            lstLog.IntegralHeight = false;
            lstLog.ItemHeight = 20;
            lstLog.Location = new Point(20, 394);
            lstLog.Name = "lstLog";
            lstLog.SelectionMode = SelectionMode.None;
            lstLog.Size = new Size(840, 108);
            lstLog.TabIndex = 1;
            lstLog.TabStop = false;
            // 
            // btnDovtloh
            // 
            btnDovtloh.BackColor = Color.FromArgb(200, 50, 60);
            btnDovtloh.Cursor = Cursors.Hand;
            btnDovtloh.FlatAppearance.BorderSize = 0;
            btnDovtloh.FlatStyle = FlatStyle.Flat;
            btnDovtloh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDovtloh.ForeColor = Color.White;
            btnDovtloh.Location = new Point(20, 514);
            btnDovtloh.Name = "btnDovtloh";
            btnDovtloh.Size = new Size(160, 66);
            btnDovtloh.TabIndex = 2;
            btnDovtloh.Text = " Довтлох";
            btnDovtloh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDovtloh.UseVisualStyleBackColor = false;
            btnDovtloh.Click += btnDovtloh_Click;
            // 
            // btnHuchtei
            // 
            btnHuchtei.BackColor = Color.FromArgb(120, 75, 180);
            btnHuchtei.Cursor = Cursors.Hand;
            btnHuchtei.FlatAppearance.BorderSize = 0;
            btnHuchtei.FlatStyle = FlatStyle.Flat;
            btnHuchtei.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnHuchtei.ForeColor = Color.White;
            btnHuchtei.Location = new Point(190, 514);
            btnHuchtei.Name = "btnHuchtei";
            btnHuchtei.Size = new Size(160, 66);
            btnHuchtei.TabIndex = 3;
            btnHuchtei.Text = " Хүчтэй";
            btnHuchtei.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuchtei.UseVisualStyleBackColor = false;
            btnHuchtei.Click += btnHuchtei_Click;
            // 
            // btnHamgaalah
            // 
            btnHamgaalah.BackColor = Color.FromArgb(60, 100, 190);
            btnHamgaalah.Cursor = Cursors.Hand;
            btnHamgaalah.FlatAppearance.BorderSize = 0;
            btnHamgaalah.FlatStyle = FlatStyle.Flat;
            btnHamgaalah.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnHamgaalah.ForeColor = Color.White;
            btnHamgaalah.Location = new Point(360, 514);
            btnHamgaalah.Name = "btnHamgaalah";
            btnHamgaalah.Size = new Size(160, 66);
            btnHamgaalah.TabIndex = 4;
            btnHamgaalah.Text = " Хамгаалах";
            btnHamgaalah.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHamgaalah.UseVisualStyleBackColor = false;
            btnHamgaalah.Click += btnHamgaalah_Click;
            // 
            // btnEm
            // 
            btnEm.BackColor = Color.FromArgb(50, 150, 80);
            btnEm.Cursor = Cursors.Hand;
            btnEm.FlatAppearance.BorderSize = 0;
            btnEm.FlatStyle = FlatStyle.Flat;
            btnEm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEm.ForeColor = Color.White;
            btnEm.Location = new Point(530, 514);
            btnEm.Name = "btnEm";
            btnEm.Size = new Size(160, 66);
            btnEm.TabIndex = 5;
            btnEm.Text = " Эм уух";
            btnEm.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEm.UseVisualStyleBackColor = false;
            btnEm.Click += btnEm_Click;
            // 
            // btnButsah
            // 
            btnButsah.BackColor = Color.FromArgb(80, 76, 105);
            btnButsah.Cursor = Cursors.Hand;
            btnButsah.FlatAppearance.BorderSize = 0;
            btnButsah.FlatStyle = FlatStyle.Flat;
            btnButsah.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnButsah.ForeColor = Color.White;
            btnButsah.Location = new Point(700, 514);
            btnButsah.Name = "btnButsah";
            btnButsah.Size = new Size(160, 66);
            btnButsah.TabIndex = 6;
            btnButsah.Text = " Буцах";
            btnButsah.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnButsah.UseVisualStyleBackColor = false;
            btnButsah.Click += btnButsah_Click;
            // 
            // timer1
            // 
            timer1.Interval = 15;
            timer1.Tick += timer1_Tick;
            // 
            // FormTulaan
            // 
            FormClosing += FormTulaan_FormClosing;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 16, 36);
            ClientSize = new Size(880, 600);
            Controls.Add(picTalbar);
            Controls.Add(lstLog);
            Controls.Add(btnDovtloh);
            Controls.Add(btnHuchtei);
            Controls.Add(btnHamgaalah);
            Controls.Add(btnEm);
            Controls.Add(btnButsah);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormTulaan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Тулаан";
            Load += FormTulaan_Load;
            ((System.ComponentModel.ISupportInitialize)picTalbar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picTalbar;
        private ListBox lstLog;
        private Button btnDovtloh;
        private Button btnHuchtei;
        private Button btnHamgaalah;
        private Button btnEm;
        private Button btnButsah;
        private System.Windows.Forms.Timer timer1;
    }
}
