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
            lblSongoh = new Label();
            cmbMangas = new ComboBox();
            btnEhleh = new Button();
            lblShagnal = new Label();
            pnlBaatar = new Panel();
            lblBaatarNer = new Label();
            picBaatar = new PictureBox();
            pnlBaatarHuree = new Panel();
            pnlBaatarAmi = new Panel();
            lblBaatarAmi = new Label();
            lblBaatarHohirol = new Label();
            pnlMangas = new Panel();
            lblMangasNer = new Label();
            picMangas = new PictureBox();
            pnlMangasHuree = new Panel();
            pnlMangasAmi = new Panel();
            lblMangasAmi = new Label();
            lblMangasHohirol = new Label();
            lstLog = new ListBox();
            btnDovtloh = new Button();
            btnHuchtei = new Button();
            btnEm = new Button();
            btnZugtah = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picBaatar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMangas).BeginInit();
            pnlBaatar.SuspendLayout();
            pnlBaatarHuree.SuspendLayout();
            pnlMangas.SuspendLayout();
            pnlMangasHuree.SuspendLayout();
            SuspendLayout();
            // 
            // lblSongoh
            // 
            lblSongoh.BackColor = Color.Transparent;
            lblSongoh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSongoh.ForeColor = Color.White;
            lblSongoh.Location = new Point(20, 18);
            lblSongoh.Name = "lblSongoh";
            lblSongoh.Size = new Size(70, 30);
            lblSongoh.TabIndex = 0;
            lblSongoh.Text = "Мангас:";
            lblSongoh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbMangas
            // 
            cmbMangas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMangas.Font = new Font("Segoe UI", 12F);
            cmbMangas.FormattingEnabled = true;
            cmbMangas.Location = new Point(95, 19);
            cmbMangas.Name = "cmbMangas";
            cmbMangas.Size = new Size(250, 29);
            cmbMangas.TabIndex = 1;
            cmbMangas.SelectedIndexChanged += cmbMangas_SelectedIndexChanged;
            // 
            // btnEhleh
            // 
            btnEhleh.BackColor = Color.FromArgb(255, 200, 60);
            btnEhleh.Cursor = Cursors.Hand;
            btnEhleh.FlatAppearance.BorderSize = 0;
            btnEhleh.FlatStyle = FlatStyle.Flat;
            btnEhleh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEhleh.ForeColor = Color.FromArgb(28, 25, 44);
            btnEhleh.Location = new Point(360, 14);
            btnEhleh.Name = "btnEhleh";
            btnEhleh.Size = new Size(160, 38);
            btnEhleh.TabIndex = 2;
            btnEhleh.Text = "Тулаан эхлэх";
            btnEhleh.UseVisualStyleBackColor = false;
            btnEhleh.Click += btnEhleh_Click;
            // 
            // lblShagnal
            // 
            lblShagnal.BackColor = Color.Transparent;
            lblShagnal.Font = new Font("Segoe UI", 11F);
            lblShagnal.ForeColor = Color.FromArgb(255, 200, 60);
            lblShagnal.Location = new Point(535, 18);
            lblShagnal.Name = "lblShagnal";
            lblShagnal.Size = new Size(305, 30);
            lblShagnal.TabIndex = 3;
            lblShagnal.Text = "Шагнал";
            lblShagnal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlBaatar
            // 
            pnlBaatar.Controls.Add(lblBaatarNer);
            pnlBaatar.Controls.Add(picBaatar);
            pnlBaatar.Controls.Add(pnlBaatarHuree);
            pnlBaatar.Controls.Add(lblBaatarAmi);
            pnlBaatar.Controls.Add(lblBaatarHohirol);
            pnlBaatar.BackColor = Color.FromArgb(42, 38, 64);
            pnlBaatar.Location = new Point(20, 70);
            pnlBaatar.Name = "pnlBaatar";
            pnlBaatar.Size = new Size(260, 305);
            pnlBaatar.TabIndex = 4;
            // 
            // lblBaatarNer
            // 
            lblBaatarNer.BackColor = Color.Transparent;
            lblBaatarNer.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBaatarNer.ForeColor = Color.FromArgb(255, 200, 60);
            lblBaatarNer.Location = new Point(0, 10);
            lblBaatarNer.Name = "lblBaatarNer";
            lblBaatarNer.Size = new Size(260, 30);
            lblBaatarNer.TabIndex = 0;
            lblBaatarNer.Text = "Нэр";
            lblBaatarNer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picBaatar
            // 
            picBaatar.BackColor = Color.Transparent;
            picBaatar.Location = new Point(50, 45);
            picBaatar.Name = "picBaatar";
            picBaatar.Size = new Size(160, 160);
            picBaatar.SizeMode = PictureBoxSizeMode.Zoom;
            picBaatar.TabIndex = 1;
            picBaatar.TabStop = false;
            // 
            // pnlBaatarHuree
            // 
            pnlBaatarHuree.Controls.Add(pnlBaatarAmi);
            pnlBaatarHuree.BackColor = Color.FromArgb(28, 25, 44);
            pnlBaatarHuree.Location = new Point(20, 218);
            pnlBaatarHuree.Name = "pnlBaatarHuree";
            pnlBaatarHuree.Size = new Size(220, 22);
            pnlBaatarHuree.TabIndex = 2;
            // 
            // pnlBaatarAmi
            // 
            pnlBaatarAmi.BackColor = Color.FromArgb(50, 150, 80);
            pnlBaatarAmi.Location = new Point(0, 0);
            pnlBaatarAmi.Name = "pnlBaatarAmi";
            pnlBaatarAmi.Size = new Size(220, 22);
            pnlBaatarAmi.TabIndex = 0;
            // 
            // lblBaatarAmi
            // 
            lblBaatarAmi.BackColor = Color.Transparent;
            lblBaatarAmi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBaatarAmi.ForeColor = Color.White;
            lblBaatarAmi.Location = new Point(0, 242);
            lblBaatarAmi.Name = "lblBaatarAmi";
            lblBaatarAmi.Size = new Size(260, 24);
            lblBaatarAmi.TabIndex = 3;
            lblBaatarAmi.Text = "0 / 0";
            lblBaatarAmi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBaatarHohirol
            // 
            lblBaatarHohirol.BackColor = Color.Transparent;
            lblBaatarHohirol.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBaatarHohirol.ForeColor = Color.FromArgb(255, 120, 120);
            lblBaatarHohirol.Location = new Point(0, 266);
            lblBaatarHohirol.Name = "lblBaatarHohirol";
            lblBaatarHohirol.Size = new Size(260, 34);
            lblBaatarHohirol.TabIndex = 4;
            lblBaatarHohirol.Text = "";
            lblBaatarHohirol.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMangas
            // 
            pnlMangas.Controls.Add(lblMangasNer);
            pnlMangas.Controls.Add(picMangas);
            pnlMangas.Controls.Add(pnlMangasHuree);
            pnlMangas.Controls.Add(lblMangasAmi);
            pnlMangas.Controls.Add(lblMangasHohirol);
            pnlMangas.BackColor = Color.FromArgb(42, 38, 64);
            pnlMangas.Location = new Point(580, 70);
            pnlMangas.Name = "pnlMangas";
            pnlMangas.Size = new Size(260, 305);
            pnlMangas.TabIndex = 5;
            // 
            // lblMangasNer
            // 
            lblMangasNer.BackColor = Color.Transparent;
            lblMangasNer.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMangasNer.ForeColor = Color.FromArgb(255, 200, 60);
            lblMangasNer.Location = new Point(0, 10);
            lblMangasNer.Name = "lblMangasNer";
            lblMangasNer.Size = new Size(260, 30);
            lblMangasNer.TabIndex = 0;
            lblMangasNer.Text = "Нэр";
            lblMangasNer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picMangas
            // 
            picMangas.BackColor = Color.Transparent;
            picMangas.Location = new Point(50, 45);
            picMangas.Name = "picMangas";
            picMangas.Size = new Size(160, 160);
            picMangas.SizeMode = PictureBoxSizeMode.Zoom;
            picMangas.TabIndex = 1;
            picMangas.TabStop = false;
            // 
            // pnlMangasHuree
            // 
            pnlMangasHuree.Controls.Add(pnlMangasAmi);
            pnlMangasHuree.BackColor = Color.FromArgb(28, 25, 44);
            pnlMangasHuree.Location = new Point(20, 218);
            pnlMangasHuree.Name = "pnlMangasHuree";
            pnlMangasHuree.Size = new Size(220, 22);
            pnlMangasHuree.TabIndex = 2;
            // 
            // pnlMangasAmi
            // 
            pnlMangasAmi.BackColor = Color.FromArgb(200, 50, 60);
            pnlMangasAmi.Location = new Point(0, 0);
            pnlMangasAmi.Name = "pnlMangasAmi";
            pnlMangasAmi.Size = new Size(220, 22);
            pnlMangasAmi.TabIndex = 0;
            // 
            // lblMangasAmi
            // 
            lblMangasAmi.BackColor = Color.Transparent;
            lblMangasAmi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMangasAmi.ForeColor = Color.White;
            lblMangasAmi.Location = new Point(0, 242);
            lblMangasAmi.Name = "lblMangasAmi";
            lblMangasAmi.Size = new Size(260, 24);
            lblMangasAmi.TabIndex = 3;
            lblMangasAmi.Text = "0 / 0";
            lblMangasAmi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMangasHohirol
            // 
            lblMangasHohirol.BackColor = Color.Transparent;
            lblMangasHohirol.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMangasHohirol.ForeColor = Color.FromArgb(255, 120, 120);
            lblMangasHohirol.Location = new Point(0, 266);
            lblMangasHohirol.Name = "lblMangasHohirol";
            lblMangasHohirol.Size = new Size(260, 34);
            lblMangasHohirol.TabIndex = 4;
            lblMangasHohirol.Text = "";
            lblMangasHohirol.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lstLog
            // 
            lstLog.BackColor = Color.FromArgb(42, 38, 64);
            lstLog.BorderStyle = BorderStyle.None;
            lstLog.Font = new Font("Segoe UI", 10F);
            lstLog.ForeColor = Color.White;
            lstLog.HorizontalScrollbar = true;
            lstLog.IntegralHeight = false;
            lstLog.ItemHeight = 17;
            lstLog.Location = new Point(300, 70);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(260, 305);
            lstLog.TabIndex = 6;
            // 
            // btnDovtloh
            // 
            btnDovtloh.BackColor = Color.FromArgb(200, 50, 60);
            btnDovtloh.Cursor = Cursors.Hand;
            btnDovtloh.FlatAppearance.BorderSize = 0;
            btnDovtloh.FlatStyle = FlatStyle.Flat;
            btnDovtloh.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnDovtloh.ForeColor = Color.White;
            btnDovtloh.Location = new Point(20, 392);
            btnDovtloh.Name = "btnDovtloh";
            btnDovtloh.Size = new Size(196, 60);
            btnDovtloh.TabIndex = 7;
            btnDovtloh.Text = "Довтлох";
            btnDovtloh.UseVisualStyleBackColor = false;
            btnDovtloh.Click += btnDovtloh_Click;
            // 
            // btnHuchtei
            // 
            btnHuchtei.BackColor = Color.FromArgb(120, 75, 180);
            btnHuchtei.Cursor = Cursors.Hand;
            btnHuchtei.FlatAppearance.BorderSize = 0;
            btnHuchtei.FlatStyle = FlatStyle.Flat;
            btnHuchtei.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnHuchtei.ForeColor = Color.White;
            btnHuchtei.Location = new Point(228, 392);
            btnHuchtei.Name = "btnHuchtei";
            btnHuchtei.Size = new Size(196, 60);
            btnHuchtei.TabIndex = 8;
            btnHuchtei.Text = "Хүчтэй цохилт";
            btnHuchtei.UseVisualStyleBackColor = false;
            btnHuchtei.Click += btnHuchtei_Click;
            // 
            // btnEm
            // 
            btnEm.BackColor = Color.FromArgb(50, 150, 80);
            btnEm.Cursor = Cursors.Hand;
            btnEm.FlatAppearance.BorderSize = 0;
            btnEm.FlatStyle = FlatStyle.Flat;
            btnEm.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnEm.ForeColor = Color.White;
            btnEm.Location = new Point(436, 392);
            btnEm.Name = "btnEm";
            btnEm.Size = new Size(196, 60);
            btnEm.TabIndex = 9;
            btnEm.Text = "Эм уух";
            btnEm.UseVisualStyleBackColor = false;
            btnEm.Click += btnEm_Click;
            // 
            // btnZugtah
            // 
            btnZugtah.BackColor = Color.FromArgb(80, 76, 105);
            btnZugtah.Cursor = Cursors.Hand;
            btnZugtah.FlatAppearance.BorderSize = 0;
            btnZugtah.FlatStyle = FlatStyle.Flat;
            btnZugtah.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnZugtah.ForeColor = Color.White;
            btnZugtah.Location = new Point(644, 392);
            btnZugtah.Name = "btnZugtah";
            btnZugtah.Size = new Size(196, 60);
            btnZugtah.TabIndex = 10;
            btnZugtah.Text = "Зугтах";
            btnZugtah.UseVisualStyleBackColor = false;
            btnZugtah.Click += btnZugtah_Click;
            // 
            // timer1
            // 
            timer1.Interval = 600;
            timer1.Tick += timer1_Tick;
            // 
            // FormTulaan
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 25, 44);
            ClientSize = new Size(860, 470);
            Controls.Add(lblSongoh);
            Controls.Add(cmbMangas);
            Controls.Add(btnEhleh);
            Controls.Add(lblShagnal);
            Controls.Add(pnlBaatar);
            Controls.Add(pnlMangas);
            Controls.Add(lstLog);
            Controls.Add(btnDovtloh);
            Controls.Add(btnHuchtei);
            Controls.Add(btnEm);
            Controls.Add(btnZugtah);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormTulaan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Тулаан";
            Load += FormTulaan_Load;
            ((System.ComponentModel.ISupportInitialize)picBaatar).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMangas).EndInit();
            pnlBaatar.ResumeLayout(false);
            pnlBaatarHuree.ResumeLayout(false);
            pnlMangas.ResumeLayout(false);
            pnlMangasHuree.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSongoh;
        private ComboBox cmbMangas;
        private Button btnEhleh;
        private Label lblShagnal;
        private Panel pnlBaatar;
        private Label lblBaatarNer;
        private PictureBox picBaatar;
        private Panel pnlBaatarHuree;
        private Panel pnlBaatarAmi;
        private Label lblBaatarAmi;
        private Label lblBaatarHohirol;
        private Panel pnlMangas;
        private Label lblMangasNer;
        private PictureBox picMangas;
        private Panel pnlMangasHuree;
        private Panel pnlMangasAmi;
        private Label lblMangasAmi;
        private Label lblMangasHohirol;
        private ListBox lstLog;
        private Button btnDovtloh;
        private Button btnHuchtei;
        private Button btnEm;
        private Button btnZugtah;
        private System.Windows.Forms.Timer timer1;
    }
}
