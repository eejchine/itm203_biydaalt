namespace BIY_DAALT
{
    partial class FormTsunh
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
            lblGarchig = new Label();
            lblTailbar = new Label();
            flpTsunh = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(38, 48);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(250, 48);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "ЦҮНХ";
            lblGarchig.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTailbar
            // 
            lblTailbar.BackColor = Color.Transparent;
            lblTailbar.Font = new Font("Segoe UI", 10F);
            lblTailbar.ForeColor = Color.FromArgb(180, 175, 200);
            lblTailbar.Location = new Point(340, 48);
            lblTailbar.Name = "lblTailbar";
            lblTailbar.Size = new Size(500, 48);
            lblTailbar.TabIndex = 1;
            lblTailbar.Text = "Зэвсэг, хуяг дээр дарж өмсөнө. Эмийг тулааны үед ууна.";
            lblTailbar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpTsunh
            // 
            flpTsunh.AutoScroll = true;
            flpTsunh.BackColor = Color.Transparent;
            flpTsunh.Location = new Point(38, 108);
            flpTsunh.Name = "flpTsunh";
            flpTsunh.Size = new Size(830, 468);
            flpTsunh.TabIndex = 2;
            // 
            // FormTsunh
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 16, 36);
            ClientSize = new Size(880, 590);
            Controls.Add(lblGarchig);
            Controls.Add(lblTailbar);
            Controls.Add(flpTsunh);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormTsunh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Цүнх";
            Load += FormTsunh_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGarchig;
        private Label lblTailbar;
        private FlowLayoutPanel flpTsunh;
    }
}
