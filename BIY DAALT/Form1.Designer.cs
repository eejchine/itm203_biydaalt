namespace BIY_DAALT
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
            picLogo = new PictureBox();
            lblGarchig = new Label();
            lblNer = new Label();
            txtNer = new TextBox();
            lblNuuts = new Label();
            txtNuuts = new TextBox();
            btnNevtreh = new Button();
            btnBurtguuleh = new Button();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Location = new Point(150, 20);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(120, 120);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(0, 145);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(420, 45);
            lblGarchig.TabIndex = 1;
            lblGarchig.Text = "БААТРЫН ТУЛААН";
            lblGarchig.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNer
            // 
            lblNer.BackColor = Color.Transparent;
            lblNer.Font = new Font("Segoe UI", 10F);
            lblNer.ForeColor = Color.White;
            lblNer.Location = new Point(70, 205);
            lblNer.Name = "lblNer";
            lblNer.Size = new Size(280, 24);
            lblNer.TabIndex = 2;
            lblNer.Text = "Тоглогчийн нэр";
            lblNer.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNer
            // 
            txtNer.Font = new Font("Segoe UI", 12F);
            txtNer.Location = new Point(70, 230);
            txtNer.MaxLength = 20;
            txtNer.Name = "txtNer";
            txtNer.Size = new Size(280, 29);
            txtNer.TabIndex = 3;
            // 
            // lblNuuts
            // 
            lblNuuts.BackColor = Color.Transparent;
            lblNuuts.Font = new Font("Segoe UI", 10F);
            lblNuuts.ForeColor = Color.White;
            lblNuuts.Location = new Point(70, 268);
            lblNuuts.Name = "lblNuuts";
            lblNuuts.Size = new Size(280, 24);
            lblNuuts.TabIndex = 4;
            lblNuuts.Text = "Нууц үг";
            lblNuuts.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNuuts
            // 
            txtNuuts.Font = new Font("Segoe UI", 12F);
            txtNuuts.Location = new Point(70, 293);
            txtNuuts.MaxLength = 30;
            txtNuuts.Name = "txtNuuts";
            txtNuuts.Size = new Size(280, 29);
            txtNuuts.TabIndex = 5;
            txtNuuts.UseSystemPasswordChar = true;
            // 
            // btnNevtreh
            // 
            btnNevtreh.BackColor = Color.FromArgb(255, 200, 60);
            btnNevtreh.Cursor = Cursors.Hand;
            btnNevtreh.FlatAppearance.BorderSize = 0;
            btnNevtreh.FlatStyle = FlatStyle.Flat;
            btnNevtreh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnNevtreh.ForeColor = Color.FromArgb(28, 25, 44);
            btnNevtreh.Location = new Point(70, 350);
            btnNevtreh.Name = "btnNevtreh";
            btnNevtreh.Size = new Size(280, 45);
            btnNevtreh.TabIndex = 6;
            btnNevtreh.Text = "Нэвтрэх";
            btnNevtreh.UseVisualStyleBackColor = false;
            btnNevtreh.Click += btnNevtreh_Click;
            // 
            // btnBurtguuleh
            // 
            btnBurtguuleh.BackColor = Color.FromArgb(80, 76, 105);
            btnBurtguuleh.Cursor = Cursors.Hand;
            btnBurtguuleh.FlatAppearance.BorderSize = 0;
            btnBurtguuleh.FlatStyle = FlatStyle.Flat;
            btnBurtguuleh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBurtguuleh.ForeColor = Color.White;
            btnBurtguuleh.Location = new Point(70, 405);
            btnBurtguuleh.Name = "btnBurtguuleh";
            btnBurtguuleh.Size = new Size(280, 45);
            btnBurtguuleh.TabIndex = 7;
            btnBurtguuleh.Text = "Шинээр бүртгүүлэх";
            btnBurtguuleh.UseVisualStyleBackColor = false;
            btnBurtguuleh.Click += btnBurtguuleh_Click;
            // 
            // Form1
            // 
            AcceptButton = btnNevtreh;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 25, 44);
            ClientSize = new Size(420, 490);
            Controls.Add(picLogo);
            Controls.Add(lblGarchig);
            Controls.Add(lblNer);
            Controls.Add(txtNer);
            Controls.Add(lblNuuts);
            Controls.Add(txtNuuts);
            Controls.Add(btnNevtreh);
            Controls.Add(btnBurtguuleh);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Баатрын тулаан - Нэвтрэх";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picLogo;
        private Label lblGarchig;
        private Label lblNer;
        private TextBox txtNer;
        private Label lblNuuts;
        private TextBox txtNuuts;
        private Button btnNevtreh;
        private Button btnBurtguuleh;
    }
}
